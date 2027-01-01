using TeyvatEcho.Content.Items.Pylons;
using TeyvatEcho.Data;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Tiles.Pylons
{
	/// <summary>雷七天神像方块（紫）。</summary>
	public class PylonTile_Electro : PylonTileBase
	{
		public override TravelerElement Element => TravelerElement.Electro;
		protected override int DropItemType => ModContent.ItemType<PylonItem_Electro>();
	}
}
