using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>
	/// 玩家状态中心：形态、能量、冷却、命座、精炼、共鸣元素。
	/// M1 阶段只做字段容器与占位响应，具体形态效果在 M3 之后逐步接入。
	/// </summary>
	public class EchoPlayer : ModPlayer
	{
		/// <summary>当前激活的形态 Key，空字符串表示未激活。</summary>
		public string ActiveFormKey = "";

		/// <summary>神之眼能量，0~100。</summary>
		public float Energy;

		/// <summary>E 技能剩余冷却帧数。</summary>
		public int SkillECooldown;

		/// <summary>Q 技能剩余冷却帧数。</summary>
		public int SkillQCooldown;

		/// <summary>角色 Key → 命座等级 0~6。</summary>
		public Dictionary<string, int> Constellations;

		/// <summary>专武 Key → 精炼等级 1~5。</summary>
		public Dictionary<string, int> Refinements;

		/// <summary>已共鸣过的元素，永久记录，解锁过就不再移除。</summary>
		public HashSet<TravelerElement> ResonatedElements;

		/// <summary>当前共鸣元素，null 表示无元素（未共鸣状态）。</summary>
		public TravelerElement? CurrentElement;

		/// <summary>是否持有「星海旅印」。</summary>
		public bool HasStarSeaSeal;

		/// <summary>Q 期间的生命变动量累计，用于芙宁娜气氛值。</summary>
		public float LifeChangeAccum;

		/// <summary>上一帧生命值，用于计算生命变动量。</summary>
		public int LastLifeSnapshot;

		/// <summary>是否处于形态激活状态。</summary>
		public bool FormActive => !string.IsNullOrEmpty(ActiveFormKey);

		public override void Initialize()
		{
			// 字典与集合必须在这里重新 new，否则切换世界会残留上一个世界的数据
			ActiveFormKey = "";
			Energy = 0f;
			SkillECooldown = 0;
			SkillQCooldown = 0;
			Constellations = new Dictionary<string, int>();
			Refinements = new Dictionary<string, int>();
			ResonatedElements = new HashSet<TravelerElement>();
			CurrentElement = null;
			HasStarSeaSeal = false;
			LifeChangeAccum = 0f;
			LastLifeSnapshot = 0;
		}

		public override void ResetEffects()
		{
			// 每帧临时修正的清理位。M10 处理胡桃生命上限减益时在此补齐
		}

		public override void PostUpdateEquips()
		{
			if (Energy < 0f) {
				Energy = 0f;
			}
			else if (Energy > 100f) {
				Energy = 100f;
			}

			if (SkillECooldown > 0) {
				SkillECooldown--;
			}
			if (SkillQCooldown > 0) {
				SkillQCooldown--;
			}
		}

		public override void ProcessTriggers(TriggersSet triggersSet)
		{
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}

			if (EchoSystem.ToggleFormKey != null && EchoSystem.ToggleFormKey.JustPressed) {
				Main.NewText("[TeyvatEcho] 形态切换 (M1 占位)", 200, 220, 255);
			}
			if (EchoSystem.SkillEKey != null && EchoSystem.SkillEKey.JustPressed) {
				Main.NewText("[TeyvatEcho] E 技能 (M1 占位)", 200, 220, 255);
			}
			if (EchoSystem.SkillQKey != null && EchoSystem.SkillQKey.JustPressed) {
				Main.NewText("[TeyvatEcho] Q 技能 (M1 占位)", 200, 220, 255);
			}
			if (EchoSystem.ElementSwitchKey != null && EchoSystem.ElementSwitchKey.JustPressed) {
				Main.NewText("[TeyvatEcho] 元素切换 (M1 占位)", 200, 220, 255);
			}
		}

		public override void SaveData(TagCompound tag)
		{
			tag["activeForm"] = ActiveFormKey;
			tag["energy"] = Energy;
			tag["hasSeal"] = HasStarSeaSeal;

			// 字典拆成 keys/values 两条列表，避免依赖 TagCompound 对 Dictionary 的序列化支持
			tag["constKeys"] = Constellations.Keys.ToList();
			tag["constValues"] = Constellations.Values.ToList();
			tag["refineKeys"] = Refinements.Keys.ToList();
			tag["refineValues"] = Refinements.Values.ToList();

			tag["resonated"] = ResonatedElements.Select(e => (int)e).ToList();
		}

		public override void LoadData(TagCompound tag)
		{
			Initialize();

			if (tag.TryGet("activeForm", out string form)) {
				ActiveFormKey = form ?? "";
			}
			if (tag.TryGet("energy", out float energy)) {
				Energy = energy;
			}
			if (tag.TryGet("hasSeal", out bool hasSeal)) {
				HasStarSeaSeal = hasSeal;
			}

			ReadIntMap(tag, "constKeys", "constValues", Constellations);
			ReadIntMap(tag, "refineKeys", "refineValues", Refinements);

			if (tag.TryGet("resonated", out List<int> resonated)) {
				foreach (int value in resonated) {
					ResonatedElements.Add((TravelerElement)value);
				}
			}
		}

		private static void ReadIntMap(TagCompound tag, string keysName, string valuesName, Dictionary<string, int> target)
		{
			if (!tag.TryGet(keysName, out List<string> keys) || !tag.TryGet(valuesName, out List<int> values)) {
				return;
			}

			int count = keys.Count < values.Count ? keys.Count : values.Count;
			for (int i = 0; i < count; i++) {
				target[keys[i]] = values[i];
			}
		}

		// 以下三个方法为多人同步预留位置，实现放在 M13
		public override void CopyClientState(ModPlayer targetCopy)
		{
		}

		public override void SendClientChanges(ModPlayer clientPlayer)
		{
		}

		public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
		{
		}
	}
}
