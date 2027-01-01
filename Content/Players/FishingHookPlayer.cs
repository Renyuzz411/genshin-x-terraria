using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.NPCs;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Players
{
	/// <summary>
	/// M4 钓鱼钩子：每次成功钓鱼计数 +1；世界里没有派蒙时，保底（每 N 次）/幸运（1/N）
	/// 直接钓出昏迷的派蒙（不进背包、取消原钓获物）。
	/// M5-A：钓到物品时 12% 概率把本次钓获物替换为枫丹水下特产（走原版 itemDrop，与鱼/宝匣一样收杆后获得；钓出派蒙那次不给）。
	/// </summary>
	public class FishingHookPlayer : ModPlayer
	{
		public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
		{
			EchoPlayer ep = Player.GetModPlayer<EchoPlayer>();
			ep.FishCount++;

			// 世界里已有派蒙（昏迷/苏醒/已入住任意状态）→ 不再触发，正常钓获
			bool worldHasPaimon = NPC.AnyNPCs(ModContent.NPCType<Paimon>()) || NPC.AnyNPCs(ModContent.NPCType<PaimonDowned>());
			bool pity = !worldHasPaimon && EchoTuning.FishingPityCount > 0 && ep.FishCount % EchoTuning.FishingPityCount == 0;
			bool luck = !worldHasPaimon && EchoTuning.FishingLuckDenominator > 0 && Main.rand.Next(EchoTuning.FishingLuckDenominator) == 0;

			if (pity || luck) {
				// 钓出昏迷的派蒙：不进背包、不出原钓获物，在玩家旁边生成昏迷体；本次不给水特产
				itemDrop = 0;
				npcSpawn = -1;
				NPC.NewNPC(Player.GetSource_FromThis(), (int)Player.Center.X - 12, (int)Player.Center.Y - 40, ModContent.NPCType<PaimonDowned>());
				Main.NewText(Language.GetTextValue("Mods.TeyvatEcho.Messages.PaimonFished"));
				return;
			}

			// 枫丹水下特产：12% 概率把本次钓获物替换为 1 个特产（走原版 itemDrop，和鱼/宝匣一样收杆时钓上来）
			if (itemDrop > 0 && Main.rand.NextFloat() < EchoTuning.DropRateHydroSpecialFishing * ep.GatheringDropMultiplier()) {
				itemDrop = ModContent.ItemType<HydroSpecial>();
			}
		}
	}
}
