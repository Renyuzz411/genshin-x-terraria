using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Core;

namespace TeyvatEcho.Content.Items
{
	/// <summary>星海旅印：击败月亮领主必掉；首次拾取标记 EchoPlayer.HasStarSeaSeal（存盘 hasSeal），远离神像按 G 打开元素轮盘。</summary>
	public class StarSeaSeal : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = 1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override bool OnPickup(Player player)
		{
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (!ep.HasStarSeaSeal) {
				ep.HasStarSeaSeal = true;
				CombatText.NewText(player.getRect(), new Color(180, 220, 255), Language.GetTextValue("Mods.TeyvatEcho.Messages.SealObtained"));
			}
			return true;
		}
	}
}
