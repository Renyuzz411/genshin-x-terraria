using TeyvatEcho.Content.Items.Pylons;
using TeyvatEcho.Data;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>冰七天神像方块（浅青）。</summary>
	public class PylonTile_Cryo : PylonTileBase
	{
		public override TravelerElement Element => TravelerElement.Cryo;
		protected override int DropItemType => ModContent.ItemType<PylonItem_Cryo>();
	}
}
