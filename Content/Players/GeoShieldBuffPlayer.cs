using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Buffs;
using TeyvatEcho.Core;

namespace TeyvatEcho.Content.Players
{
	/// <summary>
	/// M8-B 追加：护盾值 > 0 时给本地玩家挂「护盾」Buff（每帧续 2 tick；盾被打空或 6s 到期自动消失）。
	/// 只做显示，不参与吸收（吸收在 EchoPlayer.Traveler.ModifyHurt）。
	/// </summary>
	public class GeoShieldBuffPlayer : ModPlayer
	{
		public override void PostUpdate()
		{
			if (Player.whoAmI != Main.myPlayer || Player.dead) {
				return;
			}
			EchoPlayer ep = Player.GetModPlayer<EchoPlayer>();
			if (ep.TravelerShield <= 0) {
				return;
			}
			Player.AddBuff(ModContent.BuffType<GeoShield>(), 2);
		}
	}
}
