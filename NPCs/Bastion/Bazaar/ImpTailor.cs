using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Armor.Vanity.BalvathTunic;
using Redemption.Items.Armor.Vanity.BewitchingImp;
using Redemption.Items.Armor.Vanity.CursedShinkite;
using Redemption.Items.Armor.Vanity.DemonDealer;
using Redemption.Items.Armor.Vanity.DemonYapper;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Armor.Vanity.ImpTailor;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Usable.Summons;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Bastion;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion.Bazaar
{
    public class ImpTailor : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 24;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);
            BetterDialogue.BetterDialogue.RegisterShoppableNPC(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(21, 6),
                PortraitPositionYOverride = 21,
                PortraitPositionXOverride = -19,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 90;
            NPC.height = 56;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.behindTiles = true;
            threadColor = Utils.Next(Main.rand, threadColors);
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            DialogueBoxStyle = DEMON;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.ImpTailor"))
            });
        }
        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

        Color threadColor = Color.White;
        private readonly Color[] threadColors = [Color.White, Color.AliceBlue, Color.MediumPurple, Color.LawnGreen, Color.Gold, Color.IndianRed, Color.PaleVioletRed, Color.Orange, Color.DarkGray];

        public Point16 Parent
        {
            get => new((int)NPC.ai[1], (int)NPC.ai[2]);
            set
            {
                NPC.ai[1] = value.X;
                NPC.ai[2] = value.Y;
            }
        }

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<DemonTailorTentTile>() || RedeQuest.eymenVar == 13 || RedeQuest.BastionRaidEvent || RedeQuest.BastionDefend)
            {
                NPC.active = false;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y > 23)
                    NPC.frame.Y = 0;
            }
        }

        public override void AddShops()
        {
            var npcShop = new NPCShop(Type)
                .Add(new Item(ItemType<BalvathWraps>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhasesEven)
                .Add(new Item(ItemType<BalvathTunic>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhasesEven)
                .Add(new Item(ItemType<BalvathSash>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhasesEven)
                .Add(new Item(ItemType<BalvathWraps2>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhasesOdd)
                .Add(new Item(ItemType<BalvathTunic2>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhasesOdd)
                .Add(new Item(ItemType<BalvathSash2>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhasesOdd)
                .Add(new Item(ItemType<CursedShinkiteHead>()) { shopCustomPrice = 400, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<CursedShinkiteBody>()) { shopCustomPrice = 400, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<CursedShinkiteLeggings>()) { shopCustomPrice = 400, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<DemonDealerJacket>()) { shopCustomPrice = 500, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<DemonDealerSkirt>()) { shopCustomPrice = 450, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<DemonYapperHood>()) { shopCustomPrice = 750, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<DemonYapperRobes>()) { shopCustomPrice = 800, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<ImpTailorHat>()) { shopCustomPrice = 2250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<ImpTailorCoat>()) { shopCustomPrice = 2500, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<BewitchingImpHat>()) { shopCustomPrice = 650, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<BewitchingImpDress>()) { shopCustomPrice = 700, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<DemonVIPHat>()) { shopCustomPrice = 5000, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<TemplarTabard>()) { shopCustomPrice = 50, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemID.MoltenLegionFlag) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseFull)
                .Add(new Item(ItemID.DiabolicSigil) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseWaningGibbous)
                .Add(new Item(ItemID.HellboundBanner) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseThirdQuarter)
                .Add(new Item(ItemID.HellHammerBanner) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseWaningCrescent)
                .Add(new Item(ItemID.HelltowerBanner) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseNew)
                .Add(new Item(ItemID.LostHopesofManBanner) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseWaxingCrescent)
                .Add(new Item(ItemID.ObsidianWatcherBanner) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseFirstQuarter)
                .Add(new Item(ItemID.LavaEruptsBanner) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, Condition.MoonPhaseWaxingGibbous);

            npcShop.Register();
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
            WeightedRandom<string> chat = new(Main.rand);

            if (RedeQuest.TemplarsLeft && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.ImpTailorSpoken2))
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.ImpTailorSpoken2);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.ImpTailorSpoken);
                string s = Mod.GetLocalization("Dialogue.ImpTailor.Chat7").Value;
                SaveLine(NPC, s);
                return s;
            }

            if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.ImpTailorSpoken))
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.ImpTailorSpoken);
                return Mod.GetLocalization("Dialogue.ImpTailor.Chat0").Value;
            }

            if (player.armor[10].rare == RarityType<DonatorRarity>() || player.armor[11].rare == RarityType<DonatorRarity>() || player.armor[12].rare == RarityType<DonatorRarity>())
                chat.Add(Mod.GetLocalization("Dialogue.ImpTailor.Chat1").Value);
            if (BasePlayer.HasArmorSet(Mod, player, "Shinkite", true) || BasePlayer.HasArmorSet(Mod, player, "Shinkite", false))
                chat.Add(Mod.GetLocalization("Dialogue.ImpTailor.Chat2").Value);
            if (BasePlayer.HasAccessory(player, ItemType<CosmicLocket>(), true, true))
                chat.Add(Mod.GetLocalization("Dialogue.ImpTailor.Chat3").Value);
            if (player.RedemptionPlayerBuff().ChickenForm)
                chat.Add(Mod.GetLocalization("Dialogue.ImpTailor.Chat4").Value);
            if (BasePlayer.HasChestplate(player, ItemType<HallamHoodie>(), true) && BasePlayer.HasLeggings(player, ItemType<HallamLeggings>(), true))
                chat.Add(Mod.GetLocalization("Dialogue.ImpTailor.Chat5").Value);
            if (BasePlayer.HasArmorSet(Mod, player, "Tied's", true))
                chat.Add(Mod.GetLocalization("Dialogue.ImpTailor.Chat6").Value);
            if (string.IsNullOrEmpty(chat))
                return Mod.GetLocalization("Dialogue.ImpTailor.Chat8").Value;
            return chat;
        }

        Asset<Texture2D> extraTex;
        Asset<Texture2D> overlayTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle rect = texture.Frame(1, 24, 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2;

            extraTex ??= Request<Texture2D>(Texture + "_Extra");
            overlayTex ??= Request<Texture2D>(Texture + "_Overlay");

            spriteBatch.Draw(extraTex.Value, NPC.Center + new Vector2(31, -30) - screenPos, null, NPC.GetAlpha(drawColor), 0, extraTex.Size() / 2, 1, 0, 0);

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), 0, origin, 1, 0, 0);

            if (!NPC.IsABestiaryIconDummy)
            {
                Color threadC = Lighting.GetColor(NPC.Center.ToTileCoordinates(), threadColor);
                spriteBatch.Draw(overlayTex.Value, NPC.Center - screenPos, rect, NPC.ColorTintedAndOpacity(threadC), 0, origin, 1, 0, 0);
            }
            return false;
        }
    }
}