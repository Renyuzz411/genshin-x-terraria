using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>
	/// 七天神像方块基类（3×5 静态多方块，锚点在底部中间格）。
	/// M5-A 建造链路：只做放置与破坏；右键传送/世界登记为 B 轮。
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
