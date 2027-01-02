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
	/// 顶部技能 HUD（ADR-11 口径）：左 E 冷却条 170×14，右大招充能条 210×14，默认屏幕顶部居中。
	/// 全 MagicPixel 纯色块 + 文字，无贴图。M2.5：支持右键拖拽，位置随玩家存档（EchoPlayer.HudX/HudY）。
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

		// 拖拽状态（static 仅运行时用，不持久化；位置存 EchoPlayer.HudX/HudY 随玩家存档）
		private static bool dragging;
		private static Vector2 dragOffset;

		public static void Draw(SpriteBatch spriteBatch)
		{
			if (Main.dedServ || Main.gameMenu) {
				dragging = false;
				return;
			}
			Player player = Main.LocalPlayer;
			if (player == null || !player.active || player.dead) {
				dragging = false;
				return;
			}
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (!ep.FormActive) {
				dragging = false;
				return;
			}

			// 技能条上方提示：E 储存段数（仅旅行者·地元素·命座≥2）/ 大招冷却剩余秒数
			bool showECharge = FormRegistry.IsTraveler(ep.ActiveFormKey) && ep.CurrentElement == TravelerElement.Geo && ep.TravelerConstellation() >= 2;
			bool showQCooldown = ep.SkillQCooldown > 0;
			float topPad = (showECharge || showQCooldown) ? 44f : 26f;

			// 坐标系（反编译 tModLoader 1.4.4 核实，2027-01-02 19:20）：
			//   本层 InterfaceScaleType.UI → GameInterfaceLayer.Draw 先调 PlayerInput.SetZoom_UI()（除以 UIScale），
			//   再用 Main.UIScaleMatrix（CreateScale(UIScale)）作为 SpriteBatch 变换，然后才调 DrawSelf。
			//   所以绘制期间 Main.mouseX/mouseY 与 Main.screenWidth/screenHeight 已经是「UI 坐标」
			//   （= 原始像素 / UIScale），与我们画 HUD 用的坐标系完全一致，不需要也不能再除以 UIScale。
			//   （之前除以 us 是二次缩放：悬停/拖拽命中区被放大并偏到右下 1/UIScale 处、xMax 被压成半屏、
			//    拖动位移只有鼠标的 1/UIScale —— 即"只能从某个点触发、拖不到右边"的根因。）
			float totalW = EBarWidth + Gap + QBarWidth;
			float screenW = Main.screenWidth;
			float screenH = Main.screenHeight;
			float x = ep.HudX >= 0f ? ep.HudX : (screenW - totalW) / 2f;
			float y = ep.HudY >= 0f ? ep.HudY : EchoTuning.HudY;
			Vector2 mouse = new Vector2(Main.mouseX, Main.mouseY);

			// 每帧钳制（防分辨率/UI 缩放变化后跑出屏幕）；窗口极窄 min>max 时用 Math.Min 保底到上限
			float xMax = screenW - totalW - EchoTuning.HudDragMargin;
			float yMax = screenH - BarHeight - EchoTuning.HudDragMargin * 2f;
			x = MathHelper.Clamp(x, Math.Min(EchoTuning.HudDragMargin, xMax), xMax);
			y = MathHelper.Clamp(y, Math.Min(EchoTuning.HudDragMinY, yMax), yMax);

			// 悬停判定：统一包围盒（两条、条间缝、上方标签都包进去）
			Rectangle hitBox = new Rectangle((int)(x - 4f), (int)(y - topPad), (int)totalW + 8, (int)(BarHeight + topPad + 4f));
			bool hover = hitBox.Contains((int)mouse.X, (int)mouse.Y);

			// 右键拖拽（左键不参与）：mouseRight && mouseRightRelease = 右键刚按下（官方惯用法，查后已核实）
			if (!dragging) {
				if (hover && Main.mouseRight && Main.mouseRightRelease) {
					dragging = true;
					dragOffset = new Vector2(mouse.X - x, mouse.Y - y);
					Main.mouseRightRelease = false; // 吞掉本次右键，避免同时触发手持物品的右键使用/交互
				}
			}
			else if (!Main.mouseRight) {
				dragging = false;
			}
			else {
				x = mouse.X - dragOffset.X;
				y = mouse.Y - dragOffset.Y;
				x = MathHelper.Clamp(x, Math.Min(EchoTuning.HudDragMargin, xMax), xMax);
				y = MathHelper.Clamp(y, Math.Min(EchoTuning.HudDragMinY, yMax), yMax);
				ep.HudX = x;
				ep.HudY = y;
			}

			// 悬停或拖拽中：HUD 外围 1px 半透明白色描边（画在面板之前）
			if (hover || dragging) {
				DrawHoverOutline(spriteBatch, x, y, totalW, topPad);
			}

			// 上方提示文字（画在面板之前）：E 储存段数 / 大招冷却
			if (showECharge) {
				string chargeText = Language.GetTextValue("Mods.TeyvatEcho.UI.Hud.EChargeLabel", ep.GeoPillarCharges, EchoTuning.GeoPillarChargeMax);
				Color chargeColor = (ep.GeoPillarCharges > 0 ? Color.White : new Color(190, 190, 190)) * 0.9f;
				Utils.DrawBorderString(spriteBatch, chargeText, new Vector2((int)x, y - 22f), chargeColor, 0.7f, 0f, 1f);
			}
			if (showQCooldown) {
				int qSec = (int)Math.Ceiling(ep.SkillQCooldown / 60f);
				string cdText = Language.GetTextValue("Mods.TeyvatEcho.UI.Hud.QCooldown", qSec);
				Utils.DrawBorderString(spriteBatch, cdText, new Vector2((int)(x + EBarWidth + Gap), y - 22f), new Color(255, 190, 120) * 0.95f, 0.7f, 0f, 1f);
			}

			// 左：E 冷却条（冷却中按 剩余/总冷却 从满往左缩；就绪满条绿 + 「就绪」）
			int remaining = Math.Max(0, ep.SkillECooldown);
			if (remaining <= 0) {
				DrawPanel(spriteBatch, (int)x, y, EBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.SkillELabel", 1f, ReadyColor, Language.GetTextValue("Mods.TeyvatEcho.UI.Hud.Ready"));
			}
			else {
				float ratio = ep.SkillECooldownMax > 0 ? remaining / (float)ep.SkillECooldownMax : 0f;
				DrawPanel(spriteBatch, (int)x, y, EBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.SkillELabel", ratio, EFillColor, $"{(int)Math.Ceiling(remaining / 60f)}s");
			}

			// 右：大招充能条（未满显示 x.x / 10；满 10 且不在冷却 → 金色脉动 + 「大招就绪 [Z]」；冷却中只显示能量，冷却秒数在条上方）
			if (ep.Energy >= EchoTuning.EnergyMax - 0.001f && ep.SkillQCooldown <= 0) {
				float pulse = 0.85f + 0.15f * MathF.Sin(Main.GlobalTimeWrappedHourly * 6f);
				DrawPanel(spriteBatch, (int)(x + EBarWidth + Gap), y, QBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.BurstLabel", 1f, QFillColor * pulse, Language.GetTextValue("Mods.TeyvatEcho.UI.Hud.BurstReady"));
			}
			else {
				float ratio = ep.Energy / EchoTuning.EnergyMax;
				DrawPanel(spriteBatch, (int)(x + EBarWidth + Gap), y, QBarWidth, BarHeight, "Mods.TeyvatEcho.UI.Hud.BurstLabel", ratio, QFillColor, $"{ep.Energy:0.0} / {EchoTuning.EnergyMax:0}");
			}
		}

		/// <summary>HUD 外围 1px 半透明白色描边（上/下/左/右四条 MagicPixel 细矩形），仅悬停/拖拽时画。</summary>
		private static void DrawHoverOutline(SpriteBatch spriteBatch, float x, float y, float totalW, float topPad)
		{
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Color border = Color.White * 0.45f;
			int ix = (int)(x - 5f);
			int iy = (int)(y - topPad - 1f);
			int w = (int)totalW + 10;
			int h = (int)(BarHeight + topPad + 6f);
			spriteBatch.Draw(pixel, new Rectangle(ix, iy, w, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(ix, iy + h - 1, w, 1), border);
			spriteBatch.Draw(pixel, new Rectangle(ix, iy, 1, h), border);
			spriteBatch.Draw(pixel, new Rectangle(ix + w - 1, iy, 1, h), border);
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
