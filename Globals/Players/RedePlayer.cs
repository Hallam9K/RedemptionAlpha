using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals.UI;
using Redemption.Items;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Donator.Lizzy;
using Redemption.Items.Donator.Uncon;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Furniture.Kingdom;
using Redemption.Items.Placeable.Furniture.Lab;
using Redemption.Items.Placeable.Furniture.PetrifiedWood;
using Redemption.Items.Placeable.Furniture.Shade;
using Redemption.Items.Placeable.Furniture.Silverwood;
using Redemption.Items.Quest;
using Redemption.Items.Tools.PostML;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.Tiles.Furniture.Lab;
using Redemption.Tiles.Furniture.Misc;
using Redemption.Tiles.Furniture.SlayerShip;
using Redemption.UI;
using Redemption.Walls;
using Redemption.WorldGeneration;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using static Redemption.Globals.RedeNet;

namespace Redemption.Globals.Players
{
    public class RedePlayer : ModPlayer
    {
        public bool foundHall;
        public bool foundLab;
        public bool omegaGiftGiven;
        public bool noEnemySpawns;

        public bool medKit;
        public bool blackHeart;
        public bool earthenHeart;
        public bool galaxyHeart;
        public int heartStyle;

        public bool crystalMagnolia;
        public int manaStyle;

        public bool bionicAugment;

        public bool usedHourglass;
        public bool hourglassReduce;
        public bool usedDepthBlessing;
        public bool depthBlessing;
        public bool usedTwoLoversBlessing;
        public bool twoLoversBlessing;
        public bool usedKingBlessing;
        public bool kingBlessing;
        public bool usedSpiritBanjo;
        public bool spiritBanjo;
        public bool usedCruxPack;
        public bool cruxPack;
        public bool luckyTalisman;
        public bool usedLuckyTalisman;
        public bool grandMagnet;
        public bool usedGrandMagnet;

        public int runeChipCount;
        public int runeChipCD;

        public bool elementStatsUISeen;
        public bool passiveEffectsUISeen;

        public bool InCombat;
        private int inCombatTimer;

        public float musicVolume;
        public int slayerStarRating;
        public bool contactImmune;
        public bool contactImmuneTrue;
        public bool slayerCursor;
        public Rectangle meleeHitbox;
        public int crystalGlaiveLevel;
        public int crystalGlaiveShotCount;
        public bool parryStance;
        public int parryDuration = 10;
        public bool parried;
        public bool yesChoice;
        public bool noChoice;
        public bool onHit;
        public byte nearGoldenGateway;

        public int poopenBeamTimer = 0;

        public int cruxSpiritCD = 0;
        public float cruxSpiritCDMultiplier = 1;

        public override void ResetEffects()
        {
            //Player.fullRotation = 0;

            if (contactImmune)
                contactImmuneTrue = true;
            else
                contactImmuneTrue = false;
            meleeHitbox = Rectangle.Empty;
            slayerCursor = false;
            contactImmune = false;
            parryDuration = 10;
            parried = false;
            onHit = false;
            noEnemySpawns = false;

            InCombat = false;

            cruxSpiritCDMultiplier = 1;
            if (cruxSpiritCD > 0)
                cruxSpiritCD--;

            if (nearGoldenGateway > 0)
                nearGoldenGateway--;

            if (!Player.sitting.isSitting)
            {
                poopenBeamTimer = 0;
            }
        }
        public override void Initialize()
        {
            foundHall = false;
            foundLab = false;
            omegaGiftGiven = false;
            medKit = false;
            blackHeart = false;
            earthenHeart = false;
            galaxyHeart = false;
            crystalMagnolia = false;
            usedHourglass = false;
            hourglassReduce = false;
            usedDepthBlessing = false;
            depthBlessing = false;
            usedTwoLoversBlessing = false;
            twoLoversBlessing = false;
            usedKingBlessing = false;
            kingBlessing = false;
            usedSpiritBanjo = false;
            spiritBanjo = false;
            usedCruxPack = false;
            cruxPack = false;
            usedLuckyTalisman = false;
            luckyTalisman = false;
            usedGrandMagnet = false;
            grandMagnet = false;
            elementStatsUISeen = false;
            passiveEffectsUISeen = false;
            bionicAugment = false;
            heartStyle = 0;
            manaStyle = 0;
            runeChipCount = 0;
            runeChipCD = 0;
        }

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            if (hourglassReduce)
                Player.respawnTimer /= 2;
        }
        public override void OnRespawn()
        {
            if (depthBlessing && SubworldSystem.IsActive<SoullessSub>())
                Player.statLife = Player.statLifeMax2;
        }
        public override void UpdateDead()
        {
            Player.fullRotation = 0f;
            slayerStarRating = 0;
            parried = false;
        }
        public override void PostUpdateBuffs()
        {
            if (Player.Redemption().depthBlessing)
                Player.RedemptionPlayerBuff().ElementalResistance[ElementID.Earth] += .02f;
            if (Player.Redemption().twoLoversBlessing)
                Player.RedemptionPlayerBuff().ElementalResistance[ElementID.Arcane] += .02f;
            if (Player.Redemption().kingBlessing)
                Player.RedemptionPlayerBuff().ElementalResistance[ElementID.Nature] += .02f;
        }
        public Rectangle parryHitbox;
        public void CreateParryWindow(Rectangle hitbox, ref bool active)
        {
            if (active)
            {
                parryHitbox = hitbox;
                return;
            }
            parryHitbox = Rectangle.Empty;
        }
        public override bool ImmuneTo(PlayerDeathReason damageSource, int cooldownCounter, bool dodgeable)
        {
            if ((damageSource.SourceNPCIndex >= 0 || (damageSource.SourceProjectileLocalIndex >= 0 && Main.projectile[damageSource.SourceProjectileLocalIndex].Redemption().TechnicallyMelee)) && contactImmuneTrue)
                return true;
            return base.ImmuneTo(damageSource, cooldownCounter, dodgeable);
        }
        public override void OnHurt(Terraria.Player.HurtInfo info)
        {
            onHit = true;
            inCombatTimer = 300;
        }
        public override void OnHitAnything(float x, float y, Entity victim)
        {
            inCombatTimer = 300;
        }
        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            if (Player.HasItem(ItemType<Taikasauva>()) && !Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.NoitaDeath);
            if (BasePlayer.HasArmorSet(Mod, Player, "Springlock", true) && !Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.AftonScream);
            return base.PreKill(damage, hitDirection, pvp, ref playSound, ref genGore, ref damageSource);
        }
        public override void OnEnterWorld()
        {
            if (SubworldSystem.Current != null)
                return;

            if (Player.RedemptionSubworld().useReturnSpawnPoint && Player.RedemptionSubworld().returnSpawnPoint != Point.Zero)
            {
                Player.position = Player.RedemptionSubworld().returnSpawnPoint.ToVector2() * 16;

                Player.RedemptionSubworld().returnSpawnPoint = Point.Zero;
                Player.RedemptionSubworld().useReturnSpawnPoint = false;
            }

            if (RedeConfigServer.Instance.FindNewStructureCoords)
            {
                RedeGen.LabPoint = Point16.Zero;
                RedeGen.gathicPortalPoint = Point16.Zero;
                RedeGen.HallOfHeroesPoint = Point16.Zero;
                RedeGen.newbCavePoint = Point16.Zero;
                RedeGen.slayerShipPoint = Point16.Zero;
                RedeGen.GoldenGatewayPoint = Point16.Zero;
            }
            if (RedeGen.BastionPoint.X == 0 || RedeGen.TemplarPoint.X == 0)
                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Warning1"), Colors.RarityRed);
            if (!LabSearch() || !GathPortalSearch() || !HallOfHeroesSearch() || !AnglonPortalSearch() || !ShipSearch() || !GoldenGatewaySearch())
                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Warning2"), Colors.RarityRed);

            if (RedeConfigServer.Instance.FunniAllWasteland || RedeConfigServer.Instance.FunniJanitor || RedeConfigServer.Instance.FunniSpiders || RedeConfigServer.Instance.FunniWasteland)
                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Caution"), Colors.RarityOrange);

            localNukeTimer = RedeWorld.nukeTimer;
        }
        #region Structure Search
        public static bool LabSearch()
        {
            if (RedeGen.LabPoint.X == 0)
            {
                for (int x = 20; x < Main.maxTilesX - 20; x++)
                {
                    for (int y = 20; y < Main.maxTilesY - 20; y++)
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (!tile.HasTile || tile.TileType != TileType<KariBedTile>())
                            continue;
                        RedeGen.LabPoint = new Point16(x - 142, y - 209);
                        return true;
                    }
                }
                return false;
            }
            return true;
        }
        public static bool GathPortalSearch()
        {
            if (RedeGen.gathicPortalPoint.X == 0)
            {
                for (int x = 20; x < Main.maxTilesX - 20; x++)
                {
                    for (int y = 20; y < Main.maxTilesY - 20; y++)
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (!tile.HasTile || tile.TileType != TileType<GathuramPortalTile>())
                            continue;
                        RedeGen.gathicPortalPoint = new Point16(x - 51, y - 11);
                        return true;
                    }
                }
                return false;
            }
            return true;
        }
        public static bool GoldenGatewaySearch()
        {
            if (RedeGen.GoldenGatewayPoint.X == 0)
            {
                for (int x = 20; x < Main.maxTilesX - 20; x++)
                {
                    for (int y = 20; y < 400; y++)
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (!tile.HasTile || tile.TileType != TileType<GoldenGatewayTile>())
                            continue;
                        RedeGen.GoldenGatewayPoint = new Point16(x - 69, y - 28);
                        return true;
                    }
                }
                return false;
            }
            return true;
        }
        public static bool HallOfHeroesSearch()
        {
            if (RedeGen.HallOfHeroesPoint.X == 0)
            {
                for (int x = 20; x < Main.maxTilesX - 20; x++)
                {
                    for (int y = 20; y < Main.maxTilesY - 20; y++)
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (!tile.HasTile || tile.TileType != TileType<AncientAltarTile>())
                            continue;
                        RedeGen.HallOfHeroesPoint = new Point16(x - 67, y - 48);
                        return true;
                    }
                }
                return false;
            }
            return true;
        }
        public static bool AnglonPortalSearch()
        {
            if (RedeGen.newbCavePoint.X == 0)
            {
                for (int x = 20; x < Main.maxTilesX - 20; x++)
                {
                    for (int y = 20; y < Main.maxTilesY - 20; y++)
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (!tile.HasTile || tile.TileType != TileType<AnglonPortalTile>())
                            continue;
                        RedeGen.newbCavePoint = new Point16(x - 29, y);
                        return true;
                    }
                }
                return false;
            }
            return true;
        }
        public static bool ShipSearch()
        {
            if (RedeGen.slayerShipPoint.X == 0)
            {
                for (int x = 20; x < Main.maxTilesX - 20; x++)
                {
                    for (int y = 20; y < Main.maxTilesY - 20; y++)
                    {
                        Tile tile = Framing.GetTileSafely(x, y);
                        if (!tile.HasTile || tile.TileType != TileType<SlayerChairTile>())
                            continue;
                        RedeGen.slayerShipPoint = new Point16(x - 90, y - 23);
                        return true;
                    }
                }
                return false;
            }
            return true;
        }
        #endregion
        public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
        {
            health = StatModifier.Default;
            health.Base = (medKit || blackHeart || earthenHeart ? 50 : 0) + (galaxyHeart ? 50 : 0);
            mana = StatModifier.Default;
            mana.Base = crystalMagnolia ? 100 : 0;
        }
        public override void ModifyLuck(ref float luck)
        {
            if (luckyTalisman)
                luck += 0.25f;
        }
        public override void PostUpdateMiscEffects()
        {
            if (Main.netMode != NetmodeID.Server && Player.whoAmI == Main.myPlayer)
            {
                Asset<Texture2D> emptyTex = Request<Texture2D>("Redemption/Empty");
                Asset<Texture2D> cursor0 = Request<Texture2D>("Terraria/Images/UI/Cursor_0");
                Asset<Texture2D> cursor1 = Request<Texture2D>("Terraria/Images/UI/Cursor_1");
                Asset<Texture2D> cursor11 = Request<Texture2D>("Terraria/Images/UI/Cursor_11");
                Asset<Texture2D> cursor12 = Request<Texture2D>("Terraria/Images/UI/Cursor_12");
                if (slayerCursor)
                {
                    TextureAssets.Cursors[0] = emptyTex;
                    TextureAssets.Cursors[1] = emptyTex;
                    TextureAssets.Cursors[11] = emptyTex;
                    TextureAssets.Cursors[12] = emptyTex;
                }
                else
                {
                    TextureAssets.Cursors[0] = cursor0;
                    TextureAssets.Cursors[1] = cursor1;
                    TextureAssets.Cursors[11] = cursor11;
                    TextureAssets.Cursors[12] = cursor12;
                }
            }
            if (Player.InModBiome<LabBiome>() || SubworldSystem.AnyActive<Redemption>())
            {
                Player.buffImmune[BuffID.Shimmer] = true;
            }

            if (inCombatTimer > 0)
            {
                inCombatTimer--;
                InCombat = true;
            }

            if (Main.dayTime && Main.time == 1 && runeChipCD > 0)
            {
                runeChipCD--;
                if (runeChipCD <= 0)
                {
                    runeChipCount = 0;
                    runeChipCD = 3;
                }
            }

            if (SubworldSystem.Current == null && RedeBossDowned.GoldenGateway && !RedeQuest.TemplarsLeft && Player.Hitbox.Intersects(BastionArea.GetBastionRect()))
            {
                Player.AddBuff(BuffID.NoBuilding, 10);
                Player.noBuilding = true;
            }

            UpdateFilterEffects();
            UpdateNukeCountdown();
        }

        private void UpdateFilterEffects()
        {
            if (Main.dedServ)
                return;

            if (Player.InModBiome<SoullessBiome>())
            {
                if (!Main.dedServ)
                {
                    if (!Filters.Scene["MoR:Shake"].IsActive())
                    {
                        Filters.Scene.Activate("MoR:Shake", Player.position, Array.Empty<object>());
                    }
                    Filters.Scene["MoR:Shake"].GetShader()
                        .UseIntensity((Main.LocalPlayer.RedemptionPlayerBuff().shadevision || RedeConfigClient.Instance.DisableSoullessCavernsHaze) ? 0 : 0.3f);
                }
            }

            int PalebatImpID = NPC.FindFirstNPC(NPCType<PalebatImp>());
            if (PalebatImpID >= 0)
            {
                if ((Main.npc[PalebatImpID].ModNPC as PalebatImp).shakeTimer > 0)
                {
                    if (!Filters.Scene["MoR:Shake"].IsActive())
                    {
                        Filters.Scene.Activate("MoR:Shake", Main.LocalPlayer.position);
                    }
                    Filters.Scene["MoR:Shake"].GetShader().UseIntensity((Main.npc[PalebatImpID].ModNPC as PalebatImp).shakeTimer);
                }
                else
                {
                    if (Filters.Scene["MoR:Shake"].IsActive())
                        Filters.Scene.Deactivate("MoR:Shake");
                }
            }

            if (Player.GetModPlayer<BuffPlayer>().island)
            {
                if (!Filters.Scene["MoR:Shake"].IsActive())
                    Filters.Scene.Activate("MoR:Shake", Main.LocalPlayer.position);

                Filters.Scene["MoR:Shake"].GetShader().UseIntensity(0.5f);
            }
        }

        private int localNukeTimer = 1800;
        private void UpdateNukeCountdown()
        {
            if (Main.dedServ)
                return;

            if (!RedeWorld.nukeCountdownActive)
            {
                localNukeTimer = RedeWorld.nukeTimer;
            }
            else
            {
                int nukeTimerShown = localNukeTimer / 60;
                if (localNukeTimer % 60 == 0 && localNukeTimer > 0)
                {
                    UISystem.GetState<MoRDialogueUI>().DisplayDialogue(nukeTimerShown.ToString(), 40, 8, 1, null, ((30f - nukeTimerShown) / 30f) * 2, Color.Red, Color.Black);
                }
                localNukeTimer--;
                if (localNukeTimer <= 0)
                {
                    MoonlordDeathDrama.RequestLight(1f, RedeWorld.nukeGroundZero);

                    if (Vector2.Distance(Player.Center, RedeWorld.nukeGroundZero) < 287 * 16)
                        MoonlordDeathDrama.RequestLight(1f, Player.Center);
                    else if (Vector2.Distance(Player.Center, RedeWorld.nukeGroundZero) < 287 * 2 * 16)
                        MoonlordDeathDrama.RequestLight(0.5f, Player.Center);
                    else
                        MoonlordDeathDrama.RequestLight(0.35f, Player.Center);
                }

                if (localNukeTimer <= -60)
                {
                    SoundEngine.PlaySound(CustomSounds.NukeExplosion, RedeWorld.nukeGroundZero);
                }
            }
        }


        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            bool inWater = !attempt.inLava && !attempt.inHoney;
            if (!inWater)
                return;

            if (attempt.crate && !attempt.veryrare && !attempt.legendary && attempt.rare && Main.rand.NextBool())
            {
                if (Player.InModBiome<LabBiome>() && NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)
                {
                    if (NPC.downedMoonlord)
                        itemDrop = ItemType<LabCrate2>();
                    else
                        itemDrop = ItemType<LabCrate>();
                    return;
                }
            }
            if (Player.InModBiome<WastelandPurityBiome>())
            {
                int blinky = ItemType<Blinky>();
                if (attempt.questFish == blinky && attempt.uncommon)
                {
                    itemDrop = blinky;
                    return;
                }
                if (attempt.crate && !attempt.veryrare && !attempt.legendary && attempt.rare)
                {
                    itemDrop = ItemType<PetrifiedCrate>();
                    return;
                }
                else
                {
                    WeightedRandom<int> choice = new(Main.rand);
                    if (attempt.common)
                    {
                        choice.Add(ItemID.TinCan, 1);
                        choice.Add(ItemID.FishingSeaweed, 1);
                        choice.Add(ItemID.OldShoe, 1);
                        choice.Add(ItemID.Bone, .5);
                        choice.Add(ItemType<BloatedTrout>(), 2);
                    }
                    else if (attempt.uncommon)
                    {
                        choice.Add(ItemType<ToxicGlooper>(), 1);
                        choice.Add(ItemType<HookedDaggerfish>(), 1);
                    }
                    else if (attempt.rare)
                    {
                        choice.Add(ItemType<ScrapMetal>(), 1);
                    }
                    else if (attempt.veryrare)
                    {
                        choice.Add(ItemID.AdhesiveBandage, 1);
                        choice.Add(ItemType<GasMask>(), 1);
                    }
                    else if (attempt.legendary)
                        choice.Add(ItemID.FartinaJar, 1);
                    itemDrop = choice;
                    return;
                }
            }
            if (Player.InModBiome<SoullessBiome>())
            {
                if (attempt.crate && !attempt.veryrare && !attempt.legendary && attempt.rare)
                {
                    itemDrop = ItemType<ShadestoneCrate>();
                    return;
                }
                else
                {
                    WeightedRandom<int> choice = new(Main.rand);
                    if (attempt.common)
                    {
                        choice.Add(ItemType<LurkingKetred>(), 10);
                    }
                    else if (attempt.uncommon)
                    {
                        choice.Add(ItemType<ChakrogAngler>(), 3);
                        choice.Add(ItemType<AbyssStinger>(), 3);
                    }
                    else if (attempt.rare)
                    {
                        choice.Add(ItemType<AbyssBloskus>(), 2);
                        choice.Add(ItemType<DarkStar>(), 1);
                        choice.Add(ItemType<SlumberEel>(), 1);
                    }
                    else if (attempt.veryrare || attempt.legendary)
                    {
                        choice.Add(ItemType<ArtifactFragment1>());
                        choice.Add(ItemType<ArtifactFragment2>());
                        choice.Add(ItemType<ArtifactFragment3>());
                        choice.Add(ItemType<ArtifactFragment4>());
                        choice.Add(ItemType<ArtifactFragment5>());
                        choice.Add(ItemType<ArtifactFragment6>());
                        if (RedeBossDowned.downedVV || RedeBossDowned.downedWarden)
                        {
                            choice.Add(ItemType<ShadowGlare>());
                        }
                    }
                    itemDrop = choice;
                    return;
                }
            }
            if (Player.InModBiome<RuinedKingdomBiome>())
            {
                if (attempt.crate && !attempt.veryrare && !attempt.legendary && attempt.rare)
                {
                    if (KingdomArea.PlayerInKeep(Player))
                        itemDrop = ItemType<EvergoldCrate>();
                    else
                        itemDrop = ItemType<SilverwoodCrate>();
                    return;
                }
                else
                {
                    WeightedRandom<int> choice = new(Main.rand);
                    if (attempt.common)
                    {
                        choice.Add(ItemType<SlateShell>(), 10);
                        choice.Add(ItemType<Boulderslate>(), 9);
                    }
                    else if (attempt.waterTilesCount < 300 && attempt.rare)
                    {
                        choice.Add(ItemType<BrokenSword>(), 1);
                        choice.Add(ItemType<EmptyBauble>(), 1);
                    }
                    else if (attempt.uncommon)
                    {
                        choice.Add(ItemType<StormShrimp>(), 3);
                        choice.Add(ItemType<GhostCrab>(), 3);
                    }
                    else if (attempt.rare)
                        choice.Add(ItemType<GrandMagnet>(), 6);
                    else if (attempt.veryrare)
                    {
                        choice.Add(ItemType<EvergoldenFishingRod>(), 6);
                        choice.Add(ItemType<LastLight>(), 6);
                        if (KingdomArea.timeBroken)
                            choice.Add(ItemType<SilverwoodHourglass>(), 6);
                    }
                    else if (attempt.legendary)
                        choice.Add(ItemType<EvergoldNautilus>(), 1);

                    itemDrop = choice;
                    return;
                }
            }
        }

        readonly int[] bannedTeleportWalls = new int[]
        {
            WallType<BlackHardenedSludgeWallTile>(),
            WallType<DangerTapeWallTile>(),
            WallType<HardenedSludgeWallTile>(),
            WallType<JunkMetalWall>(),
            WallType<LabPlatingWallTileUnsafe>(),
            WallType<MossyLabPlatingWallTile>(),
            WallType<MossyLabWallTile>(),
            WallType<SlayerShipPanelWallTile>(),
            WallType<VentWallTile>(),
        };
        public override bool CanBeTeleportedTo(Vector2 teleportPosition, string context)
        {
            Point16 point = teleportPosition.ToTileCoordinates16();
            Tile tile = Framing.GetTileSafely(point.X, point.Y);

            if (context == "CheckForGoodTeleportationSpot" && bannedTeleportWalls.Contains(tile.WallType))
                return false;

            return base.CanBeTeleportedTo(teleportPosition, context);
        }
        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {
            if (!mediumCoreDeath && (Player.name.Contains("Liz") || Player.name.Contains("Lizzy") || Player.name.Contains("Elizabeth")))
            {
                return new[] {
                    new Item(ItemType<LizzyCookie>())
                };
            }
            if (!mediumCoreDeath && (Player.name == "Uncon" || Player.name == "Dahlia"))
            {
                return new[] {
                    new Item(ItemType<UnconHead>()),
                    new Item(ItemType<UnconBody>()),
                    new Item(ItemType<UnconLegs>()),
                    new Item(ItemType<UnconPatreon_CapeAcc>()),
                    new Item(ItemType<UnconPetItem>())
                };
            }
            return base.AddStartingItems(mediumCoreDeath);
        }

        public override void CopyClientState(ModPlayer targetCopy)
        {
            RedePlayer redePlayer = targetCopy as RedePlayer;

            redePlayer.yesChoice = yesChoice;
            redePlayer.noChoice = noChoice;
        }

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            RedePlayer redePlayer = clientPlayer as RedePlayer;

            if (redePlayer.yesChoice != yesChoice || redePlayer.noChoice != noChoice)
                SyncPlayer(-1, -1, false);
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)ModMessageType.SyncRedePlayer);
            packet.Write((byte)Player.whoAmI);
            BitsByte bb = new(yesChoice, noChoice);
            packet.Write(bb);
            packet.Send(toWho, fromWho);
        }

        public static void ReceiveSyncPlayer(BinaryReader reader, int sender)
        {
            int player = reader.ReadByte();
            RedePlayer redePlayer = Main.player[player].GetModPlayer<RedePlayer>();
            BitsByte bb = reader.ReadByte();
            bb.Retrieve(ref redePlayer.yesChoice, ref redePlayer.noChoice);

            if (Main.netMode == NetmodeID.Server)
                redePlayer.SyncPlayer(-1, sender, false);
        }

        public override void SaveData(TagCompound tag)
        {
            var saveS = new List<string>();
            if (foundHall) saveS.Add("foundHall");
            if (foundLab) saveS.Add("foundLab");
            if (omegaGiftGiven) saveS.Add("omegaGiftGiven");
            if (medKit) saveS.Add("medKit");
            if (blackHeart) saveS.Add("blackHeart");
            if (earthenHeart) saveS.Add("earthenHeart");
            if (galaxyHeart) saveS.Add("galaxyHeart");
            if (crystalMagnolia) saveS.Add("crystalMagnolia");
            if (bionicAugment) saveS.Add("bionicAugment");

            if (usedHourglass) saveS.Add("usedHourglass");
            if (hourglassReduce) saveS.Add("hourglassReduce");
            if (usedDepthBlessing) saveS.Add("usedDepthBlessing");
            if (depthBlessing) saveS.Add("depthBlessing");
            if (usedTwoLoversBlessing) saveS.Add("usedTwoLoversBlessing");
            if (twoLoversBlessing) saveS.Add("twoLoversBlessing");
            if (usedKingBlessing) saveS.Add("usedKingBlessing");
            if (kingBlessing) saveS.Add("kingBlessing");
            if (usedSpiritBanjo) saveS.Add("usedSpiritBanjo");
            if (spiritBanjo) saveS.Add("spiritBanjo");
            if (usedCruxPack) saveS.Add("usedCruxPack");
            if (cruxPack) saveS.Add("cruxPack");
            if (usedLuckyTalisman) saveS.Add("usedLuckyTalisman");
            if (luckyTalisman) saveS.Add("luckyTalisman");
            if (usedGrandMagnet) saveS.Add("usedGrandMagnet");
            if (grandMagnet) saveS.Add("grandMagnet");

            if (elementStatsUISeen) saveS.Add("elementStatsUISeen");
            if (passiveEffectsUISeen) saveS.Add("passiveEffectsUISeen");

            tag["saveS"] = saveS;
            tag["heartStyle"] = heartStyle;
            tag["manaStyle"] = manaStyle;
            tag["runeChipCount"] = runeChipCount;
            tag["runeChipCD"] = runeChipCD;
        }

        public override void LoadData(TagCompound tag)
        {
            var saveS = tag.GetList<string>("saveS");
            foundHall = saveS.Contains("foundHall");
            foundLab = saveS.Contains("foundLab");
            omegaGiftGiven = saveS.Contains("omegaGiftGiven");
            medKit = saveS.Contains("medKit");
            blackHeart = saveS.Contains("blackHeart");
            earthenHeart = saveS.Contains("earthenHeart");
            galaxyHeart = saveS.Contains("galaxyHeart");
            crystalMagnolia = saveS.Contains("crystalMagnolia");
            bionicAugment = saveS.Contains("bionicAugment");

            usedHourglass = saveS.Contains("usedHourglass");
            hourglassReduce = saveS.Contains("hourglassReduce");
            usedDepthBlessing = saveS.Contains("usedDepthBlessing");
            depthBlessing = saveS.Contains("depthBlessing");
            usedTwoLoversBlessing = saveS.Contains("usedTwoLoversBlessing");
            twoLoversBlessing = saveS.Contains("twoLoversBlessing");
            usedKingBlessing = saveS.Contains("usedKingBlessing");
            kingBlessing = saveS.Contains("kingBlessing");
            usedSpiritBanjo = saveS.Contains("usedSpiritBanjo");
            spiritBanjo = saveS.Contains("spiritBanjo");
            usedCruxPack = saveS.Contains("usedCruxPack");
            cruxPack = saveS.Contains("cruxPack");
            usedLuckyTalisman = saveS.Contains("usedLuckyTalisman");
            luckyTalisman = saveS.Contains("luckyTalisman");
            usedGrandMagnet = saveS.Contains("usedGrandMagnet");
            grandMagnet = saveS.Contains("grandMagnet");

            elementStatsUISeen = saveS.Contains("elementStatsUISeen");
            passiveEffectsUISeen = saveS.Contains("passiveEffectsUISeen");

            heartStyle = tag.GetInt("heartStyle");
            manaStyle = tag.GetInt("manaStyle");
            runeChipCount = tag.GetInt("runeChipCount");
            runeChipCD = tag.GetInt("runeChipCD");
        }
    }
}
