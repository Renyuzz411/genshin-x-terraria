using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Tiles
{
	/// <summary>M8-B 岩柱（E）管理器：找位置、放置、到期清除（不走掉落）；同时 1 座（C2 2 座）。仅本地逻辑。</summary>
	public class GeoPillarSystem : ModSystem
	{
		private struct Pillar
		{
			public int X;
			public int Y;
			public int ExpireTick;
		}

		// 鼠标格是 7 宽岩柱的中心列（left = mx - 3）；放不下时整体左右平移 1~2 格再试
		private static readonly int[] PlaceOffsets = { 0, -1, 1, -2, 2 };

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

		/// <summary>找 7×5 岩柱左上角：鼠标列为柱子正中（left = mx - 3），向下最多 15 格找地面且 7×5 全空气；放不下按 0,-1,+1,-2,+2 平移再试。</summary>
		public static bool TryFindPlacement(Player player, out int left, out int top)
		{
			left = 0;
			top = 0;
			int mx = (int)(Main.MouseWorld.X / 16f);
			int my = (int)(Main.MouseWorld.Y / 16f);
			for (int i = 0; i < PlaceOffsets.Length; i++) {
				int lx = mx - 3 + PlaceOffsets[i];
				if (TryColumn(lx, my, out int ty)) {
					left = lx;
					top = ty;
					return true;
				}
			}
			return false;
		}

		private static bool TryColumn(int left, int my, out int top)
		{
			const int W = 7;
			const int H = 5;
			top = 0;
			int groundY = -1;
			int maxY = my + EchoTuning.GeoPillarSearchDown;
			for (int y = my; y <= maxY && groundY < 0; y++) {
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

		/// <summary>放置岩柱：超出 maxCount 先移除最旧；durationTicks 帧后自动移除。只写 tile 字段，不调 SquareTileFrame。</summary>
		public static bool TryPlace(int left, int top, int durationTicks, int maxCount)
		{
			GeoPillarSystem sys = ModContent.GetInstance<GeoPillarSystem>();
			while (sys.pillars.Count >= maxCount && sys.pillars.Count > 0) {
				sys.Remove(sys.pillars[0]);
				sys.pillars.RemoveAt(0);
			}
			int type = ModContent.TileType<GeoPillarTile>();
			for (int dx = 0; dx < 7; dx++) {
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
			sys.pillars.Add(new Pillar { X = left, Y = top, ExpireTick = sys.tick + durationTicks });
			return true;
		}

		private static bool IsSolid(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			return tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType];
		}

		private void Remove(Pillar p)
		{
			int type = ModContent.TileType<GeoPillarTile>();
			for (int dx = 0; dx < 7; dx++) {
				for (int dy = 0; dy < 5; dy++) {
					int x = p.X + dx;
					int y = p.Y + dy;
					if (!WorldGen.InWorld(x, y)) {
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == type) {
						tile.ClearTile(); // 只清 tile，不清背景墙
					}
				}
			}
		}
	}
}
