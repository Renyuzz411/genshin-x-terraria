using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace TeyvatEcho.Content.Tiles
{
	/// <summary>M8-B 岩柱（E）：7 格宽 × 5 格高临时实心多方块（可站、可挡弹幕）；只由 GeoPillarSystem 放置/移除，玩家挖不掉、炸不坏。</summary>
	public class GeoPillarTile : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = false;
			Main.tileFrameImportant[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
			TileObjectData.newTile.Width = 7;
			TileObjectData.newTile.Height = 5;
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16 };
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.Origin = new Point16(3, 4);
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(180, 130, 60));
			HitSound = SoundID.Tink;
			DustType = DustID.Stone;
			MineResist = 8f;
		}

		public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

		// API 差异记录：卡片原代码有 CanExplode(int,int) => false；经 tModLoader.xml 全文核实，
		// 1.4.4.9 的 CanExplode 只存在于 ModBlockType / GlobalBlockType，ModTile 没有该可重写成员
		//（卡片已预案：删掉本行并在回报里注明）。
	}
}
