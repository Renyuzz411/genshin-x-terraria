using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>雷之结晶（M5-A：雷元素材料；怪物掉落/神像配方）。</summary>
	public class ElectroCrystal : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 9999;
			Item.value = Item.sellPrice(silver: 20);
			Item.rare = ItemRarityID.Blue;
		}
	}
}
