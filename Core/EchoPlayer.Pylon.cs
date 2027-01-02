using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>EchoPlayer 的神像相关 partial（M5-B 传送冷却；M5-C 神像回血 / G 共鸣 / 旅行者采集倍率）。</summary>
	public partial class EchoPlayer : ModPlayer
	{
		/// <summary>神像传送冷却剩余帧数（0 = 可传送）。</summary>
		public int PylonTeleportCooldown;

		/// <summary>神像回血的浮点累加器（不写 lifeRegen；不存盘）。</summary>
		public float PylonHealAccumulator;

		public override void PostUpdate()
		{
			if (PylonTeleportCooldown > 0) {
				PylonTeleportCooldown--;
			}
			UpdatePylonHeal();
			TickTravelerTimers();
			UpdateElementWheel();
		}

		/// <summary>20 格内有已放置神像时每秒回 40 HP（浮点累加器）；满血/失效/出界时累加器清零。</summary>
		private void UpdatePylonHeal()
		{
			if (Player.whoAmI != Main.myPlayer || Player.dead) {
				return;
			}
			if (Player.statLife >= Player.statLifeMax2) {
				PylonHealAccumulator = 0f;
				return;
			}
			if (!PylonSystem.IsPlayerWithinAnyPylon(Player, EchoTuning.PylonHealRange) || PylonSystem.IsHealBlocked()) {
				PylonHealAccumulator = 0f;
				return;
			}
			PylonHealAccumulator += EchoTuning.PylonHealPerSecond / 60f;
			if (PylonHealAccumulator >= 1f) {
				int heal = (int)PylonHealAccumulator;
				PylonHealAccumulator -= heal;
				Player.statLife = Math.Min(Player.statLife + heal, Player.statLifeMax2);
			}
		}

		/// <summary>G 键：与 5 格内的神像共鸣（须激活旅行者契约）。距离按神像底座中心算（站在底座旁即可，不用跳/飞）。</summary>
		public void TryResonate()
		{
			if (!FormActive || !FormRegistry.IsTraveler(ActiveFormKey)) {
				CombatText.NewText(Player.getRect(), new Color(255, 210, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.ResonateNeedTraveler"));
				return;
			}
			// M8-C：轮盘开着再按 G = 关闭轮盘（优先于共鸣）
			if (ElementWheelOpen) {
				CloseElementWheel();
				return;
			}

			EchoWorld world = EchoWorld.Instance;
			Vector2 playerTile = Player.Center / 16f;
			TravelerElement? found = null;
			float best = EchoTuning.PylonResonateRange;
			for (int e = 0; e < 7; e++) {
				if (!world.HasPylon((TravelerElement)e)) {
					continue;
				}
				float d = Vector2.Distance(playerTile, PylonSystem.PylonBaseCenter(world.PylonByElement[e]));
				if (d <= best) {
					best = d;
					found = (TravelerElement)e;
				}
			}
			if (found == null) {
				// M8-C：5 格内无神像时，持有星海旅印 → 打开元素轮盘；否则原提示
				if (HasStarSeaSeal) {
					OpenElementWheel();
				}
				else {
					CombatText.NewText(Player.getRect(), new Color(255, 210, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.ResonateNoPylon"));
				}
				return;
			}

			TravelerElement el = found.Value;
			ResonatedElements.Add(el);
			CurrentElement = el;
			OnTravelerResonated(el);
			string elName = Language.GetTextValue("Mods.TeyvatEcho.Elements." + el);
			bool awakened = el == TravelerElement.Anemo || el == TravelerElement.Geo;
			string key = awakened ? "ResonateOk" : "ResonateDormant";
			CombatText.NewText(Player.getRect(), new Color(180, 240, 255), Language.GetTextValue("Mods.TeyvatEcho.Messages." + key, elName));
		}

		/// <summary>采集掉率倍率：旅行者形态激活时 ×2，否则 1。</summary>
		public float GatheringDropMultiplier()
		{
			return FormActive && FormRegistry.IsTraveler(ActiveFormKey) ? EchoTuning.TravelerDropMultiplier : 1f;
		}
	}
}
