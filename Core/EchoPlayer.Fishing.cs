using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// EchoPlayer 的钓鱼/派蒙 partial（M4）：FishCount 与 PaimonTipIndex 均存盘。
	/// </summary>
	public partial class EchoPlayer : ModPlayer
	{
		/// <summary>已成功钓鱼次数（含钓出派蒙那次）；存盘。</summary>
		public int FishCount;

		/// <summary>派蒙「对话」提示看到第几条（0=还没看过，1..TipCount）；存盘。</summary>
		public int PaimonTipIndex;

		/// <summary>清空钓鱼/派蒙状态（Initialize 调用）。</summary>
		public void ResetFishingState()
		{
			FishCount = 0;
			PaimonTipIndex = 0;
		}

		/// <summary>保存钓鱼/派蒙状态。</summary>
		public void SaveFishing(TagCompound tag)
		{
			tag["fishCount"] = FishCount;
			tag["paimonTipIndex"] = PaimonTipIndex;
		}

		/// <summary>读取钓鱼/派蒙状态（旧存档缺 key 时保持默认 0）。</summary>
		public void LoadFishing(TagCompound tag)
		{
			if (tag.TryGet("fishCount", out int fish)) {
				FishCount = fish < 0 ? 0 : fish;
			}
			if (tag.TryGet("paimonTipIndex", out int tip)) {
				PaimonTipIndex = tip < 0 ? 0 : tip;
			}
		}
	}
}
