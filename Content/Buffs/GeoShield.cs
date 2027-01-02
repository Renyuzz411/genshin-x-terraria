using Terraria;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Buffs
{
	/// <summary>
	/// M8-B 追加：C4「护盾」显示型 Buff —— 岩元素 Q 后 6 秒内护盾值 > 0 时挂上，护盾被打空或到期即消失。
	/// 实际吸收逻辑在 Core/EchoPlayer.Traveler.cs（GrantTravelerShield / ModifyHurt），这里只负责显示。
	/// </summary>
	public class GeoShield : ModBuff
	{
		public override void SetStaticDefaults()
		{
			Main.buffNoSave[Type] = true;       // 条件型 buff，不存盘
			Main.buffNoTimeDisplay[Type] = true; // 不显示倒计时
		}
	}
}
