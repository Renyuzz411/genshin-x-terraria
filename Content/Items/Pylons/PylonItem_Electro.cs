using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>雷七天神像物品（铁砧合成）。</summary>
	public class PylonItem_Electro : PylonItemBase
	{
		public override TravelerElement Element => TravelerElement.Electro;
		protected override int PlaceTileType => ModContent.TileType<PylonTile_Electro>();
		protected override int SpecialItemType => ModContent.ItemType<ElectroSpecial>();
		protected override int CrystalItemType => ModContent.ItemType<ElectroCrystal>();
	}
}
