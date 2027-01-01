using TeyvatEcho.Content.Items.Pylons;
using TeyvatEcho.Data;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>岩七天神像方块（金）。</summary>
	public class PylonTile_Geo : PylonTileBase
	{
		public override TravelerElement Element => TravelerElement.Geo;
		protected override int DropItemType => ModContent.ItemType<PylonItem_Geo>();
	}
}
