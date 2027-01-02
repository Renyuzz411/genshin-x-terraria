using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>齿轮的命星：C3 命座材料，机械三王集齐掉落（maxStack=1）。</summary>
	public class Mat_StarGear : ModItem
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
