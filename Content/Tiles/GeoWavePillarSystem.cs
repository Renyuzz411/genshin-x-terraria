using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Tiles
{
	/// <summary>M8-B 岩柱海浪（Q）浪柱管理器：按列找地面、放置、36 帧后自动清除（不走掉落）；数量不限。</summary>
	public class GeoWavePillarSystem : ModSystem
	{
		private struct Pillar
		{
			public int X;
			public int Y;
			public int ExpireTick;
		}

		private readonly List<Pillar> pillars = new List<Pillar>();
		private int tick;

		public override void ClearWorld()
		{
			pillars.Clear();
			tick = 0;
		}

		public override void PostUpdateWorld()
		{
			tick++;
			for (int i = pillars.Count - 1; i >= 0; i--) {
				if (tick >= pillars[i].ExpireTick) {
					Remove(pillars[i]);
					pillars.RemoveAt(i);
				}
			}
		}

		/// <summary>给 2 列宽的浪柱找落点：从 startRow 向下最多 15 格找第一行实心地面，top = 地面行 - 5，要求 2×5 全空。</summary>
		public static bool TryFindTop(int left, int startRow, out int top)
		{
			const int W = 2;
			const int H = 5;
			top = 0;
			int groundY = -1;
			int maxY = startRow + EchoTuning.GeoPillarSearchDown;
			for (int y = startRow; y <= maxY && groundY < 0; y++) {
				for (int dx = 0; dx < W; dx++) {
					if (WorldGen.InWorld(left + dx, y) && IsSolid(left + dx, y)) {
						groundY = y;
						break;
					}
				}
			}
			if (groundY < 0) {
				return false;
			}
			int ty = groundY - H;
			if (ty < 1 || !WorldGen.InWorld(left, ty) || !WorldGen.InWorld(left + W - 1, ty + H - 1)) {
				return false;
			}
			for (int dx = 0; dx < W; dx++) {
				for (int dy = 0; dy < H; dy++) {
					if (Main.tile[left + dx, ty + dy].HasTile) {
						return false;
					}
				}
			}
			top = ty;
			return true;
		}

		/// <summary>放置一根浪柱（36 帧后自动清除）。只写 tile 字段，不调 SquareTileFrame。</summary>
		public static void Place(int left, int top)
		{
			GeoWavePillarSystem sys = ModContent.GetInstance<GeoWavePillarSystem>();
			int type = ModContent.TileType<GeoWavePillarTile>();
			for (int dx = 0; dx < 2; dx++) {
				for (int dy = 0; dy < 5; dy++) {
					if (!WorldGen.InWorld(left + dx, top + dy)) {
						continue;
					}
					Tile tile = Main.tile[left + dx, top + dy];
					tile.HasTile = true;
					tile.TileType = (ushort)type;
					tile.TileFrameX = (short)(dx * 18);
					tile.TileFrameY = (short)(dy * 18);
				}
			}
			sys.pillars.Add(new Pillar { X = left, Y = top, ExpireTick = sys.tick + EchoTuning.GeoWavePillarLifetime });
		}

		private static bool IsSolid(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			return tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType];
		}

		private void Remove(Pillar p)
		{
			int type = ModContent.TileType<GeoWavePillarTile>();
			for (int dx = 0; dx < 2; dx++) {
				for (int dy = 0; dy < 5; dy++) {
					int x = p.X + dx;
					int y = p.Y + dy;
					if (!WorldGen.InWorld(x, y)) {
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == type) {
						tile.ClearTile();
					}
				}
			}
		}
	}
}
