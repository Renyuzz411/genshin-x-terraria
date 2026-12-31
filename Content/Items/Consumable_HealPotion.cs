using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Items
{
	/// <summary>
	/// 治疗药水（M4）：派蒙商店出售（50 银）；回复 120 生命 + 药水病冷却。
	/// 图标 Content/Items/Consumable_HealPotion.png（20×20）同名同目录自动加载。
	/// </summary>
	public class Consumable_HealPotion : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLong;
			Item.useTime = 17;
			Item.useAnimation = 17;
			Item.UseSound = SoundID.Item3;
			Item.healLife = 120;
			Item.potion = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 50);
		}
	}
}
