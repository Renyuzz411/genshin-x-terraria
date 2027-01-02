using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>
	/// M2.5 临时占位大招：满充能按 Z，以玩家为中心环形发射 12 发诅咒焰。
	/// M8 整文件替换为角色真 Q。弹幕 ID 固定 CursedFlameFriendly，不许改。
	/// </summary>
	public class TestBurstSkill : ISkill
	{
		public SkillSlot Slot => SkillSlot.Q;

		public int CooldownTicks => 1200;

		public float EnergyCost => EchoTuning.BurstCostDefault;

		public float EnergyCostFor(Player player, EchoPlayer ep) => EnergyCost;

		public bool CanCast(Player player, EchoPlayer ep)
		{
			return ep.SkillQCooldown <= 0 && ep.Energy >= EnergyCost;
		}

		public void Cast(Player player, EchoPlayer ep)
		{
			int damage = (int)player.GetDamage(DamageClass.Magic).ApplyTo(120f);
			for (int i = 0; i < 12; i++) {
				Vector2 dir = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 12f);
				Projectile.NewProjectile(
					player.GetSource_FromThis(),
					player.Center,
					dir * 8f,
					ProjectileID.CursedFlameFriendly,
					damage,
					3f,
					player.whoAmI);
			}
		}

		public void OnTick(Player player, EchoPlayer ep, ref int timer)
		{
			if (timer >= 15) timer = -1;
		}

		public void OnEnd(Player player, EchoPlayer ep)
		{
		}
	}
}
