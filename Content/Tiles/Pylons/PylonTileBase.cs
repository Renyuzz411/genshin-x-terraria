using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>
	/// 七天神像方块基类（7×20 静态多方块，锚点在底部中间格）。
	/// M5-B：放置登记 EchoWorld、挖除清登记、右键传送到下一座已放置神像。
	/// </summary>
	public abstract class PylonTileBase : ModTile
	{
		/// <summary>该神像对应的元素。</summary>
		public abstract TravelerElement Element { get; }

		/// <summary>该方块被破坏时掉落的 PylonItem 物品类型。</summary>
		protected abstract int DropItemType { get; }

		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLavaDeath[Type] = false;

			// 7 宽 × 20 高静态多方块；锚点在底部中间格（Origin (3,19)）
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
			TileObjectData.newTile.Width = 7;
			TileObjectData.newTile.Height = 20;
			TileObjectData.newTile.CoordinateHeights = new[] {
				16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
				16, 16, 16, 16, 16, 16, 16, 16, 16, 16
			};
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.Origin = new Point16(3, 19);
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.addTile(Type);

			// API 差异记录：卡片的 ItemDrop 属性在 1.4.4.9 不存在（CS0103）；实际 API 为 RegisterItemDrop(itemType, tileStyles)（XML 已核实）；
			// 单样式神像 → 手动注册 style 0 掉落，优先于自动推断（卡片意图：显式设置）
			RegisterItemDrop(DropItemType, new int[] { 0 });
			AddMapEntry(PylonMapColor(Element), Language.GetText("Mods.TeyvatEcho.Tiles.Pylon.MapEntry"));
		}

		public override void NumDust(int i, int j, bool fail, ref int num)
		{
			num = fail ? 1 : 6;
		}

		public override void PlaceInWorld(int i, int j, Item item)
		{
			// i,j = 鼠标放置格（不一定是左上角）→ 用 frame 反推左上角
			Tile tile = Main.tile[i, j];
			int localX = tile.TileFrameX / 18;
			int localY = tile.TileFrameY / 18;
			EchoWorld.Instance.SetPylon(Element, new Point16(i - localX, j - localY));
		}

		public override void KillMultiTile(int i, int j, int frameX, int frameY)
		{
			// 只清登记；物品掉落由 RegisterItemDrop / GetItemDrops 处理（已实机验证）
			EchoWorld.Instance.ClearPylon(Element);
		}

		public override bool CanPlace(int i, int j)
		{
			// 每种神像一个世界最多放一座（已有同元素神像时拒绝放置）
			return !EchoWorld.Instance.HasPylon(Element);
		}

		public override bool RightClick(int i, int j)
		{
			Player player = Main.LocalPlayer;
			if (player.whoAmI != Main.myPlayer) {
				return false;
			}
			PylonSystem.OpenMap(player);
			return true;
		}

		private static Color PylonMapColor(TravelerElement e)
		{
			switch (e) {
				case TravelerElement.Anemo: return new Color(79, 195, 161);
				case TravelerElement.Geo: return new Color(217, 164, 65);
				case TravelerElement.Electro: return new Color(155, 107, 201);
				case TravelerElement.Dendro: return new Color(127, 179, 58);
				case TravelerElement.Hydro: return new Color(63, 143, 224);
				case TravelerElement.Pyro: return new Color(224, 86, 60);
				default: return new Color(138, 216, 232); // Cryo
			}
		}
	}
}
