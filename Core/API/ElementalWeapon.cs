using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core.API
{
	/// <summary>
	/// 专武基类契约骨架（M12 实装）。本阶段只留空壳。
	/// </summary>
	public abstract class ElementalWeapon : ModItem
	{
		/// <summary>武器伤害类型（子类按需重写）。</summary>
		public virtual DamageClass WeaponClass => DamageClass.Generic;

		/// <summary>武器元素（M8 之后启用）。</summary>
		public virtual TravelerElement? WeaponElement => null;

		public override void SetDefaults()
		{
			// 空体：子类重写时必须调用 base.SetDefaults()
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
		{
			// 空体：专武命中效果 M12 实装
		}
	}
}
