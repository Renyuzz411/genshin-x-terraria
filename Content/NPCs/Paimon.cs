using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Content.Items;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.NPCs
{
	/// <summary>
	/// 派蒙（M4）：正常城镇 NPC（原版 AI 自己找空房入住）；对话 = 动态两按钮二级菜单
	/// （对话提示 / 商店 / 命星占位）。SetChatButtons 每帧重算，故可按 page 状态切换按钮含义。
	/// </summary>
	[AutoloadHead]
	public class Paimon : ModNPC
	{
		private const int PageRoot = 0; // 首页：对话 / 更多…
		private const int PageTalk = 1; // 提示页：下一条 / 返回
		private const int PageMore = 2; // 功能页：商店 / 命星系统
		public const int TipCount = 6; // Tips.Tip1..Tip6；以后加提示改 hjson + 这个常量
		private static int page = PageRoot;
		private static int lastTalkNpc = -1;

		private static void EnsureFreshSession()
		{
			int talk = Main.LocalPlayer.talkNPC;
			if (talk != lastTalkNpc) {
				lastTalkNpc = talk;
				page = PageRoot; // 每次重新开口说话都从首页开始
			}
		}

		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 25;
			NPCID.Sets.ExtraFramesCount[Type] = 9;
			NPCID.Sets.AttackFrameCount[Type] = 4;
			NPCID.Sets.DangerDetectRange[Type] = 700;
			NPCID.Sets.AttackType[Type] = 2; // 魔法
			NPCID.Sets.AttackTime[Type] = 20;
			NPCID.Sets.AttackAverageChance[Type] = 30;
			NPCID.Sets.HatOffsetY[Type] = 2;
		}

		public override void SetDefaults()
		{
			NPC.townNPC = true;
			NPC.friendly = true;
			NPC.width = 18;
			NPC.height = 40;
			NPC.aiStyle = NPCAIStyleID.Passive;
			NPC.damage = 10;
			NPC.defense = 15;
			NPC.lifeMax = 250;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.5f;
			AnimationType = NPCID.Guide;
		}

		public override bool CanTownNPCSpawn(int numTownNPCs) => false;

		// API 差异记录：卡片写的 TownNPCName() 在 1.4.4.9 不存在（CS0115）；实际钩子为 ModNPC.DisplayName 属性，类型 LocalizedText（CS1715 核实）
		public override LocalizedText DisplayName => Language.GetText("Mods.TeyvatEcho.NPCs.Paimon.DisplayName");

		public override string GetChat()
		{
			EnsureFreshSession();
			return Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.Greet");
		}

		public override void SetChatButtons(ref string button, ref string button2)
		{
			EnsureFreshSession();
			if (page == PageTalk) {
				button = Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.NextTipButton"); // 下一条
				button2 = Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.BackButton"); // 返回
			}
			else if (page == PageMore) {
				button = Language.GetTextValue("LegacyInterface.28"); // 商店（原版 key）
				button2 = Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.ConstellationButton"); // 命星系统
			}
			else {
				button = Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.TalkButton"); // 对话
				button2 = Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.MoreButton"); // 更多…
			}
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (page == PageRoot) {
				if (firstButton) {
					page = PageTalk;
					Main.npcChatText = NextTip();
				}
				else {
					page = PageMore;
					Main.npcChatText = Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.MorePrompt");
				}
			}
			else if (page == PageTalk) {
				if (firstButton) {
					Main.npcChatText = NextTip(); // 连点「下一条」不用关窗
				}
				else {
					page = PageRoot;
					Main.npcChatText = Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.Greet");
				}
			}
			else {
				if (firstButton) {
					shopName = "PaimonShop";
				}
				else {
					Main.npcChatText = HandleConstellation();
				}
			}
		}

		private static string NextTip()
		{
			EchoPlayer ep = Main.LocalPlayer.GetModPlayer<EchoPlayer>();
			int next = ep.PaimonTipIndex + 1;
			if (next > TipCount) {
				next = 1;
			}
			ep.PaimonTipIndex = next;
			return Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.Tips.Tip" + next);
		}

		/// <summary>M7「命星系统」：读形态槽契约 → 升 1 级（材料不足/满级/未装备分别给提示）。</summary>
		private static string HandleConstellation()
		{
			UpgradeOutcome outcome = ConstellationUpgrade.TryUpgrade(Main.LocalPlayer, out string charKey, out int level, out StarMaterial need);
			string charName = string.IsNullOrEmpty(charKey) ? "" : Language.GetTextValue("Mods.TeyvatEcho.Characters." + charKey);
			switch (outcome) {
				case UpgradeOutcome.NoContract:
					return Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.ConstellationNeedContract");
				case UpgradeOutcome.MaxLevel:
					return Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.ConstellationMax", charName);
				case UpgradeOutcome.MissingMaterial:
					return Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.ConstellationMissing",
						charName, level, level + 1, Lang.GetItemNameValue(StarItems.ItemType(need)));
				default:
					return Language.GetTextValue("Mods.TeyvatEcho.NPCs.Paimon.ConstellationUpgraded", charName, level);
			}
		}

		public override void AddShops()
		{
			NPCShop shop = new NPCShop(Type, "PaimonShop");
			shop.Add(new Item(ModContent.ItemType<Contract_HuTao>()) { shopCustomPrice = Item.buyPrice(gold: 20) });
			shop.Add(new Item(ModContent.ItemType<Contract_Aether>()) { shopCustomPrice = Item.buyPrice(gold: 8) });
			shop.Add(new Item(ModContent.ItemType<Contract_Lumine>()) { shopCustomPrice = Item.buyPrice(gold: 8) });
			shop.Add(new Item(ModContent.ItemType<Consumable_HealPotion>()) { shopCustomPrice = Item.buyPrice(silver: 50) });
			shop.Register();
		}
	}
}
