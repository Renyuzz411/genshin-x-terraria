using Terraria;
using TeyvatEcho.Core;
using TeyvatEcho.Data;

namespace TeyvatEcho.Content.Items.Materials
{
	public enum UpgradeOutcome
	{
		NoContract,      // 形态槽没装契约
		MaxLevel,        // 已 C6
		MissingMaterial, // 背包里没有下一级所需命星材料
		Upgraded,        // 成功 +1 级
	}

	/// <summary>M7：读形态槽内契约 → 查背包命星材料 → 扣 1 个 → 命座 +1（只记等级；C1~C6 具体效果在角色技能轮次实现）。</summary>
	public static class ConstellationUpgrade
	{
		public static UpgradeOutcome TryUpgrade(Player player, out string charKey, out int level, out StarMaterial need)
		{
			charKey = "";
			level = 0;
			need = StarMaterial.Broken;

			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (!FormRegistry.TryGet(ep.EquippedFormKey, out _)) {
				return UpgradeOutcome.NoContract;
			}
			charKey = FormRegistry.ConstellationKey(ep.EquippedFormKey); // 空/荧 → traveler

			if (!ep.Constellations.TryGetValue(charKey, out level)) {
				level = 0;
			}
			if (level >= StarMaterials.MaxLevel) {
				return UpgradeOutcome.MaxLevel;
			}

			int next = level + 1;
			need = StarMaterials.RequiredFor(next);
			int itemType = StarItems.ItemType(need);

			int slot = -1;
			for (int i = 0; i < player.inventory.Length; i++) {
				Item it = player.inventory[i];
				if (it != null && it.active && it.type == itemType && it.stack > 0) {
					slot = i;
					break;
				}
			}
			if (slot < 0) {
				return UpgradeOutcome.MissingMaterial;
			}

			Item mat = player.inventory[slot];
			mat.stack--;
			if (mat.stack <= 0) {
				mat.TurnToAir();
			}
			ep.Constellations[charKey] = next;
			level = next;
			return UpgradeOutcome.Upgraded;
		}
	}
}
