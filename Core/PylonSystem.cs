using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>M5-B 七天神像传送：按 TravelerElement 顺序循环找下一座已放置神像。</summary>
	public static class PylonSystem
	{
		/// <summary>从 from 起按元素顺序（步进 1..6，跳过自己）找第一座已放置的神像。</summary>
		public static bool TryGetNextPylon(TravelerElement from, out TravelerElement target)
		{
			EchoWorld world = EchoWorld.Instance;
			for (int step = 1; step < 7; step++) {
				TravelerElement e = (TravelerElement)(((int)from + step) % 7);
				if (world.HasPylon(e)) {
					target = e;
					return true;
				}
			}
			target = from;
			return false;
		}

		/// <summary>右键神像 → 传送到下一座（10s 冷却；失败用 CombatText 提示）。</summary>
		public static void TeleportToNext(Player player, TravelerElement from)
		{
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (ep.PylonTeleportCooldown > 0) {
				CombatText.NewText(player.getRect(), new Color(255, 160, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.PylonCooldown"));
				return;
			}
			if (!TryGetNextPylon(from, out TravelerElement target)) {
				CombatText.NewText(player.getRect(), new Color(255, 210, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.PylonNoOther"));
				return;
			}

			EchoWorld world = EchoWorld.Instance;
			Point16 pos = world.PylonByElement[(int)target];

			// 防护：目标格已不是神像（被炸掉/被移除）→ 清登记并提示
			if (!WorldGen.InWorld(pos.X, pos.Y)) {
				world.ClearPylon(target);
				CombatText.NewText(player.getRect(), new Color(255, 210, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.PylonNoOther"));
				return;
			}
			Tile tile = Main.tile[pos.X, pos.Y];
			if (!tile.HasTile || !(TileLoader.GetTile(tile.TileType) is PylonTileBase)) {
				world.ClearPylon(target);
				CombatText.NewText(player.getRect(), new Color(255, 210, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.PylonNoOther"));
				return;
			}

			// 落点：神像底部中间列正下方地面（神像 7 宽 20 高，底部中间列 = pos.X + 3，底边下一行 = pos.Y + 20）
			Vector2 dest = new Vector2((pos.X + 3) * 16 + 8 - player.width / 2f, (pos.Y + 20) * 16 - player.height);
			player.position = dest;
			player.velocity = Vector2.Zero;
			player.fallStart = (int)(dest.Y / 16f);
			ep.PylonTeleportCooldown = EchoTuning.PylonTeleportCooldown;

			string targetName = Language.GetTextValue($"Mods.TeyvatEcho.Items.PylonItem_{target}.DisplayName");
			CombatText.NewText(player.getRect(), new Color(180, 240, 255), Language.GetTextValue("Mods.TeyvatEcho.Tiles.Pylon.TeleportTo", targetName));
		}
	}
}
