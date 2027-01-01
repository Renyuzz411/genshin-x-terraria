using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>火七天神像物品（铁砧合成）。</summary>
	public class PylonItem_Pyro : PylonItemBase
	{
		public override TravelerElement Element => TravelerElement.Pyro;
		protected override int PlaceTileType => ModContent.TileType<PylonTile_Pyro>();
		protected override int SpecialItemType => ModContent.ItemType<PyroSpecial>();
		protected override int CrystalItemType => ModContent.ItemType<PyroCrystal>();
	}
}
