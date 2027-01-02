using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>花的命星：C4 命座材料，击败世纪之花掉落（maxStack=1）。</summary>
	public class Mat_StarFlower : ModItem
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
