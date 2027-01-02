using Terraria;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.Projectiles
{
	/// <summary>M8-B 岩柱海浪的冒出闪光（纯视觉无伤害）：ai[0] = 初始缩放（小浪 1.4 / 最远 2.2）；20 帧渐大淡出。</summary>
	public class Proj_GeoWaveBurst : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 48;
			Projectile.height = 48;
			Projectile.aiStyle = -1;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 20;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
		}

		public override void AI()
		{
			float progress = 1f - Projectile.timeLeft / 20f;
			Projectile.alpha = (int)(255f * progress);
			Projectile.scale = Projectile.ai[0] * (1f + 0.4f * progress);
		}
	}
}
