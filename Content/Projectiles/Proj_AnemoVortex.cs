using Terraria;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Projectiles
{
	/// <summary>M8-A 风涡爆发视觉（纯展示）：30 帧旋转淡出；ai[0] = 起始缩放（半径 5 用 2.6，半径 3 用 1.6）。贴图 64×64。</summary>
	public class Proj_AnemoVortex : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 64;
			Projectile.height = 64;
			Projectile.aiStyle = -1;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 30;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.alpha = 255;
		}

		public override void AI()
		{
			Projectile.rotation += 0.30f;
			float baseScale = Projectile.ai[0] > 0f ? Projectile.ai[0] : 1.8f;
			float progress = 1f - Projectile.timeLeft / 30f;
			Projectile.alpha = (int)(210f * progress * progress);
			Projectile.scale = baseScale + 0.4f * progress;
		}
	}
}
