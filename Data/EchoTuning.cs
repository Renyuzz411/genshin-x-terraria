namespace TeyvatEcho.Data
{
	/// <summary>
	/// 全局调参常量（ADR-11：充能口径 0~10；HUD 布局参数）。
	/// </summary>
	public static class EchoTuning
	{
		/// <summary>充能上限（0~10 充能点，ADR-11 暂定）。</summary>
		public const float EnergyMax = 10f;

		/// <summary>单次伤害回能上限。</summary>
		public const float EnergyPerHitCap = 1f;

		/// <summary>回能 = min(cap, damage / divisor)。</summary>
		public const float EnergyHitDivisor = 40f;

		/// <summary>击杀回能（原 +8 / 10）。</summary>
		public const float EnergyKillGain = 0.8f;

		/// <summary>受击回能（原 +2 / 10）。</summary>
		public const float EnergyHurtGain = 0.2f;

		/// <summary>大招默认消耗：满充能才能放。</summary>
		public const int BurstCostDefault = 10;

		/// <summary>HUD 距屏幕顶距离（16 贴顶导致标签被裁，实测下调到 56；与 Boss 条重叠时再调）。</summary>
		public const float HudY = 56f;

		/// <summary>拖拽时 HUD 纵坐标下限（保证条上方标签不被屏幕上沿裁切）。</summary>
		public const float HudDragMinY = 24f;

		/// <summary>拖拽时距屏幕左右/下边缘的留白（像素）。</summary>
		public const float HudDragMargin = 2f;

		/// <summary>钓鱼保底：每 N 次成功钓鱼必钓出昏迷的派蒙（测试期暂 2，上线改回 25）。</summary>
		public const int FishingPityCount = 2;

		/// <summary>钓鱼随机提前触发的分母：1/N 概率提前钓出（暂 50）。</summary>
		public const int FishingLuckDenominator = 50;
	}
}
