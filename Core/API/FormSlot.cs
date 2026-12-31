using Microsoft.Xna.Framework;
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

		// 显式固定位置（2026-12-31 实机反馈：CustomLocation=null 时 tML 把槽排在右侧饰品列最下方，
		// 且只在装备页显示，窗口化 1080p 下容易看不到）。改为打开背包即在屏幕上方居中固定显示一个契约格，
		// 不依赖装备页（源码：customLoc 为真时跳过 EquipPage==0 检查与默认列定位）。
		public override Vector2? CustomLocation => new Vector2(Main.screenWidth * 0.5f - 24f, 96f);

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
