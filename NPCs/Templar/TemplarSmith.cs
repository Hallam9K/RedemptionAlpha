using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Usable.Summons;
using Redemption.UI;
using Redemption.UI.Dialect;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;
using static Redemption.NPCs.Templar.AnglonTemplar_DHN;

namespace Redemption.NPCs.Templar
{
    public class TemplarSmith : ModRedeNPC
    {
        private bool IsHidden() => !NPC.IsABestiaryIconDummy && (RedeQuest.nozaVar == 2 || NPC.AnyNPCs(NPCType<TemplarSmith_DHN>()));
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 7;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.SpawnsWithCustomName[Type] = true;
            NPCID.Sets.AllowDoorInteraction[Type] = true;

            NPCID.Sets.TownNPCBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(-8, 2),
                SpriteDirection = -1
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            TownNPCStayingHomeless = true;
            NPC.dontTakeDamage = true;
            NPC.width = 32;
            NPC.height = 48;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.chaseable = false;
            NPC.behindTiles = true;
            SpawnModBiomes = new int[1] { GetInstance<TemplarCampBiome>().Type };

            DialogueBoxStyle = EPIDOTRA;
        }
        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Erthel" };
        }

        public override bool HasTalkButton() => RedeWorld.GetAlignment() >= 0 && !RedeQuest.AfterSewers;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(2);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => !IsHidden() && !RedeQuest.BastionDefendEvent;
        public override bool CheckActive()
        {
            return false;
        }
        public override bool NeedSaving() => true;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (IsHidden())
                return false;

            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle frame = texture.Frame(1, Main.npcFrameCount[NPC.type], 0, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }

        bool hiddenCheck;
        public override bool PreAI()
        {
            if (RedeQuest.DownedTemplarSmith || RedeBossDowned.downedEymen)
                NPC.active = false;
            if (NPC.ai[0] == 2 && !RedeHelper.ChatOpen(NPC))
            {
                int n = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 24, (int)NPC.Center.Y + 24, NPCType<TemplarSmith_DHN>());
                Main.npc[n].localAI[0] = (int)ActionState.SmithFindTemplars;
                Main.npc[n].netUpdate = true;
                NPC.ai[0] = 0;
                NPC.netUpdate = true;
            }
            if (IsHidden())
            {
                if (!NPC.AnyNPCs(NPCType<TemplarSmith_DHN>()))
                {
                    int n = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 24, (int)NPC.Center.Y + 24, NPCType<TemplarSmith_DHN>());
                    Main.npc[n].localAI[0] = (int)ActionState.SmithMoveToTent;
                    Main.npc[n].netUpdate = true;
                }

                hiddenCheck = true;
                NPC.ShowNameOnHover = false;
                return false;
            }
            if (hiddenCheck)
            {
                NPC.ShowNameOnHover = true;
                hiddenCheck = false;
            }
            return base.PreAI();
        }
        public override void AI()
        {
            NPC.spriteDirection = -1;
        }
        public override void FindFrame(int frameHeight)
        {
            if (IsHidden())
                return;
            if (Main.LocalPlayer.talkNPC == NPC.whoAmI)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = 6;
                return;
            }
            if (++NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                if (NPC.frame.Y == 0)
                    SoundEngine.PlaySound(SoundID.Item37 with { Volume = .1f }, NPC.position);
                if (++NPC.frame.Y >= 6)
                    NPC.frame.Y = 0;
            }
        }

        public static int TalkID;
        public override string GetChat()
        {
            Player player = Main.LocalPlayer;

            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;


            if (RedeWorld.GetAlignment() >= 0)
            {
                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmithSpoken))
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmithSpoken);
                    if (RedeQuest.AfterSewers)
                    {
                        string s = Mod.GetLocalization("Dialogue.TemplarSmith.Chat0Late").Value;
                        SaveLine(NPC, s);
                        return s;
                    }

                    if (RedeQuest.eymenVar >= 5)
                    {
                        string s = Mod.GetLocalization("Dialogue.TemplarSmith.Chat0B").Value;
                        SaveLine(NPC, s);
                        return s;
                    }
                    else
                    {
                        string s = Mod.GetLocalization("Dialogue.TemplarSmith.Chat0").Value;
                        SaveLine(NPC, s);
                        return s;
                    }
                }
            }
            else
            {
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.EymenSpoken))
                    return Mod.GetLocalization("Dialogue.TemplarSmith.Chat0BadB").Value;
                else
                    return Mod.GetLocalization("Dialogue.TemplarSmith.Chat0Bad").Value;
            }

            // Heaven's Core Gift
            if (RedeQuest.templarSmithVar == 1 && RedeQuest.TemplarsLeft)
                return Mod.GetLocalization("Dialogue.TemplarSmith.Chat6").Value;

            WeightedRandom<string> chat = new(Main.rand);

            chat.Add(Mod.GetLocalization("Dialogue.TemplarSmith.Chat1").Value);
            chat.Add(Mod.GetLocalization("Dialogue.TemplarSmith.Chat2").Value);
            if (RedeQuest.AfterSewers)
                chat.Add(Mod.GetLocalization("Dialogue.TemplarSmith.Chat3B").Value);
            else
                chat.Add(Mod.GetLocalization("Dialogue.TemplarSmith.Chat3").Value);

            if (player.RedemptionQuest().mealPrepCount > 0)
                chat.Add(Mod.GetLocalization("Dialogue.TemplarSmith.Chat4").Value);

            if (BasePlayer.HasArmorSet(Mod, player, "Common Guard", true) || BasePlayer.HasArmorSet(Mod, player, "Common Guard", false))
                chat.Add(Mod.GetLocalization("Dialogue.TemplarSmith.Chat5").Value);

            return chat;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<TemplarSmith_DHN>()], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.TemplarSmith"))
            });
        }

        #region Buttons
        public sealed class HeavensCoreButton_TemplarSmith : ChatButton
        {
            public override double Priority => 50.0;

            static bool TemplarRequestAvailable() => HikariteGem.LandedActive() && !NPC.AnyNPCs(NPCType<AnglonTemplar_DHN>());

            public override string Text(NPC npc, Player player)
            {
                if (TemplarRequestAvailable())
                    return Mod.GetLocalization("DialogueBox.TemplarSmith.RequestTemplars").Value;
                return Mod.GetLocalization("DialogueBox.AcceptGift").Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarSmith>() && !RedeGlobalButton.talkActive && RedeQuest.TemplarsLeft && npc.ai[0] == 0 && RedeWorld.GetAlignment() >= 0 && (RedeQuest.templarSmithVar == 1 || TemplarRequestAvailable());
            public override Color? OverrideColor(NPC npc, Player player) => null;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.templarSmithVar == 1)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.AcceptGift").Value;
                    SaveLine(npc, Main.npcChatText);

                    Main.npcChatCornerItem = ItemType<HeavensCore>();
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<HeavensCore>());

                    if (RedeQuest.templarSmithVar < 2)
                    {
                        RedeQuest.templarSmithVar = 2;
                        RedeQuest.SyncData();
                    }
                    return;
                }
                if (!TemplarRequestAvailable())
                    return;

                Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.RequestTemplars").Value;
                SaveLine(npc, Main.npcChatText);

                npc.ai[0] = 2;
                npc.netUpdate = true;
            }
        }
        public sealed class Button0_TemplarSmith : HangingButtonBase
        {
            public override int NPCType => NPCType<TemplarSmith>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.TemplarSmith.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                if (RedeQuest.eymenVar >= 5 && TalkID == 0)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.A0B").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.A" + TalkID).Value;

                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_TemplarSmith : HangingButtonBase
        {
            public override int NPCType => NPCType<TemplarSmith>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.TemplarSmith.B0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith1);
            }
        }
        public sealed class Button2_TemplarSmith : HangingButtonBase
        {
            public override int NPCType => NPCType<TemplarSmith>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.TemplarSmith.C0").Value;
            public override string Description(NPC npc, Player player) => RedeQuest.eymenVar < 5 ? Mod.GetLocalization("DialogueBox.TemplarSmith.EymenPriestCondition").Value : string.Empty;

            public override Color? NewColor(NPC npc, Player player) => RedeQuest.eymenVar < 5 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                if (RedeQuest.eymenVar < 5)
                    return;

                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.C0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith2);
            }
        }
        public sealed class Button3_TemplarSmith : HangingButtonBase
        {
            public override int NPCType => NPCType<TemplarSmith>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.TemplarSmith.D0").Value;
            public override string Description(NPC npc, Player player) => RedeQuest.eymenVar < 5 ? Mod.GetLocalization("DialogueBox.TemplarSmith.EymenPriestCondition").Value : string.Empty;

            public override Color? NewColor(NPC npc, Player player) => RedeQuest.eymenVar < 5 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                if (RedeQuest.eymenVar < 5)
                    return;

                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.D0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarSmith3);
            }
        }
        public sealed class SmithButton_TemplarSmith : ChatButton
        {
            public override double Priority => 10.0;

            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.TemplarSmith.Smith").Value;
            public override string Description(NPC npc, Player player) => string.Empty;

            private static bool Condition => RedeWorld.GetAlignment() >= 0 && RedeQuest.eymenVar >= 9;

            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarSmith>() && RedeWorld.GetAlignment() >= 0 && !RedeGlobalButton.talkActive;

            public override Color? OverrideColor(NPC npc, Player player)
            {
                return Condition ? null : Color.Gray;
            }

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.eymenVar >= 9)
                {
                    if (RedeQuest.templarSmithVar < 1)
                    {
                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.SmithB").Value;
                        RedeQuest.templarSmithVar = 1;
                        RedeQuest.SyncData();
                    }
                    else
                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.SmithC").Value;

                    SoundEngine.PlaySound(SoundID.MenuOpen);
                    TradeUI.DisplayTradeUI(npc.type);
                }
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarSmith.Smith").Value;
            }
        }
        #endregion
    }
}