using TeyvatEcho.Content.Items.Pylons;
using TeyvatEcho.Data;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>草七天神像方块（绿）。</summary>
	public class PylonTile_Dendro : PylonTileBase
	{
		public override TravelerElement Element => TravelerElement.Dendro;
		protected override int DropItemType => ModContent.ItemType<PylonItem_Dendro>();
	}
}
