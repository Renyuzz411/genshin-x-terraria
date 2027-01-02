using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>M8-C 元素轮盘运行时状态（G 键开/关、悬停、左键切换；不存盘）。</summary>
	public partial class EchoPlayer : ModPlayer
	{
		/// <summary>轮盘是否打开（运行时，不存盘）。</summary>
		public bool ElementWheelOpen;

		/// <summary>悬停扇区：-1 无；0..6 = TravelerElement 枚举顺序（风/岩/雷/草/水/火/冰），恰好等于 UI 图标数组下标。</summary>
		public int ElementWheelHover = -1;

		public void OpenElementWheel()
		{
			ElementWheelOpen = true;
			ElementWheelHover = -1;
		}

		public void CloseElementWheel()
		{
			ElementWheelOpen = false;
			ElementWheelHover = -1;
		}

		/// <summary>每帧（PostUpdate）：轮盘开着但条件失效（非本地玩家/形态失效/非旅行者/无旅印/死亡）→ 自动关闭。</summary>
		public void UpdateElementWheel()
		{
			if (!ElementWheelOpen) {
				return;
			}
			if (Player.whoAmI != Main.myPlayer || !FormActive || !FormRegistry.IsTraveler(ActiveFormKey) || !HasStarSeaSeal || Player.dead) {
				CloseElementWheel();
			}
		}

		/// <summary>轮盘左键点击：未觉醒元素（雷草水火冰）只提示不切换；已是当前元素无反应；否则切换并记入 ResonatedElements（不要求先共鸣过该神像）。</summary>
		public void TrySwitchWheelElement(TravelerElement el)
		{
			if (el != TravelerElement.Anemo && el != TravelerElement.Geo) {
				CombatText.NewText(Player.getRect(), new Color(255, 210, 140),
					Language.GetTextValue("Mods.TeyvatEcho.Messages.SwitchDormant", Language.GetTextValue("Mods.TeyvatEcho.Elements." + el)));
				return;
			}
			if (CurrentElement.HasValue && CurrentElement.Value == el) {
				return;
			}
			ResonatedElements.Add(el);
			CurrentElement = el;
			OnTravelerResonated(el);
			CloseElementWheel();
			CombatText.NewText(Player.getRect(), new Color(180, 240, 255),
				Language.GetTextValue("Mods.TeyvatEcho.Messages.SwitchOk", Language.GetTextValue("Mods.TeyvatEcho.Elements." + el)));
		}
	}
}
