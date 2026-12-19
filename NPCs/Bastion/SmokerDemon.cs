using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Trophies;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.UI.Dialect;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using static Redemption.Globals.Players.DialoguePlayer;

namespace Redemption.NPCs.Bastion
{
    public class SmokerDemon : ModRedeNPC
    {
        public ref float AIState => ref NPC.ai[0];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 25;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);
            BetterDialogue.BetterDialogue.RegisterShoppableNPC(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(4, 16),
                PortraitPositionYOverride = 12,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 38;
            NPC.height = 68;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            DialogueBoxStyle = DEMON;
        }
        public override bool HasTalkButton() => !GetTalkStateLocal(TalkType.SmokerDemon0) || (GetTalkStateLocal(TalkType.SmokerDemon0) && RedeQuest.TemplarsLeft && !GetTalkStateLocal(TalkType.SmokerDemon1));
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive && !GetTalkStateLocal(TalkType.SmokerDemon0);
        public override bool HasRightHangingButton(Player player) => Main.masterMode && RedeGlobalButton.talkActive;

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

        public Point16 Parent
        {
            get => new((int)NPC.ai[1], (int)NPC.ai[2]);
            set
            {
                NPC.ai[1] = value.X;
                NPC.ai[2] = value.Y;
            }
        }
        bool spawnDust;
        bool isStanding;
        public override void AI()
        {
            if (!spawnDust)
            {
                for (int i = 0; i < 100; i++)
                {
                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Wraith, 0, -2, Scale: 1.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].fadeIn = 120;
                }
                spawnDust = true;
            }

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            Point npcPoint = NPC.Center.ToTileCoordinates();
            int tileType = Framing.GetTileSafely(npcPoint.X + (1 * NPC.spriteDirection), npcPoint.Y + 1).TileType;
            if (!(tileType is TileID.Tables or TileID.Tables2 || tileType == TileType<CasinoTableTile>()))
                isStanding = true;
            else
                isStanding = false;

            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<CasinoChairTile>())
            {
                SoundEngine.PlaySound(SoundID.NPCDeath6, NPC.position);
                for (int i = 0; i < 100; i++)
                {
                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Wraith, 0, -2, Scale: 2);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].fadeIn = 120;
                }
                NPC.active = false;
            }

            if (Framing.GetTileSafely(Parent).TileFrameX != 0)
                NPC.spriteDirection = 1;
            else
                NPC.spriteDirection = -1;
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y >= Main.npcFrameCount[NPC.type])
                    NPC.frame.Y = 0;
            }
        }

        Asset<Texture2D> standing;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle frame = texture.Frame(1, Main.npcFrameCount[NPC.type], 0, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;

            if (NPC.IsABestiaryIconDummy || isStanding)
            {
                standing ??= Request<Texture2D>(Texture + "_Stand");

                frame = standing.Frame(1, Main.npcFrameCount[NPC.type], 0, NPC.frame.Y);
                origin = frame.Size() / 2;

                spriteBatch.Draw(standing.Value, NPC.Center + new Vector2(NPC.spriteDirection == -1 ? -9 : 25, -7) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(NPC.spriteDirection == -1 ? -9 : 25, -1) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.SmokerDemon").Value)
            });
        }

        public static int TalkID;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            Player player = Main.LocalPlayer;

            if (RedeQuest.eymenVar == 10)
                return Mod.GetLocalization("Dialogue.SmokerDemon.RaidWarning").Value;

            if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                return Mod.GetLocalization("Dialogue.SmokerDemon.ChatRaid").Value;

            if (GetTalkStateLocal(TalkType.SmokerDemon0))
            {
                if (isStanding)
                    return Mod.GetLocalization("Dialogue.SmokerDemon.Chat4").Value;

                if (BasePlayer.HasHelmet(player, ItemType<DemonVIPHat>()))
                    return Mod.GetLocalization("Dialogue.SmokerDemon.Chat3").Value;

                if (RedeQuest.TemplarsLeft)
                    return Mod.GetLocalization("Dialogue.SmokerDemon.Chat2").Value;

                if (Main.rand.NextBool(10))
                    return Mod.GetLocalization("Dialogue.SmokerDemon.Chat1").Value;
                return "...";
            }

            return Mod.GetLocalization("Dialogue.SmokerDemon.Chat0").Value;
        }

        public override void AddShops()
        {
            var npcShop = new NPCShop(Type)
                .Add<BuckFigurine>()
                .Add<RagnosFigurine>(RedeConditions.DownedOmega4)
                .Add<EntombedAutomatonFigurine>(RedeConditions.DownedEntombedAutomaton)
                .Add<BobTheBlobFigurine>(RedeConditions.DownedBobTheBlob)
                .Add<SpacePaladinFigurine>(RedeConditions.DownedSpacePaladin)
                .Add<DemonSpiritFigurine>(RedeConditions.DownedDemonSpirit)
                .Add<SpiritZealotFigurine>(RedeConditions.DownedSpiritZealot)
                .Add<GorbavFigurine>(RedeConditions.DownedOrSavedGorbav)
                .Add<ErthelFigurine>(RedeConditions.DownedErthelOrTemplarsLeft)
                .Add<TwinfaceFigurine>(RedeConditions.DownedTwinfaceSoulless)
                .Add<HandymanFigurine>(RedeConditions.DownedHandyman)
                .Add<WandererFigurine>(RedeConditions.DownedWanderer)
                .Add<AbyssalLeviathanFigurine>(RedeConditions.FinishedAqueducts)
                .Add<KingPuppetFigurine>(RedeConditions.DownedVV)
                .Add<CoffinFigurine>(RedeConditions.DownedTheCoffin)
                .Add<PriestAutomatonFigurine>(RedeConditions.DownedPriestAutomaton)
                .Add<TimeshifterFigurine>(RedeConditions.DownedTimeshifter);

            npcShop.Register(); // Name of this shop tab
        }

        public sealed class Button0_SmokerDemon : HangingButtonBase
        {
            public override int NPCType => NPCType<SmokerDemon>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && !GetTalkStateLocal(TalkType.SmokerDemon0);

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SmokerDemon.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => GetTalkStateLocal(TalkType.SmokerDemon0) ? Color.Gray : (TalkID == 1 ? RedeColor.QuestMarkerColour : null);

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = HasAskedSoulmate() ? 4 : 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SmokerDemon.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    RedeGlobalButton.talkActive = false;
                    SetTalkStateLocal(TalkType.SmokerDemon0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_SmokerDemon : HangingButtonBase
        {
            public override int NPCType => NPCType<SmokerDemon>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => Main.masterMode && RedeGlobalButton.talkActive && !GetTalkStateLocal(TalkType.SmokerDemon1);
            public override bool RevealRequirements(NPC npc) => GetTalkStateLocal(TalkType.SmokerDemon0) && RedeQuest.TemplarsLeft;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SmokerDemon.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => GetTalkStateLocal(TalkType.SmokerDemon1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = ItemLists.IsFigurine.Contains(player.HeldItem.type) ? 3 : 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SmokerDemon.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    RedeGlobalButton.talkActive = false;
                    SetTalkStateLocal(TalkType.SmokerDemon1);
                    TalkID = 0;
                }
            }
        }
    }
}