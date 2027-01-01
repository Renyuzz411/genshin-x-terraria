using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>蕈草（M5-A：草地区特产；丛林方块掉落）。</summary>
	public class DendroSpecial : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 9999;
			Item.value = Item.sellPrice(silver: 10);
			Item.rare = ItemRarityID.Blue;
		}
	}
}
