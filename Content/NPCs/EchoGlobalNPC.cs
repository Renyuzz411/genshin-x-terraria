using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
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
	}
}
