using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core.UI
{
	/// <summary>
	/// 顶部技能 HUD（ADR-11 口径）：左 E 冷却条 170×14，右大招充能条 210×14，屏幕顶部居中。
	/// 全 MagicPixel 纯色块 + 文字，无贴图。M2.5。
	/// </summary>
	public static class SkillHud
	{
		private const int EBarWidth = 170;
		private const int QBarWidth = 210;
		private const int BarHeight = 14;
		private const int Gap = 12;

		private static readonly Color BaseSlotColor = new Color(16, 20, 28) * 0.82f;
		private static readonly Color EFillColor = new Color(90, 190, 255);
		private static readonly Color ReadyColor = new Color(120, 255, 160);
		private static readonly Color QFillColor = new Color(255, 205, 90);

		public static void Draw(SpriteBatch spriteBatch)
		{
			if (Main.dedServ || Main.gameMenu) {
				return;
			}
			Player player = Main.LocalPlayer;
			if (player == null || !player.active || player.dead) {
				return;
			}
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (!ep.FormActive && !EchoTuning.DebugShowHud) {
				return;
			}

			int startX = (Main.screenWidth - (EBarWidth + Gap + QBarWidth)) / 2;
			float y = EchoTuning.HudY;

			// 左：E 冷却条（冷却中按 剩余/总冷却 从满往左缩；就绪满条绿 + 「就绪」）
			int remaining = Math.Max(0, ep.SkillECooldown);
			if (remaining <= 0) {
				DrawPanel(spriteBatch, startX, y, EBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.SkillELabel", 1f, ReadyColor, Language.GetTextValue("Mods.TeyvatEcho.UI.Hud.Ready"));
			}
			else {
				float ratio = ep.SkillECooldownMax > 0 ? remaining / (float)ep.SkillECooldownMax : 0f;
				DrawPanel(spriteBatch, startX, y, EBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.SkillELabel", ratio, EFillColor, $"{(int)Math.Ceiling(remaining / 60f)}s");
			}

			// 右：大招充能条（未满显示 x.x / 10；满 10 金色脉动 + 「大招就绪 [Z]」）
			if (ep.Energy >= EchoTuning.EnergyMax - 0.001f) {
				float pulse = 0.85f + 0.15f * MathF.Sin(Main.GlobalTimeWrappedHourly * 6f);
				DrawPanel(spriteBatch, startX + EBarWidth + Gap, y, QBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.BurstLabel", 1f, QFillColor * pulse, Language.GetTextValue("Mods.TeyvatEcho.UI.Hud.BurstReady"));
			}
			else {
				float ratio = ep.Energy / EchoTuning.EnergyMax;
				DrawPanel(spriteBatch, startX + EBarWidth + Gap, y, QBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.BurstLabel", ratio, QFillColor, $"{ep.Energy:0.0} / {EchoTuning.EnergyMax:0}");
			}
		}

		private static void DrawPanel(SpriteBatch spriteBatch, int x, float y, int width, int height, string labelKey, float fillRatio, Color fillColor, string text)
		{
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			int yi = (int)y;

			// 标签：左下锚点贴条左上，避免压条
			Utils.DrawBorderString(spriteBatch, Language.GetTextValue(labelKey), new Vector2(x, y - 4), Color.White * 0.9f, 0.75f, 0f, 1f);

			// 黑边 2px（先画外扩矩形），再画底槽与填充
			spriteBatch.Draw(pixel, new Rectangle(x - 2, yi - 2, width + 4, height + 4), Color.Black * 0.9f);
			spriteBatch.Draw(pixel, new Rectangle(x, yi, width, height), BaseSlotColor);
			int fillW = (int)(width * MathHelper.Clamp(fillRatio, 0f, 1f));
			if (fillW > 0) {
				spriteBatch.Draw(pixel, new Rectangle(x, yi, fillW, height), fillColor);
			}

			// 条内文字：以条中心为锚点
			Utils.DrawBorderString(spriteBatch, text, new Vector2(x + width * 0.5f, y + height * 0.5f - 1f), Color.White, 0.8f, 0.5f, 0.5f);
		}
	}
}
