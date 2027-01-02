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
			// API 差异记录：卡片的 player.Bottom 在 tML 中是 Vector2（非 float，CS0019）；改用 position.Y + height（脚底 Y，语义同「底边对齐玩家脚底」）
			Vector2 pos = new Vector2(player.Center.X - EchoTuning.TravelerTornadoWidth * 0.5f,
				player.position.Y + player.height - EchoTuning.TravelerTornadoHeight);
			Projectile.NewProjectile(player.GetSource_FromThis(), pos,
				new Vector2(dir * EchoTuning.TravelerTornadoSpeed, 0f),
				ModContent.ProjectileType<Proj_AnemoTornado>(), 0, 0f, player.whoAmI, dir, 0f);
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