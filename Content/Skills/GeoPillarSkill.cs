using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Tiles;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Skills
{
	/// <summary>M8-B 旅行者·岩 E「岩柱」：鼠标所指处（鼠标格 = 7 宽柱中心列）立起 7×5 可站可挡的岩柱（5s；C2 同时 2 座 8s）；生成瞬间整根柱外扩 1 格 65 魔法；CD 12s。</summary>
	public class GeoPillarSkill : ISkill
	{
		public SkillSlot Slot => SkillSlot.E;
		public int CooldownTicks => EchoTuning.GeoPillarCooldown;
		public float EnergyCost => 0f;
		public float EnergyCostFor(Player player, EchoPlayer ep) => 0f;

		public bool CanCast(Player player, EchoPlayer ep)
		{
			return ep.SkillECooldown <= 0 && GeoPillarSystem.TryFindPlacement(player, out _, out _);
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
