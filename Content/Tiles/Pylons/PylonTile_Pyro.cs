using TeyvatEcho.Content.Items.Pylons;
using TeyvatEcho.Data;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>火七天神像方块（红）。</summary>
	public class PylonTile_Pyro : PylonTileBase
	{
		public override TravelerElement Element => TravelerElement.Pyro;
		protected override int DropItemType => ModContent.ItemType<PylonItem_Pyro>();
	}
}
