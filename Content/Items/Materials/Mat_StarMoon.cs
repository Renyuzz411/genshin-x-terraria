using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>月之命星：C6 命座材料，击败月亮领主掉落（maxStack=1）。</summary>
	public class Mat_StarMoon : ModItem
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
