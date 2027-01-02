using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Projectiles;
using TeyvatEcho.Content.Tiles;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>M8-B 旅行者·岩 Q「岩柱海浪」：以玩家为中心，左右两侧依次在 3/5/7/9/15 格处从地面冒出 2×5 浪柱；小浪 50 魔法、最远 150 魔法；能量 6（C5 4.5）；CD 30s；C4 后给护盾。</summary>
	public class GeoWaveSkill : ISkill
	{
		private const int MaxSpawns = 10;
		private readonly int[] spawnLeft = new int[MaxSpawns];
		private readonly int[] spawnTop = new int[MaxSpawns];
		private readonly int[] spawnDue = new int[MaxSpawns];
		private readonly bool[] spawnFinal = new bool[MaxSpawns];
		private readonly bool[] spawnDone = new bool[MaxSpawns];
		private int spawnCount;

		public SkillSlot Slot => SkillSlot.Q;
		public int CooldownTicks => EchoTuning.GeoWaveCooldown;
		public float EnergyCost => EchoTuning.TravelerQEnergyCost;
		public float EnergyCostFor(Player player, EchoPlayer ep)
			=> ep.TravelerConstellation() >= 5 ? EchoTuning.TravelerQEnergyCostC5 : EchoTuning.TravelerQEnergyCost;

		public bool CanCast(Player player, EchoPlayer ep) => ep.SkillQCooldown <= 0;

		public void Cast(Player player, EchoPlayer ep)
		{
			spawnCount = 0;
			float centerX = player.Center.X;
			int footRow = (int)((player.position.Y + player.height) / 16f);
			int startRow = footRow - 3;
			float[] distances = EchoTuning.GeoWaveDistances;
			for (int w = 0; w < distances.Length; w++) {
				bool final = w == distances.Length - 1;
				for (int side = -1; side <= 1; side += 2) {
					float cx = centerX + side * distances[w] * 16f;
					int left = (int)Math.Floor((cx - 16f) / 16f);
					if (!GeoWavePillarSystem.TryFindTop(left, startRow, out int top)) {
						continue;
					}
					spawnLeft[spawnCount] = left;
					spawnTop[spawnCount] = top;
					spawnDue[spawnCount] = w * EchoTuning.GeoWaveStepTicks;
					spawnFinal[spawnCount] = final;
					spawnDone[spawnCount] = false;
					spawnCount++;
				}
			}
			ep.GrantTravelerShield(); // C4
		}

		public void OnTick(Player player, EchoPlayer ep, ref int timer)
		{
			for (int i = 0; i < spawnCount; i++) {
				if (spawnDone[i] || timer < spawnDue[i]) {
					continue;
				}
				spawnDone[i] = true;
				SpawnPillar(player, ep, spawnLeft[i], spawnTop[i], spawnFinal[i]);
			}
			if (timer >= EchoTuning.GeoWaveSkillDuration) {
				timer = -1;
			}
		}

		public void OnEnd(Player player, EchoPlayer ep)
		{
			spawnCount = 0;
		}

		private static void SpawnPillar(Player player, EchoPlayer ep, int left, int top, bool final)
		{
			GeoWavePillarSystem.Place(left, top);

			float baseDamage = final ? EchoTuning.GeoWaveDamageFinal : EchoTuning.GeoWaveDamageLow;
			int damage = (int)player.GetDamage(DamageClass.Magic).ApplyTo(
				baseDamage * ep.TravelerSkillDamageMult(false, TravelerElement.Geo));
			// 判定：2×5 柱外扩 1 格
			Rectangle hit = new Rectangle(left * 16 - 16, top * 16 - 16, 2 * 16 + 32, 5 * 16 + 32);
			Vector2 center = new Vector2(left * 16 + 16f, top * 16 + 40f);
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC npc = Main.npc[i];
				if (!npc.active || !npc.CanBeChasedBy()) {
					continue;
				}
				if (!npc.Hitbox.Intersects(hit)) {
					continue;
				}
				player.ApplyDamageToNPC(npc, damage, 0f, npc.Center.X >= center.X ? 1 : -1);
			}

			float scale = final ? 2.2f : 1.4f;
			Projectile.NewProjectile(player.GetSource_FromThis(), center, Vector2.Zero,
				ModContent.ProjectileType<Proj_GeoWaveBurst>(), 0, 0f, player.whoAmI, scale, 0f);
		}
	}
}
