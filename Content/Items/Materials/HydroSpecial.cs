using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>枫丹水下特产（M5-A：水地区特产；钓鱼额外掉落）。</summary>
	public class HydroSpecial : ModItem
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
