using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Core;

namespace TeyvatEcho.Core.API
{
	/// <summary>
	/// 召唤物基类（契约骨架，M4 甘雨/芙宁娜召唤继承）。抽象类不贴图。
	/// AI 六步按 R1 任务书 B2.3 写死：owner 检查 → 存活计时 → 索敌 → 移动 → 攻击 → 朝向。
	/// </summary>
	public abstract class EchoMinionBase : ModProjectile
	{
		/// <summary>攻击间隔（帧）。</summary>
		public virtual int AttackInterval => 60;

		/// <summary>索敌半径（像素）。</summary>
		public virtual float SearchRange => 320f;

		/// <summary>同类最大存活数（供子类 SpawnAttack 前自查）。</summary>
		public virtual int MaxAlive => 3;

		/// <summary>存活帧数上限（ai[0] 计时超过即 Kill）。</summary>
		public virtual int Lifetime => 1500;

		/// <summary>拥有者玩家（从 Projectile.owner 取；owner 无效时为 null）。</summary>
		public Player OwnerPlayer => (Projectile.owner >= 0 && Projectile.owner < Main.maxPlayers) ? Main.player[Projectile.owner] : null;

		public override void SetStaticDefaults()
		{
			// 基类留空，子类可复用
		}

		public override void SetDefaults()
		{
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.netImportant = true;
			Projectile.timeLeft = int.MaxValue;
			// DamageType 不在基类设死，由子类 SetDefaults 指定（R1 B2.3 易错项；R2 T4 同样不设）
		}

		public override void AI()
		{
			// 1. owner 不存活或形态不再激活 → 消散
			Player ownerPlayer = OwnerPlayer;
			if (ownerPlayer == null || !ownerPlayer.active || !ownerPlayer.GetModPlayer<EchoPlayer>().FormActive) {
				Projectile.Kill();
				return;
			}

			// 2. 存活计时：ai[0] 自增，超过 Lifetime 则 Kill
			Projectile.ai[0]++;
			if (Projectile.ai[0] > Lifetime) {
				Projectile.Kill();
				return;
			}

			// 3. 目标选择：ai[1] 存「索引+1」（0 = 无目标）；仍有效则锁定，否则 SearchRange 内索敌
			int targetIndex = (int)Projectile.ai[1] - 1;
			if (!IsValidHostile(targetIndex)) {
				targetIndex = FindNearestHostile();
			}
			Projectile.ai[1] = targetIndex + 1;
			if (targetIndex < 0) {
				Projectile.velocity *= 0.9f; // 无目标：缓慢减速悬浮
				return;
			}
			NPC target = Main.npc[targetIndex];

			// 4. 移动：lerp 向目标，保持 3~5 格（48~80 像素），sin 轻微上下浮动
			Vector2 offset = target.Center - Projectile.Center;
			float distance = offset.Length();
			Vector2 direction = offset.SafeNormalize(Vector2.UnitX);
			Vector2 desiredVelocity;
			if (distance > 80f) {
				desiredVelocity = direction * 6f;
			}
			else if (distance < 48f) {
				desiredVelocity = -direction * 6f;
			}
			else {
				desiredVelocity = Vector2.Zero;
			}
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.1f);
			Projectile.velocity.Y += (float)System.Math.Sin(Projectile.ai[0] * 0.05f) * 0.08f;

			// 5. 攻击计时：localAI[0] 达 AttackInterval → SpawnAttack + OnAttackTick（localAI[1] 计数）
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] >= AttackInterval) {
				Projectile.localAI[0] = 0;
				Projectile.localAI[1]++;
				SpawnAttack(target);
				OnAttackTick((int)Projectile.localAI[1]);
			}

			// 6. 绘制朝向跟随目标方向
			Projectile.spriteDirection = target.Center.X >= Projectile.Center.X ? 1 : -1;
		}

		/// <summary>
		/// 有效敌对目标：CanBeChasedBy（文档：视为可攻击的敌人；attacker 参数未使用，ignoreDontTakeDamage 传 false；
		/// 内部已检查 active / chaseable / lifeMax&gt;5 / 非 friendly / 非 immortal / 非 dontTakeDamage）。
		/// </summary>
		private bool IsValidHostile(int index)
		{
			if (index < 0 || index >= Main.maxNPCs) {
				return false;
			}
			NPC npc = Main.npc[index];
			return npc.active && npc.CanBeChasedBy(null, false);
		}

		/// <summary>SearchRange 内找最近的有效敌对 NPC；没有则返回 -1。</summary>
		private int FindNearestHostile()
		{
			int best = -1;
			float bestDistance = SearchRange;
			for (int i = 0; i < Main.maxNPCs; i++) {
				if (!Main.npc[i].active) {
					continue;
				}
				if (!IsValidHostile(i)) {
					continue;
				}
				float distance = Vector2.Distance(Main.npc[i].Center, Projectile.Center);
				if (distance <= bestDistance) {
					bestDistance = distance;
					best = i;
				}
			}
			return best;
		}

		/// <summary>生成攻击弹幕（子类实现）。</summary>
		public abstract void SpawnAttack(NPC target);

		/// <summary>攻击命中回调（子类的攻击弹幕命中时回掉）。</summary>
		public virtual void OnAttackHit(NPC target, int damage)
		{
		}

		/// <summary>每 AttackInterval 帧攻击一次的回调（芙宁娜扣血等用）。</summary>
		public virtual void OnAttackTick(int attackCount)
		{
		}

		public override void OnKill(int timeLeft)
		{
			// 消散特效留空；M4 子类按需重写（届时加 if (Main.dedServ) return; 守卫）
		}
	}
}
