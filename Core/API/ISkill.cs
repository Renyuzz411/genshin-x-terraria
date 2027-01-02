using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Core;

namespace TeyvatEcho.Core.API
{
	/// <summary>
	/// 技能接口。冷却归属 EchoPlayer（SkillECooldown / SkillQCooldown），
	/// 技能实例自身不存状态；按键时由 EchoPlayer 调用 CanCast / Cast。
	/// </summary>
	public interface ISkill
	{
		SkillSlot Slot { get; }

		/// <summary>冷却帧数，60 帧 = 1 秒。</summary>
		int CooldownTicks { get; }

		/// <summary>消耗的神之眼能量，0~100。</summary>
		float EnergyCost { get; }

		/// <summary>本次施放实际消耗（默认 = EnergyCost；命座可改写，如旅行者 C5 风龙卷 6→4.5）。</summary>
		float EnergyCostFor(Player player, EchoPlayer ep);

		bool CanCast(Player player, EchoPlayer ep);

		void Cast(Player player, EchoPlayer ep);

		void OnTick(Player player, EchoPlayer ep, ref int timer);

		void OnEnd(Player player, EchoPlayer ep);
	}
}
