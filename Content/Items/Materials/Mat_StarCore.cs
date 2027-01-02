using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>岩心的命星：C5 命座材料，击败石巨人掉落（maxStack=1）。</summary>
	public class Mat_StarCore : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 1;
			Item.rare = ItemRarityID.LightRed;
		}
	}
}
