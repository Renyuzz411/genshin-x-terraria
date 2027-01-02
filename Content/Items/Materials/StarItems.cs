using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Materials
{
	/// <summary>StarMaterial 枚举 → ModItem 类型映射。</summary>
	public static class StarItems
	{
		public static int ItemType(StarMaterial m)
		{
			switch (m) {
				case StarMaterial.Tempered: return ModContent.ItemType<Mat_StarTempered>();
				case StarMaterial.Gear: return ModContent.ItemType<Mat_StarGear>();
				case StarMaterial.Flower: return ModContent.ItemType<Mat_StarFlower>();
				case StarMaterial.Core: return ModContent.ItemType<Mat_StarCore>();
				case StarMaterial.Moon: return ModContent.ItemType<Mat_StarMoon>();
				default: return ModContent.ItemType<Mat_StarBroken>();
			}
		}
	}
}
