using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>
	/// M2 测试技能：按 R 向鼠标方向发射一枚火球（原版弹幕），命中造成魔法伤害，冷却 8 秒。
	/// </summary>
	public class TestFireballSkill : ISkill
	{
		public SkillSlot Slot => SkillSlot.E;

		public int CooldownTicks => 480;

		public float EnergyCost => 0f;

		public float EnergyCostFor(Player player, EchoPlayer ep) => EnergyCost;

		public bool CanCast(Player player, EchoPlayer ep)
		{
			return ep.SkillECooldown <= 0 && ep.Energy >= EnergyCost;
		}

		public void Cast(Player player, EchoPlayer ep)
		{
			Vector2 dir = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
			int damage = (int)player.GetDamage(DamageClass.Magic).ApplyTo(75f);
			// 替换说明：任务书原指定 ProjectileID.FlamingArrow，但经核对官方 Wiki 弹射物 ID 表（1.4.4.9 当期），
			// FlamingArrow(82) 是骷髅弓箭手 / 海盗弩手 / 精灵弓箭手等敌对 NPC 使用的 hostile 弹幕，无法伤害 NPC；
			// 故按任务书预案改用玩家侧友方弹幕 CursedFlameFriendly(95)。（玩家火焰箭弹药实际使用的是 FireArrow(2)。）
			Projectile.NewProjectile(
				player.GetSource_FromThis(),
				player.Center,
				dir * 10f,
				ProjectileID.CursedFlameFriendly,
				damage,
				3f,
				player.whoAmI);
		}

		public void OnTick(Player player, EchoPlayer ep, ref int timer)
		{
			// R2 约定：Timer 从 0 起自增，置负值请求结束（TickSkills 随后调 OnEnd 并清空）
			if (timer >= 10) timer = -1;
		}

		public void OnEnd(Player player, EchoPlayer ep)
		{
		}
	}
}
