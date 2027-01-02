using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace TeyvatEcho.Content.Tiles
{
	/// <summary>M8-B 岩柱海浪（Q）浪柱：2 格宽 × 5 格高临时实心多方块；只由 GeoWavePillarSystem 放置/移除，玩家挖不掉。</summary>
	public class GeoWavePillarTile : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = false;
			Main.tileFrameImportant[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
			TileObjectData.newTile.Width = 2;
			TileObjectData.newTile.Height = 5;
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16 };
			TileObjectData.newTile.CoordinateWidth = 16;
			TileObjectData.newTile.CoordinatePadding = 2;
			TileObjectData.newTile.Origin = new Point16(0, 4);
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(180, 130, 60));
			HitSound = SoundID.Tink;
			DustType = DustID.Stone;
			MineResist = 8f;
		}

		public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

		// API 差异记录：同 GeoPillarTile——1.4.4.9 的 ModTile 没有 CanExplode(int,int) 可重写成员（卡片预案：删行注明）。
	}
}
