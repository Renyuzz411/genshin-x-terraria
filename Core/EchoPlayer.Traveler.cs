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

		/// <summary>风涡长按进行中（每帧 ResetEffects 清零、长按 OnTick 置 true；PostUpdateRunSpeeds 用它套移速减速）。</summary>
		public bool TravelerVortexHolding;

		/// <summary>风涡长按的 75% 减速：移速上限/跑速乘 0.25（maxRunSpeed 等只能在 PostUpdateRunSpeeds 里改才生效，改 moveSpeed 只有 17→15 mph）。</summary>
		public override void PostUpdateRunSpeeds()
		{
			if (!TravelerVortexHolding) {
				return;
			}
			float mult = EchoTuning.TravelerVortexSlowMultiplier;
			Player.maxRunSpeed *= mult;
			Player.accRunSpeed *= mult;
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