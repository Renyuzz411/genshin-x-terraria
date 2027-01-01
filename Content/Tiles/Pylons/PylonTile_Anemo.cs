using TeyvatEcho.Content.Items.Pylons;
using TeyvatEcho.Data;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>风七天神像方块（青绿）。</summary>
	public class PylonTile_Anemo : PylonTileBase
	{
		public override TravelerElement Element => TravelerElement.Anemo;
		protected override int DropItemType => ModContent.ItemType<PylonItem_Anemo>();
	}
}
