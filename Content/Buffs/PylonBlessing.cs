using Terraria;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Buffs
{
	/// <summary>
	/// M5-C 追加：「祝福」显示型 Buff —— 靠近已放置的七天神像（回血生效范围内）时挂上，离开或回血失效即消失。
	/// 实际回血逻辑在 EchoPlayer.Pylon.UpdatePylonHeal，这里只负责显示。
	/// </summary>
	public class PylonBlessing : ModBuff
	{
		public override void SetStaticDefaults()
		{
			Main.buffNoSave[Type] = true;       // 条件型 buff，不存盘
			Main.buffNoTimeDisplay[Type] = true; // 不显示倒计时
		}
	}
}
