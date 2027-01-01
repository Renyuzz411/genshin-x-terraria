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

		/// <summary>特产·蒲公英籽掉率（破坏地表草/野草 8%）。</summary>
		public const float DropRateSpecialDandelion = 0.08f;

		/// <summary>其余地区特产掉率（琉璃袋/鸣草/蕈草/烈焰花/冰雾花 6%）。</summary>
		public const float DropRateSpecialCommon = 0.06f;

		/// <summary>结晶常规掉率（怪掉落 3%）。</summary>
		public const float DropRateCrystal = 0.03f;

		/// <summary>水之结晶掉率（海洋怪 5%）。</summary>
		public const float DropRateCrystalHydro = 0.05f;

		/// <summary>枫丹水下特产钓鱼掉率（12% 概率把本次钓获物替换为特产，走原版钓获流程与鱼/宝匣一样收杆获得）。</summary>
		public const float DropRateHydroSpecialFishing = 0.12f;

		/// <summary>神像右键传送冷却（帧）：10 秒。</summary>
		public const int PylonTeleportCooldown = 600;

		/// <summary>神像传送可用范围（格）：玩家须在某座已放置神像该距离内才能从地图传送（暂定 20 格）。</summary>
		public const float PylonTeleportRange = 20f;

		/// <summary>神像回血半径（格）：玩家须在某座已放置神像该距离内才回血（暂定 20 格）。</summary>
		public const float PylonHealRange = 20f;

		/// <summary>神像回血速度：每秒回复生命值（+40 HP/s）。</summary>
		public const float PylonHealPerSecond = 40f;

		/// <summary>与神像共鸣的判定距离（格）：玩家须站在神像该距离内按 G。</summary>
		public const float PylonResonateRange = 5f;

		/// <summary>旅行者形态激活时的采集掉率倍率（×2）。</summary>
		public const float TravelerDropMultiplier = 2f;
	}
}
