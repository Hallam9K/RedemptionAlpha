using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.UI;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.PostML.Hikarite;
using Redemption.Items.Armor.PostML.Shinkite;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Tools.PostML;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Bazaar;
using Redemption.NPCs.Bastion.Skivix;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.NPCs.Templar;
using Redemption.UI.Dialect;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;
using static BetterDialogue.UI.DialogueStyle;

namespace Redemption.UI
{
    public class TradeUI : AutoUIState
    {
        public static TradeUI Instance => UISystem.GetState<TradeUI>();

        private readonly UIImage BgSprite = new(Request<Texture2D>(Redemption.EMPTY_TEXTURE));

        private int AppendedNPCType;
        private int currentNPCType;
        public static void DisplayTradeUI(int traderNPCType)
        {
            Instance.AppendedNPCType = traderNPCType;
            UISystem.SetActive<TradeUI>();
        }

        public override void OnInitialize()
        {
            Width = Height = StyleDimension.Fill;
            HAlign = .5f;

            BgSprite.Width.Set(200, 0f);
            BgSprite.Height.Set(500, 0f);
            BgSprite.Top.Set(230, 0f);
            BgSprite.Left.Set(0, 0f);
            BgSprite.HAlign = .5f;
        }
        public override void OnDeactivate()
        {
            if (Redemption.Instance.IsModLoading)
                return;

            currentNPCType = 0;
            BgSprite.Left.Set(0, 0f);
            BgSprite.RemoveAllChildren();
        }
        public override void OnActivate()
        {
            if (Redemption.Instance.IsModLoading)
                return;

            bool talkWithType = Main.npc[Main.LocalPlayer.talkNPC].type == AppendedNPCType;
            if (talkWithType && currentNPCType != AppendedNPCType)
            {
                BgSprite.Left.Set(0, 0f);
                BgSprite.RemoveAllChildren();
                if (AppendedNPCType == NPCType<ForestNymph_Friendly>())
                {
                    Color bgColor = new Color(27, 63, 42) * 0.7f;
                    AppendPanel(0, ItemID.HerbBag, ItemType<ForestCore>(), c: bgColor);
                    AppendPanel(1, ItemType<AnglonicMysticBlossom>(), ItemType<ForestNymphsSickle>(), c: bgColor);
                    AppendPanel(2, ItemID.JungleRose, ItemID.NaturesGift, c: bgColor);
                    AppendPanel(3, ItemID.NaturesGift, ItemID.JungleRose, c: bgColor);
                    AppendPanel(4, ItemID.Fireblossom, ItemID.ObsidianRose, 10, c: bgColor);
                    AppendPanel(5, ItemID.Moonglow, ItemType<ErleasFlower>(), 10, c: bgColor);
                    AppendPanel(6, ItemID.Blinkroot, ItemID.MetalDetector, 10, c: bgColor);
                    AppendPanel(7, ItemType<LostSoul>(), ItemID.HerbBag, 8, c: bgColor);
                }
                else if (AppendedNPCType == NPCType<TreebarkDryad>() || AppendedNPCType == NPCType<TreebarkDryad_Savanna>())
                {
                    AppendPanel(0, ItemID.TealMushroom, ItemID.HermesBoots);
                    AppendPanel(1, ItemID.GreenMushroom, ItemID.HermesBoots);
                    AppendPanel(2, ItemID.SkyBlueFlower, ItemID.CloudinaBottle);
                    AppendPanel(3, ItemID.OrangeBloodroot, ItemID.BandofRegeneration);
                    AppendPanel(4, ItemID.LimeKelp, ItemID.WaterWalkingBoots);
                    AppendPanel(5, ItemID.PinkPricklyPear, ItemID.ShoeSpikes);
                    AppendPanel(6, ItemType<PlantMatter>(), ItemID.CordageGuide, 8);
                }
                else if (AppendedNPCType == NPCType<Calavia_NPC>())
                {
                    AppendPanel(0, ItemType<Zweihander>(), ItemType<BladeOfTheMountain>());
                    AppendPanel(1, ItemType<ElderWoodCrossbow>(), ItemType<PureIronCrossbow>());
                    AppendPanel(2, ItemType<Mistfall>(), ItemType<Icefall>());
                }
                else if (AppendedNPCType == NPCType<TemplarSmith>())
                {
                    AppendPanel(0, ItemType<HikariteAlloy>(), ItemType<HikariteHelmet>(), 12);
                    AppendPanel(1, ItemType<HikariteAlloy>(), ItemType<HikariteBreastplate>(), 24);
                    AppendPanel(2, ItemType<HikariteAlloy>(), ItemType<HikariteGreaves>(), 18);
                    AppendPanel(3, ItemType<HikariteAlloy>(), ItemType<BladeOfDawn>(), 16);
                    AppendPanel(4, ItemType<HikariteAlloy>(), ItemType<Lightstrike>(), 12);
                    AppendPanel(5, ItemType<HikariteAlloy>(), ItemType<HeavenlyTouch>(), 12);
                    AppendPanel(6, ItemType<HikariteAlloy>(), ItemType<FeatherOfLight>(), 10);
                    AppendPanel(7, ItemType<HikariteAlloy>(), ItemType<ChampionsHerald>(), 16);
                    AppendPanel(8, ItemType<HikariteAlloy>(), ItemType<HikariteDagger>(), 10);
                    AppendPanel(9, ItemType<HikariteAlloy>(), ItemType<HikariteSpiritWeapon>(), 14);
                    AppendPanel(10, ItemType<HikariteAlloy>(), ItemType<HikaritePickaxe>(), 18);
                }
                else if (AppendedNPCType == NPCType<HollowfireSmith>())
                {
                    Color bgColor = new Color(33, 9, 0) * 0.7f;
                    Color borderColor = new(68, 68, 68);
                    AppendPanel2(0, ItemType<RuneChip>(), ItemType<UnrefinedShinkite>(), ItemType<Shinkite>(), 100, 30, 10, c: bgColor, c2: borderColor);
                    AppendPanel(2, ItemType<Shinkite>(), ItemType<ShinkiteHelmet>(), 12, c: bgColor, c2: borderColor);
                    AppendPanel(3, ItemType<Shinkite>(), ItemType<ShinkiteChestplate>(), 24, c: bgColor, c2: borderColor);
                    AppendPanel(4, ItemType<Shinkite>(), ItemType<ShinkiteLeggings>(), 18, c: bgColor, c2: borderColor);
                    AppendPanel(5, ItemType<Shinkite>(), ItemType<TormentorsMaul>(), 16, c: bgColor, c2: borderColor);
                    AppendPanel(6, ItemType<Shinkite>(), ItemType<WickedGrimoire>(), 12, c: bgColor, c2: borderColor);
                    AppendPanel(7, ItemType<Shinkite>(), ItemType<CinderShiv>(), 10, c: bgColor, c2: borderColor);
                    AppendPanel(8, ItemType<Shinkite>(), ItemType<CinderGazerStaff>(), 16, c: bgColor, c2: borderColor);
                    AppendPanel(9, ItemType<Shinkite>(), ItemType<GuiltyGutter>(), 10, c: bgColor, c2: borderColor);
                    AppendPanel(10, ItemType<Shinkite>(), ItemType<HauntedSkull>(), 14, c: bgColor, c2: borderColor);
                    AppendPanel(11, ItemType<Shinkite>(), ItemType<ShinkitePickaxe>(), 18, c: bgColor, c2: borderColor);
                }
                else if (AppendedNPCType == NPCType<ShadyDemon>() || AppendedNPCType == NPCType<DemonDealer>())
                {
                    if (AppendedNPCType == NPCType<DemonDealer>())
                    {
                        BgSprite.Left.Set(-100, 0f);
                    }

                    Color bgColor = new Color(33, 9, 0) * 0.7f;
                    Color borderColor = new(68, 68, 68);
                    AppendPanel(0, ItemType<RuneChip>(), ItemID.SilverCoin, 1, 10, c: bgColor, c2: borderColor);
                    AppendPanel(1, ItemType<RuneChip>(), ItemID.SilverCoin, 5, 50, c: bgColor, c2: borderColor);
                    AppendPanel(2, ItemType<RuneChip>(), ItemID.GoldCoin, 10, c: bgColor, c2: borderColor);
                    AppendPanel(3, ItemType<RuneChip>(), ItemID.GoldCoin, 100, 10, c: bgColor, c2: borderColor);
                    AppendPanel(4, ItemType<RuneChip>(), ItemID.GoldCoin, 500, 50, c: bgColor, c2: borderColor);
                    AppendPanel(5, ItemType<RuneChip>(), ItemID.PlatinumCoin, 1000, c: bgColor, c2: borderColor);
                }
                else if (AppendedNPCType == NPCType<BalvathBouncer>() || AppendedNPCType == NPCType<Skivix_Sitting>())
                {
                    Color bgColor = new Color(33, 9, 0) * 0.7f;
                    Color borderColor = new(68, 68, 68);
                    AppendPanel(0, ItemType<CasinoCoupon>(), ItemType<SlotSword>(), 5, 1, c: bgColor, c2: borderColor);
                    AppendPanel(1, ItemType<CasinoCoupon>(), ItemType<SuperZap>(), 5, 1, c: bgColor, c2: borderColor);
                    AppendPanel(2, ItemType<CasinoCoupon>(), ItemType<SunderMaracas>(), 5, 1, c: bgColor, c2: borderColor);
                    AppendPanel(3, ItemType<CasinoCoupon>(), ItemType<ChipLauncher>(), 5, 1, c: bgColor, c2: borderColor);
                    AppendPanel(4, ItemType<CasinoCoupon>(), ItemType<LuckyTalisman>(), 10, 1, c: bgColor, c2: borderColor);
                }
                Append(BgSprite);
                BgSprite.Recalculate();
                BgSprite.RecalculateChildren();
                currentNPCType = AppendedNPCType;
            }
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (Main.LocalPlayer.talkNPC == -1)
            {
                UISystem.SetInactive<TradeUI>();
                return;
            }
            bool talkWithType = Main.npc[Main.LocalPlayer.talkNPC].type == AppendedNPCType;
            if (!Main.LocalPlayer.releaseInventory || !talkWithType || RedeGlobalButton.talkActive)
                UISystem.SetInactive<TradeUI>();
        }
        private void AppendPanel(int padding, int inputItem, int outputItem, int inputStack = 1, int outputStack = 1, Color? c = null, Color? c2 = null)
        {
            BgSprite.Append(new TradePanelUI(new Item(inputItem, inputStack), new Item(outputItem, outputStack), inputStack, outputStack, AppendedNPCType, c, c2) { Top = new StyleDimension(padding * 36, 0), Left = new StyleDimension(0, 0) });
        }
        private void AppendPanel2(int padding, int inputItem1, int inputItem2, int outputItem, int inputStack1 = 1, int inputStack2 = 1, int outputStack = 1, Color? c = null, Color? c2 = null)
        {
            BgSprite.Append(new TradePanel2UI(new Item(inputItem1, inputStack1), new Item(inputItem2, inputStack2), new Item(outputItem, outputStack), inputStack1, inputStack2, outputStack, AppendedNPCType, c, c2) { Top = new StyleDimension(padding * 36, 0), Left = new StyleDimension(0, 0) });
        }

        string textCache;
        int amountOfLines;
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (textCache != Main.npcChatText)
            {
                Cache.PrepareCache(Main.npcChatText, Color.White);
                amountOfLines = Cache.AmountOfLines;
                textCache = Main.npcChatText;
            }

            float y = 230f + (amountOfLines * 30);

            if (BgSprite.Top.Pixels != y)
            {
                BgSprite.Top.Pixels = y;
                BgSprite.Recalculate();
            }

            base.Draw(spriteBatch);
        }
    }
}