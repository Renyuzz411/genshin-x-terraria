using Terraria.ModLoader;
using TeyvatEcho.Content.Skills;
using TeyvatEcho.Core;

namespace TeyvatEcho
{
	public class TeyvatEcho : Mod
	{
		public override void Load()
		{
			// M8-A：技能按形态/元素路由（旅行者风真技能；其他形态测试占位待 M9~M11 替换）
			EchoPlayer.SkillProvider = SkillRouter.Resolve;
			EchoPlayer.SkillBlockedHandler = SkillRouter.OnBlocked;
		}

		public override void Unload()
		{
			EchoPlayer.SkillProvider = null;
			EchoPlayer.SkillBlockedHandler = null;
		}
	}
}