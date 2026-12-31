using Terraria;
using Terraria.ModLoader;

namespace TeyvatEcho.Core.API
{
	/// <summary>
	/// Mod 专属形态槽（ADR-01/12：只功能槽，无外观/染料子槽，只接受 FormContractItem）。
	/// 注册自动：ModType.Register 走 AccessorySlotLoader（1.4.4 源码已核实，无需手动注册）。
	/// </summary>
	public class FormSlot : ModAccessorySlot
	{
		// 只保留功能槽：关闭外观与染料子槽的绘制（API 已核实：DrawVanitySlot/DrawDyeSlot 虚属性，默认 true）
		public override bool DrawVanitySlot => false;
		public override bool DrawDyeSlot => false;

		// CustomLocation 默认即 null（走 tML 默认位置，T4.2 无需重写；已核实：Vector2? CustomLocation => null）

		/// <summary>只接受契约；空物品（移出/清空）按 tML 默认语义处理（API 已核实：CanAcceptItem）。</summary>
		public override bool CanAcceptItem(Item checkItem, AccessorySlotType context)
		{
			if (checkItem == null || checkItem.IsAir) {
				return base.CanAcceptItem(checkItem, context);
			}
			return checkItem.ModItem is FormContractItem;
		}
	}
}
