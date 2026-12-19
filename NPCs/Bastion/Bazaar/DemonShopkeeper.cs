using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Furniture.Bastion;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.UI.Dialect;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.Bazaar
{
    public class DemonShopkeeper : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);
            BetterDialogue.BetterDialogue.RegisterShoppableNPC(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 40;
            NPC.height = 42;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.behindTiles = true;
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            DialogueBoxStyle = DEMON;
        }

        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive && !RedeQuest.TemplarsLeft;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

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

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<DemonShopTentTile>() || RedeQuest.eymenVar == 13 || RedeQuest.BastionRaidEvent || RedeQuest.BastionDefend)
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
                if (NPC.frame.Y > 3)
                    NPC.frame.Y = 0;
            }
        }

        public override void AddShops()
        {
            var npcShop = new NPCShop(Type)
                .Add(new Item(ItemType<SickeningSlugStaff>()) { shopCustomPrice = 2000, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<SkullOfBloodstone>()) { shopCustomPrice = 2500, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<PotOfAshes>()) { shopCustomPrice = 5000, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<MoltenGolemPlush>()) { shopCustomPrice = 400, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<BoneLeviathanPlush>()) { shopCustomPrice = 600, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<CoolBouncerPainting>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<StrathiquiPainting>()) { shopCustomPrice = 500, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<SkivixAnatomyPainting>()) { shopCustomPrice = 500, shopSpecialCurrency = RedeCurrency.RuneChipCurrency })
                .Add(new Item(ItemType<ShinkiteBrick>()) { shopCustomPrice = 1, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<CasinoDrinks>()) { shopCustomPrice = 10, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<CasinoBarStool>()) { shopCustomPrice = 25, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<CasinoChair>()) { shopCustomPrice = 25, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<CasinoTable>()) { shopCustomPrice = 50, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<BigCasinoTable1>()) { shopCustomPrice = 100, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<BigCasinoTable2>()) { shopCustomPrice = 100, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<NeonCardsSign>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<NeonDrinksSign>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<NeonSlotsSign>()) { shopCustomPrice = 250, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<CasinoJukebox>()) { shopCustomPrice = 1000, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft)
                .Add(new Item(ItemType<SlotsMachine>()) { shopCustomPrice = 2000, shopSpecialCurrency = RedeCurrency.RuneChipCurrency }, RedeConditions.TemplarsLeft);

            npcShop.Register();
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.DemonShopkeeper"))
            });
        }

        Asset<Texture2D> extraTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle rect = texture.Frame(1, 4, 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2;

            extraTex ??= Request<Texture2D>(Texture + "_Extra");

            Vector2 offset = Vector2.Zero;
            if (NPC.IsABestiaryIconDummy)
                offset = new Vector2(0, 6);

            spriteBatch.Draw(extraTex.Value, NPC.Center + new Vector2(4, -8) + offset - screenPos, null, NPC.GetAlpha(drawColor), 0, extraTex.Size() / 2, 1, 0, 0);

            spriteBatch.Draw(texture.Value, NPC.Center + offset - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), 0, origin, 1, 0, 0);
            return false;
        }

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

            Player player = Main.LocalPlayer;

            if (BasePlayer.HasArmorSet(Mod, player, "Shinkite", true) || BasePlayer.HasArmorSet(Mod, player, "Shinkite", false))
                return Mod.GetLocalization("Dialogue.DemonShopkeeper.Chat3").Value;

            if (BasePlayer.HasArmorSet(Mod, player, "Hikarite", true) || BasePlayer.HasArmorSet(Mod, player, "Hikarite", false) || BasePlayer.HasChestplate(player, ItemType<TemplarTabard>()))
                return Mod.GetLocalization("Dialogue.DemonShopkeeper.Chat4").Value;

            if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeperSpoken))
            {
                if (Main.rand.NextBool())
                    return Mod.GetLocalization("Dialogue.DemonShopkeeper.Chat2").Value;
                else
                    return Mod.GetLocalization("Dialogue.DemonShopkeeper.Chat1").Value;
            }

            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeperSpoken);
            return Mod.GetLocalization("Dialogue.DemonShopkeeper.Chat0").Value;
        }

        #region Buttons
        public sealed class Button0_DemonShopkeeper : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonShopkeeper>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonShopkeeper.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeper0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonShopkeeper.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeper0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_DemonShopkeeper : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonShopkeeper>();
            public override int YOffset => 1;
            public override bool RightSide => false;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonShopkeeper.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeper1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonShopkeeper.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeper1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button2_DemonShopkeeper : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonShopkeeper>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && !RedeQuest.TemplarsLeft;
            public override bool RevealRequirements(NPC npc) => true;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 3;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonShopkeeper.C" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeper2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 3;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonShopkeeper.C" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonShopkeeper2);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        #endregion
    }
}