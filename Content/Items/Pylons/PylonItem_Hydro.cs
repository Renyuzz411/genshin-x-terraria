using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>水七天神像物品（铁砧合成）。</summary>
	public class PylonItem_Hydro : PylonItemBase
	{
		public override TravelerElement Element => TravelerElement.Hydro;
		protected override int PlaceTileType => ModContent.TileType<PylonTile_Hydro>();
		protected override int SpecialItemType => ModContent.ItemType<HydroSpecial>();
		protected override int CrystalItemType => ModContent.ItemType<HydroCrystal>();
	}
}
