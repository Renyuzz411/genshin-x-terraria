using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Tiles
{
	/// <summary>
	/// M5-A 地区特产掉落：破坏特定方块时按掉率额外掉落对应特产。
	/// 客户端不生成（多人时由服务端处理）；掉率在 EchoTuning。
	/// </summary>
	public class EchoGlobalTile : GlobalTile
	{
		public override void Drop(int i, int j, int type)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}

			int dropType = 0;
			float chance = 0f;
			switch (type) {
				case TileID.Grass:
				case TileID.Plants:
				case TileID.Plants2:
					if (j < Main.worldSurface) {
						dropType = ModContent.ItemType<AnemoSpecial>();
						chance = EchoTuning.DropRateSpecialDandelion;
					}
					break;
				case TileID.Stone:
					if (j > Main.worldSurface) {
						dropType = ModContent.ItemType<GeoSpecial>();
						chance = EchoTuning.DropRateSpecialCommon;
					}
					break;
				case TileID.CorruptGrass:
				case TileID.Ebonstone:
				case TileID.CrimsonGrass:
				case TileID.Crimstone:
				case TileID.CorruptPlants:
				case TileID.CrimsonPlants:
					dropType = ModContent.ItemType<ElectroSpecial>();
					chance = EchoTuning.DropRateSpecialCommon;
					break;
				case TileID.JungleGrass:
				case TileID.Mud:
				case TileID.JunglePlants:
				case TileID.JunglePlants2:
					dropType = ModContent.ItemType<DendroSpecial>();
					chance = EchoTuning.DropRateSpecialCommon;
					break;
				case TileID.Ash:
					dropType = ModContent.ItemType<PyroSpecial>();
					chance = EchoTuning.DropRateSpecialCommon;
					break;
				case TileID.SnowBlock:
				case TileID.IceBlock:
					dropType = ModContent.ItemType<CryoSpecial>();
					chance = EchoTuning.DropRateSpecialCommon;
					break;
			}

			if (dropType > 0 && chance > 0f) {
				float mult = Main.LocalPlayer.GetModPlayer<EchoPlayer>().GatheringDropMultiplier();
				if (Main.rand.NextFloat() < chance * mult) {
					Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, dropType);
				}
			}
		}
	}
}
