using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Buffs;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Players
{
	/// <summary>
	/// M5-C 追加：在神像回血生效范围内给玩家挂「祝福」Buff（仅本地玩家；每帧续 2 tick，离开/失效自动消失）。
	/// 只做显示，不回血（回血仍由 EchoPlayer.Pylon.UpdatePylonHeal 负责）。
	/// </summary>
	public class PylonBlessingPlayer : ModPlayer
	{
		public override void PostUpdate()
		{
			if (Player.whoAmI != Main.myPlayer || Player.dead) {
				return;
			}
			if (PylonSystem.IsHealBlocked() || !PylonSystem.IsPlayerWithinAnyPylon(Player, EchoTuning.PylonHealRange)) {
				return;
			}
			Player.AddBuff(ModContent.BuffType<PylonBlessing>(), 2);
		}
	}
}
