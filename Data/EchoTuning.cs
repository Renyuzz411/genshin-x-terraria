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

		// ---- M8 旅行者 · 风 ----
		/// <summary>风涡 E：短按/终结半径 5 格（80px）、基础 75 魔法、短按冷却 8s（480 帧）。</summary>
		public const float TravelerVortexDamage = 75f;
		public const float TravelerVortexRadius = 80f;
		public const int TravelerVortexCooldown = 480;

		/// <summary>风涡 E 长按：判定阈值 0.25s（15 帧）、冷却 10s（600 帧）、最长 3s（180 帧）、每 0.5s（30 帧）一跳、半径 3 格（48px）、单跳 = 短按 30%、移速 ×0.25。</summary>
		public const int TravelerVortexHoldThreshold = 15;
		public const int TravelerVortexHoldCooldown = 600;
		public const int TravelerVortexHoldMaxTicks = 180;
		public const int TravelerVortexHoldInterval = 30;
		public const float TravelerVortexHoldRadius = 48f;
		public const float TravelerVortexHoldDamageRatio = 0.3f;
		public const float TravelerVortexSlowMultiplier = 0.25f;

		/// <summary>C1：一次半径 5 的爆发命中 ≥3 敌 → 本次冷却 -2s（120 帧）。</summary>
		public const int TravelerVortexC1CooldownCut = 120;

		/// <summary>风龙卷 Q：判定宽 3 格（48px）× 高 15 格（240px）、持续 5s（300 帧）、每 0.5s（30 帧）一跳、每跳 50 魔法、移动速度 2px/帧、阻挡检测起自判定底边上方 7 格（112px）、冷却 30s（1800 帧）。</summary>
		public const int TravelerTornadoWidth = 48;
		public const int TravelerTornadoHeight = 240;
		public const int TravelerTornadoBlockHeight = 112;
		public const float TravelerTornadoTickDamage = 50f;
		public const int TravelerTornadoTickInterval = 30;
		public const int TravelerTornadoDuration = 300;
		public const int TravelerTornadoCooldown = 1800;
		public const float TravelerTornadoSpeed = 2f;

		/// <summary>旅行者 Q 能量消耗：6 格（C5 后 4.5 格）。</summary>
		public const float TravelerQEnergyCost = 6f;
		public const float TravelerQEnergyCostC5 = 4.5f;

		/// <summary>被动·元素共鸣：共鸣后 3s（180 帧）内同元素技能伤害 +20%。</summary>
		public const int TravelerResonanceWindowTicks = 180;
		public const float TravelerResonanceBonus = 0.2f;

		/// <summary>C3：E 伤害 +20%。</summary>
		public const float TravelerC3EDamageBonus = 0.2f;

		/// <summary>C6：共鸣/切换重置 E 冷却的内置冷却 15s（900 帧）。</summary>
		public const int TravelerC6InnerCooldown = 900;

		// ---- M8-B 旅行者 · 岩（R2：E 7x5 岩柱 / Q 两侧岩柱海浪）----
		/// <summary>岩柱 E：生成瞬间 65 魔法（整根 7x5 柱外扩 1 格判定）、冷却 12s（720 帧）、持续 5s（300 帧）/C2 8s（480 帧）、同时 1 座/C2 2 座、向下找地面最多 15 格。</summary>
		public const float GeoPillarDamage = 65f;
		public const int GeoPillarCooldown = 720;
		public const int GeoPillarDuration = 300;
		public const int GeoPillarDurationC2 = 480;
		public const int GeoPillarMaxCount = 1;
		public const int GeoPillarMaxCountC2 = 2;
		public const int GeoPillarSearchDown = 15;

		/// <summary>C2（2027-01-02 18:50 定稿）：E 岩柱改为「两段充能」——最多存 2 段、可连放两座（各 8s），每 12s 恢复 1 段；SkillECooldown 显示下一段充能倒计时。</summary>
		public const int GeoPillarChargeMax = 2;

		/// <summary>岩柱海浪 Q：左右各一套，距离 3/5/7/9/15 格依次冒出 2x5 浪柱；小浪 50 魔法、最远 150 魔法；每级间隔 15 帧（0.25s）；浪柱存在 36 帧（0.6s）；技能总时长 105 帧；冷却 30s（1800 帧）。</summary>
		public static readonly float[] GeoWaveDistances = { 3f, 5f, 7f, 9f, 15f };
		public const float GeoWaveDamageLow = 50f;
		public const float GeoWaveDamageFinal = 150f;
		public const int GeoWaveCooldown = 1800;
		public const int GeoWaveStepTicks = 15;
		public const int GeoWavePillarLifetime = 36;
		public const int GeoWaveSkillDuration = 105;

		/// <summary>C4 护盾：吸收最大生命 20%，持续 6s（360 帧）。</summary>
		public const float TravelerShieldRatio = 0.2f;
		public const int TravelerShieldDuration = 360;

		// ---- M8-C 旅行者 · 无元素 / 未觉醒元素被动 + 星海旅印 ----
		/// <summary>无元素（未与任何神像共鸣）被动：全伤害 +10%（DamageClass.Generic）。</summary>
		public const float TravelerElementlessDamageBonus = 0.1f;

		/// <summary>无元素被动：移速 +10%（PostUpdateRunSpeeds 里乘 maxRunSpeed / accRunSpeed）。</summary>
		public const float TravelerElementlessMoveBonus = 0.1f;

		/// <summary>未觉醒元素（雷/草/水/火/冰）共鸣被动：魔法伤害 +10%（DamageClass.Magic）。</summary>
		public const float TravelerDormantMagicBonus = 0.1f;
	}
}
