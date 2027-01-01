using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>草七天神像物品（铁砧合成）。</summary>
	public class PylonItem_Dendro : PylonItemBase
	{
		public override TravelerElement Element => TravelerElement.Dendro;
		protected override int PlaceTileType => ModContent.TileType<PylonTile_Dendro>();
		protected override int SpecialItemType => ModContent.ItemType<DendroSpecial>();
		protected override int CrystalItemType => ModContent.ItemType<DendroCrystal>();
	}
}
