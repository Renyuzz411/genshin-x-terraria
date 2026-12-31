using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// EchoPlayer 的形态运行时 partial（M3 契约版）：形态槽契约扫描、V 激活/取消、自动取消。
	/// 本文件属 Core 层，禁止反向引用 Content 命名空间。
	/// </summary>
	public partial class EchoPlayer : ModPlayer
	{
		/// <summary>形态槽内当前契约的 FormKey（每帧重算；不存盘）。</summary>
		public string EquippedFormKey = "";

		// E3 绕行句柄：modded 槽物品存于 ModAccessorySlotPlayer.exAccessorySlot（internal，mod 不可见），而非 Player.armor；
		// FormSlot 为 public 且其 FunctionalItem 属性即读 exAccessorySlot[Type]；M3 单形态槽（Type=0），构造一次用于读取。
		private static readonly FormSlot FormSlotRef = new FormSlot();

		/// <summary>每帧：扫描形态槽内契约 → EquippedFormKey；激活形态与槽内不一致时自动取消。</summary>
		public void UpdateFormState()
		{
			EquippedFormKey = "";
			Item equipped = FormSlotRef.FunctionalItem;
			if (equipped != null && equipped.ModItem is FormContractItem c) {
				EquippedFormKey = c.FormKey ?? "";
			}
			if (FormActive && ActiveFormKey != EquippedFormKey) {
				DeactivateForm();
			}
		}

		/// <summary>V 键：已激活则取消，否则尝试激活槽内契约。</summary>
		public void ToggleForm()
		{
			if (FormActive) {
				DeactivateForm();
				return;
			}
			ActivateForm();
		}

		/// <summary>激活：EquippedFormKey 在注册表内才置位；无效 key/空静默不动（不改 Energy、不弹聊天栏）。</summary>
		public void ActivateForm()
		{
			if (FormRegistry.TryGet(EquippedFormKey, out _)) {
				ActiveFormKey = EquippedFormKey;
			}
		}

		/// <summary>取消：能量清零 + 中断进行中技能（OnEnd）；冷却照常倒计时（不清零）。</summary>
		public void DeactivateForm()
		{
			if (!FormActive) {
				return;
			}
			ActiveFormKey = "";
			Energy = 0f;
			CancelActiveSkills();
		}
	}
}
