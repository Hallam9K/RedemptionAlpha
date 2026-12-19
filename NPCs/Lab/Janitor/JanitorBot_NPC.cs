using Redemption.Base;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity.TBot;
using Redemption.Items.Placeable.Furniture.Lab;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Tools.PostML;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Summons;
using Redemption.NPCs.Bastion;
using Redemption.Tiles.Tiles;
using Redemption.UI.Dialect;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Lab.Janitor
{
    public class JanitorBot_NPC : ModRedeNPC
    {
        public override string Texture => "Redemption/NPCs/Lab/Janitor/JanitorBot_Cleaning";

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("The Janitor");
            Main.npcFrameCount[NPC.type] = 5;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);
            BetterDialogue.BetterDialogue.RegisterShoppableNPC(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 44;
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = false;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.npcSlots = 0;

            DialogueBoxStyle = LIDEN;
        }
        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(3, false, -2);
        public override HangingButtonParams RightHangingButton(Player player) => new(2, false, -2);
        public override string HasPortrait(Player player) => "Janitor";

        public override bool UsesPartyHat() => false;
        public override bool CanChat() => true;
        public override void FindFrame(int frameHeight)
        {
            if (NPC.frameCounter++ >= 20)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 3 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
        public override void AddShops()
        {
            var npcShop = new NPCShop(Type)
                .Add<LabHologramDevice>()
                .Add<OmegaTransmitter>(RedeConditions.DownedBlisterface)
                .Add<LabPlating>()
                .Add<HalogenLamp>()
                .Add<LabRail_L>()
                .Add<LabRail_Mid>()
                .Add<LabRail_R>()
                .Add<XeniumRefinery>(RedeConditions.DownedVolt)
                .Add<XeniumSmelter>(RedeConditions.DownedVolt)
                .Add<ElectricitySign>()
                .Add<SkullSign>()
                .Add<BiohazardSign>()
                .Add<RadioactiveSign>()
                .Add<TestTubes>()
                .Add<LabWallFan>()
                .Add<LabBackDoor2>()
                .Add<ServerCabinet>()
                .Add<HospitalBed>()
                .Add<LabIntercom>()
                .Add<LabComputer>()
                .Add<LabReceptionCouch>()
                .Add<LabCeilingMonitor>()
                .Add<LabReceptionDesk>()
                .Add<LabCeilingLamp>()
                .Add<LabToilet>()
                .Add<JanitorEquipment>()
                .Add<OperatorHead>(RedeConditions.IsTBotHead)
                .Add<VoltHead>(RedeConditions.IsTBotHead)
                .Add<JanitorOutfit>(RedeConditions.IsTBotHead)
                .Add<JanitorPants>(RedeConditions.IsTBotHead)
                .Add<AndroidArmour>(RedeConditions.IsTBotHead)
                .Add<AndroidPants>(RedeConditions.IsTBotHead)
                .Add<NoveltyMop>(RedeConditions.IsJanitor)
                .Add<BotHanger>(RedeConditions.DownedVolt)
                .Add<EmptyBotHanger>(RedeConditions.DownedVolt)
                .Add<Keycard>(RedeConditions.KeycardGiven)
                .Add<NanoPickaxe>(RedeConditions.DownedVolt);

            npcShop.Register();
        }
        public static bool LabClean;
        public static int TalkID;
        public override string GetChat()
        {
            if (RedeBossDowned.omega4Death >= 4)
                return Mod.GetLocalization("Dialogue.TBot.Liden").Value;

            LabClean = true;
            for (int x = -190; x <= 110; x++)
            {
                for (int y = -110; y <= 120; y++)
                {
                    Point tileToNPC = NPC.Center.ToTileCoordinates();
                    int type = Main.tile[tileToNPC.X + x, tileToNPC.Y + y].TileType;
                    if (type == TileType<LabPlatingTileUnsafe>() || type == TileType<LabPlatingTileUnsafe2>())
                    {
                        LabClean = false;
                        break;
                    }
                }
            }
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new();
            if (BasePlayer.HasChestplate(player, ItemType<JanitorOutfit>(), true) && BasePlayer.HasLeggings(player, ItemType<JanitorPants>(), true))
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Janitor.ChatJanitor1"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Janitor.ChatJanitor2"));
            }
            else
            {
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Janitor.Chat1"));
                if (LabClean)
                    return Main.rand.NextBool() ? chat : Language.GetTextValue("Mods.Redemption.Dialogue.Janitor.ChatClean");
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Janitor.Chat2"));
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Janitor.Chat3"));
            }
            return chat;
        }

        #region Buttons
        public sealed class Button0_Janitor : HangingButtonBase
        {
            public override int NPCType => NPCType<JanitorBot_NPC>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Janitor.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Janitor0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                string s = "Dialogue.Janitor.A" + TalkID;
                if (TalkID == 0 && LabClean)
                    s += "Clean";
                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Janitor0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_Janitor : HangingButtonBase
        {
            public override int NPCType => NPCType<JanitorBot_NPC>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeBossDowned.downedVolt;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Janitor.B0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Janitor1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                string s = "Dialogue.Janitor.B0";
                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Janitor1);
            }
        }
        public sealed class Button2_Janitor : HangingButtonBase
        {
            public override int NPCType => NPCType<JanitorBot_NPC>();
            public override int YOffset => 2;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeBossDowned.downedMACE;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Janitor.C0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Janitor2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                string s = "Dialogue.Janitor.C0";
                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Janitor2);
            }
        }
        public sealed class Button3_Janitor : HangingButtonBase
        {
            public override int NPCType => NPCType<JanitorBot_NPC>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Janitor.D0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Janitor3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                string s = "Dialogue.Janitor.D0";
                if (LabClean)
                    s += "Clean";
                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Janitor3);
            }
        }
        public sealed class Button4_Janitor : HangingButtonBase
        {
            public override int NPCType => NPCType<JanitorBot_NPC>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.AdamStrangeVoice);

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Janitor.E0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Janitor4) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                string s = "Dialogue.Janitor.E0";
                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Janitor4);
            }
        }
        #endregion
    }
}