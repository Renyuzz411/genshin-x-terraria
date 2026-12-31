using Terraria.ID;
using TeyvatEcho.Core.API;

namespace TeyvatEcho.Content.Items
{
	/// <summary>
	/// 胡桃契约（M3 正式落地；M4 派蒙商店直接卖它，类名/FormKey 不再改）。
	/// 图标 Content/Items/Contract_HuTao.png 同名同目录自动加载。
	/// </summary>
	public class Contract_HuTao : FormContractItem
	{
		public override string FormKey => "hutao";

		// 临时调试配方（M4 派蒙商店上线后删除）：工作台 + 1 土块 → 胡桃契约，防手滑丢掉
		public override void AddRecipes()
		{
			CreateRecipe().AddIngredient(ItemID.DirtBlock, 1).AddTile(TileID.WorkBenches).Register();
		}
	}
}
