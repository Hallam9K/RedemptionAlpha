using Microsoft.Xna.Framework.Graphics;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Items;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Lore;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.MusicBoxes;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Tools.PostML;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Summons;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bastion.ObsidianWatcher;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Bosses.Gigapora;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Bosses.PatientZero;
using Redemption.NPCs.Bosses.SeedOfInfection;
using Redemption.NPCs.Bosses.Thorn;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.FowlMorning;
using Redemption.NPCs.HM;
using Redemption.NPCs.Kingdom.Alrok;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Redemption.NPCs.Kingdom.ChurchAutomaton;
using Redemption.NPCs.Lab;
using Redemption.NPCs.Lab.Behemoth;
using Redemption.NPCs.Lab.Blisterface;
using Redemption.NPCs.Lab.Janitor;
using Redemption.NPCs.Lab.MACE;
using Redemption.NPCs.Lab.Volt;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.NPCs.Minibosses.EaglecrestGolem;
using Redemption.NPCs.Minibosses.FowlEmperor;
using Redemption.NPCs.Minibosses.SkullDigger;
using Redemption.NPCs.PreHM;
using Redemption.NPCs.Soulless.VV;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.CrossMod
{
    internal class WeakReferences
    {
        public static List<int> FargosInstas = new();
        public static void PerformModSupport()
        {
            Redemption mod = Redemption.Instance;
            ModLoader.TryGetMod("Wikithis", out Mod wikithis);
            if (wikithis != null && !Main.dedServ)
                wikithis.Call("AddModURL", mod, "https://modofredemption.wiki.gg/wiki/{}");

            PerformBossChecklistSupport();
            PerformFargosSupport();
            PerformMusicDisplaySupport();

            if (ModLoader.TryGetMod("Fargowiltas", out var fargo))
            {
                if (fargo.TryFind("AutoHouse", out ModItem AutoHouse)) FargosInstas.Add(AutoHouse.Type);
                if (fargo.TryFind("CityBuster", out ModItem CityBuster)) FargosInstas.Add(CityBuster.Type);
                if (fargo.TryFind("DoubleObsidianInstabridge", out ModItem DoubleObsidianInstabridge)) FargosInstas.Add(DoubleObsidianInstabridge.Type);
                if (fargo.TryFind("HalfInstavator", out ModItem HalfInstavator)) FargosInstas.Add(HalfInstavator.Type);
                if (fargo.TryFind("InstaBridge", out ModItem InstaBridge)) FargosInstas.Add(InstaBridge.Type);
                if (fargo.TryFind("InstaPond", out ModItem InstaPond)) FargosInstas.Add(InstaPond.Type);
                if (fargo.TryFind("InstaTrack", out ModItem InstaTrack)) FargosInstas.Add(InstaTrack.Type);
                if (fargo.TryFind("Instavator", out ModItem Instavator)) FargosInstas.Add(Instavator.Type);
                if (fargo.TryFind("ObsidianInstaBridge", out ModItem ObsidianInstaBridge)) FargosInstas.Add(ObsidianInstaBridge.Type);
            }
            if (ModLoader.TryGetMod("RecipeBrowser", out Mod browser))
            {
                browser.Call("AddItemCategory", "Ritualist", "Weapons", TextureAssets.Item[ItemType<WornDagger>()], new Predicate<Item>(x => x.CountsAsClass(GetInstance<RitualistClass>())));
            }
            if (ModLoader.TryGetMod("ColoredDamageTypes", out Mod coloreddamagetypes))
            {
                coloreddamagetypes.Call("AddDamageType", GetInstance<RitualistClass>(), new Color(252, 94, 2), new Color(252, 94, 2), new Color(252, 5, 95));
                coloreddamagetypes.Call("AddDamageType", GetInstance<RitualistDaggerClass>(), new Color(252, 94, 2), new Color(252, 94, 2), new Color(252, 5, 95));
                coloreddamagetypes.Call("AddDamageType", GetInstance<HikaritePickaxeClass>(), new Color(254, 121, 2), new Color(254, 121, 2), new Color(253, 62, 3));
            }
            if (CrossMod.TooltipIcon.Enabled)
            {
                CrossMod.TooltipIcon.Instance.Call("AddNormalIcon", "Redemption", "SpiritScale", CommonTextures.RitExtractScale);
                CrossMod.TooltipIcon.Instance.Call("AddNormalIcon", "Redemption", "MaxLife", CommonTextures.HealthIcon);
                CrossMod.TooltipIcon.Instance.Call("AddNormalIcon", "Redemption", "Defense", CommonTextures.DefenseIcon);
                CrossMod.TooltipIcon.Instance.Call("AddDamageClassIcon", GetInstance<RitualistClass>(), CommonTextures.RitSpiritDamage, null, null, null);
                CrossMod.TooltipIcon.Instance.Call("AddDamageClassIcon", GetInstance<RitualistDaggerClass>(), CommonTextures.RitDamage, null, null, null);
            }
        }
        private static void PerformBossChecklistSupport()
        {
            Redemption mod = Redemption.Instance;
            if (ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
            {
                #region Fowl Emperor
                bossChecklist.Call("LogMiniBoss", mod, nameof(FowlEmperor), 0.1f, () => RedeBossDowned.downedFowlEmperor, NPCType<FowlEmperor>(),
                    new Dictionary<string, object>()
                    {
                        ["spawnItems"] = ItemType<EggCrown>(),
                        ["collectibles"] = new List<int>
                        {
                            ItemType<FowlEmperorRelic>(),
                            ItemType<EggPet>(),
                            ItemType<FowlEmperorTrophy>(),
                            ItemType<FowlCrown>(),
                            ItemType<FowlEmperorBox>()
                        },
                        ["availability"] = () => RedeBossDowned.downedFowlEmperor,
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/FowlEmperor").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        }
                    });
                #endregion

                #region Fowl Morning
                bossChecklist.Call("LogEvent", mod, "FowlMorning", 0.11f, () => RedeBossDowned.downedFowlMorning, new List<int>()
                    {
                        NPCType<ChickenScratcher>(),
                        NPCType<ChickenBomber>(),
                        NPCType<RoosterBooster>(),
                        NPCType<Haymaker>(),
                        NPCType<HeadlessChicken>(),
                        NPCType<Cockatrice>(),
                        NPCType<Basan>()
                    }, new Dictionary<string, object>()
                    {
                        ["spawnItems"] = ItemType<FowlWarHorn>(),
                        ["collectibles"] = new List<int>
                        {
                            ItemType<CockatriceRelic>(),
                            ItemType<FowlFeather>(),
                            ItemType<CockatriceTrophy>(),
                            ItemType<BasanRelic>(),
                            ItemType<SpicyDrumstick>(),
                            ItemType<BasanTrophy>(),
                            ItemType<FowlMorningBox>()
                        },
                        ["availability"] = () => RedeBossDowned.downedFowlEmperor,
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/FowlMorning").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        },
                        ["overrideHeadTextures"] = "Redemption/Gores/Boss/FowlEmperor_Crown"
                    });
                #endregion

                #region Cockatrice
                bossChecklist.Call("LogMiniBoss", mod, nameof(Cockatrice), 0.111f, () => RedeBossDowned.downedFowlMorning, NPCType<Cockatrice>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<FowlWarHorn>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<CockatriceRelic>(),
                            ItemType<FowlFeather>(),
                            ItemType<CockatriceTrophy>(),
                            ItemType<FowlMorningBox>()
                        },
                    ["availability"] = () => RedeBossDowned.downedFowlEmperor,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Cockatrice").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Basan
                bossChecklist.Call("LogMiniBoss", mod, nameof(Basan), 0.112f, () => RedeBossDowned.downedFowlMorning, NPCType<Basan>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<FowlWarHorn>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<BasanRelic>(),
                            ItemType<SpicyDrumstick>(),
                            ItemType<BasanTrophy>(),
                            ItemType<FowlMorningBox>()
                        },
                    ["availability"] = () => RedeBossDowned.downedFowlEmperor,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Basan").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Buck
                bossChecklist.Call("LogMiniBoss", mod, nameof(Buck), 0.12f, () => RedeBossDowned.downedBuck, NPCType<Buck_DHN>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                        {
                            ItemType<BuckFigurine>()
                        },
                    ["availability"] = () => RedeBossDowned.downedBuck,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Buck").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Thorn
                bossChecklist.Call("LogBoss", mod, nameof(Thorn), 1.5f, () => RedeBossDowned.downedThorn, NPCType<Thorn>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<HeartOfThorns>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<ThornRelic>(),
                            ItemType<BouquetOfThorns>(),
                            ItemType<ThornTrophy>(),
                            ItemType<ThornMask>(),
                            ItemType<ThornBox>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Thorn").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Erhan
                bossChecklist.Call("LogBoss", mod, nameof(PalebatImp), 1.9f, () => RedeBossDowned.downedErhan || RedeBossDowned.erhanDeath > 0, NPCType<PalebatImp>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<DemonScroll>(),
                    ["availability"] = () => RedeBossDowned.erhanDeath == 0 || RedeBossDowned.erhanDeath == 1,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/PalebatImp").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    },
                    ["overrideHeadTextures"] = "Redemption/Items/HintIcon",
                    ["displayName"] = Language.GetText("Mods.Redemption.NPCs.PalebatImp.DisplayName")
                });

                bossChecklist.Call("LogBoss", mod, nameof(Erhan), 1.9f, () => RedeBossDowned.downedErhan, NPCType<Erhan>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<DemonScroll>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<ErhanRelic>(),
                            ItemType<DevilsAdvocate>(),
                            ItemType<ErhanTrophy>(),
                            ItemType<ErhanHelmet>(),
                            ItemType<ErhanBox>(),
                        },
                    ["availability"] = () => RedeBossDowned.erhanDeath > 1 || RedeBossDowned.downedErhan,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Erhan").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Raveyard
                bossChecklist.Call("LogEvent", mod, "Raveyard", 1.91f, () => RedeBossDowned.downedSkeletonInvasion, new List<int>()
                    {
                        NPCType<RaveyardSkeleton>(),
                        NPCType<EpidotrianSkeleton>(),
                        NPCType<SkeletonWanderer>(),
                        NPCType<SkeletonAssassin>(),
                        NPCType<SkeletonDuelist>(),
                        NPCType<SkeletonFlagbearer>(),
                        NPCType<SkeletonNoble>(),
                        NPCType<SkeletonWarden>(),
                        NPCType<MoonflareSkeleton>(),
                        NPCType<CorpseWalkerPriest>(),
                        NPCType<JollyMadman>()
                    }, new Dictionary<string, object>()
                    {
                        ["spawnItems"] = ItemType<SpookyPopper>(),
                        ["collectibles"] = new List<int>
                        {
                            ItemType<Trumpet>(),
                            ItemType<RaveyardBox>()
                        },
                        ["availability"] = () => RedeBossDowned.downedSkeletonInvasion,
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Raveyard").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        },
                        ["overrideHeadTextures"] = "Redemption/Items/Armor/Vanity/EpidotrianSkull"
                    });
                #endregion

                #region The Keeper
                bossChecklist.Call("LogBoss", mod, nameof(Keeper), 2.4f, () => RedeBossDowned.downedKeeper, NPCType<Keeper>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<WeddingRing>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<KeeperRelic>(),
                            ItemType<OcciesCollar>(),
                            ItemType<KeeperTrophy>(),
                            ItemType<KeepersVeil>(),
                            ItemType<KeeperBox>(),
                            ItemType<KeepersCirclet>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Keeper").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Skull Digger
                bossChecklist.Call("LogMiniBoss", mod, nameof(SkullDigger), 2.41f, () => RedeBossDowned.downedSkullDigger, NPCType<SkullDigger>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<SorrowfulEssence>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<SkullDiggerMask>(),
                            ItemType<AbandonedTeddy>(),
                            ItemType<SkullDiggerBox>()
                        },
                    ["availability"] = () => RedeBossDowned.downedKeeper,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/SkullDigger").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Eaglecrest Golem
                bossChecklist.Call("LogMiniBoss", mod, nameof(EaglecrestGolem), 3.48f, () => RedeBossDowned.downedEaglecrestGolem, NPCType<EaglecrestGolem>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<EaglecrestSpelltome>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<EaglecrestGolemRelic>(),
                            ItemType<StonePuppet>(),
                            ItemType<EaglecrestGolemTrophy>(),
                            ItemType<EaglecrestHead>(),
                            ItemType<ForestBossBox>(),
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/EaglecrestGolem").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Seed of Infection
                bossChecklist.Call("LogBoss", mod, nameof(SoI), 3.6f, () => RedeBossDowned.downedSeed, NPCType<SoI>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<AnomalyDetector>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<SoIRelic>(),
                            ItemType<CuddlyTeratoma>(),
                            ItemType<SoITrophy>(),
                            ItemType<InfectedMask>(),
                            ItemType<SoIBox>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/SeedOfInfection").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Obsidian Watcher
                bossChecklist.Call("LogMiniBoss", mod, nameof(ObsidianWatcher), 5.1f, () => RedeBossDowned.downedObsidianWatcher, NPCType<ObsidianWatcher>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                        {
                            ItemType<ObsidianWatcherRelic>(),
                            ItemType<RoseOfTheWatchers>(),
                            ItemType<ObsidianWatcherTrophy>(),
                            ItemType<ObsidianWatcherMask>(),
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/ObsidianWatcher").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Calavia
                bossChecklist.Call("LogMiniBoss", mod, nameof(Calavia), 5.2f, () => RedeBossDowned.downedCalavia || RedeQuest.calaviaVar >= 3, NPCType<Calavia>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                        {
                            ItemType<CalaviaRelic>(),
                            ItemType<KyrethasLock>(),
                            ItemType<ChiefWarriorsHelmet>(),
                            ItemType<ForestBossBox>()
                        },
                    ["availability"] = () => NPC.downedBoss3,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Calavia").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Spirit Zealot
                bossChecklist.Call("LogMiniBoss", mod, nameof(SpiritZealot), 7.04f, () => RedeQuest.spiritZealotVar >= 3, NPCType<SpiritZealot>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<ElderKey>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<SpiritZealotFigurine>()
                        },
                    ["availability"] = () => RedeQuest.spiritZealotVar > 0 || RedeWorld.GetAlignment() >= 0,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/SpiritZealot").Value;
                        Texture2D flareTex = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        Vector2 centered2 = new(rect.X + (rect.Width / 2) - (flareTex.Width / 2), rect.Y + (rect.Height / 2) - (flareTex.Height / 2));
                        sb.Draw(flareTex, centered2, new(195, 231, 231));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Demon Spirit
                bossChecklist.Call("LogMiniBoss", mod, nameof(DemonSpirit), 7.05f, () => RedeQuest.demonSpiritVar >= 3, NPCType<DemonSpirit>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<DeadRinger>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<DemonSpiritFigurine>()
                        },
                    ["availability"] = () => RedeQuest.demonSpiritVar > 0 || RedeWorld.GetAlignment() < 0,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/DemonSpirit").Value;
                        Texture2D flareTex = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        Vector2 centered2 = new(rect.X + (rect.Width / 2) - (flareTex.Width / 2), rect.Y + (rect.Height / 2) - (flareTex.Height / 2));
                        sb.Draw(flareTex, centered2, Color.Orange);
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region The Abandoned Lab
                bossChecklist.Call("LogEvent", mod, "AbandonedLaboratory", 11.1f, () => RedeBossDowned.downedBlisterface, new List<int>()
                    {
                        NPCType<OozeBlob>(),
                        NPCType<BlisteredScientist>(),
                        NPCType<OozingScientist>(),
                        NPCType<BloatedScientist>(),
                        NPCType<JanitorBot>(),
                        NPCType<IrradiatedBehemoth>(),
                        NPCType<Blisterface>()
                    }, new Dictionary<string, object>()
                    {
                        ["spawnItems"] = ItemType<IOLocator>(),
                        ["collectibles"] = new List<int>
                        {
                            ItemType<HazmatSuit2>(),
                            ItemType<FloppyDisk1>(),
                            ItemType<FloppyDisk2>(),
                            ItemType<FloppyDisk2_1>(),
                            ItemType<FloppyDisk3>(),
                            ItemType<FloppyDisk3_1>(),
                            ItemType<LabMusicBox>(),
                            ItemType<LabBossMusicBox>(),
                        },
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Lab").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        },
                        ["overrideHeadTextures"] = "Redemption/Textures/Bestiary/TeochromeIcon"
                    });
                #endregion

                #region King Slayer III
                bossChecklist.Call("LogBoss", mod, nameof(KS3), 11.999f, () => RedeBossDowned.downedSlayer, NPCType<KS3>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<CyberTech>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<KS3Relic>(),
                            ItemType<SlayerProjector>(),
                            ItemType<KS3Trophy>(),
                            ItemType<KingSlayerMask>(),
                            ItemType<KSBox>(),
                            ItemType<SlayerMedal>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/KingSlayer").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Omega Cleaver
                bossChecklist.Call("LogBoss", mod, nameof(OmegaCleaver), 12.5f, () => RedeBossDowned.downedOmega1, NPCType<OmegaCleaver>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<OmegaTransmitter>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<CleaverRelic>(),
                            ItemType<OmegaCleaverTrophy>(),
                            ItemType<OmegaBox>(),
                            ItemType<SwordRemote>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/OmegaCleaver").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Omega Gigapora
                bossChecklist.Call("LogBoss", mod, nameof(Gigapora), 14f, () => RedeBossDowned.downedOmega2, NPCType<Gigapora>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<OmegaTransmitter>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<GigaporaRelic>(),
                            ItemType<PowerDrill>(),
                            ItemType<OmegaGigaporaTrophy>(),
                            ItemType<OmegaBox>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/OmegaGigapora").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Omega Obliterator
                bossChecklist.Call("LogBoss", mod, nameof(OO), 18.1f, () => RedeBossDowned.downedOmega3, NPCType<OO>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<OmegaTransmitter>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<ToasterPet>(),
                            ItemType<OORelic>(),
                            ItemType<OmegaObliteratorTrophy>(),
                            ItemType<OmegaBox2>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/OmegaObliterator").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Patient Zero
                bossChecklist.Call("LogEvent", mod, "AbandonedLaboratory2", 18.05f, () => RedeBossDowned.downedMACE, new List<int>()
                {
                    NPCType<ProtectorVolt>(),
                    NPCType<MACEProject>()
                }, new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<Keycard>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<NanoPickaxe>(),
                            ItemType<Electronade>(),
                            ItemType<FloppyDisk5>(),
                            ItemType<FloppyDisk5_1>(),
                            ItemType<FloppyDisk5_2>(),
                            ItemType<FloppyDisk5_3>(),
                            ItemType<FloppyDisk6>(),
                            ItemType<FloppyDisk6_1>(),
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Lab2").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    },
                    ["overrideHeadTextures"] = "Redemption/Textures/Bestiary/TeochromeIcon"
                });

                bossChecklist.Call("LogBoss", mod, nameof(PZ), 19.1f, () => RedeBossDowned.downedPZ, NPCType<PZ>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<Keycard>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<PZRelic>(),
                            ItemType<Xenoemia>(),
                            ItemType<PZTrophy>(),
                            ItemType<PZMask>(),
                            ItemType<FloppyDisk7>(),
                            ItemType<FloppyDisk7_1>(),
                            ItemType<PZMusicBox>()
                        },
                    ["availability"] = () => RedeBossDowned.downedMACE,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/PatientZero").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered - new Vector2(0, 20), color);
                    }
                });
                #endregion

                #region VV
                bossChecklist.Call("LogMiniBoss", mod, nameof(VoidVentriloquist), 19.4f, () => RedeBossDowned.downedVV, new List<int>
                    {
                        NPCType<VoidVentriloquist>()
                    }, new Dictionary<string, object>()
                    {
                        ["collectibles"] = new List<int>
                        {
                            ItemType<VVRelic>(),
                            ItemType<KingPuppetFigurine>(),
                            ItemType<PuppeteerGlove>(),
                            ItemType<VentriloquistTrophy>(),
                            //ItemType<WardenMask>(),
                            ItemType<VVBox>(),
                        },
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/VV").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        }
                    });
                #endregion

                #region The Warden
                bossChecklist.Call("LogBoss", mod, nameof(Warden), 19.5f, () => RedeBossDowned.downedWarden, new List<int>
                    {
                        NPCType<Warden>(),
                        NPCType<Warden_Fake>()
                    }, new Dictionary<string, object>()
                    {
                        ["collectibles"] = new List<int>
                        {
                            ItemType<WardenRelic>(),
                            ItemType<BlackBouquet>(),
                            ItemType<WardenTrophy>(),
                            ItemType<WardenMask>(),
                            ItemType<WardenBox>(),
                            ItemType<WardenBox2>()
                        },
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Warden").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        }
                    });
                #endregion

                #region Soulless Keeper
                bossChecklist.Call("LogMiniBoss", mod, "SoullessKeeper", 19.6f, () => RedeBossDowned.downedKeeperSoulless || RedeBossDowned.wardenSaved, new List<int> { NPCType<Keeper_Soulless>() }, new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<WeddingRing>(),
                    ["collectibles"] = new List<int>
                        {
                            ItemType<SoullessKeeperBox>(),
                        },
                    ["availability"] = () => RedeQuest.shadesoulVar >= 3,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/KeeperSoulless").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Ancient Deity Duo
                bossChecklist.Call("LogBoss", mod, nameof(EaglecrestGolem2), 20f, () => RedeBossDowned.downedADD, NPCType<EaglecrestGolem2>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<GolemEye>(),
                    ["availability"] = () => RedeBossDowned.downedEaglecrestGolem && RedeBossDowned.ADDDeath == 0,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/EaglecrestGolem").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    },
                    ["overrideHeadTextures"] = "Redemption/NPCs/Minibosses/EaglecrestGolem/EaglecrestGolem_Head_Boss"
                });
                bossChecklist.Call("LogBoss", mod, "AncientDeityDuo", 20.001f, () => RedeBossDowned.downedADD, new List<int>
                    {
                        NPCType<Ukko>(),
                        NPCType<Akka>()
                    }, new Dictionary<string, object>()
                    {
                        ["spawnItems"] = ItemType<AncientSigil>(),
                        ["collectibles"] = new List<int>
                        {
                            ItemType<UkkoRelic>(),
                            ItemType<AkkaRelic>(),
                            ItemType<JyrinaMount>(),
                            ItemType<UkonKirvesTrophy>(),
                            ItemType<AkanKirvesTrophy>(),
                            ItemType<UkkoMask>(),
                            ItemType<AkkaMask>(),
                            ItemType<ForestBossBox2>(),
                        },
                        ["availability"] = () => RedeBossDowned.ADDDeath > 0,
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/UkkoAkka").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        },
                    });
                #endregion

                #region Golden Gateway
                bossChecklist.Call("LogEvent", mod, "GoldenGateway", 21f, () => RedeBossDowned.GoldenGateway, new List<int>()
                    {
                        NPCType<Warden>(),
                        NPCType<Ukko>(),
                        NPCType<Akka>(),
                        NPCType<PZ>(),
                    }, new Dictionary<string, object>()
                    {
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/GoldenGateway").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        },
                    });
                #endregion

                #region Hikarite Ambush
                bossChecklist.Call("LogEvent", mod, "HikariteAmbush", 21.5f, () => RedeQuest.eymenVar >= 9 || RedeQuest.nozaVar >= 5, new List<int>()
                    {
                        NPCType<HikariteGem>(),
                        NPCType<Balvath_DHN>(),
                        NPCType<ElderBalvath_DHN>(),
                        NPCType<HollowfireDemon>(),
                        NPCType<WarImp>(),
                        NPCType<CinderWitness>(),
                        NPCType<AnglonTemplar_DHN>(),
                    }, new Dictionary<string, object>()
                    {
                        ["availability"] = () => RedeBossDowned.GoldenGateway,
                        ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                        {
                            Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/HikariteAmbush").Value;
                            Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                            sb.Draw(texture, centered, color);
                        },
                        ["overrideHeadTextures"] = "Redemption/NPCs/Templar/HikariteGem_Head_Boss"
                    });
                #endregion

                #region Eymen
                bossChecklist.Call("LogMiniBoss", mod, nameof(Eymen), 22f, () => RedeBossDowned.downedEymen, NPCType<Eymen>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                    {
                        ItemType<EymenRelic>(),
                        ItemType<DevilsAdvocateSequel>(),
                        ItemType<EymenTrophy>(),
                        ItemType<EymenBox>(),
                    },
                    ["availability"] = () => RedeBossDowned.GoldenGateway && RedeWorld.GetAlignment() < 0,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Eymen").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Noza
                bossChecklist.Call("LogMiniBoss", mod, nameof(Noza), 22f, () => RedeBossDowned.downedNoza, NPCType<Noza>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                    {
                        ItemType<NozaRelic>(),
                        ItemType<Lavagna>(),
                        ItemType<NozaTrophy>(),
                        ItemType<NozaBox>(),
                    },
                    ["availability"] = () => RedeBossDowned.GoldenGateway && RedeWorld.GetAlignment() >= 0,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Noza").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Nebuleus
                bossChecklist.Call("LogBoss", mod, nameof(Nebuleus), 23f, () => RedeBossDowned.downedNebuleus, NPCType<Nebuleus>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<CosmicLocket>(),
                    ["collectibles"] = new List<int>
                        {
                        ItemType<NebRelic>(),
                        ItemType<GildedBonnet>(),
                        ItemType<NebuleusTrophy>(),
                        ItemType<NebuleusMask>(),
                        ItemType<NebBox>()
                        },
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.HallowBossDye);
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Neb").Value;
                        Texture2D wingTex = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Neb_Wings").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                        sb.End();
                        sb.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
                        GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
                        sb.Draw(wingTex, centered, color);
                        sb.End();
                        sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
                    }
                });
                #endregion

                #region Ancient Automaton
                bossChecklist.Call("LogMiniBoss", mod, nameof(AncientAutomaton), 24.05f, () => RedeBossDowned.downedAutomaton, NPCType<AncientAutomaton>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                    {
                        ItemType<AncientAutomatonRelic>(),
                        ItemType<ToyCog>(),
                        ItemType<AncientAutomatonTrophy>(),
                        ItemType<AutomatonMask>(),
                        ItemType<RKMinibossBox>(),
                    },
                    ["availability"] = () => RedeWorld.newbGone && RedeBossDowned.downedNebuleus,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/AncientAutomaton").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Alrok
                bossChecklist.Call("LogMiniBoss", mod, nameof(EmeraldKnight), 24.1f, () => RedeBossDowned.downedAlrok, NPCType<EmeraldKnight>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                    {
                        ItemType<AlrokRelic>(),
                        ItemType<HauntedChains>(),
                        ItemType<AlrokTrophy>(),
                        ItemType<AlrokHelmet>(),
                        ItemType<RKMinibossBox>(),
                    },
                    ["availability"] = () => RedeWorld.newbGone && RedeBossDowned.downedNebuleus,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/Alrok").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region Church Automaton
                bossChecklist.Call("LogMiniBoss", mod, nameof(ChurchAutomaton), 24.2f, () => RedeBossDowned.downedChurchAutomaton, NPCType<ChurchAutomaton>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                    {
                        ItemType<PriestAutomatonFigurine>(),
                        ItemType<RKKeepBox>(),
                    },
                    ["availability"] = () => RedeWorld.newbGone && RedeBossDowned.downedNebuleus && RedeBossDowned.downedChurchAutomaton,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/ChurchAutomaton").Value;
                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    }
                });
                #endregion

                #region The Fool
                bossChecklist.Call("LogBoss", mod, nameof(FoolBoss), 25f, () => RedeBossDowned.downedFool, NPCType<FoolBoss>(), new Dictionary<string, object>()
                {
                    ["collectibles"] = new List<int>
                        {
                        ItemType<FoolRelic>(),
                        ItemType<PocketClock>(),
                        ItemType<FoolTrophy>(),
                        ItemType<ReversedCrown>(),
                        ItemType<DylithBox1>(),
                        ItemType<DylithBox2>(),
                        ItemType<CrystalMagnolia>()
                        },
                    ["availability"] = () => (RedeWorld.newbGone && RedeBossDowned.downedNebuleus) || RedeBossDowned.downedFool,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/TheFool").Value;
                        if (RedeBossDowned.foolDeath <= 0 && !RedeBossDowned.downedFool)
                            texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/TheFool_Hidden").Value;

                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    },
                    ["overrideHeadTextures"] = "Redemption/NPCs/Bosses/Fool/FoolBoss_Head_Boss2"
                });
                #endregion

                #region Omega Slayer
                bossChecklist.Call("LogBoss", mod, nameof(OS), 26f, () => RedeBossDowned.downedOmega4, NPCType<OS>(), new Dictionary<string, object>()
                {
                    ["spawnItems"] = ItemType<OmegaTransmitter>(),
                    ["collectibles"] = new List<int>
                        {
                        ItemType<OmegaSlayerRelic>(),
                        ItemType<RagnosFigurine>(),
                        ItemType<ModdedController>(),
                        ItemType<OmegaSlayerTrophy>(),
                        ItemType<OmegaSlayerMask>(),
                        ItemType<RadianMask>(),
                        ItemType<OSBox>(),
                        ItemType<OSBox2>(),
                        ItemType<OSBox3>()
                        },
                    ["availability"] = () => RedeBossDowned.downedOmega3 || RedeBossDowned.downedNebuleus || RedeBossDowned.omega4Death > 0,
                    ["customPortrait"] = (SpriteBatch sb, Rectangle rect, Color color) =>
                    {
                        Texture2D texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/OmegaSlayer").Value;
                        if (RedeBossDowned.omega4Death <= 0 && !RedeBossDowned.downedOmega4)
                            texture = Request<Texture2D>("Redemption/CrossMod/BossChecklist/OmegaSlayer_Hidden").Value;

                        Vector2 centered = new(rect.X + (rect.Width / 2) - (texture.Width / 2), rect.Y + (rect.Height / 2) - (texture.Height / 2));
                        sb.Draw(texture, centered, color);
                    },
                });
                #endregion

                /*KingSlime = 1f;
                EyeOfCthulhu = 2f;
                EaterOfWorlds = 3f; // and Brain of Cthulhu
                QueenBee = 4f;
                Skeletron = 5f;
                DeerClops = 6f;
                WallOfFlesh = 7f;
                QueenSlime = 8f;
                TheTwins = 9f;
                TheDestroyer = 10f;
                SkeletronPrime = 11f;
                Plantera = 12f;
                Golem = 13f;
                Betsy = 14f;
                EmpressOfLight = 15f;
                DukeFishron = 16f;
                LunaticCultist = 17f;
                Moonlord = 18f;*/
            }
        }
        private static void PerformFargosSupport()
        {
            if (ModLoader.TryGetMod("Fargowiltas", out Mod fargos))
            {
                fargos.Call("AddSummon", 0.1f, "Redemption", "EggCrown", () => RedeBossDowned.downedFowlEmperor, Item.buyPrice(0, 4));
                fargos.Call("AddSummon", 1.5f, "Redemption", "HeartOfThorns", () => RedeBossDowned.downedThorn, Item.buyPrice(0, 6));
                fargos.Call("AddSummon", 1.9f, "Redemption", "DemonScroll", () => RedeBossDowned.downedErhan, Item.buyPrice(0, 6));
                fargos.Call("AddSummon", 2.4f, "Redemption", "WeddingRing", () => RedeBossDowned.downedKeeper, Item.buyPrice(0, 8));
                fargos.Call("AddSummon", 2.41f, "Redemption", "SorrowfulEssence", () => RedeBossDowned.downedSkullDigger, Item.buyPrice(0, 4));
                fargos.Call("AddSummon", 3.48f, "Redemption", "AnomalyDetector", () => RedeBossDowned.downedSeed, Item.buyPrice(0, 10));
                fargos.Call("AddSummon", 11.1f, "Redemption", "LabHologramDevice", () => RedeBossDowned.downedBehemoth, Item.buyPrice(0, 20));
                fargos.Call("AddSummon", 11.999f, "Redemption", "CyberTech", () => RedeBossDowned.downedSlayer, Item.buyPrice(0, 40));
                fargos.Call("AddSummon", 12.5f, "Redemption", "OmegaTransmitter", () => RedeBossDowned.downedOmega1 || RedeBossDowned.downedOmega2 || RedeBossDowned.downedOmega3, Item.buyPrice(0, 60));
                fargos.Call("AddSummon", 20f, "Redemption", "AncientSigil", () => RedeBossDowned.downedADD, Item.buyPrice(4));
                fargos.Call("AddSummon", 21f, "Redemption", "CosmicLocket", () => RedeBossDowned.downedNebuleus, Item.buyPrice(10));

                fargos.Call("AddEventSummon", 1f, "Redemption", "FowlWarHorn", () => RedeBossDowned.downedFowlMorning, Item.buyPrice(0, 4, 50));
            }
        }
        private static void PerformMusicDisplaySupport()
        {
            Redemption mod = Redemption.Instance;
            if (!ModLoader.TryGetMod("MusicDisplay", out Mod display))
                return;

            void AddMusic(string path, string name, string author = "musicman") => display.Call("AddMusic", (short)MusicLoader.GetMusicSlot(mod, path), name, "by " + author, "Mod of Redemption");

            AddMusic("Sounds/Music/BossErhan", "Holy Inquisition (Erhan Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/BossEymen", "Divine Retribution (Eymen Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/BossForest1", "Dramatic4 (Epidotran Opponent Theme)", "Peritune");
            AddMusic("Sounds/Music/BossUkko", "Nature's Wrath (Ancient Deity Duo Theme)", "Yuri O");
            AddMusic("Sounds/Music/BossFool1", "Forgotten Gold (The Fool Theme)", "musicman");
            AddMusic("Sounds/Music/BossFool2", "Heart of Epidotra (Dylith Theme)", "musicman");
            AddMusic("Sounds/Music/BossNoza", "Cage Match (Noza Theme)", "Yuri O");
            AddMusic("Sounds/Music/BossSoulless", "Crushing Emptiness (The Warden Theme)", "TYESKI");
            AddMusic("Sounds/Music/BossSoulless2", "UNMASKED (The Warden Theme 2)", "TYESKI");
            AddMusic("Sounds/Music/BossVV", "Strings Attached (Void Ventriloquist Theme)", "musicman");
            AddMusic("Sounds/Music/FowlMorning", "Dawn of the Coop (Fowl Morning Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/HallofHeroes", "Ode to Legends (Hall of Heroes Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/BossKeeper", "Haunting Loneliness (The Keeper Theme)", "SpectralAves");
            AddMusic("Sounds/Music/TitaniumWill", "Titanium Will (King Slayer III Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/BeyondSteel", "Beyond Steel (King Slayer III Overclock Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/LabBossMusic", "Safety Violation (Abandoned Lab Minibosses Theme)", "inSignia");
            AddMusic("Sounds/Music/LabBossMusicIB", "Safety Violation (Abandoned Lab Minibosses Theme)", "inSignia");
            AddMusic("Sounds/Music/LabBossMusicMP", "Safety Violation (Abandoned Lab Minibosses Theme)", "inSignia");
            AddMusic("Sounds/Music/LabMusic", "Facility of Contagion (Abandoned Lab Theme)", "inSignia");
            AddMusic("Sounds/Music/BossStarGod1", "Interstellar Isolation (Nebuleus Theme)", "musicman");
            AddMusic("Sounds/Music/BossStarGod2", "Hypernova (Nebuleus' Final Form Theme)", "musicman");
            AddMusic("Sounds/Music/BossOmega1", "Armageddon Interface (Omega Prototypes Theme)", "musicman");
            AddMusic("Sounds/Music/BossOmega2", "HAILFIRE (Omega Obliterator Theme)", "TYESKI");
            AddMusic("Sounds/Music/BossOmegaFinal", "Betrayal of Steel (Omega Slayer Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/BossOmegaFinal2", "Rusted Heart (Omega Slayer Theme 2)", "MaestroVGM");
            AddMusic("Sounds/Music/BossOmegaFinal3B", "The New Man (Omega Slayer..? Theme)", "TYESKI");
            AddMusic("Sounds/Music/LabBossMusic2", "Xenostate (Patient Zero Theme)", "TYESKI");
            AddMusic("Sounds/Music/SlayerShipMusic", "Waiting for Slayer to Respond (Slayer's Crashed Ship Theme)", "Kweequ");
            AddMusic("Sounds/Music/BossXeno1", "Virogenesis (Seed of Infection Theme)", "musicman");
            AddMusic("Sounds/Music/SoullessCaverns2", "Soulless Caverns (Soulless Caverns Theme)", "TYESKI");
            AddMusic("Sounds/Music/Wasteland", "The Wastelands (Wasteland Theme)", "Musearys");
            AddMusic("Sounds/Music/BossFowl", "Fowl Play (Fowl Emperor Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/DusksEdge", "Dusk's Edge (Deep Space Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/BossRK", "Soul Extraction (Ruined Kingdom Miniboss Theme)", "Yuri O");
            AddMusic("Sounds/Music/Epidotra", "Epidotra (Epidotra Menu Theme)", "musicman");
            AddMusic("Sounds/Music/ImpOfDoom", "Imp of Doom (Palebat Imp Theme)", "musicman");
            AddMusic("Sounds/Music/Island", "████ (The Island Theme)", "████");
            AddMusic("Sounds/Music/OmegaOverheat", "MELTDOWN (Obliterator Overheat Theme)", "TYESKI");
            AddMusic("Sounds/Music/RuinedKingdom", "The Ruined Kingdom (Ruined Kingdom Theme)", "musicman");
            AddMusic("Sounds/Music/RuinedKingdomKeep", "Castle of Fools (Ruined Kingdom Keep Alt Theme)", "musicman");
            AddMusic("Sounds/Music/RuinedKingdomKeep2", "Tears of Ryoga (Ruined Kingdom Keep Theme)", "musicman");
            AddMusic("Sounds/Music/RuinedKingdomMines", "Deep Red (Ruined Mines Theme)", "musicman");
            AddMusic("Sounds/Music/SilentCaverns", "The Loudness of Silence (Skull Digger Theme)", "Yuri O");
            AddMusic("Sounds/Music/SoullessCaverns", "Soulless Caverns Alt (Soulless Caverns Theme)", "TYESKI");
            AddMusic("Sounds/Music/SoullessAqueduct", "ASPHYXIATION (Soulless Aqueducts Theme)", "TYESKI");
            AddMusic("Sounds/Music/SpiritRealm", "Spectral Interloper (Spirit Realm Theme)", "Yuri O");
            AddMusic("Sounds/Music/Raveyard", "Spook3 (Raveyard Theme)", "PeriTune");
            AddMusic("Sounds/Music/Warhead", "Detonation Sequence (Nuclear Countdown Theme)", "musicman");
            AddMusic("Sounds/Music/BossThorn", "Every Rose... (Thorn Theme)", "musicman");
            AddMusic("Sounds/Music/DevilsDen", "Devil's Den (Bastion Casino Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/HikariteAmbush", "Onslaught (Templar Ambush Theme)", "musicman");
            AddMusic("Sounds/Music/JukeboxMoment", "Holy Inquisition..? (Erhan Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/Octavia2", "Lost Lover's Melody (Lost Lovers Theme)", "MaestroVGM");
            AddMusic("Sounds/Music/RagnosBattle", "Mighty Cooperation (Ragnos Theme)", "boredguy9");
            AddMusic("Sounds/Music/ShadowForest1", "Last Light (Shadow Forest Theme)", "boredguy9");
            AddMusic("Sounds/Music/ShadowForestChase", "No Face to Cover (??? Theme)", "boredguy9");
            AddMusic("Sounds/Music/TemplarCamp", "Templar Camp (Templar Camp Theme)", "musicman");
        }
    }
}