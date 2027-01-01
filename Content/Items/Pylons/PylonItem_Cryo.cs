using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>冰七天神像物品（铁砧合成）。</summary>
	public class PylonItem_Cryo : PylonItemBase
	{
		public override TravelerElement Element => TravelerElement.Cryo;
		protected override int PlaceTileType => ModContent.TileType<PylonTile_Cryo>();
		protected override int SpecialItemType => ModContent.ItemType<CryoSpecial>();
		protected override int CrystalItemType => ModContent.ItemType<CryoCrystal>();
	}
}
