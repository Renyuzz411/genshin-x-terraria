using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.Localization;
using Terraria.ModLoader;
using TeyvatEcho.Content.Tiles.Pylons;
using TeyvatEcho.Data;

namespace TeyvatEcho.Core
{
	/// <summary>M5-B：七天神像的晶塔式传送（地图点击任意已放置神像图标）。</summary>
	public static class PylonSystem
	{
		/// <summary>神像在地图图标/传送目标意义上的中心（tile 坐标）：7 宽 20 高 → 左上角 + (3.5, 10)。</summary>
		public static Vector2 PylonCenter(Point16 topLeft)
		{
			return new Vector2(topLeft.X + 3.5f, topLeft.Y + 10f);
		}

		/// <summary>神像底座中心（tile 坐标）：底部中间格 (3, 19) 的中心 → 左上角 + (3.5, 19.5)。
		/// 地面共鸣判定用它：PylonCenter 离地 10 格，玩家站在底座旁够不到（2027-01-02 实机反馈）。</summary>
		public static Vector2 PylonBaseCenter(Point16 topLeft)
		{
			return new Vector2(topLeft.X + 3.5f, topLeft.Y + 19.5f);
		}

		/// <summary>玩家是否在任意一座已放置神像的 range 格内。</summary>
		public static bool IsPlayerWithinAnyPylon(Player player, float range)
		{
			EchoWorld world = EchoWorld.Instance;
			Vector2 playerTile = player.Center / 16f;
			for (int e = 0; e < 7; e++) {
				if (!world.HasPylon((TravelerElement)e)) {
					continue;
				}
				if (Vector2.Distance(playerTile, PylonCenter(world.PylonByElement[e])) <= range) {
					return true;
				}
			}
			return false;
		}

		public static bool IsPlayerNearAnyPylon(Player player)
		{
			return IsPlayerWithinAnyPylon(player, EchoTuning.PylonTeleportRange);
		}

		/// <summary>回血失效条件：Boss 存活 / 入侵 / 日食 / 血月 / 南瓜月 / 霜月 / 撒旦军队。</summary>
		public static bool IsHealBlocked()
		{
			if (Main.eclipse || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon) {
				return true;
			}
			if (Main.invasionType > 0) {
				return true;
			}
			if (DD2Event.Ongoing) {
				return true;
			}
			if (Main.CurrentFrameFlags.AnyActiveBossNPC) {
				return true;
			}
			return false;
		}

		/// <summary>右键神像：打开全屏地图并把视图对到玩家（像晶塔那样，在地图上点图标传送）。</summary>
		public static void OpenMap(Player player)
		{
			Main.mapFullscreen = true;
			Main.mapFullscreenPos = new Vector2(player.Center.X / 16f, player.Center.Y / 16f);
		}

		/// <summary>传送到指定元素的已放置神像（由地图图标点击调用）。返回是否成功。</summary>
		public static bool TryTeleportTo(Player player, TravelerElement target)
		{
			EchoPlayer ep = player.GetModPlayer<EchoPlayer>();
			if (ep.PylonTeleportCooldown > 0) {
				CombatText.NewText(player.getRect(), new Color(255, 160, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.PylonCooldown"));
				return false;
			}
			if (!IsPlayerNearAnyPylon(player)) {
				CombatText.NewText(player.getRect(), new Color(255, 210, 140), Language.GetTextValue("Mods.TeyvatEcho.Messages.PylonTooFar"));
				return false;
			}

			EchoWorld world = EchoWorld.Instance;
			if (!world.HasPylon(target)) {
				return false;
			}
			Point16 pos = world.PylonByElement[(int)target];
			if (!WorldGen.InWorld(pos.X, pos.Y)) {
				world.ClearPylon(target);
				return false;
			}
			Tile tile = Main.tile[pos.X, pos.Y];
			if (!tile.HasTile || !(TileLoader.GetTile(tile.TileType) is PylonTileBase)) {
				world.ClearPylon(target);
				return false;
			}

			// 落点：神像底部中间列正下方地面（7 宽 20 高：底部中间列 = pos.X + 3，底边下一行 = pos.Y + 20）
			Vector2 dest = new Vector2((pos.X + 3) * 16 + 8 - player.width / 2f, (pos.Y + 20) * 16 - player.height);
			player.position = dest;
			player.velocity = Vector2.Zero;
			player.fallStart = (int)(dest.Y / 16f);
			ep.PylonTeleportCooldown = EchoTuning.PylonTeleportCooldown;
			Main.mapFullscreen = false;

			string targetName = Language.GetTextValue($"Mods.TeyvatEcho.Items.PylonItem_{target}.DisplayName");
			CombatText.NewText(player.getRect(), new Color(180, 240, 255), Language.GetTextValue("Mods.TeyvatEcho.Tiles.Pylon.TeleportTo", targetName));
			return true;
		}
	}
}
