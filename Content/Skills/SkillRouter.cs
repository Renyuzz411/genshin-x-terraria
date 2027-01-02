using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>M8-A 技能路由：激活旅行者 → 按 CurrentElement 分派（风：风涡/风龙卷；其余 null + OnBlocked 提示）；其他形态暂用测试占位技能。</summary>
	public static class SkillRouter
	{
		private static readonly AnemoVortexSkill AnemoVortex = new AnemoVortexSkill();
		private static readonly AnemoTornadoSkill AnemoTornado = new AnemoTornadoSkill();
		private static readonly GeoPillarSkill GeoPillar = new GeoPillarSkill();
		private static readonly GeoWaveSkill GeoWave = new GeoWaveSkill();
		private static readonly TestFireballSkill TestE = new TestFireballSkill();
		private static readonly TestBurstSkill TestQ = new TestBurstSkill();

		public static ISkill Resolve(Player player, SkillSlot slot)
		{
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (FormRegistry.IsTraveler(ep.ActiveFormKey)) {
				if (ep.CurrentElement == TravelerElement.Anemo) {
					if (slot == SkillSlot.E) {
						return AnemoVortex;
					}
					if (slot == SkillSlot.Q) {
						return AnemoTornado;
					}
				}
				if (ep.CurrentElement == TravelerElement.Geo) {
					if (slot == SkillSlot.E) {
						return GeoPillar;
					}
					if (slot == SkillSlot.Q) {
						return GeoWave;
					}
				}
				return null; // 无元素 / 未觉醒（雷草水冰）
			}
			if (slot == SkillSlot.E) {
				return TestE;
			}
			if (slot == SkillSlot.Q) {
				return TestQ;
			}
			return null;
		}

		/// <summary>旅行者按 E/Q 但无可用技能时的头顶提示（设定 3.2：未觉醒不可静默）；其他形态保持静默。</summary>
		public static void OnBlocked(Player player, SkillSlot slot)
		{
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (!FormRegistry.IsTraveler(ep.ActiveFormKey)) {
				return;
			}
			string msg;
			if (ep.CurrentElement == null) {
				msg = Language.GetTextValue("Mods.TeyvatEcho.Messages.TravelerNoElement");
			}
			else if (ep.CurrentElement == TravelerElement.Anemo || ep.CurrentElement == TravelerElement.Geo) {
				return;
			}
			else {
				string elName = Language.GetTextValue("Mods.TeyvatEcho.Elements." + ep.CurrentElement.Value);
				msg = Language.GetTextValue("Mods.TeyvatEcho.Messages.TravelerDormant", elName);
			}
			CombatText.NewText(player.getRect(), new Color(255, 210, 140), msg);
		}
	}
}
