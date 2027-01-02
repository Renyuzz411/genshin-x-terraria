using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// EchoPlayer 的技能运行时 partial：E/Q 槽实例与计时、施法入口、回能钩子。
	/// 本文件属 Core 层，禁止反向引用 Content 命名空间；技能实例由 Content 层
	/// 在 Mod.Load 时通过 SkillProvider 注入（见 TeyvatEcho.Load），M8 再接反射/工厂。
	/// </summary>
	public partial class EchoPlayer : ModPlayer
	{
		/// <summary>当前激活的 E/Q 技能实例（运行时状态，不存盘）。</summary>
		public ISkill ActiveSkillE;
		public ISkill ActiveSkillQ;

		/// <summary>E/Q 技能持续时间计时器（不存盘）：从 0 起自增，技能置负值请求结束。</summary>
		public int SkillETimer;
		public int SkillQTimer;

		/// <summary>E/Q 技能冷却最大值（HUD 倒计时比例用；运行时，不存盘）。</summary>
		public int SkillECooldownMax;
		public int SkillQCooldownMax;

		/// <summary>技能实例提供者：Player + 槽位 → 实例（按形态/元素路由），null 表示该槽位无技能。</summary>
		public static Func<Player, SkillSlot, ISkill> SkillProvider;

		/// <summary>按了技能键但该槽位无技能（null）时的回调（Content 层给提示用；可空）。</summary>
		public static Action<Player, SkillSlot> SkillBlockedHandler;

		/// <summary>增加能量；Energy 的钳制统一在此一处（0~EchoTuning.EnergyMax）。</summary>
		public void AddEnergy(float delta) => Energy = MathHelper.Clamp(Energy + delta, 0f, EchoTuning.EnergyMax);

		private static ISkill GetSkillInstance(Player player, SkillSlot slot)
		{
			return SkillProvider?.Invoke(player, slot);
		}

		/// <summary>清空技能运行时状态（Initialize 调用；不存盘）。</summary>
		public void ResetSkillRuntime()
		{
			ActiveSkillE = null;
			ActiveSkillQ = null;
			SkillETimer = 0;
			SkillQTimer = 0;
			SkillECooldownMax = 0;
			SkillQCooldownMax = 0;
		}

		/// <summary>
		/// 尝试施放槽位技能。无实例 / 冷却中 / 能量不足 / CanCast 拒绝 → 静默返回 false；
		/// 冷却提示由 ProcessTriggers 负责（T2 选项 A，全程保持一致）。
		/// </summary>
		public bool TryCast(SkillSlot slot)
		{
			// M3：未激活形态不能施放技能（静默）
			if (!FormActive) {
				return false;
			}
			// M8-A：引导中（长按 E 等）防重入
			if ((slot == SkillSlot.E && ActiveSkillE != null) || (slot == SkillSlot.Q && ActiveSkillQ != null)) {
				return false;
			}
			ISkill skill = GetSkillInstance(Player, slot);
			if (skill == null) {
				SkillBlockedHandler?.Invoke(Player, slot);
				return false;
			}
			if ((slot == SkillSlot.E && SkillECooldown > 0) || (slot == SkillSlot.Q && SkillQCooldown > 0)) {
				// C2 岩柱 E 等充能型技能：冷却条显示的是「下一段充能倒计时」，只要还有充能就能再放一次
				bool coolingOk = slot == SkillSlot.E && skill is ICoolingCastable coolable && coolable.CanCastWhileCooling(Player, this);
				if (!coolingOk) {
					return false;
				}
			}
			float cost = skill.EnergyCostFor(Player, this);
			if (Energy < cost) {
				return false;
			}
			if (!skill.CanCast(Player, this)) {
				return false;
			}
			AddEnergy(-cost);
			if (slot == SkillSlot.E) {
				// 充能型技能在充能倒计时进行中再放一次时不重置倒计时（保留已走的充能进度）
				if (!(skill is ICoolingCastable) || SkillECooldown <= 0) {
					SkillECooldown = skill.CooldownTicks;
					SkillECooldownMax = skill.CooldownTicks;
				}
				ActiveSkillE = skill;
				SkillETimer = 0;
			}
			else {
				SkillQCooldown = skill.CooldownTicks;
				SkillQCooldownMax = skill.CooldownTicks;
				ActiveSkillQ = skill;
				SkillQTimer = 0;
			}
			skill.Cast(Player, this);
			return true;
		}

		/// <summary>每帧技能计时：Timer 从 0 起自增，技能把 Timer 置负 → 调 OnEnd 并清空。</summary>
		public void TickSkills()
		{
			if (ActiveSkillE != null) {
				SkillETimer++;
				ActiveSkillE.OnTick(Player, this, ref SkillETimer);
				if (SkillETimer < 0) {
					ActiveSkillE.OnEnd(Player, this);
					ActiveSkillE = null;
					SkillETimer = 0;
				}
			}
			if (ActiveSkillQ != null) {
				SkillQTimer++;
				ActiveSkillQ.OnTick(Player, this, ref SkillQTimer);
				if (SkillQTimer < 0) {
					ActiveSkillQ.OnEnd(Player, this);
					ActiveSkillQ = null;
					SkillQTimer = 0;
				}
			}
		}

		/// <summary>中断进行中的技能（取消形态时调用）：OnEnd → 清空 → 计时归零；不碰冷却及其 Max。</summary>
		public void CancelActiveSkills()
		{
			if (ActiveSkillE != null) {
				ActiveSkillE.OnEnd(Player, this);
				ActiveSkillE = null;
				SkillETimer = 0;
			}
			if (ActiveSkillQ != null) {
				ActiveSkillQ.OnEnd(Player, this);
				ActiveSkillQ = null;
				SkillQTimer = 0;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
			=> AddEnergy(System.Math.Min(EchoTuning.EnergyPerHitCap, damageDone / EchoTuning.EnergyHitDivisor));

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (proj.owner != Player.whoAmI) {
				return;
			}
			AddEnergy(System.Math.Min(EchoTuning.EnergyPerHitCap, damageDone / EchoTuning.EnergyHitDivisor));
		}
	}
}
