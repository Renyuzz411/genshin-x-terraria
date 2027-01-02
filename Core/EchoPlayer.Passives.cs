using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>M8-C：无元素 / 未觉醒元素被动（仅旅行者契约激活时生效）。</summary>
	public partial class EchoPlayer : ModPlayer
	{
		/// <summary>无元素被动当帧生效标志（ApplyTravelerPassives 每帧自清；PostUpdateRunSpeeds 用它套 +10% 移速）。</summary>
		public bool TravelerElementlessActive;

		/// <summary>每帧（PostUpdateEquips，TickSkills 之前）：旅行者激活时无元素 → 全伤害 +10%（Generic）+ 移速标志；未觉醒元素（雷/草/水/火/冰）→ 魔法 +10%。风/岩不加。</summary>
		public void ApplyTravelerPassives()
		{
			TravelerElementlessActive = false;
			if (!FormActive || !FormRegistry.IsTraveler(ActiveFormKey)) {
				return;
			}
			if (CurrentElement == null) {
				Player.GetDamage(DamageClass.Generic) += EchoTuning.TravelerElementlessDamageBonus;
				TravelerElementlessActive = true;
			}
			else if (CurrentElement.Value != TravelerElement.Anemo && CurrentElement.Value != TravelerElement.Geo) {
				Player.GetDamage(DamageClass.Magic) += EchoTuning.TravelerDormantMagicBonus;
			}
		}
	}
}
