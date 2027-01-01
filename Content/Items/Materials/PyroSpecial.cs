using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>烈焰花（M5-A：火地区特产；地狱灰烬块掉落）。</summary>
	public class PyroSpecial : ModItem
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
