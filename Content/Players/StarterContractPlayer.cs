using Terraria;
using Terraria.ModLoader;
using TeyvatEcho.Content.Items;

namespace TeyvatEcho.Content.Players
{
	/// <summary>
	/// M3 过渡：没有派蒙前，进世界直接补发胡桃契约（不存标记：丢了/换存档会再补）。
	/// M4 派蒙商店上线后整文件删除。
	/// </summary>
	public class StarterContractPlayer : ModPlayer
	{
		public override void OnEnterWorld()
		{
			if (Main.dedServ) {
				return; // 服务器端不补发（T6 卡片指引）；多人时各客户端的本地玩家由自己客户端补发
			}
			int type = ModContent.ItemType<Contract_HuTao>();
			if (!Player.HasItem(type)) {
				Player.QuickSpawnItem(Player.GetSource_Misc("TeyvatEchoStarter"), type);
			}
		}
	}
}
