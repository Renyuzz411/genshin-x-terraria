using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// 世界状态中心：机械 Boss 计数、七天神像坐标与放置状态。
	/// </summary>
	public class EchoWorld : ModSystem
	{
		/// <summary>本轮已击败的机械 Boss Type，三只集齐后清空并发放命座材料。</summary>
		public HashSet<int> MechBossDown;

		/// <summary>七座神像各自已放置神像的左上角格坐标；X &lt; 0 表示未放置。下标 = TravelerElement。</summary>
		public Point16[] PylonByElement;

		public static EchoWorld Instance => ModContent.GetInstance<EchoWorld>();

		public EchoWorld()
		{
			ResetState();
		}

		private void ResetState()
		{
			MechBossDown = new HashSet<int>();
			PylonByElement = new Point16[7];
			for (int i = 0; i < PylonByElement.Length; i++) {
				PylonByElement[i] = new Point16(-1, -1);
			}
		}

		public override void ClearWorld()
		{
			// 必须实现，否则新建世界会继承上一个世界的神像坐标
			ResetState();
		}

		public override void SaveWorldData(TagCompound tag)
		{
			tag["mechDown"] = MechBossDown.ToList();
			tag["pylonElemX"] = PylonByElement.Select(p => (int)p.X).ToList();
			tag["pylonElemY"] = PylonByElement.Select(p => (int)p.Y).ToList();
		}

		public override void LoadWorldData(TagCompound tag)
		{
			ResetState();

			if (tag.TryGet("mechDown", out List<int> mechDown)) {
				foreach (int type in mechDown) {
					MechBossDown.Add(type);
				}
			}

			if (tag.TryGet("pylonElemX", out List<int> pex) && tag.TryGet("pylonElemY", out List<int> pey)) {
				int count = Math.Min(Math.Min(pex.Count, pey.Count), PylonByElement.Length);
				for (int i = 0; i < count; i++) {
					PylonByElement[i] = new Point16(pex[i], pey[i]);
				}
			}
		}

		public bool HasPylon(TravelerElement element)
		{
			return PylonByElement[(int)element].X >= 0;
		}

		/// <summary>登记/覆盖某元素的神像左上角坐标（同元素重复放置以最新为准）。</summary>
		public void SetPylon(TravelerElement element, Point16 topLeft)
		{
			PylonByElement[(int)element] = topLeft;
		}

		public void ClearPylon(TravelerElement element)
		{
			PylonByElement[(int)element] = new Point16(-1, -1);
		}

		/// <summary>记录一次机械 Boss 击杀，返回三只是否已集齐。集齐时由调用方负责清空并发放材料。</summary>
		public bool RegisterMechBossDefeat(int npcType)
		{
			MechBossDown.Add(npcType);
			return MechBossDown.Count >= 3;
		}

		public void ResetMechBossDefeat()
		{
			MechBossDown.Clear();
		}
	}
}
