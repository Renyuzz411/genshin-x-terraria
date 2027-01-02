namespace TeyvatEcho.Data
{
	/// <summary>M7 六种命星材料（C1~C6 逐级对应；图标在 Content/Items/Materials/Mat_Star*.png）。</summary>
	public enum StarMaterial
	{
		Broken = 0,   // C1 破碎的命星（骷髅王）
		Tempered = 1, // C2 淬火的命星（血肉之墙）
		Gear = 2,     // C3 齿轮的命星（机械三王集齐）
		Flower = 3,   // C4 花的命星（世纪之花）
		Core = 4,     // C5 岩心的命星（石巨人）
		Moon = 5,     // C6 月之命星（拜月教徒）
	}

	/// <summary>命星材料规则常量。</summary>
	public static class StarMaterials
	{
		public const int MaxLevel = 6;

		/// <summary>升到 level（1~6）所需材料：C1→Broken … C6→Moon（越界钳制到 1~6）。</summary>
		public static StarMaterial RequiredFor(int level)
		{
			int idx = level - 1;
			if (idx < 0) { idx = 0; }
			if (idx > 5) { idx = 5; }
			return (StarMaterial)idx;
		}
	}
}
