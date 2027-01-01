using Terraria.ModLoader;

namespace TeyvatEcho.Core
{
	/// <summary>EchoPlayer 的神像传送冷却 partial（M5-B，仅运行时，不存盘）。</summary>
	public partial class EchoPlayer : ModPlayer
	{
		/// <summary>神像传送冷却剩余帧数（0 = 可传送）。</summary>
		public int PylonTeleportCooldown;

		public override void PostUpdate()
		{
			if (PylonTeleportCooldown > 0) {
				PylonTeleportCooldown--;
			}
		}
	}
}
