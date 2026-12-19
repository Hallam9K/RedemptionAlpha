using BetterDialogue.UI;
using MonoMod.Core.Utils;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Lore;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bastion.Bazaar;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Lab.Volt;
using Redemption.UI.Dialect;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_NPC : ModRedeNPC
    {
        public enum Location
        {
            Chapel,
            Vault,
            Joe,
            Portal,
            Forest,
            Lift,
        }
        public Location LocationID
        {
            get => (Location)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 7;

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
            NPC.width = 24;
            NPC.height = 54;
            NPC.lifeMax = 999;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;

            DialogueBoxStyle = KINGDOM;
        }

        public override bool HasRightHangingButton(Player player) => !KingdomArea.foolRematchReady;
        public override HangingButtonParams RightHangingButton(Player player) => new(1);
        public override string HasPortrait(Player player) => "FoolSerious2";

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => NPC.ai[1] != 2;
        public override bool CheckActive() => false;

        public override void AI()
        {
            if (NPC.AnyNPCs(NPCType<FoolBoss>()))
            {
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, NPC.position);
                for (int i = 0; i < 20; i++)
                {
                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                    {
                        PositionInWorld = RedeHelper.RandAreaInEntity(NPC),
                        MovementVector = Vector2.Zero
                    });
                }
                for (int i = 0; i < 40; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center - new Vector2(30, -(NPC.width / 2) + 14), 60, 2, DustID.Firework_Green, Scale: 1);
                    Main.dust[dustIndex].velocity.Y -= Main.rand.Next(2, 11);
                    Main.dust[dustIndex].noGravity = false;
                }

                NPC.active = false;
                return;
            }

            Lighting.AddLight(NPC.Center, .7f, .6f, .5f);
            NPC.direction = (int)NPC.ai[2];
            NPC.spriteDirection = NPC.direction;

            if (NPC.ai[1] == 2)
            {
                if (!NPC.AnyNPCs(NPCType<SpiritJoe>()))
                    NPC.ai[1] = 0;
                return;
            }
            if (RedeHelper.ChatOpen(NPC))
            {
                NPC.ai[1] = 1;
            }
            else
            {
                NPC.ai[1] = 0;
            }
        }

        static int TalkID;
        static int JournalTalkID;
        static string savedLine;
        public static bool joeHeardAboutDoppel;
        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            string chat = "...";

            if (TalkID > 0 && !string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (JournalTalkID > 0 && !string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (TalkID <= 0 && player.HasItem(ItemType<GarethsJournal>()))
                return Mod.GetLocalization("Dialogue.Dylith.JournalGarethIdle").Value;

            switch (LocationID)
            {
                case Location.Chapel:
                    chat = Mod.GetLocalization("Dialogue.Dylith.Chapel0").Value;
                    break;
                case Location.Vault:
                    player.RedemptionSubworld().dylithDialogue[0] = true;
                    chat = Mod.GetLocalization("Dialogue.Dylith.Vault0").Value;
                    break;
                case Location.Joe:
                    chat = Mod.GetLocalization("Dialogue.Dylith.Joe0").Value;
                    break;
                case Location.Portal:
                    chat = Mod.GetLocalization("Dialogue.Dylith.Portal0").Value;
                    break;
                case Location.Forest:
                    chat = Mod.GetLocalization("Dialogue.Dylith.Forest0").Value;
                    break;
                case Location.Lift:
                    chat = Mod.GetLocalization("Dialogue.Dylith.Lift0").Value;
                    break;
            }
            return chat;
        }

        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[1] == 2)
            {
                NPC.frame.Y = 6 * frameHeight;
                return;
            }
            if (NPC.ai[1] == 0)
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y -= frameHeight;
                    if (NPC.frame.Y < 0)
                        NPC.frame.Y = 0;
                }
            }
            else
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y >= 6 * frameHeight)
                        NPC.frame.Y = 5 * frameHeight;
                }
            }
        }
        public sealed class VaultInfoButton_Dylith : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Dylith.VaultInfo").Value;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<FoolBoss_NPC>() && npc.ai[0] != (int)Location.Vault && !player.RedemptionSubworld().dylithDialogue[0] && TalkID <= 0 && JournalTalkID <= 0;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Dylith.VaultInfo").Value;
            }
        }
        public sealed class GarethButton_Dylith : ChatButton
        {
            public override double Priority => 20.0;
            public override string Text(NPC npc, Player player) => clicked ? Mod.GetLocalization("DialogueBox.Dylith.Gareth1").Value : Mod.GetLocalization("DialogueBox.Dylith.Gareth0").Value;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<FoolBoss_NPC>() && KingdomArea.garethRep == 2 && TalkID <= 0 && JournalTalkID <= 0;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

            private bool clicked;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (clicked)
                {
                    if (KingdomArea.garethRep < 3 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.garethRep = 3;
                        if (Main.netMode != NetmodeID.SinglePlayer)
                            NetMessage.SendData(MessageID.WorldData);
                    }

                    Main.npcChatText = Mod.GetLocalization("Dialogue.Dylith.Gareth1").Value;
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.GarethGhost2, true);
                    return;
                }
                clicked = true;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Dylith.Gareth0").Value;
            }
        }
        public sealed class TalkButton_Dylith : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player)
            {
                string text = Mod.GetLocalization("DialogueBox.Talk").Value;
                if (TalkID > 0)
                    text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                return text;
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<FoolBoss_NPC>() && !player.RedemptionSubworld().dylithDialogue[(int)npc.ai[0] + 1] && JournalTalkID <= 0 && !player.HasItem(ItemType<GarethsJournal>());

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                string chatType;
                int maxLines;
                switch (npc.ai[0])
                {
                    default:
                        chatType = "Chapel";
                        maxLines = 6;
                        break;
                    case (int)Location.Vault:
                        chatType = "Vault";
                        maxLines = 2;
                        break;
                    case (int)Location.Joe:
                        chatType = "Joe";
                        maxLines = 13;

                        if (TalkID >= 3)
                            joeHeardAboutDoppel = true;
                        break;
                    case (int)Location.Portal:
                        chatType = "Portal";
                        maxLines = 6;
                        break;
                    case (int)Location.Forest:
                        chatType = "Forest";
                        maxLines = 6;
                        break;
                    case (int)Location.Lift:
                        chatType = "Lift";
                        maxLines = 6;
                        break;
                }
                Main.npcChatText = Mod.GetLocalization("Dialogue.Dylith." + chatType + (TalkID + 1)).Value;
                savedLine = Main.npcChatText;
                TalkID++;
                if (TalkID >= maxLines)
                {
                    player.RedemptionSubworld().dylithDialogue[(int)npc.ai[0] + 1] = true;
                    TalkID = 0;
                }
            }
        }
        public sealed class NirinButton_Dylith : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player)
            {
                string text = Mod.GetLocalization("DialogueBox.Dylith.Nirin").Value;
                if (TalkID > 0)
                    text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                return text;
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<FoolBoss_NPC>() && player.RedemptionSubworld().dylithDialogue[4] && !player.RedemptionSubworld().dylithDialogue[7] && npc.ai[0] == (int)Location.Portal && RedeQuest.spiritLadyVar >= 2 && JournalTalkID <= 0;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Dylith.Portal" + (TalkID + 7)).Value;
                savedLine = Main.npcChatText;
                TalkID++;
                if (TalkID > 1)
                {
                    player.RedemptionSubworld().dylithDialogue[7] = true;
                    TalkID = 0;
                }
            }
        }
        public sealed class JournalButton_Dylith : ChatButton
        {
            public override double Priority => 25.0;

            private static bool HasJournal(Player player) => player.HasItem(ItemType<GarethsJournal>()) || player.HasItem(ItemType<RikisJournal>());

            public override string Text(NPC npc, Player player)
            {
                int itemID = ItemType<RikisJournal>();
                if (player.HasItem(ItemType<GarethsJournal>()))
                    itemID = ItemType<GarethsJournal>();

                string text = Mod.GetLocalization("DialogueBox.Offer").WithFormatArgs(Lang.GetItemNameValue(itemID)).Value;
                if (JournalTalkID > 0)
                    text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                return text;
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<FoolBoss_NPC>() && HasJournal(player) && TalkID <= 0;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                int journalType = 1;
                if (player.HasItem(ItemType<GarethsJournal>()))
                    journalType = 0;

                string chatType;
                int maxLines;
                switch (journalType)
                {
                    default:
                        chatType = "JournalGareth";
                        maxLines = 4;
                        break;
                    case 1:
                        chatType = "JournalRiki";
                        maxLines = 3;
                        break;
                }

                Main.npcChatText = Mod.GetLocalization("Dialogue.Dylith." + chatType + JournalTalkID).Value;

                if (journalType == 1 && JournalTalkID == 0 && player.HasItem(ItemType<GarethsTome>()))
                    Main.npcChatText = Main.npcChatText.Insert(0, Mod.GetLocalization("Dialogue.Dylith.JournalRiki0B").Value);

                savedLine = Main.npcChatText;
                JournalTalkID++;
                if (JournalTalkID > maxLines)
                {
                    switch (journalType)
                    {
                        default:
                            player.ConsumeItem(ItemType<GarethsJournal>());

                            Main.npcChatCornerItem = ItemType<GarethsTome>();
                            player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<GarethsTome>());
                            break;
                        case 1:
                            player.ConsumeItem(ItemType<RikisJournal>());

                            Main.npcChatCornerItem = ItemType<RikisTome>();
                            player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<RikisTome>());
                            break;
                    }
                    JournalTalkID = 0;
                }
            }
        }
        public sealed class RematchButton_Dylith : HangingButtonBase
        {
            public override int NPCType => NPCType<FoolBoss_NPC>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => TalkID <= 0 && !KingdomArea.foolRematchReady;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Rematch").Value;
            public override Color? NewColor(NPC npc, Player player) => RedeColor.TextCaution;

            public override void NewOnClick(NPC npc, Player player)
            {
                KingdomArea.foolRematchReady = true;
                KingdomArea.SyncData();

                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Dylith.Rematch").Value;
            }
        }
    }
}