using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>岩七天神像物品（铁砧合成）。</summary>
	public class PylonItem_Geo : PylonItemBase
	{
		public override TravelerElement Element => TravelerElement.Geo;
		protected override int PlaceTileType => ModContent.TileType<PylonTile_Geo>();
		protected override int SpecialItemType => ModContent.ItemType<GeoSpecial>();
		protected override int CrystalItemType => ModContent.ItemType<GeoCrystal>();
	}
}
