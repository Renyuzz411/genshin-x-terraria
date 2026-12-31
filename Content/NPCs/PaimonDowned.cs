using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TeyvatEcho.Content.NPCs
{
	/// <summary>
	/// 昏迷的派蒙（M4 钓鱼钓出）：无敌、不动，右键对话「叫醒她」。
	/// 占位贴图 PaimonDowned.png（40×56 单帧躺倒，底边对齐第 40 行，配 18×40 碰撞箱）。
	/// </summary>
	public class PaimonDowned : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
		}

		public override void SetDefaults()
		{
			NPC.width = 18;
			NPC.height = 40;
			NPC.aiStyle = -1; // 不用原版 AI，下面 AI() 自己写（保持昏迷）
			NPC.friendly = true;
			NPC.townNPC = false;
			NPC.damage = 0;
			NPC.defense = 0;
			NPC.lifeMax = 250;
			NPC.knockBackResist = 0f;
			NPC.dontTakeDamage = true; // 无敌
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void AI()
		{
			// 保持昏迷：只把水平速度清零；重力/落地交给原版
			NPC.velocity.X = 0f;
		}

		public override bool CanChat() => true;

		public override string GetChat() => Language.GetTextValue("Mods.TeyvatEcho.NPCs.PaimonDowned.ChatComatose");

		public override void SetChatButtons(ref string button, ref string button2)
		{
			button = Language.GetTextValue("Mods.TeyvatEcho.NPCs.PaimonDowned.WakeButton");
			button2 = "";
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (!firstButton) {
				return;
			}
			// 唤醒：在原地生成正常派蒙，移除昏迷体
			NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Bottom.Y - 40, ModContent.NPCType<Paimon>());
			Main.NewText(Language.GetTextValue("Mods.TeyvatEcho.Messages.PaimonWoke"));
			NPC.active = false;
		}
	}
}
