using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TeyvatEcho.Core.API
{
	/// <summary>
	/// 形态契约物品基类（ADR-12：纯能力道具，不改外观，不做任何时装/装备贴图加载）。
	/// 子类返回 FormRegistry 冻结的 FormKey；槽位检测统一走 EchoPlayer.Forms。
	/// </summary>
	public abstract class FormContractItem : ModItem
	{
		/// <summary>该契约对应的形态 Key（必须是 FormRegistry 冻结键）。</summary>
		public abstract string FormKey { get; }

		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.maxStack = 1;
			Item.value = 0;
			Item.rare = ItemRarityID.Blue;
			// 关键：原版 ItemSlot 的装备/拖放逻辑只把 Item.accessory=true 的物品当作可放入饰品槽，
			// 否则右键/拖拽都进不了 FormSlot（实机 19:50 复现：槽在但放不进去）。
			// 普通饰品栏仍由下面的 CanEquipAccessory(modded) 拦截，契约只会进 modded 槽位。
			Item.accessory = true;
		}

		/// <summary>契约只能占用 modded 槽位（形态槽）；原版饰品栏/时装栏一律拒绝（T4.4；API 已核实：CanEquipAccessory 的 modded 参数）。</summary>
		public override bool CanEquipAccessory(Player player, int slot, bool modded)
		{
			return modded;
		}
	}
}
