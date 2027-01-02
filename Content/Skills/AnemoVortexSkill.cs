using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Projectiles;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>
	/// M8-A 旅行者·风 E「风涡」：点按/长按。
	/// 短按：鼠标落点半径 5 格 75 魔法；长按(≥0.25s)：移速×0.25，最长 3s，每 0.5s 在鼠标落点半径 3 格 30% 伤害，松手/满 3s 再放一次半径 5 全额。
	/// 鼠标落点：玩家中心→鼠标连线遇实心方块(非平台)则取最近阻挡方块中心，否则鼠标位置；伤害可穿墙。
	/// </summary>
	public class AnemoVortexSkill : ISkill
	{
		public SkillSlot Slot => SkillSlot.E;
		// 冷却不在此处统一设置：短按爆发 / 长按终结爆发后再由 OnTick 进入冷却（8s / 10s），避免引导期间提前倒计时
		public int CooldownTicks => 0;
		public float EnergyCost => 0f;
		public float EnergyCostFor(Player player, EchoPlayer ep) => 0f;

		public bool CanCast(Player player, EchoPlayer ep) => ep.SkillECooldown <= 0;

		public void Cast(Player player, EchoPlayer ep)
		{
			// 只启动状态机；短按/长按判定在 OnTick 里按“E 键是否仍按住”进行
		}

		public void OnTick(Player player, EchoPlayer ep, ref int timer)
		{
			int threshold = EchoTuning.TravelerVortexHoldThreshold;
			if (timer <= threshold) {
				if (!EchoSystem.SkillEKey.Current) {
					// 短按：释放后进入 8s 冷却（Burst 内 C1 命中 ≥3 还会再减 2s）
					ep.SkillECooldown = EchoTuning.TravelerVortexCooldown;
					ep.SkillECooldownMax = EchoTuning.TravelerVortexCooldown;
					Burst(player, ep, EchoTuning.TravelerVortexRadius, EchoTuning.TravelerVortexDamage);
					timer = -1;
					return;
				}
				if (timer < threshold) {
					return;
				}
				// timer == threshold 且仍按住 → 进入长按；此时不设冷却，等最后一段攻击后再进冷却
			}

			// 长按中：标记减速（实际在 EchoPlayer.PostUpdateRunSpeeds 里把 maxRunSpeed/accRunSpeed ×0.25）
			ep.TravelerVortexHolding = true;

			int holdTicks = timer - threshold;
			// 每 0.5s 一跳（0,30,…,150 共 6 跳；到 3.0s 那帧只做终结爆发，不再多打一跳小伤害）
			if (holdTicks < EchoTuning.TravelerVortexHoldMaxTicks && holdTicks % EchoTuning.TravelerVortexHoldInterval == 0) {
				Burst(player, ep, EchoTuning.TravelerVortexHoldRadius,
					EchoTuning.TravelerVortexDamage * EchoTuning.TravelerVortexHoldDamageRatio);
			}

			bool released = !EchoSystem.SkillEKey.Current;
			bool expired = holdTicks >= EchoTuning.TravelerVortexHoldMaxTicks;
			if (released || expired) {
				// 最后一段（终结爆发）之后才进入 10s 冷却
				ep.SkillECooldown = EchoTuning.TravelerVortexHoldCooldown;
				ep.SkillECooldownMax = EchoTuning.TravelerVortexHoldCooldown;
				Burst(player, ep, EchoTuning.TravelerVortexRadius, EchoTuning.TravelerVortexDamage);
				timer = -1;
			}
		}

		public void OnEnd(Player player, EchoPlayer ep)
		{
		}

		/// <summary>鼠标落点为中心的圆形范围魔法伤害（穿墙）；生成对应视觉；半径 5 的爆发触发 C1 减冷却。</summary>
		private static void Burst(Player player, EchoPlayer ep, float radiusPx, float baseDamage)
		{
			Vector2 center = ResolveAimPoint(player);
			int damage = (int)player.GetDamage(DamageClass.Magic).ApplyTo(baseDamage * ep.TravelerSkillDamageMult(true, TravelerElement.Anemo));

			int hits = 0;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC npc = Main.npc[i];
				if (!npc.active || !npc.CanBeChasedBy()) {
					continue;
				}
				if (Vector2.Distance(npc.Center, center) > radiusPx + npc.width * 0.5f) {
					continue;
				}
				player.ApplyDamageToNPC(npc, damage, 0f, npc.Center.X >= center.X ? 1 : -1);
				hits++;
			}

			bool isBig = radiusPx >= EchoTuning.TravelerVortexRadius - 0.5f;
			float scale = isBig ? 2.6f : 1.6f;
			Projectile.NewProjectile(player.GetSource_FromThis(), center, Vector2.Zero,
				ModContent.ProjectileType<Proj_AnemoVortex>(), 0, 0f, player.whoAmI, scale, 0f);

			if (isBig && hits >= 3 && ep.TravelerConstellation() >= 1) {
				ep.SkillECooldown = System.Math.Max(0, ep.SkillECooldown - EchoTuning.TravelerVortexC1CooldownCut);
				ep.SkillECooldownMax = System.Math.Max(1, ep.SkillECooldownMax - EchoTuning.TravelerVortexC1CooldownCut);
			}
		}

		/// <summary>鼠标落点：玩家中心→鼠标世界坐标连线，第一处实心方块(非平台)返回该方块中心；否则返回鼠标世界坐标。</summary>
		private static Vector2 ResolveAimPoint(Player player)
		{
			Vector2 start = player.Center;
			Vector2 target = Main.MouseWorld;
			Vector2 delta = target - start;
			float dist = delta.Length();
			if (dist < 1f) {
				return target;
			}
			Vector2 dir = delta / dist;
			int steps = (int)(dist / 4f);
			for (int i = 1; i <= steps; i++) {
				Vector2 p = start + dir * (i * 4f);
				int tx = (int)(p.X / 16f);
				int ty = (int)(p.Y / 16f);
				if (!WorldGen.InWorld(tx, ty)) {
					break;
				}
				Tile tile = Main.tile[tx, ty];
				if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType]) {
					return new Vector2(tx * 16 + 8, ty * 16 + 8);
				}
			}
			return target;
		}
	}
}