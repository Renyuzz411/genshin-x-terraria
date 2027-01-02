using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Projectiles;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>M8-A 旅行者·风 Q「风龙卷」：朝鼠标水平方向放出 3 格宽 × 15 格高的移动龙卷风（5s，每 0.5s 50 魔法；被高≥7 格的方块挡住则原地）；能量 6（C5 4.5）；CD 30s。</summary>
	public class AnemoTornadoSkill : ISkill
	{
		public SkillSlot Slot => SkillSlot.Q;
		public int CooldownTicks => EchoTuning.TravelerTornadoCooldown;
		public float EnergyCost => EchoTuning.TravelerQEnergyCost;
		public float EnergyCostFor(Player player, EchoPlayer ep)
			=> ep.TravelerConstellation() >= 5 ? EchoTuning.TravelerQEnergyCostC5 : EchoTuning.TravelerQEnergyCost;

		public bool CanCast(Player player, EchoPlayer ep) => ep.SkillQCooldown <= 0;

		public void Cast(Player player, EchoPlayer ep)
		{
			float dir = Main.MouseWorld.X >= player.Center.X ? 1f : -1f;
			// API 事实：Projectile.NewProjectile 的 position 参数是“弹幕中心”（内部会 position = center - width/2, height/2）。
			// 要龙卷风从玩家脚下发出：中心高度 = 脚底 - 高度/2 → 底边正好落在脚底（之前按左上角传 pos，结果整体被抬高了 7.5 格）。
			float footY = player.position.Y + player.height;
			Vector2 center = new Vector2(player.Center.X, footY - EchoTuning.TravelerTornadoHeight * 0.5f);
			Projectile.NewProjectile(player.GetSource_FromThis(), center,
				new Vector2(dir * EchoTuning.TravelerTornadoSpeed, 0f),
				ModContent.ProjectileType<Proj_AnemoTornado>(), 0, 0f, player.whoAmI, dir, 0f);
			ep.GrantTravelerShield();
		}

		public void OnTick(Player player, EchoPlayer ep, ref int timer)
		{
			if (timer >= EchoTuning.TravelerTornadoDuration) {
				timer = -1;
			}
		}

		public void OnEnd(Player player, EchoPlayer ep)
		{
			// 自然结束/取消形态时清掉自己的龙卷风（弹幕本身 300 帧也会自然消失）
			int type = ModContent.ProjectileType<Proj_AnemoTornado>();
			for (int i = 0; i < Main.maxProjectiles; i++) {
				Projectile proj = Main.projectile[i];
				if (proj.active && proj.owner == player.whoAmI && proj.type == type) {
					proj.Kill();
				}
			}
		}
	}
}
