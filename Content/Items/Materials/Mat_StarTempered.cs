using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>淬火的命星：C2 命座材料，击败血肉之墙掉落（maxStack=1）。</summary>
	public class Mat_StarTempered : ModItem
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
