using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Furniture.Kingdom;
using Redemption.Items.Placeable.Furniture.Misc;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Summon.ShadestoneShackle;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Soulless;
using Redemption.Tiles.Bars;
using Redemption.Tiles.Containers;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.Tiles.Furniture.Onyxwood;
using Redemption.Tiles.Furniture.Paintings;
using Redemption.Tiles.Furniture.Shade;
using Redemption.Tiles.Furniture.Silverwood;
using Redemption.Tiles.Natural;
using Redemption.Tiles.Natural.BloodRemains;
using Redemption.Tiles.Natural.SpiritCorpses;
using Redemption.Tiles.Ores;
using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Redemption.Tiles.Trees;
using Redemption.UI.LoadingScreens;
using Redemption.Walls;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Tile_Entities;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Redemption.WorldGeneration.Soulless
{
    public class SoullessSub : RedeSubworld
    {
        private static SoullessSub instance;
        public static SoullessSub Instance { get { instance ??= new(); return instance; } }

        public override int Width => 1870;
        public override int Height => 2100;
        public override bool NormalUpdates => false;
        public override bool ShouldSave => true;
        public override bool NoPlayerSaving => false;

        public override void CopyMainWorldData()
        {
            SubworldSystem.CopyWorldData(nameof(RedeWorld.Alignment), RedeWorld.Alignment);
            SubworldSystem.CopyWorldData(nameof(RedeWorld.alignmentGiven), RedeWorld.alignmentGiven);
            SubworldSystem.CopyWorldData(nameof(RedeWorld.routeLockedGood), RedeWorld.routeLockedGood);
            SubworldSystem.CopyWorldData(nameof(RedeWorld.newbGone), RedeWorld.newbGone);
            SubworldSystem.CopyWorldData(nameof(RedeWorld.foolSCSpawnPoint), RedeWorld.foolSCSpawnPoint);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedGGBossFirst), RedeBossDowned.downedGGBossFirst);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedKeeper), RedeBossDowned.downedKeeper);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedNebuleus), RedeBossDowned.downedNebuleus);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.keeperSaved), RedeBossDowned.keeperSaved);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.skullDiggerSaved), RedeBossDowned.skullDiggerSaved);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.nebDeath), RedeBossDowned.nebDeath);
            SubworldSystem.CopyWorldData(nameof(RedeQuest.shadesoulVar), RedeQuest.shadesoulVar);
            SubworldSystem.CopyWorldData(nameof(RedeQuest.spiritLadyVar), RedeQuest.spiritLadyVar);
        }
        public override void ReadCopiedMainWorldData()
        {
            RedeWorld.SetAlignment(SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeWorld.Alignment)), Color.Transparent, sync: false);
            RedeWorld.alignmentGiven = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeWorld.alignmentGiven));
            RedeWorld.routeLockedGood = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeWorld.routeLockedGood));
            RedeWorld.newbGone = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeWorld.newbGone));
            RedeWorld.foolSCSpawnPoint = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeWorld.foolSCSpawnPoint));
            RedeBossDowned.downedGGBossFirst = SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeBossDowned.downedGGBossFirst));
            RedeBossDowned.downedKeeper = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedKeeper));
            RedeBossDowned.downedNebuleus = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedNebuleus));
            RedeBossDowned.keeperSaved = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.keeperSaved));
            RedeBossDowned.skullDiggerSaved = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.skullDiggerSaved));
            RedeBossDowned.nebDeath = SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeBossDowned.nebDeath));
            RedeQuest.shadesoulVar = SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeQuest.shadesoulVar));
            RedeQuest.spiritLadyVar = SubworldSystem.ReadCopiedWorldData<byte>(nameof(RedeQuest.spiritLadyVar));
        }
        public override void CopySubworldData()
        {
            SubworldSystem.CopyWorldData(nameof(RedeWorld.Alignment), RedeWorld.Alignment);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedGGBossFirst), RedeBossDowned.downedGGBossFirst);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedWarden), RedeBossDowned.downedWarden);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedVV), RedeBossDowned.downedVV);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.wardenSaved), RedeBossDowned.wardenSaved);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedAutomaton), RedeBossDowned.downedAutomaton);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedAlrok), RedeBossDowned.downedAlrok);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedFool), RedeBossDowned.downedFool);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedChurchAutomaton), RedeBossDowned.downedChurchAutomaton);
            SubworldSystem.CopyWorldData(nameof(RedeBossDowned.downedKeeperSoulless), RedeBossDowned.downedKeeperSoulless);
            SubworldSystem.CopyWorldData(nameof(RedeQuest.shadesoulVar), RedeQuest.shadesoulVar);
            SubworldSystem.CopyWorldData(nameof(RedeQuest.spiritLadyVar), RedeQuest.spiritLadyVar);
            SubworldSystem.CopyWorldData(nameof(KingdomArea.joeRep), KingdomArea.joeRep);
            SubworldSystem.CopyWorldData(nameof(KingdomArea.timeshifterFriendly), KingdomArea.timeshifterFriendly);
            SubworldSystem.CopyWorldData(nameof(RedeQuest.spiritAutomatonQuest), RedeQuest.spiritAutomatonQuest);
            SubworldSystem.CopyWorldData("SInt0", SoullessArea.soullessInts[0]);
            SubworldSystem.CopyWorldData("SInt1", SoullessArea.soullessInts[1]);
            SubworldSystem.CopyWorldData("SInt3", SoullessArea.soullessInts[3]);
            SubworldSystem.CopyWorldData("SBool8", SoullessArea.soullessBools[8]);
            SubworldSystem.CopyWorldData("angelUnlock0", SoullessArea.angelUnlock[0]);
        }
        public override void ReadCopiedSubworldData()
        {
            RedeWorld.SetAlignment(SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeWorld.Alignment)), Color.Transparent, sync: false);
            RedeBossDowned.downedGGBossFirst = SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeBossDowned.downedGGBossFirst));
            RedeBossDowned.downedWarden = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedWarden));
            RedeBossDowned.downedVV = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedVV));
            RedeBossDowned.wardenSaved = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.wardenSaved));
            RedeBossDowned.downedAutomaton = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedAutomaton));
            RedeBossDowned.downedAlrok = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedAlrok));
            RedeBossDowned.downedFool = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedFool));
            RedeBossDowned.downedChurchAutomaton = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedChurchAutomaton));
            RedeBossDowned.downedKeeperSoulless = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeBossDowned.downedKeeperSoulless));
            RedeQuest.shadesoulVar = SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeQuest.shadesoulVar));
            RedeQuest.spiritLadyVar = SubworldSystem.ReadCopiedWorldData<byte>(nameof(RedeQuest.spiritLadyVar));
            KingdomArea.joeRep = SubworldSystem.ReadCopiedWorldData<byte>(nameof(KingdomArea.joeRep));
            KingdomArea.timeshifterFriendly = SubworldSystem.ReadCopiedWorldData<bool>(nameof(KingdomArea.timeshifterFriendly));
            RedeQuest.spiritAutomatonQuest = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeQuest.spiritAutomatonQuest));
            SoullessArea.soullessInts[0] = SubworldSystem.ReadCopiedWorldData<int>("SInt0");
            SoullessArea.soullessInts[1] = SubworldSystem.ReadCopiedWorldData<int>("SInt1");
            SoullessArea.soullessInts[3] = SubworldSystem.ReadCopiedWorldData<int>("SInt3");
            SoullessArea.soullessBools[8] = SubworldSystem.ReadCopiedWorldData<bool>("SBool8");
            SoullessArea.angelUnlock[0] = SubworldSystem.ReadCopiedWorldData<bool>("angelUnlock0");
        }
        public override bool ChangeAudio()
        {
            if (Main.gameMenu)
            {
                Main.newMusic = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Island");
                return true;
            }
            return false;
        }
        public override Dictionary<MapColorType, Color> MapColors => new()
        {
            {MapColorType.SkyUpper, new Color(0, 0, 0)},
            {MapColorType.SkyLower, new Color(117, 38, 12)},
            {MapColorType.UndergroundUpper, new Color(20, 21, 34)},
            {MapColorType.UndergroundLower, new Color(20, 21, 34)},
            {MapColorType.CavernUpper, new Color(20, 21, 34)},
            {MapColorType.CavernLower, new Color(20, 21, 34)},
            {MapColorType.Underworld,  new Color(0, 0, 0)}
        };
        public override bool GetLight(Tile tile, int x, int y, ref FastRandom rand, ref Vector3 color)
        {
            if (Main.LocalPlayer.InModBiome<SoullessBiome>())
            {
                color.X = 0.004f;
                color.Y = 0.004f;
                color.Z = 0.004f;
            }

            if (SoullessArea.PlayerInForest(Main.LocalPlayer))
            {
                // This stops light being emitted from tiles, unless player is behind a wall
                return Main.BackgroundEnabled && Main.LocalPlayer.RedemptionSubworld().inShadowForestLighting;
            }
            if (Main.LocalPlayer.Hitbox.Intersects(KingdomArea.FoolArena) || Main.LocalPlayer.Hitbox.Intersects(KingdomArea.FoolArena2) || Main.LocalPlayer.Hitbox.Intersects(KingdomArea.minesArea))
            {
                color.X = 0.004f;
                color.Y = 0.004f;
                color.Z = 0.004f;
                return false;
            }
            return false;
        }
        public SoullessSub()
        {
            LoadingScreen = new SoullessLoadingScreen();
        }
        public override List<GenPass> Tasks => new()
        {
            new SoullessPass0(),
            new SoullessPass1(),
            new SoullessPass2(),
            new SoullessPassStructures(),
            new SoullessPassGems(),
            new SoullessPass3(),
            new SoullessPass4(),
            new SoullessPass5(),
            new SoullessPass6(),
            new SoullessPass7()
        };
        public override void OnLoad()
        {
            if (SoullessArea.soullessBools[2] && SoullessArea.soullessInts[1] < 7)
            {
                Main.spawnTileY = 1024 + SoullessArea.Offset.Y;
                Main.spawnTileX = 509 + SoullessArea.Offset.X;
            }
            if (RedeWorld.foolSCSpawnPoint)
            {
                Main.spawnTileX = 1380 + SoullessArea.Offset.X;
                Main.spawnTileY = 1077 + SoullessArea.Offset.Y;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    NPC.NewNPC(new EntitySource_WorldGen(), (1380 + SoullessArea.Offset.X) * 16, (1076 + SoullessArea.Offset.Y) * 16, NPCType<SoullessPortal>());

                    RedeWorld.foolSCSpawnPoint = false;
                    RedeWorld.SyncData();
                }
            }
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (SoullessArea.soullessInts[0] < 2)
                {
                    if (SoullessArea.soullessInts[0] < 1)
                        NPC.NewNPC(new EntitySource_WorldGen(), (496 + SoullessArea.Offset.X) * 16, (802 + SoullessArea.Offset.Y) * 16, NPCType<TwinfaceSoulless>());
                    else
                        NPC.NewNPC(new EntitySource_WorldGen(), (534 + SoullessArea.Offset.X) * 16, (802 + SoullessArea.Offset.Y) * 16, NPCType<TwinfaceSoulless>(), 0, 1, 0, Main.rand.Next(80, 280));
                }
                // First 2 lead to forest and aqueduct portals, 3rd leads to Celestine Dreamsong tower, 4th leads to Temple entrance
                NPC.NewNPC(new EntitySource_WorldGen(), (816 + SoullessArea.Offset.X) * 16, (1059 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 0, 7);
                NPC.NewNPC(new EntitySource_WorldGen(), (816 + SoullessArea.Offset.X) * 16, (1059 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 0, 8);
                NPC.NewNPC(new EntitySource_WorldGen(), (746 + SoullessArea.Offset.X) * 16, (1128 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 0, 6);
                NPC.NewNPC(new EntitySource_WorldGen(), (1091 + SoullessArea.Offset.X) * 16, (1377 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 0, 9);

                // Skull Digger appears at the entrance to Warden's arena if you told him to find Keeper
                if (RedeQuest.shadesoulVar is 6)
                    NPC.NewNPC(new EntitySource_WorldGen(), (1513 + SoullessArea.Offset.X) * 16, (1242 + SoullessArea.Offset.Y) * 16, NPCType<SkullDiggerFriendly_Spirit>(), 0, 2);
                if (RedeWorld.newbGone && RedeBossDowned.downedNebuleus && !RedeBossDowned.downedFool)
                {
                    NPC.NewNPC(new EntitySource_WorldGen(), (919 + SoullessArea.Offset.X) * 16, (542 + SoullessArea.Offset.Y) * 16, NPCType<FoolBoss_Stalk>());
                    NPC.NewNPC(new EntitySource_WorldGen(), (657 + SoullessArea.Offset.X) * 16, (326 + SoullessArea.Offset.Y) * 16, NPCType<FoolBoss_Stalk>());
                    NPC.NewNPC(new EntitySource_WorldGen(), (552 + SoullessArea.Offset.X) * 16, (292 + SoullessArea.Offset.Y) * 16, NPCType<FoolBoss_Stalk>());
                    NPC.NewNPC(new EntitySource_WorldGen(), (554 + SoullessArea.Offset.X) * 16, (498 + SoullessArea.Offset.Y) * 16, NPCType<FoolBoss_Stalk>());

                    NPC.NewNPC(new EntitySource_WorldGen(), (382 + SoullessArea.Offset.X) * 16, (560 + SoullessArea.Offset.Y) * 16, NPCType<KeepPicket>(), 0, -1);
                    NPC.NewNPC(new EntitySource_WorldGen(), (387 + SoullessArea.Offset.X) * 16, (560 + SoullessArea.Offset.Y) * 16, NPCType<KeepPicket>(), 0, -2);
                }
            }

            SoullessArea.updateCounter = 0;
            KingdomArea.updateCounter = 0;

            Main.cloudAlpha = 0;
            Main.numClouds = 0;
            Main.rainTime = 0;
            Main.raining = false;
            Main.maxRaining = 0f;
            Main.slimeRain = false;

            Main.dayTime = true;
            Main.time = 40000;
        }
        public override void OnExitWorld()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient && ArenaSystem.ArenaPlayerIDs.Count != 0)
            {
                bool removed = ArenaSystem.ArenaPlayerIDs.Remove(Main.LocalPlayer.whoAmI);
                if (removed && Main.netMode == NetmodeID.Server)
                {
                    ArenaSystem.SendSyncArena();
                }
            }
            KingdomArea.gauntletID = 0;
            KingdomArea.gauntletTimer = 0;
            KingdomArea.gauntletWave = 0;
            KingdomArea.gauntletEnemyCountMax = 0;
            Main.LocalPlayer.RedemptionSubworld().candleDie = false;
        }
        public override void Update()
        {
            SoullessArea.Update();
            KingdomArea.Update();
        }
        public static bool IsAnySoullessSubActive() => SubworldSystem.IsActive<SoullessSub>() || SubworldSystem.IsActive<SoullessSub_AutomatonQuest>();
    }

    public class SoullessPass0 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Falling into the abyss";
            WorldGen.noTileActions = true;
            Main.spawnTileY = 799 + SoullessArea.Offset.Y;
            Main.spawnTileX = 432 + SoullessArea.Offset.X;
            Main.worldSurface = 635 + SoullessArea.Offset.Y;
            Main.rockLayer = 636 + SoullessArea.Offset.Y;

            Mod mod = Redemption.Instance;
            for (int i = 235; i <= 455; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1576 + SoullessArea.Offset.Y), mod);
            for (int i = 246; i <= 422; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1551 + SoullessArea.Offset.Y), mod);
            for (int i = 326; i <= 392; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1669 + SoullessArea.Offset.Y), mod);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(337 + SoullessArea.Offset.X, 1644 + SoullessArea.Offset.Y), mod);

            for (int i = 551; i <= 595; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1649 + SoullessArea.Offset.Y), mod);
            for (int i = 540; i <= 606; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1624 + SoullessArea.Offset.Y), mod);
            for (int i = 529; i <= 595; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1599 + SoullessArea.Offset.Y), mod);
            for (int i = 540; i <= 606; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1574 + SoullessArea.Offset.Y), mod);
            for (int i = 551; i <= 595; i += 22)
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCAquaductSeg", new Point16(i + SoullessArea.Offset.X, 1549 + SoullessArea.Offset.Y), mod);
        }
        public SoullessPass0() : base("Pre-Loading", 0f) { }
    }
    public class SoullessPass1 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(0, 255, 0)] = TileType<ShadestoneTile>(),
                [new Color(0, 0, 255)] = TileType<ShadestoneBrickTile>(),
                [new Color(255, 0, 0)] = TileType<ShadestoneRubbleTile>(),
                [new Color(255, 255, 255)] = TileType<MasksTile>(),
                [new Color(20, 20, 20)] = TileType<BedrockTile>(),
                [new Color(110, 115, 157)] = TileType<PrisonBarsTile>(),
                [new Color(77, 81, 110)] = TileType<PrisonBarsBeamTile>(),
                [new Color(22, 26, 35)] = TileType<ShadestoneMossyTile>(),
                [new Color(0, 26, 35)] = TileType<ShadestoneBrickMossyTile>(),
                [new Color(0, 255, 255)] = TileType<ShadestoneSlabTile>(),
                [new Color(0, 100, 255)] = TileType<ShadestonePillarTile>(),
                [new Color(0, 70, 70)] = TileType<ShadesteelChainTile>(),
                [new Color(33, 33, 33)] = TileType<ShadowLeafTile>(),
                [new Color(86, 90, 120)] = TileType<ShadestoneGrassTile>(),
                [new Color(75, 75, 200)] = TileType<LivingOnyxwoodTile>(),
                [new Color(10, 10, 100)] = TileType<ShadowMatterTile>(),
                [new Color(200, 200, 100)] = TileType<AncientAlloyBrickTile>(),
                [new Color(200, 100, 200)] = TileType<AncientAlloyPipeTile>(),
                [new Color(100, 200, 200)] = TileType<EvergoldBrickTile>(),
                [new Color(200, 120, 100)] = TileType<AncientSlateTile>(),
                [new Color(240, 160, 140)] = TileType<MagmaSlateTile>(),
                [new Color(120, 120, 100)] = TileType<AncientSlateBrickTile>(),
                [new Color(120, 80, 100)] = TileType<AncientSlateBeamTile>(),
                [new Color(100, 80, 80)] = TileType<AncientSlatePillarTile>(),
                [new Color(100, 50, 30)] = TileType<AncientLushDirtTile>(),
                [new Color(100, 100, 30)] = TileType<AncientLushGrassTile>(),
                [new Color(100, 80, 30)] = TileType<OvergrownAncientSlateBrickTile>(),
                [new Color(255, 255, 150)] = TileType<SilverwoodTile>(),
                [new Color(255, 255, 50)] = TileType<SilverwoodFloorboardTile>(),
                [new Color(60, 60, 60)] = TileType<AncientChainTile>(),
                [new Color(70, 70, 70)] = TileType<AncientChainSolidTile>(),
                [new Color(255, 150, 50)] = TileType<SilverwoodBeamTile>(),
                [new Color(90, 80, 80)] = TileType<SlateRubbleTile>(),
                [new Color(255, 216, 0)] = TileType<SilverwoodLeafTile>(),
                [new Color(211, 98, 0)] = TileType<LivingSilverwoodTile>(),
                [new Color(175, 82, 0)] = TileType<LivingSilverwoodTwistedTile>(),
                [new Color(240, 240, 190)] = TileType<AncientSpikeTile>(),
                [new Color(69, 8, 25)] = TileType<ScorchedCoalTile>(),
                [new Color(180, 180, 140)] = TileID.BoneBlock,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(0, 0, 255)] = WallType<ShadestoneWallTile>(),
                [new Color(255, 0, 0)] = WallType<ShadestoneBrickWallTile>(),
                [new Color(200, 0, 0)] = WallType<ShadestoneBigBrickWallTile>(),
                [new Color(180, 0, 0)] = WallType<ShadeTempleBigWallTile>(),
                [new Color(100, 100, 100)] = WallType<LeadFenceBlackWall>(),
                [new Color(75, 75, 200)] = WallType<OnyxwoodWallTile>(),
                [new Color(255, 216, 0)] = WallType<SilverwoodLeafWallTile>(),
                [new Color(100, 100, 255)] = WallType<AncientSlateWallTile>(),
                [new Color(255, 0, 255)] = WallType<AncientSlateBrickWallTile>(),
                [new Color(100, 0, 100)] = WallType<SlateBigBrickWallTile>(),
                [new Color(0, 255, 255)] = WallType<AncientSlateBeamWallTile>(),
                [new Color(255, 100, 0)] = WallType<AncientSlatePillarWallTile>(),
                [new Color(150, 50, 50)] = WallType<AncientDirtWallTile>(),
                [new Color(200, 200, 200)] = WallID.DiamondGemspark,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCaverns");
            TexGenData texWalls = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsWalls");
            TexGenData texSlopes = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsSlopes");
            TexGenData texLiquids = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsLiquids");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWalls, colorToWall, texLiquids, texSlopes);
            gen.Generate(SoullessArea.Offset.X, SoullessArea.Offset.Y, true, false, progress, Main.rand.NextBool(2000));

        }
        public SoullessPass1() : base("Loading", 1) { }
    }
    public class SoullessPass2 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Furnishing Caverns";
            Mod mod = Redemption.Instance;
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;

            #region Platforms
            Dictionary<Color, int> colorToTile2 = new()
            {
                [new Color(255, 0, 0)] = TileID.RedStucco,
                [new Color(0, 255, 0)] = TileID.YellowStucco,
                [new Color(255, 0, 255)] = TileID.GreenStucco,
                [Color.Black] = -1
            };
            TexGenData platTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsPlatforms");
            TexGen gen = TexGen.GetTexGenerator(platTex, colorToTile2);
            gen.Generate(offsetX, offsetY, true, false);

            for (int x = offsetX; x < offsetX + platTex.Width; x++)
            {
                for (int y = offsetY; y < offsetY + platTex.Height; y++)
                {
                    switch (Main.tile[x, y].TileType)
                    {
                        case TileID.RedStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<ShadestonePlatformTile>(), true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 1);
                            break;
                        case TileID.YellowStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<ShadestonePlatformTile>(), true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 2);
                            break;
                        case TileID.GreenStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<ShadestonePlatformTile>(), true, false, -1, 0);
                            break;
                    }
                }
            }
            #endregion

            progress.Set(.25f);

            TexGenData ObjectTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsObjects");
            Dictionary<Color, int> colorToObj = new()
            {
                [new Color(255, 0, 0)] = TileID.AmberGemspark,
                [new Color(150, 0, 0)] = TileID.AmethystGemspark,
                [new Color(0, 0, 255)] = TileID.AmethystGemsparkOff,
                [new Color(100, 0, 0)] = TileID.DiamondGemspark,
                [new Color(0, 255, 0)] = TileID.EmeraldGemspark,
                [new Color(0, 150, 0)] = TileID.EmeraldGemsparkOff,
                [new Color(0, 100, 0)] = TileID.RubyGemspark,
                [new Color(255, 255, 0)] = TileID.RubyGemsparkOff,
                [new Color(255, 0, 255)] = TileID.SapphireGemspark,
                [new Color(0, 255, 255)] = TileID.TopazGemspark,
                [new Color(0, 100, 100)] = TileID.TopazGemsparkOff,
                [new Color(100, 0, 100)] = TileID.AmberGemsparkOff,
                [new Color(120, 120, 120)] = TileID.DiamondGemsparkOff,
                [new Color(180, 180, 180)] = TileID.SapphireGemsparkOff,
                [new Color(141, 134, 135)] = TileID.TeamBlockBlue,
                [new Color(247, 245, 213)] = TileID.TeamBlockGreen,
                [new Color(203, 185, 151)] = TileID.TeamBlockPink,
                [new Color(255, 66, 0)] = TileID.TeamBlockRed,
                [new Color(255, 66, 66)] = TileID.TeamBlockWhite,
                [new Color(255, 200, 66)] = TileID.TeamBlockYellow,
                [new Color(255, 66, 200)] = TileID.GrayStucco,
                [new Color(255, 120, 255)] = TileID.GreenStucco,
                [new Color(100, 120, 255)] = TileID.HayBlock,
                [new Color(100, 120, 200)] = TileID.AntiPortalBlock,
                [new Color(233, 120, 233)] = TileID.SandStoneSlab,
                [new Color(220, 0, 0)] = TileID.StoneSlab,
                [new Color(200, 0, 0)] = TileID.AccentSlab,
                [new Color(141, 132, 172)] = TileID.Palladium,
                [new Color(10, 12, 255)] = TileID.BubblegumBlock,
                [Color.Black] = -1
            };
            TexGen gen2 = TexGen.GetTexGenerator(ObjectTex, colorToObj);
            gen2.Generate(offsetX, offsetY, true, false);


            #region Objects
            for (int x2 = offsetX; x2 < offsetX + ObjectTex.Width; x2++)
            {
                for (int y2 = offsetY; y2 < offsetY + ObjectTex.Height; y2++)
                {
                    switch (Main.tile[x2, y2].TileType)
                    {
                        case TileID.AmberGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneChairTile>(), 0, 1);
                            break;
                        case TileID.AccentSlab:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneChairTile>());
                            break;
                        case TileID.AmethystGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneTableTile>());
                            break;
                        case TileID.AmethystGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneTable2Tile>());
                            break;
                        case TileID.DiamondGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneBookcaseTile>());
                            break;
                        case TileID.EmeraldGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneLanternTile>());
                            break;
                        case TileID.EmeraldGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneChandelierTile>());
                            break;
                        case TileID.RubyGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneCandelabraTile>());
                            break;
                        case TileID.RubyGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneLampTile>());
                            break;
                        case TileID.SapphireGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestonePillar1Tile>());
                            break;
                        case TileID.TopazGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneSofaTile>());
                            break;
                        case TileID.TopazGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneWorkbenchTile>());
                            break;
                        case TileID.AmberGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestonePillar2Tile>());
                            break;
                        case TileID.DiamondGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneSinkTile>());
                            break;
                        case TileID.SapphireGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneCandleTile>());
                            break;
                        case TileID.TeamBlockBlue:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneDoorClosed>());
                            break;
                        case TileID.TeamBlockGreen:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneDresserTile>());
                            break;
                        case TileID.TeamBlockPink:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadesteelHangingCell2Tile>());
                            break;
                        case TileID.TeamBlockRed:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneBathtubTile>());
                            break;
                        case TileID.TeamBlockWhite:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneBedTile>(), 0, 1);
                            break;
                        case TileID.StoneSlab:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneBedTile>());
                            break;
                        case TileID.TeamBlockYellow:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestoneClockTile>());
                            break;
                        case TileID.GrayStucco:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestonePianoTile>());
                            break;
                        case TileID.GreenStucco:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadesteelHangingCellTile>(), WorldGen.genRand.Next(3));
                            break;
                        case TileID.HayBlock:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadesteelPortcullisClose>());
                            break;
                        case TileID.AntiPortalBlock:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadesteelGateClose>());
                            break;
                        case TileID.BubblegumBlock:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadesteelPortcullis2Close>());
                            break;
                        case TileID.SandStoneSlab:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileID.Books, WorldGen.genRand.Next(5));
                            break;
                        case TileID.Palladium:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<WaxCandlesTile>(), WorldGen.genRand.Next(5));
                            break;
                    }
                }
            }
            #endregion

            progress.Set(.4f);

            GenUtils.ObjectPlace(440 + offsetX, 797 + offsetY, TileType<ShadestoneCandleTile>());
            GenUtils.ObjectPlace(240 + offsetX, 765 + offsetY, TileType<ShadestoneCandleTile>());
            GenUtils.ObjectPlace(524 + offsetX, 874 + offsetY, TileType<ShadestoneCandleTile>());
            GenUtils.ObjectPlace(554 + offsetX, 833 + offsetY, TileType<ShadestoneCandelabraTile>());
            GenUtils.ObjectPlace(276 + offsetX, 853 + offsetY, TileType<ShadestoneCandelabraTile>());
            GenUtils.ObjectPlace(300 + offsetX, 749 + offsetY, TileType<GiantShadesteelChainTile>());
            GenUtils.ObjectPlace(291 + offsetX, 763 + offsetY, TileType<ShadestoneMirrorTile>());
            GenUtils.ObjectPlace(285 + offsetX, 870 + offsetY, TileType<ShadestoneMirrorTile>());
            GenUtils.ObjectPlace(235 + offsetX, 979 + offsetY, TileType<ShadestoneMirrorTile>());
            GenUtils.ObjectPlace(366 + offsetX, 1079 + offsetY, TileType<ShadestoneMirrorTile>());
            GenUtils.ObjectPlace(339 + offsetX, 1060 + offsetY, TileType<ShadestoneMirrorTile>());
            GenUtils.ObjectPlace(693 + offsetX, 1071 + offsetY, TileType<ShadestoneMirrorTile>());
            GenUtils.ObjectPlace(540 + offsetX, 843 + offsetY, TileType<ShadestoneToiletTile>());
            GenUtils.ObjectPlace(208 + offsetX, 998 + offsetY, TileType<ShadestoneCrateTile>());
            GenUtils.ObjectPlace(810 + offsetX, 1159 + offsetY, TileType<WardenPaintingTile>());
            GenUtils.ObjectPlace(277 + offsetX, 810 + offsetY, TileType<LeviPaintingTile>());

            GenUtils.ObjectPlace(352 + offsetX, 813 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(289 + offsetX, 870 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(335 + offsetX, 883 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(550 + offsetX, 835 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(398 + offsetX, 794 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(505 + offsetX, 851 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(331 + offsetX, 1085 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(418 + offsetX, 1117 + offsetY, TileType<SoullessRemainsTile2>());
            GenUtils.ObjectPlace(591 + offsetX, 1209 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(487 + offsetX, 1163 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(691 + offsetX, 1106 + offsetY, TileType<SoullessRemainsTile>());
            GenUtils.ObjectPlace(500 + offsetX, 1210 + offsetY, TileType<SoullessRemainsTile2>());
            GenUtils.ObjectPlace(467 + offsetX, 1244 + offsetY, TileType<SoullessRemainsTile2>());
            GenUtils.ObjectPlace(485 + offsetX, 1223 + offsetY, TileType<SoullessRemainsTile2>());
            GenUtils.ObjectPlace(508 + offsetX, 1247 + offsetY, TileType<SoullessRemainsTile2>());
            GenUtils.ObjectPlace(591 + offsetX, 1243 + offsetY, TileType<SoullessRemainsTile2>());

            GenUtils.ObjectPlace(378 + offsetX, 1054 + offsetY, TileType<ShadestoneMonolith1Tile>());
            GenUtils.ObjectPlace(568 + offsetX, 1243 + offsetY, TileType<ShadestoneMonolith2Tile>());

            GenUtils.ObjectPlace(602 + offsetX, 820 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(612 + offsetX, 862 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(338 + offsetX, 761 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(328 + offsetX, 786 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(498 + offsetX, 1573 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(498 + offsetX, 1656 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(928 + offsetX, 1508 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(928 + offsetX, 1438 + offsetY, TileType<ShadesteelLeverTile>());

            GenUtils.ObjectPlace(313 + offsetX, 1004 + offsetY, TileType<StalkerGateTile>());

            // Special
            GenUtils.ObjectPlace(734 + offsetX, 1055 + offsetY, TileType<AngelStatue_SC>());
            GenUtils.ObjectPlace(824 + offsetX, 802 + offsetY, TileType<AngelStatue_Broken>());
            GenUtils.ObjectPlace(234 + offsetX, 1529 + offsetY, TileType<AngelStatue_Broken>());
            GenUtils.ObjectPlace(1543 + offsetX, 1426 + offsetY, TileType<AngelStatue_SC>());
            GenUtils.ObjectPlace(801 + offsetX, 1130 + offsetY, TileType<CelestineDreamsongTile>());
            GenUtils.ObjectPlace(312 + offsetX, 1680 + offsetY, TileType<SongOfTheAbyssTile>());
            GenUtils.ObjectPlace(1148 + offsetX, 1695 + offsetY, TileType<SoullessAutomatonCorpseTile>());
            GenUtils.ObjectPlace(758 + offsetX, 902 + offsetY, TileType<WeightOfRegretsTile>());
            GenUtils.ObjectPlace(110 + offsetX, 845 + offsetY, TileType<RestrainedRemainsTile>());
            //Stakes
            GenUtils.ObjectPlace(642 + offsetX, 1574 + offsetY, TileType<AngelStakeTile>(), 1);
            GenUtils.ObjectPlace(1574 + offsetX, 1246 + offsetY, TileType<AngelStakeTile>(), 1);
            GenUtils.ObjectPlace(1472 + offsetX, 375 + offsetY, TileType<AngelStakeTile>());

            GenUtils.ObjectPlace(667 + offsetX, 1572 + offsetY, TileType<CandleBrazierTile>());
            GenUtils.ObjectPlace(912 + offsetX, 1438 + offsetY, TileType<CandleBrazierTile>());
            GenUtils.ObjectPlace(688 + offsetX, 1574 + offsetY, TileType<CandleGateTile2>());
            GenUtils.ObjectPlace(902 + offsetX, 1438 + offsetY, TileType<CandleGateTile2>());

            GenUtils.ObjectPlace(1488 + offsetX, 1318 + offsetY, TileType<CandleGateTile2>());
            GenUtils.ObjectPlace(1396 + offsetX, 1270 + offsetY, TileType<CandleGateTile>());

            // Shadow Forest
            GenUtils.ObjectPlace(755 + offsetX, 851 + offsetY, TileType<ShadeDeco12>());

            GenUtils.ObjectPlace(869 + offsetX, 849 + offsetY, TileType<CandleGateTile2>());
            GenUtils.ObjectPlace(741 + offsetX, 854 + offsetY, TileType<CandleBrazierTile>());
            GenUtils.ObjectPlace(1277 + offsetX, 847 + offsetY, TileType<CandleBrazierTile>());
            GenUtils.ObjectPlace(1147 + offsetX, 966 + offsetY, TileType<CandleBrazierTile>());
            GenUtils.ObjectPlace(863 + offsetX, 940 + offsetY, TileType<CandleBrazierTile>());

            GenUtils.ObjectPlace(1043 + offsetX, 855 + offsetY, TileType<SpectralLanternTile>());
            GenUtils.ObjectPlace(959 + offsetX, 955 + offsetY, TileType<SpectralLanternTile>());

            // Temple
            GenUtils.ObjectPlace(1459 + offsetX, 1320 + offsetY, TileType<CandleBrazierTile>());
            GenUtils.ObjectPlace(1404 + offsetX, 1270 + offsetY, TileType<CandleBrazierTile>());
            GenUtils.ObjectPlace(1542 + offsetX, 1128 + offsetY, TileType<WardenAltarTile>());
            GenUtils.ObjectPlace(1415 + offsetX, 1078 + offsetY, TileType<ShadestoneGateClose>());
            GenUtils.ObjectPlace(1668 + offsetX, 1077 + offsetY, TileType<ShadestoneGateClose>());
            GenUtils.ObjectPlace(1303 + offsetX, 1066 + offsetY, TileType<AncientMuralTile>());
            GenUtils.ObjectPlace(1307 + offsetX, 1078 + offsetY, TileType<ScribeAutomatonRemainsTile>());

            GenUtils.ObjectPlace(1459 + offsetX, 1309 + offsetY, TileType<ShadeTempleWindow2Tile>());
            GenUtils.ObjectPlace(1448 + offsetX, 1313 + offsetY, TileType<ShadeTempleWindowTile>());
            GenUtils.ObjectPlace(1470 + offsetX, 1313 + offsetY, TileType<ShadeTempleWindowTile>());

            GenUtils.ObjectPlace(1410 + offsetX, 1263 + offsetY, TileType<ShadeTempleWindowTile>());
            GenUtils.ObjectPlace(1420 + offsetX, 1253 + offsetY, TileType<ShadeTempleWindowTile>());
            GenUtils.ObjectPlace(1430 + offsetX, 1243 + offsetY, TileType<ShadeTempleWindowTile>());

            GenUtils.ObjectPlace(1727 + offsetX, 1184 + offsetY, TileType<OcStatueTile>());

            //Chests
            SpookChest(265, 854);
            SpookChest(254, 880);
            SpookChest(289, 763);
            SpookChest(404, 789);
            SpookChest(277, 804);
            SpookChest(370, 871);
            SpookChest(559, 834);
            SpookChest(658, 799);
            SpookChest(462, 841);
            SpookChest(206, 995);
            SpookChest(206, 998);
            SpookChest(274, 1054);
            SpookChest(321, 1060);
            SpookChest(242, 924);
            SpookChest(666, 1080);
            SpookChest(485, 1168, 2);
            SpookChest(379, 1169);

            SpookChest(657, 1052, 1);
            SpookChest(780, 982, 1);
            SpookChest(901, 1189, 1);
            SpookChest(341, 1645, 1);
            SpookChest(251, 1577, 1);
            SpookChest(251, 1577, 1);

            progress.Set(.5f);
            for (int i = offsetX; i < 1800 + offsetX; i++)
            {
                for (int j = offsetY; j < 1800 + offsetY; j++)
                {
                    if (Framing.GetTileSafely(i, j).TileType == TileID.Books && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).TileColor = PaintID.WhitePaint;
                    if (j > 730 + offsetY && Framing.GetTileSafely(i, j).TileType == TileType<AncientSpikeTile>() && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).TileColor = PaintID.BlackPaint;
                    if ((Framing.GetTileSafely(i, j).WallType is WallID.WroughtIronFence or WallID.Waterfall) && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).WallColor = PaintID.BlackPaint;
                    if (Framing.GetTileSafely(i, j).WallType is WallID.DiamondGemspark && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).WallColor = PaintID.ShadowPaint;
                }
            }
            for (int i = 80 + offsetX; i < 140 + offsetX; i++)
            {
                for (int j = 836 + offsetY; j < 846 + offsetY; j++)
                {
                    if (Framing.GetTileSafely(i, j).WallType == WallType<LeadFenceBlackWall>() && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).WallColor = PaintID.ShadowPaint;
                }
            }
            RuinedKingdomDeco();
            progress.Set(.8f);
            Actuation();
        }
        public static void RuinedKingdomDeco()
        {
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;
            TexGenData ObjectTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsObjects2");
            Dictionary<Color, int> colorToObj = new()
            {
                [new Color(255, 0, 0)] = TileID.AmberGemspark,
                [new Color(150, 0, 0)] = TileID.AmethystGemspark,
                [new Color(120, 120, 120)] = TileID.DiamondGemsparkOff,
                [new Color(180, 180, 180)] = TileID.SapphireGemsparkOff,
                [new Color(141, 134, 135)] = TileID.TeamBlockBlue,
                [new Color(247, 245, 213)] = TileID.TeamBlockGreen,
                [new Color(203, 185, 151)] = TileID.TeamBlockPink,
                [new Color(255, 120, 255)] = TileID.GreenStucco,
                [Color.Black] = -1
            };
            TexGen gen3 = TexGen.GetTexGenerator(ObjectTex, colorToObj);
            gen3.Generate(offsetX, offsetY, true, false);


            #region Objects
            for (int x2 = offsetX; x2 < offsetX + ObjectTex.Width; x2++)
            {
                for (int y2 = offsetY; y2 < offsetY + ObjectTex.Height; y2++)
                {
                    switch (Main.tile[x2, y2].TileType)
                    {
                        case TileID.AmberGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<AncientAlloyTile>());
                            break;
                        case TileID.AmethystGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodSignTile>());
                            break;
                        case TileID.DiamondGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<CeilingBrazierTile>(), WorldGen.genRand.Next(3));
                            break;
                        case TileID.SapphireGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<WallBrazierTile>(), WorldGen.genRand.Next(3));
                            break;
                        case TileID.TeamBlockBlue:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<AnvilLogTile>());
                            break;
                        case TileID.TeamBlockGreen:
                            Main.tile[x2, y2].ClearTile();
                            int PlacementSuccess = WorldGen.PlaceChest(x2, y2, (ushort)TileType<SilverwoodBarrelTile>(), false);
                            if (PlacementSuccess >= 0)
                            {
                                int slot = 0;
                                Chest chest = Main.chest[PlacementSuccess];

                                if (WorldGen.genRand.NextBool(4))
                                {
                                    chest.item[slot].SetDefaults(ItemType<AncientAlloy>());
                                    chest.item[slot++].stack = WorldGen.genRand.Next(2, 5);
                                }
                                if (WorldGen.genRand.NextBool(4))
                                {
                                    chest.item[slot].SetDefaults(ItemType<PaleBrittlecap>());
                                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 4);
                                }
                                if (WorldGen.genRand.NextBool(10))
                                {
                                    chest.item[slot].SetDefaults(ItemType<ToxicAngel2>());
                                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                                }
                            }
                            break;
                        case TileID.TeamBlockPink:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<BrokenSilverwoodBarrelTile>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                            break;
                        case TileID.GreenStucco:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodCratesTile>(), WorldGen.genRand.Next(3));
                            break;
                    }
                }
            }
            #endregion

            #region Platforms
            Dictionary<Color, int> colorToTile2 = new()
            {
                [new Color(255, 0, 0)] = TileID.RedStucco,
                [new Color(0, 255, 0)] = TileID.YellowStucco,
                [new Color(255, 0, 255)] = TileID.GreenStucco,
                [new Color(100, 0, 0)] = TileID.TeamBlockBlue,
                [new Color(0, 100, 0)] = TileID.TeamBlockGreen,
                [new Color(100, 0, 100)] = TileID.TeamBlockPink,
                [Color.Black] = -1
            };
            TexGenData platTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsPlatforms2");
            TexGen gen = TexGen.GetTexGenerator(platTex, colorToTile2);
            gen.Generate(offsetX, offsetY, true, false);

            for (int x = offsetX; x < offsetX + platTex.Width; x++)
            {
                for (int y = offsetY; y < offsetY + platTex.Height; y++)
                {
                    switch (Main.tile[x, y].TileType)
                    {
                        case TileID.RedStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileID.MinecartTrack, true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 1);
                            break;
                        case TileID.YellowStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileID.MinecartTrack, true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 2);
                            break;
                        case TileID.GreenStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileID.MinecartTrack, true, false, -1, 0);
                            break;
                        case TileID.TeamBlockBlue:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<SilverwoodPlatformTile>(), true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 1);
                            break;
                        case TileID.TeamBlockGreen:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<SilverwoodPlatformTile>(), true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 2);
                            break;
                        case TileID.TeamBlockPink:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<SilverwoodPlatformTile>(), true, false, -1, 0);
                            break;
                    }
                }
            }
            #endregion

            RKCrystalDeco();
            RKAutomatonDeco();

            RKChest(1665, 210);
            RKChest(1399, 132);
            RKChest(1242, 163);

            GenUtils.ObjectPlace(1256 + offsetX, 1069 + offsetY, TileType<FoolBarrierTile>());
            GenUtils.ObjectPlace(472 + offsetX, 234 + offsetY, TileType<TimeBarrierTile>());

            GenUtils.ObjectPlace(987 + offsetX, 546 + offsetY, TileType<AngelStatue_Broken>());
            GenUtils.ObjectPlace(1627 + offsetX, 782 + offsetY, TileType<AngelStatue_RK>());
            //Stone Tablets
            GenUtils.ObjectPlace(789 + offsetX, 485 + offsetY, TileType<StoneTabletTile>());
            GenUtils.ObjectPlace(1568 + offsetX, 305 + offsetY, TileType<StoneTabletTile>(), 2);

            GenUtils.ObjectPlace(1773 + offsetX, 558 + offsetY, TileType<ScarletSkullTile>());

            GenUtils.ObjectPlace(596 + offsetX, 308 + offsetY, TileType<AncientPortalFrameTile>());
            GenUtils.ObjectPlace(606 + offsetX, 308 + offsetY, TileType<ArchpriestsStaffTile>());
            GenUtils.ObjectPlace(1436 + offsetX, 362 + offsetY, TileType<AncientAlloyGateClosed>());
            GenUtils.ObjectPlace(1700 + offsetX, 557 + offsetY, TileType<AncientAlloyGateClosed>());

            GenUtils.ObjectPlace(546 + offsetX, 292 + offsetY, TileType<TempleGateTile>());
        }
        public SoullessPass2() : base("Furnishing Caverns", 0.3f) { }

        public static void RKCrystalDeco()
        {
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;
            Dictionary<Color, int> colorToObj = new()
            {
                [new Color(10, 0, 0)] = TileID.AmberGemspark,
                [new Color(20, 0, 0)] = TileID.AmethystGemspark,
                [new Color(30, 0, 0)] = TileID.AmethystGemsparkOff,
                [new Color(40, 0, 0)] = TileID.DiamondGemspark,
                [new Color(50, 0, 0)] = TileID.EmeraldGemspark,
                [new Color(60, 0, 0)] = TileID.EmeraldGemsparkOff,
                [new Color(70, 0, 0)] = TileID.RubyGemspark,
                [new Color(80, 0, 0)] = TileID.RubyGemsparkOff,
                [new Color(90, 0, 0)] = TileID.SapphireGemspark,
                [new Color(100, 0, 0)] = TileID.TopazGemspark,
                [new Color(110, 0, 0)] = TileID.TopazGemsparkOff,
                [new Color(120, 0, 0)] = TileID.AmberGemsparkOff,
                [new Color(130, 0, 0)] = TileID.DiamondGemsparkOff,
                [new Color(140, 0, 0)] = TileID.SapphireGemsparkOff,
                [new Color(150, 0, 0)] = TileID.TeamBlockBlue,
                [new Color(160, 0, 0)] = TileID.TeamBlockGreen,
                [new Color(170, 0, 0)] = TileID.TeamBlockPink,
                [new Color(180, 0, 0)] = TileID.TeamBlockRed,
                [new Color(190, 0, 0)] = TileID.TeamBlockWhite,
                [new Color(200, 0, 0)] = TileID.TeamBlockYellow,
                [Color.Black] = -1
            };
            TexGenData ObjectTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsObjectsCrystals");
            TexGen gen = TexGen.GetTexGenerator(ObjectTex, colorToObj);
            gen.Generate(offsetX, offsetY, true, false);


            #region Objects
            for (int x = offsetX; x < offsetX + ObjectTex.Width; x++)
            {
                for (int y = offsetY; y < offsetY + ObjectTex.Height; y++)
                {
                    switch (Main.tile[x, y].TileType)
                    {
                        case TileID.AmberGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small>());
                            break;
                        case TileID.AmethystGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small>(), 0, 1);
                            break;
                        case TileID.AmethystGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small>(), 1);
                            break;
                        case TileID.DiamondGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small>(), 1, 1);
                            break;
                        case TileID.EmeraldGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_SmallC>());
                            break;
                        case TileID.EmeraldGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_SmallC>(), 0, 1);
                            break;
                        case TileID.RubyGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_SmallC>(), 1);
                            break;
                        case TileID.RubyGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_SmallC>(), 1, 1);
                            break;
                        case TileID.SapphireGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small2>());
                            break;
                        case TileID.TopazGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small2>(), 0, 1);
                            break;
                        case TileID.TopazGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small2C>());
                            break;
                        case TileID.AmberGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Small2C>(), 0, 1);
                            break;
                        case TileID.DiamondGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Medium>());
                            break;
                        case TileID.SapphireGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Medium>(), 0, 1);
                            break;
                        case TileID.TeamBlockBlue:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_MediumC>());
                            break;
                        case TileID.TeamBlockGreen:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_MediumC>(), 0, 1);
                            break;
                        case TileID.TeamBlockPink:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Large>());
                            break;
                        case TileID.TeamBlockRed:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_Large>(), 0, 1);
                            break;
                        case TileID.TeamBlockWhite:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_LargeC>());
                            break;
                        case TileID.TeamBlockYellow:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<BloodCrystalTile_LargeC>(), 0, 1);
                            break;
                    }
                }
            }
            #endregion
        }

        public static void RKAutomatonDeco()
        {
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;
            Dictionary<Color, int> colorToObj = new()
            {
                [new Color(10, 0, 0)] = TileID.AmberGemspark,
                [new Color(20, 0, 0)] = TileID.AmethystGemspark,
                [new Color(30, 0, 0)] = TileID.AmethystGemsparkOff,
                [new Color(40, 0, 0)] = TileID.DiamondGemspark,
                [new Color(50, 0, 0)] = TileID.EmeraldGemspark,
                [new Color(60, 0, 0)] = TileID.EmeraldGemsparkOff,
                [new Color(70, 0, 0)] = TileID.RubyGemspark,
                [new Color(80, 0, 0)] = TileID.RubyGemsparkOff,
                [new Color(90, 0, 0)] = TileID.SapphireGemspark,
                [Color.Black] = -1
            };
            TexGenData ObjectTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/SoullessCavernsObjectsAutomaton");
            TexGen gen = TexGen.GetTexGenerator(ObjectTex, colorToObj);
            gen.Generate(offsetX, offsetY, true, false);


            #region Objects
            for (int x = offsetX; x < offsetX + ObjectTex.Width; x++)
            {
                for (int y = offsetY; y < offsetY + ObjectTex.Height; y++)
                {
                    switch (Main.tile[x, y].TileType)
                    {
                        case TileID.AmberGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<DeadAutomatonTile>());
                            break;
                        case TileID.AmethystGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<DeadAutomatonTile>(), 1);
                            break;
                        case TileID.AmethystGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<DeadAutomatonTile_Body>());
                            break;
                        case TileID.DiamondGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<DeadAutomatonTile_Body>(), 1);
                            break;
                        case TileID.EmeraldGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<DeadAutomatonTile_Drill>());
                            break;
                        case TileID.EmeraldGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<DeadAutomatonTile_Drill>(), 1);
                            break;
                        case TileID.RubyGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<HangingAutomatonTile>());
                            break;
                        case TileID.RubyGemsparkOff:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<HangingAutomatonTile2>());
                            break;
                        case TileID.SapphireGemspark:
                            Main.tile[x, y].ClearTile();
                            GenUtils.ObjectPlace(x, y, TileType<DeadAutomatonTile_Big>(), 1);
                            break;
                    }
                }
            }
            #endregion
        }

        #region Chest Contents
        public static void SpookChest(int x, int y, int chestID = 0)
        {
            int PlacementSuccess = WorldGen.PlaceChest(x + SoullessArea.Offset.X, y + SoullessArea.Offset.Y, (ushort)TileType<ShadestoneChestTile>(), false);

            int[] ChestLoot2 = new int[] {
                ItemID.MiningPotion, ItemID.BattlePotion, ItemType<LurkingKetredPotion>(), ItemID.InvisibilityPotion };
            int[] ChestLoot3 = new int[] {
                ItemID.EndurancePotion, ItemID.WrathPotion, ItemType<InsulatiumPotion>(), ItemType<ChakrogAnglerPotion>(), };

            if (PlacementSuccess >= 0)
            {
                int slot = 0;
                Chest chest = Main.chest[PlacementSuccess];

                int[] ChestLoot1 = new int[]
                { ItemType<SoulScroll>(), ItemType<MaskOfGrief>(), ItemType<StatuetteOfFaith>(), ItemType<ManiacsLantern>(), ItemType<CageFlail>(), ItemType<SoulCandles>(), ItemType<VesselDagger>(), ItemType<ShadestoneShackle>() };
                if (chestID is 1)
                {
                    ChestLoot1 = new int[]
                    { ItemType<SoulScroll>(), ItemType<MaskOfGrief>(), ItemType<ManiacsLantern>(), ItemType<CageFlail>(), ItemType<SoulCandles>(), ItemType<VesselDagger>(), ItemType<ShadestoneShackle>() };
                }

                if (chestID != 2)
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLoot1));
                    chest.item[slot++].Prefix(-1);
                }
                else
                {
                    chest.item[slot].SetDefaults(ItemType<ChakrogAnglerPotion>());
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }

                chest.item[slot].SetDefaults(ItemType<Shadesoul>());
                chest.item[slot++].stack = WorldGen.genRand.Next(1, 4);

                if (RedeHelper.GenChance(.66f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLoot2));
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
                if (RedeHelper.GenChance(.33f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLoot3));
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
            }
        }
        public static void RKChest(int x, int y)
        {
            int PlacementSuccess = WorldGen.PlaceChest(x + SoullessArea.Offset.X, y + SoullessArea.Offset.Y, (ushort)TileType<SilverwoodChestTile>(), false);

            int[] ChestLootWands = new int[] {
                ItemType<LivingSilverwoodWand>(), ItemType<LivingSilverwoodWand2>(), ItemType<LivingSilverwoodLeafWand>() };
            int[] ChestLootMetal = new int[] {
                ItemType<AncientAlloy>(), ItemType<EvergoldOre>() };
            int[] ChestLootPotions = new int[] {
                ItemType<MantlePotion>(), ItemType<CharismaPotion>(), ItemType<SoulStealerPotion>(), ItemType<AscensionPotion>(), ItemID.LuckPotionGreater, ItemID.FishingPotion, ItemID.LifeforcePotion, ItemID.WrathPotion, ItemID.BuilderPotion };

            if (PlacementSuccess >= 0)
            {
                int slot = 0;
                Chest chest = Main.chest[PlacementSuccess];

                int[] ChestLootGem = new int[]
                { ItemID.Amethyst, ItemID.Topaz, ItemID.Sapphire, ItemID.Emerald, ItemID.Ruby, ItemID.Diamond };

                chest.item[slot++].SetDefaults(ItemType<EvergoldKey>());

                chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLootGem));
                chest.item[slot++].stack = WorldGen.genRand.Next(6, 11);

                if (RedeHelper.GenChance(.66f))
                {
                    chest.item[slot++].SetDefaults(Utils.Next(WorldGen.genRand, ChestLootWands));
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLootMetal));
                    chest.item[slot++].stack = WorldGen.genRand.Next(5, 15);
                }
                if (RedeHelper.GenChance(.33f))
                {
                    WeightedRandom<int> shroom = new(WorldGen.genRand);
                    shroom.Add(ItemType<PaleBrittlecap>(), 10);
                    shroom.Add(ItemType<ToxicAngel>());

                    chest.item[slot].SetDefaults(shroom);
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 4);
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(ItemType<EvergoldDagger>());
                    chest.item[slot++].stack = WorldGen.genRand.Next(25, 50);
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(ItemID.SuperHealingPotion);
                    chest.item[slot++].stack = WorldGen.genRand.Next(3, 6);
                }
                if (RedeHelper.GenChance(.66f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLootPotions));
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(ItemType<KingdomTorch>());
                    chest.item[slot++].stack = WorldGen.genRand.Next(15, 30);
                }
            }
        }
        #endregion

        #region Actuation
        public static void Actuation()
        {
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;

            for (int x = 1295 + offsetX; x < 1301 + offsetX; x++)
            {
                for (int y = 1049 + offsetY; y < 1069 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 1553 + offsetX; x < 1601 + offsetX; x++)
            {
                for (int y = 128 + offsetY; y < 143 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>() || Framing.GetTileSafely(x, y).TileType == TileType<OvergrownAncientSlateBrickTile>())
                        Wiring.ActuateForced(x, y);
                    if ((x < 1572 + offsetX || x > 1584 + offsetX) && Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 996 + offsetX; x < 1244 + offsetX; x++)
            {
                for (int y = 1059 + offsetY; y < 1079 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 945 + offsetX; x < 964 + offsetX; x++)
            {
                for (int y = 531 + offsetY; y < 550 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 499 + offsetX; x < 566 + offsetX; x++)
            {
                for (int y = 445 + offsetY; y < 462 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 561 + offsetX; x < 568 + offsetX; x++)
            {
                for (int y = 445 + offsetY; y < 455 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 561 + offsetX; x < 607 + offsetX; x++)
            {
                for (int y = 354 + offsetY; y < 374 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 665 + offsetX; x < 671 + offsetX; x++)
            {
                for (int y = 312 + offsetY; y < 330 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 635 + offsetX; x < 640 + offsetX; x++)
            {
                for (int y = 300 + offsetY; y < 318 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 619 + offsetX; x < 624 + offsetX; x++)
            {
                for (int y = 294 + offsetY; y < 309 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 535 + offsetX; x < 540 + offsetX; x++)
            {
                for (int y = 278 + offsetY; y < 293 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 554 + offsetX; x < 559 + offsetX; x++)
            {
                for (int y = 278 + offsetY; y < 293 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBrickTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 1040 + offsetX; x < 1043 + offsetX; x++)
            {
                for (int y = 395 + offsetY; y < 414 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 950 + offsetX; x < 1098 + offsetX; x++)
            {
                for (int y = 308 + offsetY; y < 323 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<AncientSlatePillarTile>() || Framing.GetTileSafely(x, y).TileType == TileType<AncientSlateBeamTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
            for (int x = 666 + offsetX; x < 800 + offsetX; x++)
            {
                for (int y = 195 + offsetY; y < 302 + offsetY; y++)
                {
                    if (Framing.GetTileSafely(x, y).TileType == TileType<LivingSilverwoodTile>() || Framing.GetTileSafely(x, y).TileType == TileType<LivingSilverwoodTwistedTile>())
                        Wiring.ActuateForced(x, y);
                }
            }
        }
        #endregion
    }
    public class SoullessPassStructures : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Building Ruins";
            Mod mod = Redemption.Instance;
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;

            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/AquaductPuzzle3", new Point16(751 + offsetX, 1557 + offsetY), mod);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/AquaductPuzzle1", new Point16(710 + offsetX, 1550 + offsetY), mod);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/AquaductPuzzle2", new Point16(782 + offsetX, 1526 + offsetY), mod);

            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/AquaductPlatforming", new Point16(657 + offsetX, 1394 + offsetY), mod);

            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/LoversShrine", new Point16(1694 + offsetX, 1161 + offsetY), mod);

            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SoullessTempleWater", new Point16(1445 + offsetX, 1275 + offsetY), mod);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SoullessTempleTheatre", new Point16(1470 + offsetX, 1430 + offsetY), mod);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SoullessTempleSongbook", new Point16(1391 + offsetX, 1167 + offsetY), mod);

            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/ShadowCabin1", new Point16(958 + offsetX, 830 + offsetY), mod);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/ShadowCabin4", new Point16(1222 + offsetX, 915 + offsetY), mod);

            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/SCForestScaff1", new Point16(1062 + offsetX, 933 + offsetY), mod);

            progress.Set(.1f);

            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/Soulless/RuinedKingdomHouses", 1, new Point16(829 + offsetX, 439 + offsetY), mod);
            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/Soulless/RuinedKingdomHouses", 2, new Point16(811 + offsetX, 351 + offsetY), mod);

            Point16 origin = new(944 + offsetX, 193 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedKingdomTown2", origin, mod);
            //origin = new(1218 + offsetX, 239 + offsetY);
            //StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedKingdomPark", origin, mod);
            origin = new(1442 + offsetX, 232 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedKingdomDock", origin, mod);
            progress.Set(.2f);
            origin = new(1186 + offsetX, 311 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedMinesFull", origin, mod);
            origin = new(1446 + offsetX, 264 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedMinesSunkenTown", origin, mod);
            //origin = new(1555 + offsetX, 497 + offsetY);
            //StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedMinesDrop", origin, mod);
            //progress.Set(.2f);
            //origin = new(1387 + offsetX, 664 + offsetY);
            //StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedMinesSmeltery", origin, mod);
            progress.Set(.25f);
            origin = new(1489 + offsetX, 835 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedMinesAlrok", origin, mod);
            progress.Set(.3f);

            origin = new(72 + offsetX, 85 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepUpperHalf", origin, mod);
            origin = new(72 + offsetX, 329 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepLowerHalf", origin, mod);
            origin = new(665 + offsetX, 172 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepTree", origin, mod);

            /*origin = new(160 + offsetX, 535 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepEntranceHall", origin, mod);
            progress.Set(.4f);
            origin = new(306 + offsetX, 566 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepPrisonTraps", origin, mod);
            origin = new(236 + offsetX, 566 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepPrisonTraps2", origin, mod);
            origin = new(113 + offsetX, 567 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepPrisonJoe", origin, mod);
            progress.Set(.5f);
            origin = new(138 + offsetX, 440 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepStorage", origin, mod);*/
            progress.Set(.6f);
            //origin = new(470 + offsetX, 343 + offsetY);
            //StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepMurotan", origin, mod);
            origin = new(477 + offsetX, 329 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepBarracks", origin, mod);

            /*progress.Set(.7f);
            origin = new(198 + offsetX, 160 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepLeftVert", origin, mod);
            origin = new(235 + offsetX, 329 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepCollapsedRoom", origin, mod);
            progress.Set(.8f);
            origin = new(204 + offsetX, 92 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepGarden", origin, mod);
            progress.Set(.9f);
            origin = new(434 + offsetX, 160 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepRightVert", origin, mod);
            origin = new(236 + offsetX, 170 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepChapel", origin, mod);

            origin = new(470 + offsetX, 192 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/KeepThroneRoom", origin, mod);
            */
            progress.Set(.9f);

            origin = new(671 + offsetX, 267 + offsetY);
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/RuinedKingdomTown1", origin, mod);
            //origin = new(1331 + offsetX, 263 + offsetY);
            //StructureHelper.API.Generator.GenerateStructure("WorldGeneration/Soulless/UlrythTomb", origin, mod);

            GenUtils.ObjectPlace(820 + offsetX, 1554 + offsetY, TileID.LogicSensor, 3);
            TELogicSensor.Hook_AfterPlacement(820 + offsetX, 1554 + offsetY, TileID.LogicSensor, 3);

            GenUtils.ObjectPlace(981 + offsetX, 835 + offsetY, TileType<SpectralOilTile>());
            GenUtils.ObjectPlace(968 + offsetX, 841 + offsetY, TileType<SpectralOilTile>());
            GenUtils.ObjectPlace(1228 + offsetX, 934 + offsetY, TileType<SpectralOilTile>());
            GenUtils.ObjectPlace(1236 + offsetX, 956 + offsetY, TileType<SpectralOilTile>());
        }
        public SoullessPassStructures() : base("Furnishing Caverns", 0.3f) { }
    }
    public class SoullessPassGems : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Generating Gemstones";
            if (Main.getGoodWorld)
            {
                for (int k = 0; k < (int)(1800 * 1800 * 10E-04); k++)
                {
                    int tilesX = WorldGen.genRand.Next(0, 1800);
                    int tilesY = WorldGen.genRand.Next(0, 1800);

                    if (Main.tile[tilesX, tilesY].TileType == TileType<AncientSlateTile>())
                    {
                        new EvergoldOreGen(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-12, 12), new Point16(-3, 3), WorldGen.genRand.Next(4, 20), WorldGen.genRand.Next(6, 34), (ushort)TileType<MagmaSlateTile>(), false, true).Start();
                    }
                }
            }
            int[] GemArray = { TileType<AncientSlateTopazTile>(),
                TileType<AncientSlateAmethystTile>(),
                TileType<AncientSlateSapphireTile>(),
                TileType<AncientSlateEmeraldTile>(),
                TileType<AncientSlateRubyTile>(),
                TileType<AncientSlateDiamondTile>() };
            for (int k = 0; k < (int)(1800 * 1800 * 4E-04); k++)
            {
                int tilesX = WorldGen.genRand.Next(0, 1800);
                int tilesY = WorldGen.genRand.Next(0, 1800);

                progress.Set(k / (1800 * 1800 * 4E-04) / 2);
                if (Main.tile[tilesX, tilesY].TileType == TileType<AncientSlateTile>())
                {
                    new EvergoldOreGen(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-12, 12), new Point16(-3, 3), WorldGen.genRand.Next(1, 12), WorldGen.genRand.Next(4, 14), (ushort)TileType<AncientSlateGemTile>(), false, true).Start();
                }
            }
            for (int k = 0; k < (int)(1800 * 1800 * 4E-03); k++)
            {
                int gemType = Utils.Next(WorldGen.genRand, GemArray);
                int tilesX = WorldGen.genRand.Next(0, 1800);
                int tilesY = WorldGen.genRand.Next(0, 1800);

                progress.Set((k / (1800 * 1800 * 4E-03) / 2) + .5f);
                if (Main.tile[tilesX, tilesY].TileType == TileType<AncientSlateTile>())
                {
                    new EvergoldOreGen(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-12, 12), new Point16(-3, 3), WorldGen.genRand.Next(1, 12), WorldGen.genRand.Next(4, 14), (ushort)gemType, false, true).Start();
                }
            }
            if (RedeConfigServer.Instance.FunniNoSoulless)
            {
                for (int i = 0; i < Main.maxTilesX; i++)
                {
                    for (int j = 0; j < Main.maxTilesY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile)
                        {
                            if (tile.TileType == TileType<ShadestoneTile>())
                                tile.TileType = (ushort)TileType<AncientSlateTile>();
                            if (tile.TileType == TileType<ShadestoneBrickTile>())
                                tile.TileType = (ushort)TileType<AncientSlateBrickTile>();
                            if (tile.TileType == TileType<ShadestoneMossyTile>())
                                tile.TileType = (ushort)TileType<OvergrownAncientSlateBrickTile>();
                            if (tile.TileType == TileType<ShadestoneBrickMossyTile>())
                                tile.TileType = (ushort)TileType<OvergrownAncientSlateBrickTile>();
                            if (tile.TileType == TileType<ShadestoneSlabTile>())
                                tile.TileType = (ushort)TileType<AncientSlateBeamTile>();
                            if (tile.TileType == TileType<ShadestonePillarTile>())
                                tile.TileType = (ushort)TileType<AncientSlatePillarTile>();
                            if (tile.TileType == TileType<ShadestoneGrassTile>())
                                tile.TileType = (ushort)TileType<AncientLushGrassTile>();
                        }
                    }
                }
            }
        }
        public SoullessPassGems() : base("Generating Gemstones", 0.1f) { }
    }
    public class SoullessPass3 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Sprinkling Spooky Pots";
            #region Pots for Soulless Caverns
            /*for (int i = 0; i < SoullessArea.ShadowForestArea.Width / 16; i++)
            {
                for (int j = 0; j < 231; j++)
                {
                    int x = i + (SoullessArea.ShadowForestArea.X / 16);
                    int y = j + (SoullessArea.ShadowForestArea.Y / 16);
                    Tile tile = Framing.GetTileSafely(x, y);
                    if (!tile.HasTile)
                        continue;

                    if (tile.TileType == TileType<ShadestoneGrassTile>() && WorldGen.InWorld(i, j))
                        WorldGen.TryGrowingTreeByType(TileType<ShadowTree>(), i, j);
                }
            }*/
            for (int num = 0; num < 1800; num++)
            {
                int xAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.X - 45);
                int yAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.Y - 45);
                for (int DecoX = xAxis; DecoX < xAxis + 45; DecoX++)
                {
                    for (int DecoY = yAxis; DecoY < yAxis + 45; DecoY++)
                    {
                        Tile tile = Framing.GetTileSafely(DecoX, DecoY);
                        if (tile.TileType == TileType<ShadestoneBrickTile>() && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                        {
                            if (WorldGen.genRand.NextBool(15))
                                WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<ShadePots>(), true, WorldGen.genRand.Next(3));
                        }
                        if (tile.TileType == TileType<ShadestoneTile>() && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                        {
                            if (WorldGen.genRand.NextBool(30))
                                WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<ShadePots>(), true, WorldGen.genRand.Next(3));
                        }
                        if (yAxis < 900 && (tile.TileType == TileType<AncientSlateBrickTile>() || tile.TileType == TileType<AncientSlateBeamTile>()) && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                        {
                            if (WorldGen.genRand.NextBool(30))
                            {
                                if (WorldGen.genRand.NextBool(2))
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<EvergoldPot1>(), true, WorldGen.genRand.Next(3));
                                else
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<EvergoldPot2>(), true, WorldGen.genRand.Next(2));
                            }
                            if (WorldGen.genRand.NextBool(100))
                                WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<EvergoldUrnTile>(), true, WorldGen.genRand.Next(3));
                        }
                    }
                }
                progress.Set(num / 1800);
            }
            #endregion
        }
        public SoullessPass3() : base("Sprinkling Spooky Pots", 0.1f) { }
    }
    public class SoullessPass4 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Growing Cysts";
            #region Ambient Tiles
            for (int i = SoullessArea.Offset.X; i < 1800 + SoullessArea.Offset.X; i++)
            {
                for (int j = SoullessArea.Offset.Y; j < 1800 + SoullessArea.Offset.Y; j++)
                {
                    progress.Set((float)(j + i * (1800 + SoullessArea.Offset.Y)) / ((1800 + SoullessArea.Offset.X) * (1800 + SoullessArea.Offset.Y)));

                    ushort type = Framing.GetTileSafely(i, j).TileType;
                    if ((type == TileType<ShadestoneTile>() || type == TileType<ShadestoneMossyTile>()) && !Framing.GetTileSafely(i, j - 1).HasTile && WorldGen.InWorld(i, j))
                    {
                        if (WorldGen.genRand.NextBool(10))
                            WorldGen.PlaceObject(i, j - 1, TileType<ShadeCyst>(), true);
                    }
                    if (type == TileType<ShadestoneGrassTile>() && !Framing.GetTileSafely(i, j - 1).HasTile && Framing.GetTileSafely(i + 1, j).HasTile && Framing.GetTileSafely(i - 1, j).HasTile)
                    {
                        if (WorldGen.genRand.NextBool(18))
                        {
                            switch (WorldGen.genRand.Next(3))
                            {
                                default:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco9>(), true, WorldGen.genRand.Next(2));
                                    break;
                                case 1:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco10>(), true, WorldGen.genRand.Next(2));
                                    break;
                                case 2:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco11>(), true, WorldGen.genRand.Next(2));
                                    break;
                            }
                        }
                    }
                }
            }
            #endregion
        }
        public SoullessPass4() : base("Growing Cysts", 0.1f) { }
    }
    public class SoullessPass5 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Sprinkling Spooky Objects";
            #region Random Deco for Soulless Caverns
            for (int i = 50 + SoullessArea.Offset.X; i < 1750 + SoullessArea.Offset.X; i++)
            {
                progress.Set(i / 1800f / 3f);
                for (int j = 50 + SoullessArea.Offset.Y; j < 1750 + SoullessArea.Offset.Y; j++)
                {
                    ushort type = Framing.GetTileSafely(i, j).TileType;
                    if ((type == TileType<ShadestoneTile>() || type == TileType<ShadestoneMossyTile>()) && !Framing.GetTileSafely(i, j - 1).HasTile)
                    {
                        if (WorldGen.genRand.NextBool(2))
                        {
                            switch (WorldGen.genRand.Next(8))
                            {
                                default:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco2>(), true, WorldGen.genRand.Next(7));
                                    break;
                                case 1:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco1>(), true);
                                    break;
                                case 2:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco3>(), true, WorldGen.genRand.Next(3));
                                    break;
                                case 3:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco4>(), true, WorldGen.genRand.Next(2), direction: WorldGen.genRand.NextBool() ? 1 : -1);
                                    break;
                                case 4:
                                    if (WorldGen.genRand.NextBool(2))
                                        goto default;
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco6>(), true);
                                    break;
                                case 5:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco7>(), true, WorldGen.genRand.Next(4));
                                    break;
                                case 6:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco8>(), true, WorldGen.genRand.Next(2));
                                    break;
                            }
                        }
                    }
                    if ((type == TileType<ShadestoneBrickTile>() || type == TileType<ShadestoneBrickMossyTile>() || type == TileType<ShadestoneSlabTile>()) && !Framing.GetTileSafely(i, j - 1).HasTile)
                    {
                        if (WorldGen.genRand.NextBool(6))
                        {
                            switch (WorldGen.genRand.Next(8))
                            {
                                default:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco2>(), true, WorldGen.genRand.Next(7));
                                    break;
                                case 1:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco1>(), true);
                                    break;
                                case 2:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco4>(), true, WorldGen.genRand.Next(2), direction: WorldGen.genRand.NextBool() ? 1 : -1);
                                    break;
                                case 3:
                                    if (WorldGen.genRand.NextBool(2))
                                        goto default;
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco6>(), true);
                                    break;
                                case 4:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco7>(), true, 3);
                                    break;
                                case 5:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco8>(), true, WorldGen.genRand.Next(2));
                                    break;
                            }
                        }
                    }
                }
            }
            for (int num = 0; num < 1200; num++)
            {
                progress.Set((num / 1200 / 3) + .333f);

                int xAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.X - 45);
                int yAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.Y - 45);
                for (int DecoX = xAxis; DecoX < xAxis + 45; DecoX++)
                {
                    for (int DecoY = yAxis; DecoY < yAxis + 45; DecoY++)
                    {
                        if (Framing.GetTileSafely(DecoX, DecoY).WallType == WallType<ShadestoneBrickWallTile>())
                        {
                            if (WorldGen.genRand.NextBool(1400))
                                WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<ShadeDeco5>(), true, WorldGen.genRand.Next(3));
                        }
                    }
                }
            }
            for (int i = 230 + SoullessArea.Offset.X; i < 890 + SoullessArea.Offset.X; i++)
            {
                for (int j = 1530 + SoullessArea.Offset.Y; j < 1676 + SoullessArea.Offset.Y; j++)
                {
                    Tile tile = Framing.GetTileSafely(i, j);
                    if (!tile.HasTile || Framing.GetTileSafely(i, j - 1).HasTile)
                        continue;

                    if (Framing.GetTileSafely(i + 1, j).HasTile && Framing.GetTileSafely(i - 1, j).HasTile)
                    {
                        if (WorldGen.genRand.NextBool(20))
                        {
                            switch (WorldGen.genRand.Next(4))
                            {
                                default:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco13>(), true);
                                    break;
                                case 1:
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco14>(), true);
                                    break;
                                case 2:
                                    if (!Framing.GetTileSafely(i + 2, j).HasTile || !Framing.GetTileSafely(i - 2, j).HasTile)
                                        goto case 1;
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco15>(), true);
                                    break;
                                case 3:
                                    if (!Framing.GetTileSafely(i + 2, j).HasTile || !Framing.GetTileSafely(i - 2, j).HasTile || !Framing.GetTileSafely(i + 3, j).HasTile || !Framing.GetTileSafely(i - 3, j).HasTile)
                                        goto case 2;
                                    WorldGen.PlaceObject(i, j - 1, TileType<ShadeDeco16>(), true);
                                    break;
                            }
                        }
                    }
                }
            }
            #endregion
            progress.Message = "Crumbling Ruins";
            #region Random Deco for Ruined Kingdom
            for (int num = 0; num < 1800; num++)
            {
                progress.Set((num / 1800 / 3) + .666f);

                int xAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.X - 45);
                int yAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.Y - 45);
                for (int DecoX = xAxis; DecoX < xAxis + 45; DecoX++)
                {
                    for (int DecoY = yAxis; DecoY < yAxis + 45; DecoY++)
                    {
                        ushort type = Framing.GetTileSafely(DecoX, DecoY).TileType;
                        if (type == TileType<AncientSlateTile>() && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                        {
                            if (WorldGen.genRand.NextBool(4))
                            {
                                switch (WorldGen.genRand.Next(7))
                                {
                                    default:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks>(), true, WorldGen.genRand.Next(4));
                                        break;
                                    case 2:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks2>(), true, WorldGen.genRand.Next(2));
                                        break;
                                    case 3:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks3>(), true, WorldGen.genRand.Next(3));
                                        break;
                                    case 4:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks4>(), true, WorldGen.genRand.Next(3));
                                        break;
                                    case 5:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks5>(), true, WorldGen.genRand.Next(3));
                                        break;
                                }
                            }
                        }
                        if ((type == TileType<AncientSlateBrickTile>() || type == TileType<AncientSlateBeamTile>() || type == TileType<AncientSlatePillarTile>()) && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                        {
                            if (WorldGen.genRand.NextBool(6))
                            {
                                switch (WorldGen.genRand.Next(3))
                                {
                                    default:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks>(), true, WorldGen.genRand.Next(7));
                                        break;
                                    case 1:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks2>(), true, WorldGen.genRand.NextBool(60) ? 2 : WorldGen.genRand.Next(2));
                                        break;
                                    case 2:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks3>(), true, WorldGen.genRand.Next(2));
                                        break;
                                    case 3:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks4>(), true, WorldGen.genRand.Next(3));
                                        break;
                                    case 4:
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<SlateRocks5>(), true, WorldGen.genRand.Next(3));
                                        break;
                                }
                            }
                        }
                    }
                }
            }

            List<Point16> bloodThresherSpawns = [];

            for (int i = SoullessArea.Offset.X; i < 1800 + SoullessArea.Offset.X; i++)
            {
                for (int j = SoullessArea.Offset.Y; j < 900 + SoullessArea.Offset.Y; j++)
                {
                    ushort type = Framing.GetTileSafely(i, j).TileType;
                    if ((type == TileType<AncientSlateTile>() || type == TileType<AncientSlateBeamTile>() || type == TileType<AncientSlatePillarTile>() || type == TileType<AncientSlateBrickTile>() || type == TileType<SilverwoodFloorboardTile>()) && !Framing.GetTileSafely(i, j - 1).HasTile)
                    {
                        // None in Joe's hidy room
                        if (i > 93 + SoullessArea.Offset.X && j > 576 + SoullessArea.Offset.Y && i < 290 + SoullessArea.Offset.X && j < 643 + SoullessArea.Offset.Y)
                            continue;
                        // None in Alrok's hidy room
                        if (i > 1510 + SoullessArea.Offset.X && j > 830 + SoullessArea.Offset.Y && j < 900 + SoullessArea.Offset.Y)
                            continue;

                        if (i > 1130 + SoullessArea.Offset.X && j > 407 + SoullessArea.Offset.Y)
                        {
                            bool blocked = false;
                            for (int x = 0; x <= 1; x++)
                            {
                                for (int y = 1; y <= 2; y++)
                                {
                                    if (Main.tile[i + x, j - y].HasTile && !Main.tileCut[Main.tile[i + x, j - y].TileType] && !TileID.Sets.BreakableWhenPlacing[Main.tile[i + x, j - y].TileType])
                                        blocked = true;
                                }
                            }
                            if (!blocked && Framing.GetTileSafely(i + 1, j).HasTile && Framing.GetTileSafely(i, j - 1).LiquidType != LiquidID.Lava && Framing.GetTileSafely(i + 1, j).Slope == SlopeType.Solid && Framing.GetTileSafely(i, j).Slope == SlopeType.Solid)
                                bloodThresherSpawns.Add(new Point16(i, j - 1));
                        }

                        int chance = 28;
                        if (i > 1130 + SoullessArea.Offset.X && j > 320 + SoullessArea.Offset.Y)
                            chance = 5;
                        if (WorldGen.genRand.NextBool(chance))
                        {
                            switch (WorldGen.genRand.Next(2))
                            {
                                default:
                                    WorldGen.PlaceObject(i, j - 1, TileType<BloodSkeletalRemainsTile1>(), true, WorldGen.genRand.Next(3), direction: WorldGen.genRand.NextBool() ? 1 : -1);
                                    break;
                                case 1:
                                    WorldGen.PlaceObject(i, j - 1, TileType<BloodSkeletalRemainsTile2>(), true, WorldGen.genRand.Next(3), direction: WorldGen.genRand.NextBool() ? 1 : -1);
                                    break;
                            }
                        }
                    }
                }
            }
            if (bloodThresherSpawns != null && bloodThresherSpawns.Count > 0)
            {
                var amount = 4 * 4;
                for (int a = 0; a < amount; a++)
                {
                    Point16 place;
                    place = WorldGen.genRand.Next([.. bloodThresherSpawns]);
                    GenUtils.ObjectPlace(place.X, place.Y, TileType<BloodThresherTile>(), a % 4, WorldGen.genRand.NextBool() ? -1 : 1);
                    bloodThresherSpawns.Remove(place);
                }
            }
            #endregion
        }
        public SoullessPass5() : base("Sprinkling Spooky Objects", 0.1f) { }
    }
    public class SoullessPass6 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Have a Fungus";
            #region Let it Grow
            for (int k = 0; k < (int)(1800 * 1800 * 8E-03); k++)
            {
                int tilesX = WorldGen.genRand.Next(0, 1800);
                int tilesY = WorldGen.genRand.Next(0, 1800);

                if (Main.tile[tilesX, tilesY].TileType == TileType<AncientLushGrassTile>())
                {
                    new AncientGoldGrassGen(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-24, 24), new Point16(-24, 24), WorldGen.genRand.Next(12, 20), WorldGen.genRand.Next(6, 16), (ushort)TileType<AncientGoldGrassTile2>(), false, true).Start();
                }
                else if (Main.tile[tilesX, tilesY].TileType == TileType<OvergrownAncientSlateBrickTile>())
                {
                    new OvergrownGoldBrickGen(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-24, 24), new Point16(-24, 24), WorldGen.genRand.Next(12, 20), WorldGen.genRand.Next(6, 16), (ushort)TileType<OvergrownAncientSlateBrickTile3>(), false, true).Start();
                }
                else if (Main.tile[tilesX, tilesY].TileType == TileType<OvergrownAncientSlateBeamTile>())
                {
                    new OvergrownGoldBeamGen(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-24, 24), new Point16(-24, 24), WorldGen.genRand.Next(12, 20), WorldGen.genRand.Next(6, 16), (ushort)TileType<OvergrownAncientSlateBeamTile3>(), false, true).Start();
                }
            }
            for (int k = 0; k < (int)(1800 * 1800 * 8E-02); k++)
            {
                int tilesX = WorldGen.genRand.Next(0, 1800);
                int tilesY = WorldGen.genRand.Next(0, 1800);

                if (Main.tile[tilesX, tilesY].TileType == TileType<AncientGoldGrassTile2>())
                {
                    new AncientGoldGrassGen2(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-24, 24), new Point16(-24, 24), WorldGen.genRand.Next(12, 20), WorldGen.genRand.Next(6, 16), (ushort)TileType<AncientGoldGrassTile>(), false, true).Start();
                }
                else if (Main.tile[tilesX, tilesY].TileType == TileType<OvergrownAncientSlateBrickTile3>())
                {
                    new OvergrownGoldBrickGen2(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-24, 24), new Point16(-24, 24), WorldGen.genRand.Next(12, 20), WorldGen.genRand.Next(6, 16), (ushort)TileType<OvergrownAncientSlateBrickTile2>(), false, true).Start();
                }
                else if (Main.tile[tilesX, tilesY].TileType == TileType<OvergrownAncientSlateBeamTile3>())
                {
                    new OvergrownGoldBeamGen2(new Vector2(tilesX, tilesY), Vector2.Zero, new Point16(-24, 24), new Point16(-24, 24), WorldGen.genRand.Next(12, 20), WorldGen.genRand.Next(6, 16), (ushort)TileType<OvergrownAncientSlateBrickTile2>(), false, true).Start();
                }
            }
            for (int num = 0; num < 1800; num++)
            {
                progress.Set(num / 1800 / 2);

                int xAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.X - 45);
                int yAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.Y - 45);
                for (int DecoX = xAxis; DecoX < xAxis + 45; DecoX++)
                {
                    for (int DecoY = yAxis; DecoY < yAxis + 45; DecoY++)
                    {
                        ushort type = Framing.GetTileSafely(DecoX, DecoY).TileType;
                        if (type == TileType<AncientSlateTile>() || type == TileType<AncientLushDirtTile>())
                        {
                            if (!Framing.GetTileSafely(DecoX, DecoY + 1).HasTile && WorldGen.genRand.NextBool(80))
                                WorldGen.PlaceObject(DecoX, DecoY + 1, TileType<HangingBrittlecapTile>(), true, WorldGen.genRand.Next(6));
                            if (WorldGen.genRand.NextBool(50))
                            {
                                if (!Framing.GetTileSafely(DecoX + 1, DecoY).HasTile)
                                {
                                    switch (WorldGen.genRand.Next(3))
                                    {
                                        default:
                                            WorldGen.PlaceObject(DecoX + 1, DecoY, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4), 0, -1, 1);

                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX + 1, DecoY + 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4), 0, -1, 1);
                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX + 1, DecoY - 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4), 0, -1, 1);
                                            break;
                                        case 1:
                                            WorldGen.PlaceObject(DecoX + 1, DecoY, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4, 8), 0, -1, 1);

                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX + 1, DecoY + 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4, 8), 0, -1, 1);
                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX + 1, DecoY - 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4, 8), 0, -1, 1);
                                            break;
                                        case 2:
                                            WorldGen.PlaceObject(DecoX + 1, DecoY, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(8, 12), 0, -1, 1);

                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX + 1, DecoY + 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(8, 12), 0, -1, 1);
                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX + 1, DecoY - 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(8, 12), 0, -1, 1);
                                            break;
                                    }
                                }
                                if (!Framing.GetTileSafely(DecoX - 1, DecoY).HasTile)
                                {
                                    switch (WorldGen.genRand.Next(3))
                                    {
                                        default:
                                            WorldGen.PlaceObject(DecoX - 1, DecoY, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4));

                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX - 1, DecoY + 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4));
                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX - 1, DecoY - 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4));
                                            break;
                                        case 1:
                                            WorldGen.PlaceObject(DecoX - 1, DecoY, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4, 8));

                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX - 1, DecoY + 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4, 8));
                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX - 1, DecoY - 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(4, 8));
                                            break;
                                        case 2:
                                            WorldGen.PlaceObject(DecoX - 1, DecoY, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(8, 12));

                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX - 1, DecoY + 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(8, 12));
                                            if (WorldGen.genRand.NextBool())
                                                WorldGen.PlaceObject(DecoX - 1, DecoY - 1, TileType<ShelfBrittlecapTile>(), true, WorldGen.genRand.Next(8, 12));
                                            break;
                                    }
                                }
                            }
                            if (!Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                            {
                                if (WorldGen.genRand.NextBool(50))
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<PaleBrittlecapTile>(), true, WorldGen.genRand.Next(5));
                                if (WorldGen.genRand.NextBool(50))
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<PaleBrittlecapTile2>(), true, WorldGen.genRand.Next(3));
                                if (WorldGen.genRand.NextBool(1000))
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<ToxicAngelTile>(), true, WorldGen.genRand.Next(5));
                                if (WorldGen.genRand.NextBool(1500))
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<ToxicAngelBigTile>(), true, WorldGen.genRand.Next(3));
                            }
                        }
                    }
                }
            }
            for (int i = SoullessArea.Offset.X; i < 1800 + SoullessArea.Offset.X; i++)
            {
                for (int j = SoullessArea.Offset.Y; j < 1800 + SoullessArea.Offset.Y; j++)
                {
                    progress.Set(((float)(j + i * (1800 + SoullessArea.Offset.Y)) / ((1800 + SoullessArea.Offset.X) * (1800 + SoullessArea.Offset.Y)) / 2) + .5f);

                    if (WorldGen.InWorld(i, j))
                    {
                        WorldGen.TryGrowingTreeByType(TileType<ShadowTree>(), i, j);
                        WorldGen.TryGrowingTreeByType(WorldGen.genRand.NextBool(4) ? TileType<SilverwoodTree2>() : TileType<SilverwoodTree>(), i, j);

                        if (WorldGen.genRand.NextBool(10))
                            WorldGen.TryGrowingTreeByType(TileType<PaleBrittlecapTree>(), i, j);
                    }

                    Tile tile = Framing.GetTileSafely(i, j);
                    if (!tile.HasTile)
                        continue;
                    if (tile.TileType == TileType<ShadestoneBrickMossyTile>() || tile.TileType == TileType<ShadestoneMossyTile>() || tile.TileType == TileType<NooserootVines>())
                    {
                        ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                        if (tile2 != null)
                        {
                            for (int v = 0; v < 50; v++)
                            {
                                tile2.RandomUpdate(i, j);
                                GetInstance<NooserootVineGlobalTile>().VineUpdate(i, j, false);
                            }
                        }
                    }
                    if (tile.TileType == TileType<ShadestoneGrassTile>() || tile.TileType == TileType<ShadowLeafTile>() || tile.TileType == TileType<ShadowVine>())
                    {
                        ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                        if (tile2 != null)
                        {
                            for (int v = 0; v < 50; v++)
                            {
                                tile2.RandomUpdate(i, j);
                                GetInstance<ShadowVineGlobalTile>().VineUpdate(i, j, false);
                            }
                        }
                    }
                    if (tile.TileType == TileType<AncientLushGrassTile>() || tile.TileType == TileType<AncientGrassVines>() || tile.TileType == TileType<OvergrownAncientSlateBeamTile>() || tile.TileType == TileType<OvergrownAncientSlateBrickTile>())
                    {
                        ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                        if (tile2 != null)
                        {
                            for (int v = 0; v < 20; v++)
                            {
                                tile2.RandomUpdate(i, j);
                                GetInstance<AncientGrassVineGlobalTile>().VineUpdate(i, j, false);
                            }
                        }
                    }
                    if (tile.TileType == TileType<AncientGoldGrassTile>() || tile.TileType == TileType<AncientGoldGrassTile2>() || tile.TileType == TileType<AncientGrassVines_Gold>() || tile.TileType == TileType<OvergrownAncientSlateBeamTile2>() || tile.TileType == TileType<OvergrownAncientSlateBrickTile2>())
                    {
                        ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                        if (tile2 != null)
                        {
                            for (int v = 0; v < 20; v++)
                            {
                                tile2.RandomUpdate(i, j);
                                GetInstance<AncientGrassVineGlobalTile_Gold>().VineUpdate(i, j, false);
                            }
                        }
                    }
                    if (tile.TileType == TileType<AncientLushDirtTile>() || tile.TileType == TileType<AncientSlateTile>() || tile.TileType == TileType<PaleBrittlecapVines>())
                    {
                        ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                        if (tile2 != null)
                        {
                            for (int v = 0; v < 20; v++)
                                GetInstance<PaleBrittlecapVineGlobalTile>().VineUpdate(i, j, false);
                        }
                    }
                    if (tile.TileType == TileType<AncientLushDirtTile>() && Framing.GetTileSafely(i, j - 1).TileType != TileID.Trees && WorldGen.genRand.NextBool(3))
                        WorldGen.PlaceTile(i, j, TileType<AncientDirtTile>(), true, true);

                    if (i > 1290 + SoullessArea.Offset.X && j > 1220 + SoullessArea.Offset.Y && tile.TileType == TileType<ShadestoneSlabTile>())
                    {
                        bool space = true;
                        for (int n = -2; n < 3; n++)
                        {
                            if (!Framing.GetTileSafely(i + n, j).HasTile)
                            {
                                space = false;
                                break;
                            }
                        }
                        if (space && WorldGen.genRand.NextBool(50))
                        {
                            WorldGen.PlaceObject(i, j + 1, TileType<OnyxwoodRootsTile>(), true, direction: WorldGen.genRand.NextBool() ? -1 : 1);
                        }
                    }
                }
            }
            #endregion
        }
        public SoullessPass6() : base("Have a Fungus", 0.01f) { }
    }
    public class SoullessPass7 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Smoothing Tiles";
            int[] TileArray = { TileType<ShadestoneTile>(),
                TileType<MasksTile>(),
                TileType<ShadestoneMossyTile>(),
                TileType<ShadestoneGrassTile>(),
                TileType<ShadowMatterTile>(),
                TileType<AncientLushDirtTile>(),
                TileType<AncientDirtTile>(),
                TileType<AncientLushGrassTile>(),
                TileType<AncientGoldGrassTile>(),
                TileType<AncientGoldGrassTile2>(),
                TileType<AncientSlateTile>(),
                TileType<AncientSlateGemTile>(),
            };
            for (int i = SoullessArea.Offset.X; i < 1800 + SoullessArea.Offset.X; i++)
            {
                for (int j = SoullessArea.Offset.Y; j < 1800 + SoullessArea.Offset.Y; j++)
                {
                    progress.Set((float)(j + i * (1800 + SoullessArea.Offset.Y)) / ((1800 + SoullessArea.Offset.X) * (1800 + SoullessArea.Offset.Y)));

                    if (WorldGen.InWorld(i, j))
                    {
                        if (Framing.GetTileSafely(i, j).TileType is TileID.Timers or TileID.LogicSensor)
                            Framing.GetTileSafely(i, j).IsTileInvisible = true;

                        if (TileArray.Contains(Framing.GetTileSafely(i, j).TileType))
                            BaseWorldGen.SmoothTiles(i - 1, j - 1, i + 2, j + 2);

                        if (Framing.GetTileSafely(i, j).TileType == TileType<ShadestonePlatformTile>() || Framing.GetTileSafely(i, j).TileType == TileType<SilverwoodPlatformTile>() || Framing.GetTileSafely(i, j).TileType == TileID.MinecartTrack)
                            WorldGen.KillTile(i, j, true);

                        if (Framing.GetTileSafely(i, j).TileType == TileID.Dirt)
                            WorldGen.KillTile(i, j);

                        if (Framing.GetTileSafely(i, j).TileType == TileType<ShelfBrittlecapTile>())
                        {
                            if (Framing.GetTileSafely(i + 1, j).BlockType != BlockType.Solid)
                                WorldGen.KillTile(i, j);
                            if (Framing.GetTileSafely(i - 1, j).BlockType != BlockType.Solid)
                                WorldGen.KillTile(i, j);
                        }
                    }
                }
            }
            for (int i = 747 + SoullessArea.Offset.X; i < 871 + SoullessArea.Offset.X; i++)
            {
                for (int j = 1589 + SoullessArea.Offset.Y; j < 1669 + SoullessArea.Offset.Y; j++)
                {
                    if ((Framing.GetTileSafely(i, j).TileType is TileID.OutletPump or TileID.InletPump) && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).IsTileInvisible = true;
                }
            }
            if (RedeConfigServer.Instance.FunniNoSoulless)
            {
                for (int i = 0; i < Main.maxTilesX; i++)
                {
                    for (int j = 0; j < Main.maxTilesY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile)
                        {
                            if (tile.TileType == TileType<ShadestoneTile>())
                                tile.TileType = (ushort)TileType<AncientSlateTile>();
                            if (tile.TileType == TileType<ShadestoneBrickTile>())
                                tile.TileType = (ushort)TileType<AncientSlateBrickTile>();
                            if (tile.TileType == TileType<ShadestoneRubbleTile>())
                                tile.TileType = (ushort)TileType<SlateRubbleTile>();
                            if (tile.TileType == TileType<MasksTile>())
                                tile.TileType = TileID.BoneBlock;
                            if (tile.TileType == TileType<ShadestoneMossyTile>())
                                tile.TileType = (ushort)TileType<OvergrownAncientSlateBrickTile>();
                            if (tile.TileType == TileType<ShadestoneBrickMossyTile>())
                                tile.TileType = (ushort)TileType<OvergrownAncientSlateBrickTile>();
                            if (tile.TileType == TileType<ShadestoneSlabTile>())
                                tile.TileType = (ushort)TileType<AncientSlateBeamTile>();
                            if (tile.TileType == TileType<ShadestonePillarTile>())
                                tile.TileType = (ushort)TileType<AncientSlatePillarTile>();
                            if (tile.TileType == TileType<ShadesteelChainTile>())
                                tile.TileType = (ushort)TileType<AncientChainTile>();
                            if (tile.TileType == TileType<ShadowLeafTile>())
                                tile.TileType = (ushort)TileType<SilverwoodLeafTile>();
                            if (tile.TileType == TileType<ShadestoneGrassTile>())
                                tile.TileType = (ushort)TileType<AncientLushGrassTile>();
                            if (tile.TileType == TileType<LivingOnyxwoodTile>())
                                tile.TileType = (ushort)TileType<LivingSilverwoodTwistedTile>();
                            if (tile.TileType == TileType<OnyxwoodTile>())
                                tile.TileType = (ushort)TileType<SilverwoodTile>();
                            if (tile.TileType == TileType<NooserootVines>() || tile.TileType == TileType<ShadowVine>())
                                tile.TileType = (ushort)TileType<AncientGrassVines>();
                            if (tile.TileType == TileType<ShadestonePlatformTile>())
                                tile.TileType = (ushort)TileType<SilverwoodPlatformTile>();
                            if (tile.TileType == TileType<AngelStatue_SC>())
                                tile.TileType = (ushort)TileType<AngelStatue_RK>();
                            if (tile.TileType == TileType<GiantShadesteelChainTile>())
                                tile.TileType = (ushort)TileType<GiantEvergoldChain>();

                            if (tile.TileType == TileType<ShadestoneBathtubTile>() || tile.TileType == TileType<OnyxwoodBathtubTile>())
                                tile.TileType = (ushort)TileType<SilverwoodBathtubTile>();
                            if (tile.TileType == TileType<ShadestoneBedTile>() || tile.TileType == TileType<OnyxwoodBedTile>())
                                tile.TileType = (ushort)TileType<SilverwoodBedTile>();
                            if (tile.TileType == TileType<ShadestoneBookcaseTile>() || tile.TileType == TileType<OnyxwoodBookcaseTile>())
                                tile.TileType = (ushort)TileType<SilverwoodBookcaseTile>();
                            if (tile.TileType == TileType<ShadestoneCandelabraTile>() || tile.TileType == TileType<OnyxwoodCandelabraTile>())
                                tile.TileType = (ushort)TileType<SilverwoodCandelabraTile>();
                            if (tile.TileType == TileType<ShadestoneCandleTile>() || tile.TileType == TileType<OnyxwoodCandleTile>())
                                tile.TileType = (ushort)TileType<SilverwoodCandleTile>();
                            if (tile.TileType == TileType<ShadestoneChairTile>() || tile.TileType == TileType<OnyxwoodChairTile>())
                                tile.TileType = (ushort)TileType<SilverwoodChairTile>();
                            if (tile.TileType == TileType<ShadestoneChandelierTile>() || tile.TileType == TileType<OnyxwoodChandelierTile>())
                                tile.TileType = (ushort)TileType<SilverwoodChandelierTile>();
                            if (tile.TileType == TileType<ShadestoneClockTile>() || tile.TileType == TileType<OnyxwoodClockTile>())
                                tile.TileType = (ushort)TileType<SilverwoodClockTile>();
                            if (tile.TileType == TileType<ShadestoneCrateTile>())
                                tile.TileType = (ushort)TileType<SilverwoodCrateTile>();
                            if (tile.TileType == TileType<ShadestoneDoorClosed>() || tile.TileType == TileType<OnyxwoodDoorClosed>())
                                tile.TileType = (ushort)TileType<SilverwoodDoorClosed>();
                            if (tile.TileType == TileType<ShadestoneDresserTile>() || tile.TileType == TileType<OnyxwoodDresserTile>())
                                tile.TileType = (ushort)TileType<SilverwoodDresserTile>();
                            if (tile.TileType == TileType<ShadestoneLampTile>() || tile.TileType == TileType<OnyxwoodLampTile>())
                                tile.TileType = (ushort)TileType<SilverwoodLampTile>();
                            if (tile.TileType == TileType<ShadestoneLanternTile>() || tile.TileType == TileType<OnyxwoodLanternTile>())
                                tile.TileType = (ushort)TileType<SilverwoodLanternTile>();
                            if (tile.TileType == TileType<ShadestonePianoTile>() || tile.TileType == TileType<OnyxwoodPianoTile>())
                                tile.TileType = (ushort)TileType<SilverwoodPianoTile>();
                            if (tile.TileType == TileType<ShadestoneSinkTile>() || tile.TileType == TileType<OnyxwoodSinkTile>())
                                tile.TileType = (ushort)TileType<SilverwoodSinkTile>();
                            if (tile.TileType == TileType<ShadestoneSofaTile>() || tile.TileType == TileType<OnyxwoodSofaTile>())
                                tile.TileType = (ushort)TileType<SilverwoodSofaTile>();
                            if (tile.TileType == TileType<ShadestoneTableTile>() || tile.TileType == TileType<OnyxwoodTableTile>())
                                tile.TileType = (ushort)TileType<SilverwoodTableTile>();
                            if (tile.TileType == TileType<ShadestoneToiletTile>() || tile.TileType == TileType<OnyxwoodToiletTile>())
                                tile.TileType = (ushort)TileType<SilverwoodToiletTile>();
                            if (tile.TileType == TileType<ShadestoneWorkbenchTile>() || tile.TileType == TileType<OnyxwoodWorkBenchTile>())
                                tile.TileType = (ushort)TileType<SilverwoodWorkBenchTile>();
                        }
                        if (tile.WallType == WallType<OnyxwoodWallTile>())
                            tile.WallType = (ushort)WallType<LivingSilverwoodWallTile>();
                        if (tile.WallType == WallType<ShadestoneBrickWallTile>())
                            tile.WallType = (ushort)WallType<AncientSlateBrickWallTile>();
                        if (tile.WallType == WallType<ShadestoneWallTile>())
                            tile.WallType = (ushort)WallType<AncientSlateWallTile>();
                    }
                }
            }
            WorldGen.noTileActions = false;
        }
        public SoullessPass7() : base("Smoothing Tiles", 0.01f) { }
    }
    public class EvergoldOreGen : TileRunner
    {
        public EvergoldOreGen(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide) : base(pos, speed, hRange, vRange, strength, steps, type, addTile, overRide)
        {
        }
        public override bool ValidTile(Tile tile, int x, int y)
        {
            return tile.TileType == TileType<AncientSlateTile>();
        }
    }
    public class AncientGoldGrassGen : TileRunner
    {
        public AncientGoldGrassGen(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide) : base(pos, speed, hRange, vRange, strength, steps, type, addTile, overRide)
        {
        }
        public override bool ValidTile(Tile tile, int x, int y)
        {
            return tile.TileType == TileType<AncientLushGrassTile>();
        }
    }
    public class AncientGoldGrassGen2 : TileRunner
    {
        public AncientGoldGrassGen2(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide) : base(pos, speed, hRange, vRange, strength, steps, type, addTile, overRide)
        {
        }
        public override bool ValidTile(Tile tile, int x, int y)
        {
            if (BaseTile.GetClosestTileType(x, y, TileType<AncientLushGrassTile>(), 4) != default)
                return false;
            return tile.TileType == TileType<AncientGoldGrassTile2>();
        }
    }
    public class OvergrownGoldBrickGen : TileRunner
    {
        public OvergrownGoldBrickGen(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide) : base(pos, speed, hRange, vRange, strength, steps, type, addTile, overRide)
        {
        }
        public override bool ValidTile(Tile tile, int x, int y)
        {
            return tile.TileType == TileType<OvergrownAncientSlateBrickTile>();
        }
    }
    public class OvergrownGoldBeamGen : TileRunner
    {
        public OvergrownGoldBeamGen(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide) : base(pos, speed, hRange, vRange, strength, steps, type, addTile, overRide)
        {
        }
        public override bool ValidTile(Tile tile, int x, int y)
        {
            return tile.TileType == TileType<OvergrownAncientSlateBeamTile>();
        }
    }
    public class OvergrownGoldBrickGen2 : TileRunner
    {
        public OvergrownGoldBrickGen2(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide) : base(pos, speed, hRange, vRange, strength, steps, type, addTile, overRide)
        {
        }
        public override bool ValidTile(Tile tile, int x, int y)
        {
            if (BaseTile.GetClosestTileType(x, y, TileType<OvergrownAncientSlateBrickTile>(), 4) != default)
                return false;

            return tile.TileType == TileType<OvergrownAncientSlateBrickTile2>();
        }
    }
    public class OvergrownGoldBeamGen2 : TileRunner
    {
        public OvergrownGoldBeamGen2(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide) : base(pos, speed, hRange, vRange, strength, steps, type, addTile, overRide)
        {
        }
        public override bool ValidTile(Tile tile, int x, int y)
        {
            if (BaseTile.GetClosestTileType(x, y, TileType<OvergrownAncientSlateBeamTile>(), 4) != default)
                return false;

            return tile.TileType == TileType<OvergrownAncientSlateBeamTile2>();
        }
    }
}
