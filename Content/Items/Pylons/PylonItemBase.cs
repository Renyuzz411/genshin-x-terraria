using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>
	/// 七天神像物品基类：铁砧合成（石块×100 + 地区特产×5 + 结晶×2），可放置为对应神像方块。
	/// </summary>
	public abstract class PylonItemBase : ModItem
	{
		/// <summary>该神像对应的元素。</summary>
		public abstract TravelerElement Element { get; }

		/// <summary>该物品可放置的 PylonTile 方块类型。</summary>
		protected abstract int PlaceTileType { get; }

		/// <summary>对应地区特产物品类型（配方用）。</summary>
		protected abstract int SpecialItemType { get; }

		/// <summary>对应结晶物品类型（配方用）。</summary>
		protected abstract int CrystalItemType { get; }

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(PlaceTileType);
			Item.width = 32;
			Item.height = 48;
			Item.maxStack = 99;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = ItemRarityID.Orange;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.StoneBlock, 100)
				.AddIngredient(SpecialItemType, 5)
				.AddIngredient(CrystalItemType, 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
