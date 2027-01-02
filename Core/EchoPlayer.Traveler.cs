using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>EchoPlayer 的旅行者 partial（M8-A）：共鸣 3s 增伤窗口 / C6 内置冷却 / 命座读取 / 技能伤害倍率。</summary>
	public partial class EchoPlayer : ModPlayer
	{
		public int TravelerResonanceWindow;
		public int TravelerC6Cooldown;

		/// <summary>C4 护盾：剩余吸收量（0 = 无护盾）与剩余帧数。</summary>
		public int TravelerShield;
		public int TravelerShieldTimer;

		/// <summary>C2 岩柱 E 两段充能：当前可用段数（0..GeoPillarChargeMax；C0/C1 不使用，靠普通冷却）。</summary>
		public int GeoPillarCharges;

		/// <summary>风涡长按进行中（每帧 ResetEffects 清零、长按 OnTick 置 true；PostUpdateRunSpeeds 用它套移速减速）。</summary>
		public bool TravelerVortexHolding;

		/// <summary>移速修正：风涡长按 75% 减速（×0.25）；无元素被动 +10%（×1.1）。两者互斥（长按只发生在风元素）。</summary>
		public override void PostUpdateRunSpeeds()
		{
			if (TravelerVortexHolding) {
				float mult = EchoTuning.TravelerVortexSlowMultiplier;
				Player.maxRunSpeed *= mult;
				Player.accRunSpeed *= mult;
			}
			if (TravelerElementlessActive) {
				float mult = 1f + EchoTuning.TravelerElementlessMoveBonus;
				Player.maxRunSpeed *= mult;
				Player.accRunSpeed *= mult;
			}
		}

		/// <summary>Initialize 调用：清空所有旅行者运行时状态字段。</summary>
		public void ResetTravelerState()
		{
			TravelerResonanceWindow = 0;
			TravelerC6Cooldown = 0;
			TravelerVortexHolding = false;
			TravelerShield = 0;
			TravelerShieldTimer = 0;
			GeoPillarCharges = EchoTuning.GeoPillarChargeMax;
		}

		/// <summary>C4：Q 后获得护盾（吸收最大生命 20%，6s）；命座不足 4 直接返回。新护盾覆盖旧护盾。</summary>
		public void GrantTravelerShield()
		{
			if (TravelerConstellation() < 4) {
				return;
			}
			TravelerShield = (int)(Player.statLifeMax2 * EchoTuning.TravelerShieldRatio);
			TravelerShieldTimer = EchoTuning.TravelerShieldDuration;
		}

		/// <summary>C4 护盾吸收：ModifyHurtInfo 里改最终伤害；吸满用 Cancelled 取消本次受伤。</summary>
		public override void ModifyHurt(ref Player.HurtModifiers modifiers)
		{
			if (TravelerShield <= 0) {
				return;
			}
			modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => {
				if (TravelerShield <= 0) {
					return;
				}
				int absorb = System.Math.Min(TravelerShield, info.Damage);
				TravelerShield -= absorb;
				int remain = info.Damage - absorb;
				if (remain <= 0) {
					info.Cancelled = true;
				}
				else {
					info.Damage = remain;
				}
			};
		}

		/// <summary>旅行者命座等级 0~6（空/荧共用 "traveler" 键）。</summary>
		public int TravelerConstellation()
		{
			return Constellations.TryGetValue("traveler", out int level) ? level : 0;
		}

		public void TickTravelerTimers()
		{
			if (TravelerResonanceWindow > 0) {
				TravelerResonanceWindow--;
			}
			if (TravelerC6Cooldown > 0) {
				TravelerC6Cooldown--;
			}
			if (TravelerShieldTimer > 0) {
				TravelerShieldTimer--;
				if (TravelerShieldTimer == 0) {
					TravelerShield = 0;
				}
			}
			// C2 岩柱 E 两段充能回复：只在地元素旅行者下跑（SkillECooldown 当「下一段充能」倒计时用，避免和风元素 E 混用）
			if (CurrentElement == TravelerElement.Geo && TravelerConstellation() >= 2) {
				int cap = EchoTuning.GeoPillarChargeMax;
				if (GeoPillarCharges > cap) {
					GeoPillarCharges = cap;
				}
				if (GeoPillarCharges < cap && SkillECooldown <= 0) {
					GeoPillarCharges++;
					if (GeoPillarCharges < cap) {
						SkillECooldown = EchoTuning.GeoPillarCooldown;
						SkillECooldownMax = EchoTuning.GeoPillarCooldown;
					}
				}
			}
		}

		/// <summary>共鸣成功时（TryResonate 调用）：开 3s 增伤窗口；C6 且 E 在冷却中且内置冷却好 → 清 E 冷却并起 15s 内置冷却。</summary>
		public void OnTravelerResonated(TravelerElement element)
		{
			TravelerResonanceWindow = EchoTuning.TravelerResonanceWindowTicks;
			if (TravelerConstellation() >= 6 && SkillECooldown > 0 && TravelerC6Cooldown <= 0) {
				SkillECooldown = 0;
				TravelerC6Cooldown = EchoTuning.TravelerC6InnerCooldown;
			}
		}

		/// <summary>技能伤害倍率：E 且 C3 +20%；共鸣 3s 窗口内且当前元素 == element +20%。</summary>
		public float TravelerSkillDamageMult(bool isE, TravelerElement element)
		{
			float mult = 1f;
			if (isE && TravelerConstellation() >= 3) {
				mult += EchoTuning.TravelerC3EDamageBonus;
			}
			if (TravelerResonanceWindow > 0 && CurrentElement == element) {
				mult += EchoTuning.TravelerResonanceBonus;
			}
			return mult;
		}
	}
}
