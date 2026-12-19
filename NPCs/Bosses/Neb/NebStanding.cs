using BetterDialogue.UI;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.NPCs.Bosses.Neb
{
    public class NebStanding : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Nebuleus");
            Main.npcFrameCount[NPC.type] = 20;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 46;
            NPC.height = 78;
            NPC.lifeMax = 999;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;

            DialogueBoxStyle = NEBULEUS;
        }
        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => RedeQuest.nebVar is 0 ? new(2) : new(1);
        public override HangingButtonParams RightHangingButton(Player player) => new(2);
        public override string HasPortrait(Player player) => "Neb";

        public override bool UsesPartyHat() => true;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => Main.LocalPlayer.HasBuff(BuffType<HKStatueBuff>()) && NPC.ai[1] is 0;
        public override bool CheckActive() => false;
        public override void AI()
        {
            if (!RedeBossDowned.downedNebuleus || RedeBossDowned.nebDeath >= 7)
            {
                for (int m = 0; m < 8; m++)
                {
                    int dustID = Dust.NewDust(new Vector2(NPC.Center.X - 1, NPC.Center.Y - 1), 2, 2, DustID.Enchanted_Pink, 0f, 0f, 100, Color.White, 3f);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(8f, 0f), m / (float)8 * 6.28f);
                    Main.dust[dustID].noLight = false;
                    Main.dust[dustID].noGravity = true;
                }
                NPC.active = false;
            }
            if (NPC.AnyNPCs(NPCType<Nebuleus>()) || NPC.AnyNPCs(NPCType<Nebuleus2>()))
            {
                for (int i = 0; i < 15; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Enchanted_Pink, 0f, 0f, 100, default, 1.5f);
                    Main.dust[dustIndex].velocity *= 1.4f;
                }
                NPC.active = false;
            }

            if (NPC.ai[1] is 1)
            {
                Vector2 statue = new((RedeGen.HallOfHeroesPoint.X + 55) * 16, (RedeGen.HallOfHeroesPoint.Y + 28.5f) * 16);
                if (NPC.ai[2] < 260)
                {
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, statue, ScreenPlayer.CutscenePriority.High, 1200, 0, 0);
                    float speed = 0.02f;
                    if (NPC.ai[2] >= 260 && NPC.ai[2] < 300)
                        speed = .04f;
                    if (NPC.localAI[0] < NPC.localAI[1])
                        NPC.localAI[0] += speed;
                    if (NPC.localAI[0] > NPC.localAI[1])
                        NPC.localAI[0] -= speed;
                    if (Main.LocalPlayer.DistanceSQ(statue) <= 1200 * 1200)
                        Main.LocalPlayer.RedemptionScreen().customZoom = NPC.localAI[0] + 1f;
                }
                if (NPC.ai[2]++ > 30 && NPC.ai[2] < 260)
                {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Enchanted_Pink, 0, 0, 100, new Color(), 2f);
                    dust.velocity = RedeHelper.VelocityToPoint(NPC.Center, statue, 14);
                    dust.noGravity = true;
                }
                if (NPC.ai[2] == 120 || NPC.ai[2] == 180 || NPC.ai[2] == 240)
                {
                    for (int m = 0; m < 8; m++)
                    {
                        int dustID = Dust.NewDust(new Vector2(statue.X - 1, statue.Y - 1), 2, 2, DustID.Enchanted_Pink, 0f, 0f, 100, Color.White, 3f);
                        Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(4f, 0f), m / (float)8 * 6.28f);
                        Main.dust[dustID].noLight = false;
                        Main.dust[dustID].noGravity = true;
                    }
                    SoundEngine.PlaySound(SoundID.Item117, NPC.position);
                    NPC.localAI[1] += .2f;
                }
                if (NPC.ai[2] == 260)
                {
                    NPC.localAI[1] = 1.6f;
                    for (int i = 0; i < 25; i++)
                    {
                        int dustIndex = Dust.NewDust(new Vector2(statue.X, statue.Y), 2, 2, DustID.Enchanted_Gold, 0f, 0f, 100, default, 3f);
                        Main.dust[dustIndex].velocity *= 5f;
                    }
                    for (int i = 0; i < 20; i++)
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                        {
                            PositionInWorld = statue + RedeHelper.Spread(60),
                            MovementVector = Vector2.Zero
                        });
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TrueExcalibur, new ParticleOrchestraSettings
                        {
                            PositionInWorld = statue + RedeHelper.Spread(60),
                            MovementVector = Vector2.Zero
                        });
                    }
                    SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                    NPC.Shoot(statue + new Vector2(0, 13), ProjectileType<HallowedKnightGhost>(), 0, Vector2.Zero, NPC.whoAmI);
                    NPC.ai[0] = 2;
                }
                if (NPC.ai[2] > 300 && !RedeHelper.AnyProjectiles(ProjectileType<HallowedKnightGhost>()))
                {
                    NPC.ai[1] = 0;
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeQuest.nebVar = 1;
                        RedeQuest.SyncData();
                    }
                }
            }
            NPC.direction = -1;
            switch (NPC.ai[0])
            {
                case 2:
                    if (NPC.frame.Y < 18 * 80)
                        NPC.frame.Y = 18 * 80;
                    if (NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += 80;
                        if (NPC.frame.Y > 19 * 80)
                        {
                            NPC.frame.Y = 0;
                            NPC.ai[0] = 0;
                        }
                    }
                    break;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            switch (NPC.ai[0])
            {
                case 0:
                    if (Main.LocalPlayer.talkNPC > -1 && Main.npc[Main.LocalPlayer.talkNPC].whoAmI == NPC.whoAmI)
                    {
                        if (NPC.frame.Y < 5 * frameHeight)
                            NPC.frame.Y = 5 * frameHeight;

                        if (NPC.frameCounter >= 10)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y += frameHeight;
                            if (NPC.frame.Y >= 10 * frameHeight)
                                NPC.frame.Y = 5 * frameHeight;
                        }
                        break;
                    }
                    if (NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 5 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 1:
                    if (NPC.frame.Y < 10 * frameHeight)
                        NPC.frame.Y = 10 * frameHeight;
                    if (NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 17 * frameHeight)
                            NPC.frame.Y = 13 * frameHeight;
                    }
                    break;
            }
        }
        public static bool GemSee;
        public static int TalkID;
        public static int CurrentTalk;

        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (TalkID <= 0)
                CurrentTalk = 0;

            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeQuest.nebVar is 0)
                return Language.GetTextValue("Mods.Redemption.Dialogue.Nebuleus.Chat1");

            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new();

            chat.Add("...");
            if (player.IsNebVanity())
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Nebuleus.ChatNeb"), 2);
            if (BasePlayer.HasHelmet(player, ItemType<KingSlayerMask>(), true))
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Nebuleus.ChatKS3"), 2);
            if (player.RedemptionPlayerBuff().ChickenForm)
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Nebuleus.ChatChicken"), 2);
            else
            {
                if (player.IsFullTBot())
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Nebuleus.ChatTBot"), 2);
            }
            return chat;
        }

        #region Button
        public sealed class Button0_Neb : HangingButtonBase
        {
            public override int NPCType => NPCType<NebStanding>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && RedeQuest.nebVar is 0;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Nebuleus.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Nebuleus.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_Neb : HangingButtonBase
        {
            public override int NPCType => NPCType<NebStanding>();
            public override int YOffset => RedeQuest.nebVar is 0 ? 1 : 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Nebuleus.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 4;
                string s = Mod.GetLocalization("Dialogue.Nebuleus.B" + TalkID).Value;
                if (TalkID == 0 && RedeQuest.nebVar > 0)
                    s = Mod.GetLocalization("Dialogue.Nebuleus.B0H").Value;
                if (TalkID == 3)
                {
                    int NewbID = NPC.FindFirstNPC(NPCType<Newb>());
                    if (NewbID >= 0)
                        s += Mod.GetLocalization("Dialogue.Nebuleus.B3Extra").Value;
                }
                Main.npcChatText = s;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button2_Neb : HangingButtonBase
        {
            public override int NPCType => NPCType<NebStanding>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.nebVar > 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Nebuleus.D0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Nebuleus.D0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus2);
            }
        }
        public sealed class Button3_Neb : HangingButtonBase
        {
            public override int NPCType => NPCType<NebStanding>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.nebVar > 0;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 3;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Nebuleus.E" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 3;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.BorothanKnown) ? 7 : 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Nebuleus.E" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus3);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class WatchedButton_Neb : ChatButton
        {
            public override double Priority => 7.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Nebuleus.C0");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<NebStanding>() && RedeGlobalButton.talkActive && RedeQuest.nebVar is 0;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Nebuleus.C0");
                SaveLine(npc, Main.npcChatText);
                GemSee = true;
            }
        }
        public sealed class LookButton_Neb : ChatButton
        {
            public override double Priority => 8.0;
            public override string Text(NPC npc, Player player) => !GemSee ? "???" : Language.GetTextValue("Mods.Redemption.DialogueBox.Nebuleus.Look");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<NebStanding>() && !RedeGlobalButton.talkActive && RedeQuest.nebVar is 0;
            public override Color? OverrideColor(NPC npc, Player player) => !GemSee ? Color.Gray : RedeColor.QuestMarkerColour;
            public override void OnClick(NPC npc, Player player)
            {
                if (!GemSee)
                    return;
                Main.CloseNPCChatOrSign();
                npc.ai[0] = 1;
                npc.ai[1] = 1;
                npc.netUpdate = true;
            }
        }
        #endregion
    }
}