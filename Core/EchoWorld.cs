using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// 世界状态中心：机械 Boss 计数、七天神像坐标与放置状态。
	/// </summary>
	public class EchoWorld : ModSystem
	{
		/// <summary>本轮已击败的机械 Boss Type，三只集齐后清空并发放命座材料。</summary>
		public HashSet<int> MechBossDown;

		/// <summary>已放置的神像坐标。</summary>
		public List<Point16> PylonPositions;

		/// <summary>七座神像各自是否已放置，下标对应 TravelerElement 顺序。</summary>
		public bool[] PylonPlaced;

		public static EchoWorld Instance => ModContent.GetInstance<EchoWorld>();

		public EchoWorld()
		{
			ResetState();
		}

		private void ResetState()
		{
			MechBossDown = new HashSet<int>();
			PylonPositions = new List<Point16>();
			PylonPlaced = new bool[7];
		}

		public override void ClearWorld()
		{
			// 必须实现，否则新建世界会继承上一个世界的神像坐标
			ResetState();
		}

		public override void SaveWorldData(TagCompound tag)
		{
			tag["mechDown"] = MechBossDown.ToList();
			tag["pylonX"] = PylonPositions.Select(p => (int)p.X).ToList();
			tag["pylonY"] = PylonPositions.Select(p => (int)p.Y).ToList();
			tag["pylonPlaced"] = PylonPlaced.ToList();
		}

		public override void LoadWorldData(TagCompound tag)
		{
			ResetState();

			if (tag.TryGet("mechDown", out List<int> mechDown)) {
				foreach (int type in mechDown) {
					MechBossDown.Add(type);
				}
			}

			if (tag.TryGet("pylonX", out List<int> xs) && tag.TryGet("pylonY", out List<int> ys)) {
				int count = xs.Count < ys.Count ? xs.Count : ys.Count;
				for (int i = 0; i < count; i++) {
					PylonPositions.Add(new Point16(xs[i], ys[i]));
				}
			}

			if (tag.TryGet("pylonPlaced", out List<bool> placed)) {
				int count = placed.Count < PylonPlaced.Length ? placed.Count : PylonPlaced.Length;
				for (int i = 0; i < count; i++) {
					PylonPlaced[i] = placed[i];
				}
			}
		}

		public void AddPylon(Point16 pos)
		{
			if (!PylonPositions.Contains(pos)) {
				PylonPositions.Add(pos);
			}
		}

		public void RemovePylon(Point16 pos)
		{
			PylonPositions.Remove(pos);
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
