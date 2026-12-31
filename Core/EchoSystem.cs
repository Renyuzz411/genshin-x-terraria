using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// 全局系统：键位注册与能量条绘制。
	/// </summary>
	public class EchoSystem : ModSystem
	{
		public static ModKeybind ToggleFormKey;
		public static ModKeybind SkillEKey;
		public static ModKeybind SkillQKey;
		public static ModKeybind ElementSwitchKey;

		private const int BarX = 30;
		private const int BarOffsetFromBottom = 130;
		private const int BarWidth = 120;
		private const int BarHeight = 12;

		public override void Load()
		{
			// 默认键位避开原版 E(快速治疗)/F(快速使用)，V 与 G 与原版功能冲突但可在游戏内改键
			ToggleFormKey = KeybindLoader.RegisterKeybind(Mod, "ToggleForm", Keys.V);
			SkillEKey = KeybindLoader.RegisterKeybind(Mod, "SkillE", Keys.R);
			SkillQKey = KeybindLoader.RegisterKeybind(Mod, "SkillQ", Keys.Z);
			ElementSwitchKey = KeybindLoader.RegisterKeybind(Mod, "ElementSwitch", Keys.G);
		}

		public override void Unload()
		{
			ToggleFormKey = null;
			SkillEKey = null;
			SkillQKey = null;
			ElementSwitchKey = null;
		}

		public override void PostDrawInterface(SpriteBatch spriteBatch)
		{
			// 专用服务器没有界面，必须先拦截
			if (Main.dedServ || Main.gameMenu) {
				return;
			}

			Player player = Main.LocalPlayer;
			if (player == null || !player.active) {
				return;
			}

			EchoPlayer echoPlayer = player.GetModPlayer<EchoPlayer>();
			if (!echoPlayer.FormActive) {
				return;
			}

			Texture2D pixel = TextureAssets.MagicPixel.Value;
			int x = BarX;
			int y = Main.screenHeight - BarOffsetFromBottom;

			// 外框 + 内底色
			spriteBatch.Draw(pixel, new Rectangle(x, y, BarWidth + 2, BarHeight + 2), Color.Black * 0.85f);
			spriteBatch.Draw(pixel, new Rectangle(x + 1, y + 1, BarWidth, BarHeight), new Color(38, 38, 46) * 0.95f);

			float ratio = MathHelper.Clamp(echoPlayer.Energy / 100f, 0f, 1f);
			int fillWidth = (int)(BarWidth * ratio);
			if (fillWidth > 0) {
				spriteBatch.Draw(pixel, new Rectangle(x + 1, y + 1, fillWidth, BarHeight), new Color(120, 200, 255));
			}
		}
	}
}
