using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core.UI
{
	/// <summary>
	/// M8-C 元素轮盘绘制：屏幕中央七等分圆盘（风在正上方，顺时针 风→岩→雷→草→水→火→冰）。
	/// 扇区悬停高亮 + 图标放大 + 中心元素名 + 底部提示；左键点击切换（吞掉本次左键）。
	/// 坐标系：本层 InterfaceScaleType.UI，Main.screenWidth/Height 与 mouseX/mouseY 已是 UI 坐标（同 SkillHud，不再除 UIScale）。
	/// </summary>
	public static class ElementWheel
	{
		private const float Radius = 156f;
		private const float InnerRadius = 34f;
		private const float IconRadius = 95f;

		/// <summary>与 TravelerElement 枚举顺序一致（0 风 … 6 冰），也是 UI 图标数组下标。</summary>
		private static readonly string[] Names = { "Anemo", "Geo", "Electro", "Dendro", "Hydro", "Pyro", "Cryo" };

		// 静态贴图缓存：首次绘制时加载一次，之后不再 Request
		private static Texture2D bg;
		private static Texture2D[] his;
		private static Texture2D[] icons;

		public static void Draw(SpriteBatch sb)
		{
			if (Main.dedServ || Main.gameMenu) {
				return;
			}
			Player player = Main.LocalPlayer;
			if (player == null || !player.active || player.dead) {
				return;
			}
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (!ep.ElementWheelOpen) {
				return;
			}
			EnsureAssets();

			float cx = Main.screenWidth / 2f;
			float cy = Main.screenHeight / 2f;
			Vector2 mouse = new Vector2(Main.mouseX, Main.mouseY);
			float sector = 360f / 7f;
			float half = sector / 2f;

			// 悬停扇区命中：圆心距在 [InnerRadius, Radius] 内才判定；扇区 0（风）中心在正上方（-90°），顺时针递增
			int hover = -1;
			float dx = mouse.X - cx;
			float dy = mouse.Y - cy;
			float d = MathF.Sqrt(dx * dx + dy * dy);
			if (d >= InnerRadius && d <= Radius) {
				float deg = MathF.Atan2(dy, dx) * (180f / MathF.PI);
				float a = (deg + 90f + half) % 360f;
				if (a < 0f) {
					a += 360f;
				}
				hover = (int)(a / sector);
				if (hover > 6) {
					hover = 6;
				}
			}
			ep.ElementWheelHover = hover;

			// 1. 底图（320×320，圆心 = 画布中心，1:1）
			Vector2 centerOrigin = new Vector2(bg.Width / 2f, bg.Height / 2f);
			sb.Draw(bg, new Vector2(cx, cy), null, Color.White, 0f, centerOrigin, 1f, SpriteEffects.None, 0f);

			// 2. 悬停扇区高亮（与底图同位置、同 origin、scale 1）
			if (hover >= 0) {
				sb.Draw(his[hover], new Vector2(cx, cy), null, Color.White, 0f, centerOrigin, 1f, SpriteEffects.None, 0f);
			}

			// 3. 七个元素图标：扇区中心角方向、IconRadius 处；平时 52、悬停 62；未觉醒（雷草水火冰）灰暗
			for (int i = 0; i < 7; i++) {
				float rad = MathHelper.ToRadians(-90f + i * sector);
				Vector2 pos = new Vector2(cx + MathF.Cos(rad) * IconRadius, cy + MathF.Sin(rad) * IconRadius);
				float iconScale = (i == hover ? 62f : 52f) / 64f;
				Texture2D icon = icons[i];
				Color color;
				if (i < 2) {
					color = Color.White;
				}
				else {
					color = i == hover ? Color.White * 0.72f : Color.White * 0.40f;
				}
				sb.Draw(icon, pos, null, color, 0f, new Vector2(icon.Width / 2f, icon.Height / 2f), iconScale, SpriteEffects.None, 0f);
			}

			// 4. 中心文字：悬停显示元素名，否则标题；悬停未觉醒扇区时灰字
			string text = hover >= 0
				? Language.GetTextValue("Mods.TeyvatEcho.Elements." + (TravelerElement)hover)
				: Language.GetTextValue("Mods.TeyvatEcho.UI.ElementWheel.Title");
			Color textColor = hover >= 0 && hover >= 2 ? new Color(190, 190, 190) : Color.White;
			Utils.DrawBorderString(sb, text, new Vector2(cx, cy), textColor, 0.62f, 0.5f, 0.5f);

			// 5. 底部提示
			string footer = Language.GetTextValue("Mods.TeyvatEcho.UI.ElementWheel.Footer");
			Utils.DrawBorderString(sb, footer, new Vector2(cx, cy + Radius + 14f), Color.White * 0.85f, 0.65f, 0.5f, 0f);

			// 6. 左键点击切换：吞掉本次左键（避免同时挥武器）；点圆心/轮盘外不处理，轮盘保持打开
			if (hover >= 0 && Main.mouseLeft && Main.mouseLeftRelease) {
				ep.TrySwitchWheelElement((TravelerElement)hover);
				Main.mouseLeftRelease = false;
			}
		}

		/// <summary>首次绘制时加载全部贴图（底图 + 7 高亮 + 7 图标）；之后不再 Request。</summary>
		private static void EnsureAssets()
		{
			if (bg != null) {
				return;
			}
			bg = ModContent.Request<Texture2D>("TeyvatEcho/Content/UI/ElementWheel/WheelBg", AssetRequestMode.ImmediateLoad).Value;
			his = new Texture2D[7];
			icons = new Texture2D[7];
			for (int i = 0; i < 7; i++) {
				his[i] = ModContent.Request<Texture2D>("TeyvatEcho/Content/UI/ElementWheel/WheelHi_" + Names[i], AssetRequestMode.ImmediateLoad).Value;
				icons[i] = ModContent.Request<Texture2D>("TeyvatEcho/Content/UI/ElementWheel/" + Names[i], AssetRequestMode.ImmediateLoad).Value;
			}
		}
	}
}
