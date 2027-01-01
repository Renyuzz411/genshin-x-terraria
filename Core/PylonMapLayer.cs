using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content; // API 差异记录：AssetRequestMode 在 ReLogic.Content 命名空间（卡片 using 列表漏列，CS0103 后补）
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>M5-B：全屏地图上的神像图标（悬停显示名字，点击传送），类似晶塔地图层。</summary>
	public class PylonMapLayer : ModMapLayer
	{
		private static readonly Texture2D[] Icons = new Texture2D[7];

		public override void Draw(ref MapOverlayDrawContext context, ref string text)
		{
			if (!Main.mapFullscreen) {
				return;   // 只在全屏地图显示/可点
			}
			EchoWorld world = EchoWorld.Instance;
			bool nearAny = PylonSystem.IsPlayerNearAnyPylon(Main.LocalPlayer);
			for (int e = 0; e < 7; e++) {
				TravelerElement el = (TravelerElement)e;
				if (!world.HasPylon(el)) {
					continue;
				}
				if (Icons[e] == null) {
					Icons[e] = ModContent.Request<Texture2D>("TeyvatEcho/Content/Items/Pylons/PylonItem_" + el, AssetRequestMode.ImmediateLoad).Value;
				}
				Vector2 iconPos = PylonSystem.PylonCenter(world.PylonByElement[e]);
				Color color = nearAny ? Color.White : Color.Gray * 0.5f;
				if (context.Draw(Icons[e], iconPos, color, new SpriteFrame(1, 1, 0, 0), 0.5f, 1.0f, Alignment.Center).IsMouseOver) {
					text = Language.GetTextValue($"Mods.TeyvatEcho.Items.PylonItem_{el}.DisplayName");
					if (nearAny && Main.mouseLeft && Main.mouseLeftRelease) {
						PylonSystem.TryTeleportTo(Main.LocalPlayer, el);
					}
				}
			}
		}
	}
}
