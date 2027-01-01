using TeyvatEcho.Content.Items.Pylons;
using TeyvatEcho.Data;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>水七天神像方块（蓝）。</summary>
	public class PylonTile_Hydro : PylonTileBase
	{
		public override TravelerElement Element => TravelerElement.Hydro;
		protected override int DropItemType => ModContent.ItemType<PylonItem_Hydro>();
	}
}
