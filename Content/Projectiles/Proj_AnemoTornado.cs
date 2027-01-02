using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Projectiles
{
	/// <summary>
	/// M8-A 风龙卷（判定 3 格宽 × 15 格高，贴图同尺寸 48×240）：
	/// 朝 ai[0](±1) 水平移动（2px/帧）；前方判定区（判定底边上方 7 格 ~ 顶部，宽 3 格）遇实心方块则停住原地；
	/// 5s 内每 0.5s（30 帧）对矩形内敌人造成 50 魔法伤害（owner 的 Magic 伤害 + 倍率）。
	/// </summary>
	public class Proj_AnemoTornado : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = EchoTuning.TravelerTornadoWidth;
			Projectile.height = EchoTuning.TravelerTornadoHeight;
			Projectile.aiStyle = -1;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = EchoTuning.TravelerTornadoDuration;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.alpha = 90;
		}

		public override void AI()
		{
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead) {
				Projectile.Kill();
				return;
			}

			// 水平移动 + 阻挡检测（velocity.X == 0 表示已被挡，原地继续伤害）
			if (Projectile.velocity.X != 0f) {
				float dir = Projectile.ai[0];
				Vector2 next = Projectile.position + new Vector2(dir * EchoTuning.TravelerTornadoSpeed, 0f);
				Rectangle blockArea = new Rectangle(
					(int)next.X,
					(int)(next.Y + EchoTuning.TravelerTornadoBlockHeight),
					Projectile.width,
					Projectile.height - EchoTuning.TravelerTornadoBlockHeight);
				if (HasSolid(blockArea)) {
					Projectile.velocity = Vector2.Zero;
				}
				else {
					Projectile.position = next;
				}
			}

			// 每 0.5s 一跳（localAI[0] = 0,30,60…270 共 10 跳）
			if ((int)Projectile.localAI[0] % EchoTuning.TravelerTornadoTickInterval == 0) {
				DealDamage(owner);
			}
			Projectile.localAI[0]++;
		}

		private static bool HasSolid(Rectangle area)
		{
			int x0 = area.Left / 16;
			int x1 = area.Right / 16;
			int y0 = area.Top / 16;
			int y1 = area.Bottom / 16;
			for (int x = x0; x <= x1; x++) {
				for (int y = y0; y <= y1; y++) {
					if (!WorldGen.InWorld(x, y)) {
						return true; // 出世界边界视为阻挡
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType]) {
						return true;
					}
				}
			}
			return false;
		}

		private void DealDamage(Player owner)
		{
			EchoPlayer ep = owner.GetModPlayer<EchoPlayer>();
			int damage = (int)owner.GetDamage(DamageClass.Magic).ApplyTo(
				EchoTuning.TravelerTornadoTickDamage * ep.TravelerSkillDamageMult(false, TravelerElement.Anemo));
			Rectangle hit = new Rectangle((int)Projectile.position.X, (int)Projectile.position.Y, Projectile.width, Projectile.height);
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC npc = Main.npc[i];
				if (!npc.active || !npc.CanBeChasedBy()) {
					continue;
				}
				if (!hit.Intersects(npc.Hitbox)) {
					continue;
				}
				owner.ApplyDamageToNPC(npc, damage, 0f, npc.Center.X >= Projectile.Center.X ? 1 : -1);
			}
		}
	}
}
