using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Tiles;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>M8-B 旅行者·岩 E「岩柱」：鼠标所指处（鼠标格 = 7 宽柱中心列）立起 7×5 可站可挡的岩柱（5s；C2 同时 2 座 8s）；生成瞬间整根柱外扩 1 格 65 魔法；CD 12s。C2 时改为「两段充能」：可连放两座，每 12s 回 1 段。</summary>
	public class GeoPillarSkill : ISkill, ICoolingCastable
	{
		public SkillSlot Slot => SkillSlot.E;
		public int CooldownTicks => EchoTuning.GeoPillarCooldown;
		public float EnergyCost => 0f;
		public float EnergyCostFor(Player player, EchoPlayer ep) => 0f;

		public bool CanCast(Player player, EchoPlayer ep)
		{
			bool ready = ep.SkillECooldown <= 0 || CanCastWhileCooling(player, ep);
			return ready && GeoPillarSystem.TryFindPlacement(player, out _, out _);
		}

		/// <summary>C2 两段充能：E 冷却条显示「下一段充能倒计时」时，只要还有充能段数就允许再放一次。</summary>
		public bool CanCastWhileCooling(Player player, EchoPlayer ep)
		{
			return ep.TravelerConstellation() >= 2 && ep.GeoPillarCharges > 0;
		}

		public void Cast(Player player, EchoPlayer ep)
		{
			if (!GeoPillarSystem.TryFindPlacement(player, out int left, out int top)) {
				return;
			}
			bool c2 = ep.TravelerConstellation() >= 2;
			int duration = c2 ? EchoTuning.GeoPillarDurationC2 : EchoTuning.GeoPillarDuration;
			int maxCount = c2 ? EchoTuning.GeoPillarMaxCountC2 : EchoTuning.GeoPillarMaxCount;
			GeoPillarSystem.TryPlace(left, top, duration, maxCount);
			if (c2) {
				ep.GeoPillarCharges = System.Math.Max(0, ep.GeoPillarCharges - 1);
			}

			int damage = (int)player.GetDamage(DamageClass.Magic).ApplyTo(
				EchoTuning.GeoPillarDamage * ep.TravelerSkillDamageMult(true, TravelerElement.Geo));
			// 整根 7×5 柱矩形外扩 1 格
			Rectangle hit = new Rectangle(left * 16 - 16, top * 16 - 16, 7 * 16 + 32, 5 * 16 + 32);
			Vector2 center = new Vector2(left * 16 + 56f, top * 16 + 40f);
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
		}

		public void OnTick(Player player, EchoPlayer ep, ref int timer)
		{
			if (timer >= 1) {
				timer = -1;
			}
		}

		public void OnEnd(Player player, EchoPlayer ep)
		{
		}
	}
}
