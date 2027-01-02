using Terraria;

namespace TeyvatEcho.Core.API
{
	/// <summary>
	/// 可选接口：冷却条走着时仍允许再次施放（C2 岩柱 E 的「两段充能」用）。
	/// 仅作为 EchoPlayer.Skills.TryCast 冷却门槛的补充；真正能否施放仍由该技能的 CanCast 决定。
	/// </summary>
	public interface ICoolingCastable
	{
		/// <summary>本次施放是否可越过「E 冷却中」的门槛（例如还有充能段数）。</summary>
		bool CanCastWhileCooling(Player player, EchoPlayer ep);
	}
}
