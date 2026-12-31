using Terraria.ModLoader;
using TeyvatEcho.Content.Skills;
using TeyvatEcho.Core;
using TeyvatEcho.Core.API;

namespace TeyvatEcho
{
	public class TeyvatEcho : Mod
	{
		/// <summary>M2：E 槽测试技能单例（TestFireballSkill 无状态，可复用）。</summary>
		private static readonly TestFireballSkill FireballSkill = new TestFireballSkill();

		/// <summary>M2.5：Q 槽占位大招单例（M8 整文件替换）。</summary>
		private static readonly TestBurstSkill BurstSkill = new TestBurstSkill();

		public override void Load()
		{
			// M3 阶段在此注册契约/形态相关内容（ADR-12：契约不改外观，无需 EquipLoader）
			// M2：Content 层注入技能实例提供者（Core 层不反向引用 Content；M8 再接反射/工厂）
			EchoPlayer.SkillProvider = slot => slot == SkillSlot.E ? FireballSkill : slot == SkillSlot.Q ? BurstSkill : null;
		}

		public override void Unload()
		{
			EchoPlayer.SkillProvider = null;
		}
	}
}
