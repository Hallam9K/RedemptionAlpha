using BetterDialogue.UI;
using Redemption.Globals;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using static Redemption.Globals.Players.DialoguePlayer;

namespace Redemption.NPCs.Soulless.VV
{
    public class VoidVentriloquist_NPC : VoidVentriloquist
    {
        public override string Texture => "Redemption/NPCs/Soulless/VV/VoidVentriloquist";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            MaskPhase = 3;
            NPC.npcSlots = 1f;
            NPC.boss = false;
            NPC.friendly = true;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            NPC.alpha = 255;

            DialogueBoxStyle = BLACK;
        }

        public override bool CheckActive() => false;

        public static int TalkID;
        public override bool CanChat() => true;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (SoullessArea.VVPuppetinaReunited)
                return Mod.GetLocalization("Dialogue.VV.Chat1").Value;

            return Mod.GetLocalization("Dialogue.VV.Chat0").Value;
        }

        public override void OnKill() { }
        public override void BossLoot(ref int potionType) { }
        public override void ModifyNPCLoot(NPCLoot npcLoot) { }

        public override void SendExtraAI(BinaryWriter writer) { }
        public override void ReceiveExtraAI(BinaryReader reader) { }

        public override bool PreAI()
        {
            if (SoullessArea.VVPuppetinaReunited)
            {
                if (NPC.ai[0] == -1 && !RedeHelper.ChatOpen(NPC))
                {
                    NPC.velocity.Y -= .2f;
                    NPC.alpha += 4;
                    if (NPC.alpha >= 255)
                        NPC.active = false;
                }
                else
                {
                    NPC.direction = 1;
                    NPC.spriteDirection = NPC.direction;
                    if (NPC.alpha > 0)
                        NPC.alpha -= 5;
                }
            }
            else
            {
                NPC.ai[0] = -1;
                if (NPC.alpha > 0)
                    NPC.alpha -= 5;
            }

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            Lighting.AddLight(NPC.Center, 1f, 1f, 1f);

            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
            return false;
        }

        public override bool CheckDead() => true;

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) { }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) { }

        public sealed class Button0_VV : ChatButton
        {
            static bool ActiveRequirements(NPC npc) => !GetTalkStateLocal(TalkType.VV0) || (GetTalkStateLocal(TalkType.Puppetina0) && !SoullessArea.VVPuppetinaReunited);

            public override double Priority => 10.0;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<VoidVentriloquist_NPC>() && ActiveRequirements(npc);

            public override string Text(NPC npc, Player player)
            {
                if (GetTalkStateLocal(TalkType.VV0) && !SoullessArea.VVPuppetinaReunited)
                    return Mod.GetLocalization("DialogueBox.VV.B0").Value;

                return Mod.GetLocalization("DialogueBox.VV.A" + TalkID).Value;
            }
            public override Color? OverrideColor(NPC npc, Player player) => GetTalkStateLocal(TalkType.VV0) && !GetTalkStateLocal(TalkType.Puppetina0) ? Color.Gray : null;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (GetTalkStateLocal(TalkType.VV0) && !SoullessArea.VVPuppetinaReunited)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.VV.B0").Value;
                    SaveLine(npc, Main.npcChatText);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        SoullessArea.VVPuppetinaReunited = true;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                    return;
                }
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.VV.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    SetTalkStateLocal(TalkType.VV0);
                    TalkID = 0;
                }
            }
        }
    }
}