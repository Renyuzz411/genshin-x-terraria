using Terraria.ModLoader;
using TeyvatEcho.Content.Items.Materials;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Pylons
{
	/// <summary>风七天神像物品（铁砧合成）。</summary>
	public class PylonItem_Anemo : PylonItemBase
	{
		public override TravelerElement Element => TravelerElement.Anemo;
		protected override int PlaceTileType => ModContent.TileType<PylonTile_Anemo>();
		protected override int SpecialItemType => ModContent.ItemType<AnemoSpecial>();
		protected override int CrystalItemType => ModContent.ItemType<AnemoCrystal>();
	}
}
