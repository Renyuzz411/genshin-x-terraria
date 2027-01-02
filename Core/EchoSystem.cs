using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using TeyvatEcho.Core.UI;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// 全局系统：键位注册与顶部 HUD 绘制入口（HUD 本体在 Core/UI/SkillHud.cs，M2.5）。
	/// </summary>
	public class EchoSystem : ModSystem
	{
		public static ModKeybind ToggleFormKey;
		public static ModKeybind SkillEKey;
		public static ModKeybind SkillQKey;
		public static ModKeybind ElementSwitchKey;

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

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			layers.Insert(0, new LegacyGameInterfaceLayer(
				"TeyvatEcho: Skill HUD",
				() => { SkillHud.Draw(Main.spriteBatch); return true; },
				InterfaceScaleType.UI));
			layers.Insert(1, new LegacyGameInterfaceLayer(
				"TeyvatEcho: Element Wheel",
				() => { ElementWheel.Draw(Main.spriteBatch); return true; },
				InterfaceScaleType.UI));
		}
	}
}
