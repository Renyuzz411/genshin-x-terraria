using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TeyvatEcho.Content.Items;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.NPCs
{
	/// <summary>
	/// M5-A 结晶掉落：NPC 死亡（单人/服务端）时按环境区域掉落对应元素结晶。
	/// 判定顺序固定（卡片 T6）：地狱→雪原→丛林→腐化/猩红→海洋→地下→默认。
	/// </summary>
	public class EchoGlobalNPC : GlobalNPC
	{
		public override void OnKill(NPC npc)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			TryDropStarMaterial(npc);
			if (npc.friendly || npc.lifeMax <= 5 || npc.damage <= 0 || npc.type == NPCID.TargetDummy) {
				return;
			}

			// 环境按本地玩家（单人=唯一玩家；多人待 M13 统一处理）
			Player p = Main.player[Main.myPlayer];
			int dropType;
			float chance = EchoTuning.DropRateCrystal;
			if (p.ZoneUnderworldHeight) {
				dropType = ModContent.ItemType<PyroCrystal>(); // 地狱：火 3%
			}
			else if (p.ZoneSnow) {
				dropType = ModContent.ItemType<CryoCrystal>(); // 雪原：冰 3%
			}
			else if (p.ZoneJungle) {
				dropType = ModContent.ItemType<DendroCrystal>(); // 丛林：草 3%
			}
			else if (p.ZoneCorrupt || p.ZoneCrimson) {
				dropType = ModContent.ItemType<ElectroCrystal>(); // 腐化/猩红：雷 3%
			}
			else if (p.ZoneBeach) {
				dropType = ModContent.ItemType<HydroCrystal>(); // 海洋：水 5%
				chance = EchoTuning.DropRateCrystalHydro;
			}
			else if (p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight) {
				dropType = ModContent.ItemType<GeoCrystal>(); // 地下/洞穴：岩 3%
			}
			else {
				dropType = ModContent.ItemType<AnemoCrystal>(); // 其余（地表森林等）：风 3%
			}

			if (Main.rand.NextFloat() < chance * p.GetModPlayer<EchoPlayer>().GatheringDropMultiplier()) {
				Item.NewItem(npc.GetSource_Loot(), (int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, dropType);
			}
		}

		/// <summary>M7 Boss 命星掉落 + 机械三王计数器（全房间发放齿轮的命星）。</summary>
		private static void TryDropStarMaterial(NPC npc)
		{
			int drop = -1;
			if (npc.type == NPCID.SkeletronHead) { drop = ModContent.ItemType<Mat_StarBroken>(); }        // C1 骷髅王
			else if (npc.type == NPCID.WallofFlesh) { drop = ModContent.ItemType<Mat_StarTempered>(); }   // C2 血肉之墙
			else if (npc.type == NPCID.Plantera) { drop = ModContent.ItemType<Mat_StarFlower>(); }       // C4 世纪之花
			else if (npc.type == NPCID.Golem) { drop = ModContent.ItemType<Mat_StarCore>(); }            // C5 石巨人
			else if (npc.type == NPCID.MoonLordCore) { drop = ModContent.ItemType<Mat_StarMoon>(); }      // C6 月亮领主

			if (drop >= 0) {
				Item.NewItem(npc.GetSource_Loot(), (int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, drop);
				if (npc.type == NPCID.MoonLordCore) {
					Item.NewItem(npc.GetSource_Loot(), (int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, ModContent.ItemType<StarSeaSeal>());
				}
				return;
			}

			// C3 机械三王：毁灭者 / 双子魔眼（两只都倒下才算）/ 机械骷髅王，集齐 3 只发一次
			int mechKey = -1;
			if (npc.type == NPCID.TheDestroyer || npc.type == NPCID.SkeletronPrime) {
				mechKey = npc.type;
			}
			else if (npc.type == NPCID.Retinazer || npc.type == NPCID.Spazmatism) {
				bool otherTwinAlive = false;
				for (int i = 0; i < Main.maxNPCs; i++) {
					NPC other = Main.npc[i];
					if (other.active && other.life > 0 && other.whoAmI != npc.whoAmI
						&& (other.type == NPCID.Retinazer || other.type == NPCID.Spazmatism)) {
						otherTwinAlive = true;
						break;
					}
				}
				if (!otherTwinAlive) {
					mechKey = NPCID.Retinazer;
				}
			}
			if (mechKey < 0) {
				return;
			}

			EchoWorld world = EchoWorld.Instance;
			if (!world.RegisterMechBossDefeat(mechKey)) {
				return;
			}
			world.ResetMechBossDefeat();
			for (int i = 0; i < Main.maxPlayers; i++) {
				Player p = Main.player[i];
				if (p.active) {
					p.QuickSpawnItem(p.GetSource_FromThis(), ModContent.ItemType<Mat_StarGear>());
				}
			}
		}
	}
}
