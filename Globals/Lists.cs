using Redemption.Items.Placeable.Plants;
using Redemption.Items.Quest.KingSlayer;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Summons;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Bazaar;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bastion.ObsidianWatcher;
using Redemption.NPCs.Bastion.Sewers;
using Redemption.NPCs.Bastion.Skivix;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Bosses.Gigapora;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Bosses.OmegaSlayer.HK;
using Redemption.NPCs.Bosses.PatientZero;
using Redemption.NPCs.Bosses.SeedOfInfection;
using Redemption.NPCs.Bosses.Thorn;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.Critters;
using Redemption.NPCs.FowlMorning;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.Ragnos;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.HM;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Kingdom.Alrok;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Redemption.NPCs.Kingdom.ChurchAutomaton;
using Redemption.NPCs.Kingdom.KeepGuardian;
using Redemption.NPCs.Lab;
using Redemption.NPCs.Lab.Behemoth;
using Redemption.NPCs.Lab.Blisterface;
using Redemption.NPCs.Lab.Janitor;
using Redemption.NPCs.Lab.MACE;
using Redemption.NPCs.Lab.Volt;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.NPCs.Minibosses.EaglecrestGolem;
using Redemption.NPCs.Minibosses.SkullDigger;
using Redemption.NPCs.PostML;
using Redemption.NPCs.PreHM;
using Redemption.NPCs.PreHM.EntombedAutomaton;
using Redemption.NPCs.Soulless;
using Redemption.NPCs.Soulless.Leviathan;
using Redemption.NPCs.Soulless.VV;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using Redemption.NPCs.Wasteland;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Furniture.Blackhole;
using Redemption.Tiles.Furniture.ElderWood;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.Tiles.Furniture.Lab;
using Redemption.Tiles.Furniture.Misc;
using Redemption.Tiles.Furniture.Onyxwood;
using Redemption.Tiles.Furniture.PetrifiedWood;
using Redemption.Tiles.Furniture.Shade;
using Redemption.Tiles.Furniture.Silverwood;
using Redemption.Tiles.Furniture.Templar;
using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Redemption.Walls;
using System.Collections.Generic;
using Terraria.ID;

namespace Redemption.Globals
{
    public static class TileLists
    {
        #region Tile Lists
        public static List<int> BlacklistTiles = new()
        {
            TileID.BlueDungeonBrick,
            TileID.GreenDungeonBrick,
            TileID.PinkDungeonBrick,
            TileID.CrackedBlueDungeonBrick,
            TileID.CrackedGreenDungeonBrick,
            TileID.CrackedPinkDungeonBrick,
            TileID.LihzahrdBrick,
            TileID.BeeHive,
            TileID.Granite,
            TileID.Marble,
            TileType<AncientHallBrickTile>(),
            TileType<SlayerShipPanelTile>(),
            TileType<LabPlatingTileUnsafe>(),
            TileType<HangingTiedTile>(),
            TileType<ShinkiteBrickTile>(),
            TileType<ShinkiteBrickOrnateTile>(),
            TileType<DarkShinkiteBrickTile>(),
            TileType<CommandTentTile>(),
            TileType<HeartOfThornsTile>()
        };

        public static List<int> ModdedChests = new();

        public static List<int> ModdedDoors = new()
        {
            TileType<ElderWoodDoorClosed>(),
            TileType<LabDoorClosed>(),
            TileType<PetrifiedWoodDoorClosed>(),
            TileType<ShadestoneDoorClosed>(),
            TileType<SilverwoodDoorClosed>(),
            TileType<BlackholeDoorClosed>(),
            TileType<OnyxwoodDoorClosed>()
        };

        public static List<int> KeepUnbreakableTiles = new()
        {
            TileType<AncientAlloyBrickTile>(),
            TileType<AncientAlloyPipeTile>(),
            TileType<GiantEvergoldChain>(),
            TileType<SilverwoodFloorboardTile>(),
            TileType<AncientChainTile>(),
            TileType<EvergoldChainTile>(),
            TileType<AncientChainSolidTile>(),
            TileType<EvergoldChainSolidTile>(),
            TileType<AncientSlateBeamTile_Fool>(),
            TileType<AncientSlateBrickTile_Fool>(),
            TileType<AncientSlatePillarTile_Fool>(),
            TileType<SilverwoodPlatformTile>(),
            TileType<RegalCarpetBlueTile>(),
            TileType<RegalCarpetGreenTile>(),
            TileType<RegalCarpetTile>(),
            TileType<BuzzsawBigStationaryTile>(),
            TileType<BuzzsawOriginRailTile>(),
            TileType<BuzzsawRailTile>(),
            TileType<BuzzsawSmallStationaryTile>(),
            TileType<CogOriginRailTile>(),
            TileType<CogRailTile>(),
            TileType<EvergoldCogBigTile>(),
            TileType<EvergoldCogGiantTile>(),
            TileType<EvergoldCogMediumTile>(),
            TileType<EvergoldCogSmallTile>(),
            TileType<KeepGuardianStatueTile>(),
            TileType<AncientStatueTile_BigGareth>(),
            //TileType<AncientStatueTile_TimeMother>(),

            TileID.Lever,
            TileID.PressurePlates,
        };

        public static List<int> AncientTileArray = new()
        {
            TileType<GathicStoneTile>(), TileType<GathicStoneBrickTile>(), TileType<GathicGladestoneTile>(), TileType<GathicGladestoneBrickTile>(), TileType<GathicFroststoneTile>(), TileType<GathicFroststoneBrickTile>(), TileType<GathicColdstoneTile>(), TileType<GathicColdstoneBrickTile>()
        };
        public static List<int> AncientWallArray = new()
        {
            WallType<GathicFroststoneBrickWallTile>(), WallType<GathicFroststoneBrickWallTileUnsafe>(), WallType<GathicFroststoneWallTile>(), WallType<GathicFroststoneWallTileUnsafe>(), WallType<GathicGladestoneBrickWallTile>(), WallType<GathicGladestoneBrickWallTileSafe>(), WallType<GathicGladestoneWallTile>(), WallType<GathicGladestoneWallTileSafe>(), WallType<GathicStoneBrickWallTile>(), WallType<GathicStoneBrickWallTileSafe>(), WallType<GathicStoneWallTile>(), WallType<GathicStoneWallTileSafe>()
        };
        public static List<int> WoodLeaf = new()
        {
            TileID.WoodBlock, TileID.BorealWood, TileID.DynastyWood, TileID.LivingWood, TileID.PalmWood, TileID.SpookyWood, TileID.Ebonwood, TileID.Pearlwood, TileID.Shadewood, TileID.LivingMahogany, TileID.RichMahogany, TileID.LeafBlock, TileID.LivingMahoganyLeaves
        };
        public static List<int> LivingWoodLeaf = new()
        {
            TileID.LivingWood, TileID.LivingMahoganyLeaves, TileID.LivingMahogany, TileID.LeafBlock, TileType<LivingSilverwoodTile>(), TileType<LivingSilverwoodTwistedTile>(), TileType<SilverwoodLeafTile>(), TileType<ShadowLeafTile>(), TileType<LivingOnyxwoodTile>()
        };
        public static List<int> NotCeiling = new()
        {
            TileID.Cloud, TileID.RainCloud, TileID.SnowCloud
        };
        public static List<int> LivingWoodLeafWall = new()
        {
            WallID.LivingWood, WallID.LivingLeaf, WallType<LivingSilverwoodWallTile>(), WallType<SilverwoodLeafWallTile>()
        };
        #endregion
    }
    public static class NPCLists
    {
        #region NPC Lists

        public static List<int> DisablesSpawnsWhenNear = new() { NPCType<Calavia_Intro>(), NPCType<Calavia_NPC>(), NPCType<NebStanding>(), NPCType<DemonSpirit>(), NPCType<Skivix>(), NPCType<SkullDiggerFriendly>(), NPCType<Eymen_NPC>(), NPCType<ElderBalvath_Gatekeeper>(), NPCType<HollowfireSmith>(), NPCType<VoidVentriloquist_NPC>(), NPCType<Puppetina_NPC>(), NPCType<OS_HolyKnight>(), NPCType<OS_Start>() };

        public static List<int> DisablesSpawnsWhenChatting = new() { NPCType<Ragnos>(), NPCType<SpiritAssassin>(), NPCType<SpiritCommonGuard>(), NPCType<SpiritDruid>(), NPCType<SpiritGathicMan>(), NPCType<SpiritNiricLady>(), NPCType<SpiritWalkerMan>(), NPCType<SpiritZealot>(), NPCType<SkullDiggerFriendly_Spirit>(), NPCType<CloakedSpectre>(), NPCType<Buck>(), NPCType<SpiritTemplar>() };

        public static List<int> HasLostSoul = new() { NPCType<LostSoulNPC>(), NPCType<EpidotrianSkeleton>(), NPCType<CorpseWalkerPriest>(), NPCType<SkeletonAssassin>(), NPCType<SkeletonDuelist>(), NPCType<SkeletonFlagbearer>(), NPCType<SkeletonNoble>(), NPCType<SkeletonWanderer>(), NPCType<SkeletonWarden>(), NPCType<VagrantSpirit>(), NPCType<VagrantSpirit_Ferryman>(), NPCType<JollyMadman>(), NPCType<RaveyardSkeleton>(), NPCType<BloodSkeleton>(), NPCType<MoonflareSkeleton>(), NPCType<AncientGladestoneGolem>(), 77, 449, 450, 451, 452, 481, 201, 202, 203, 21, 324, 110, 323, 293, 291, 322, 292, 197, 167, 44, 635 };

        public static List<int> GoodEnemy = new() { NPCType<Erhan>(), NPCType<ErhanSpirit>(), NPCType<AnglonTemplar_DHN>(), NPCType<TemplarSmith_DHN>(), NPCType<Buck_DHN>(), NPCType<Eymen>(), NPCType<Eymen_Spirit>(), NPCType<Calavia>(), NPCType<FoolBoss>(), NPCType<FoolBoss_P2>(), NPCType<KS3>(), NPCType<KS3_Clone>(), NPCType<Nebuleus>(), NPCType<Nebuleus2>() };

        #region Skeleton
        public static List<int> Skeleton = new() { 77, 449, 450, 451, 452, 481, 201, 202, 203, 21, 324, 110, 323, 293, 291, 322, 292, 197, 167, 44, 635, NPCID.DD2SkeletonT1, NPCID.DD2SkeletonT3, NPCID.AngryBones, NPCID.AngryBonesBig, NPCID.AngryBonesBigHelmet, NPCID.AngryBonesBigMuscle, NPCID.BoneSerpentHead, NPCID.BoneSerpentBody, NPCID.BoneSerpentTail, NPCID.DarkCaster, NPCID.CursedSkull, NPCID.BlueArmoredBones, NPCID.BlueArmoredBonesMace, NPCID.BlueArmoredBonesNoPants, NPCID.BlueArmoredBonesSword, NPCID.BoneLee, NPCID.DiabolistRed, NPCID.DiabolistWhite, NPCID.GiantCursedSkull, NPCID.HellArmoredBones, NPCID.HellArmoredBonesMace, NPCID.HellArmoredBonesSpikeShield, NPCID.HellArmoredBonesSword, NPCID.Necromancer, NPCID.NecromancerArmored, NPCID.RaggedCaster, NPCID.RaggedCasterOpenCoat, NPCID.RuneWizard, NPCID.RustyArmoredBonesAxe, NPCID.RustyArmoredBonesFlail, NPCID.RustyArmoredBonesSword, NPCID.RustyArmoredBonesSwordNoArmor, NPCID.DungeonGuardian, NPCID.SkeletronHead, NPCID.SkeletronHand, NPCID.PirateGhost, NPCID.Tim, NPCType<BoneSpider>(), NPCType<EpidotrianSkeleton>(), NPCType<CorpseWalkerPriest>(), NPCType<SkeletonAssassin>(), NPCType<SkeletonDuelist>(), NPCType<SkeletonFlagbearer>(), NPCType<SkeletonNoble>(), NPCType<SkeletonWanderer>(), NPCType<SkeletonWarden>(), NPCType<RaveyardSkeleton>(), NPCType<BobTheBlob>(), NPCType<EpidotrianSkeleton_SS>(), NPCType<SkeletonAssassin_SS>(), NPCType<SkeletonFlagbearer_SS>(), NPCType<SkeletonNoble_SS>(), NPCType<SkeletonWarden_SS>(), NPCType<SkeletonDuelist_SS>(), NPCType<SkeletonWanderer_SS>(), NPCType<Asher_SS>(), NPCType<BloodBludgeon>(), NPCType<BloodskullGhost>(), NPCType<BloodAmalgam>(), NPCType<SpineTentacle_Large>(), NPCType<SpineTentacle_Small>(), NPCType<BloodSkeleton>(), NPCType<BloodGoober>(), NPCType<CoffinSkeleton>(), NPCType<MoonflareSkeleton>(), NPCType<CorpseWalkerPriest_SS>(), NPCType<MoonflareSkeleton_SS>() };


        public static List<int> SkeletonHumanoid = new() { 77, 449, 450, 451, 452, 481, 201, 202, 203, 21, 324, 110, 323, 293, 291, 322, 292, 197, 167, 44, 635, NPCID.DD2SkeletonT1, NPCID.DD2SkeletonT3, NPCID.AngryBones, NPCID.AngryBonesBig, NPCID.AngryBonesBigHelmet, NPCID.AngryBonesBigMuscle, NPCID.DarkCaster, NPCID.BlueArmoredBones, NPCID.BlueArmoredBonesMace, NPCID.BlueArmoredBonesNoPants, NPCID.BlueArmoredBonesSword, NPCID.BoneLee, NPCID.DiabolistRed, NPCID.DiabolistWhite, NPCID.HellArmoredBones, NPCID.HellArmoredBonesMace, NPCID.HellArmoredBonesSpikeShield, NPCID.HellArmoredBonesSword, NPCID.Necromancer, NPCID.NecromancerArmored, NPCID.RaggedCaster, NPCID.RaggedCasterOpenCoat, NPCID.RuneWizard, NPCID.RustyArmoredBonesAxe, NPCID.RustyArmoredBonesFlail, NPCID.RustyArmoredBonesSword, NPCID.RustyArmoredBonesSwordNoArmor, NPCID.PirateGhost, NPCID.Tim, NPCType<EpidotrianSkeleton>(), NPCType<CorpseWalkerPriest>(), NPCType<SkeletonAssassin>(), NPCType<SkeletonDuelist>(), NPCType<SkeletonFlagbearer>(), NPCType<SkeletonNoble>(), NPCType<SkeletonWanderer>(), NPCType<SkeletonWarden>(), NPCType<RaveyardSkeleton>(), NPCType<BobTheBlob>(), NPCType<EpidotrianSkeleton_SS>(), NPCType<SkeletonAssassin_SS>(), NPCType<SkeletonFlagbearer_SS>(), NPCType<SkeletonNoble_SS>(), NPCType<SkeletonWarden_SS>(), NPCType<SkeletonDuelist_SS>(), NPCType<SkeletonWanderer_SS>(), NPCType<Asher_SS>(), NPCType<BloodskullGhost>(), NPCType<BloodSkeleton>(), NPCType<MoonflareSkeleton>(), NPCType<CorpseWalkerPriest_SS>(), NPCType<MoonflareSkeleton_SS>() };
        #endregion

        public static List<int> Humanoid = new() { NPCID.Demon, NPCID.VoodooDemon, NPCID.DoctorBones, NPCID.FaceMonster, NPCID.ArmedZombieEskimo, NPCID.ZombieEskimo, NPCID.FireImp, NPCID.Gnome, NPCID.GoblinArcher, NPCID.GoblinPeon, NPCID.GoblinScout, NPCID.GoblinSorcerer, NPCID.GoblinSummoner, NPCID.GoblinThief, NPCID.GoblinWarrior, NPCID.GraniteGolem, NPCID.Harpy, NPCID.MaggotZombie, NPCID.Nymph, NPCID.Salamander, NPCID.Salamander2, NPCID.Salamander3, NPCID.Salamander4, NPCID.Salamander5, NPCID.Salamander6, NPCID.Salamander7, NPCID.Salamander8, NPCID.Salamander9, NPCID.ZombieMushroom, NPCID.ZombieMushroomHat, NPCID.Zombie, NPCID.ZombieDoctor, NPCID.ZombieElf, NPCID.ZombieElfBeard, NPCID.ZombieElfGirl, NPCID.ZombieMerman, NPCID.ZombiePixie, NPCID.ZombieRaincoat, NPCID.ZombieSuperman, NPCID.ZombieSweater, NPCID.ZombieXmas, NPCID.ArmedTorchZombie, NPCID.ArmedZombie, NPCID.ArmedZombieCenx, NPCID.ArmedZombiePincussion, NPCID.ArmedZombieSlimed, NPCID.ArmedZombieSwamp, NPCID.ArmedZombieTwiggy, NPCID.BaldZombie, NPCID.BloodZombie, NPCID.FemaleZombie, NPCID.PincushionZombie, NPCID.SlimedZombie, NPCID.SwampZombie, NPCID.TorchZombie, NPCID.TwiggyZombie, NPCID.CultistArcherBlue, NPCID.BloodMummy, NPCID.ChaosElemental, NPCID.DarkMummy, NPCID.DesertGhoul, NPCID.DesertGhoulCorruption, NPCID.DesertGhoulCrimson, NPCID.DesertGhoulHallow, NPCID.DesertDjinn, NPCID.FloatyGross, NPCID.IcyMerman, NPCID.DesertLamiaDark, NPCID.DesertLamiaLight, NPCID.Medusa, NPCID.Mummy, NPCID.RedDevil, NPCID.PossessedArmor, NPCID.Paladin, NPCID.RockGolem, NPCID.DemonTaxCollector, NPCID.Werewolf, NPCID.Clown, NPCID.CorruptPenguin, NPCID.CrimsonPenguin, NPCID.GoblinShark, NPCID.TheGroom, NPCID.TheBride, NPCID.IceGolem, NPCID.SandElemental, NPCID.DD2DarkMageT1, NPCID.DD2DarkMageT3, NPCID.DD2GoblinBomberT1, NPCID.DD2GoblinBomberT2, NPCID.DD2GoblinBomberT3, NPCID.DD2GoblinT1, NPCID.DD2GoblinT2, NPCID.DD2GoblinT3, NPCID.DD2JavelinstT1, NPCID.DD2JavelinstT2, NPCID.DD2JavelinstT3, NPCID.DD2KoboldWalkerT2, NPCID.DD2KoboldWalkerT3, NPCID.SnowmanGangsta, NPCID.SnowBalla, NPCID.MisterStabby, NPCID.PirateCaptain, NPCID.PirateCorsair, NPCID.PirateCrossbower, NPCID.PirateDeadeye, NPCID.PirateDeckhand, NPCID.Butcher, NPCID.CreatureFromTheDeep, NPCID.DrManFly, NPCID.Eyezor, NPCID.Frankenstein, NPCID.Fritz, NPCID.Nailhead, NPCID.Psycho, NPCID.SwampThing, NPCID.ThePossessed, NPCID.Vampire, NPCID.BrainScrambler, NPCID.GigaZapper, NPCID.GrayGrunt, NPCID.MartianEngineer, NPCID.MartianOfficer, NPCID.RayGunner, NPCID.Scarecrow1, NPCID.Scarecrow2, NPCID.Scarecrow3, NPCID.Scarecrow4, NPCID.Scarecrow5, NPCID.Scarecrow6, NPCID.Scarecrow7, NPCID.Scarecrow8, NPCID.Scarecrow9, NPCID.Scarecrow10, NPCID.Splinterling, NPCID.GingerbreadMan, NPCID.Krampus, NPCID.Nutcracker, NPCID.NutcrackerSpinning, NPCID.Yeti, NPCID.NebulaSoldier, NPCID.SolarSpearman, NPCID.SolarSolenian, NPCID.StardustSoldier, NPCID.VortexRifleman, NPCID.VortexSoldier, NPCID.CultistBoss, NPCID.DD2OgreT2, NPCID.DD2OgreT3, NPCID.Lihzahrd, NPCID.LihzahrdCrawler, NPCType<BlisteredScientist>(), NPCType<BloatedScientist>(), NPCType<OozingScientist>(), NPCType<ForestNymph>(), NPCType<JollyMadman>(), NPCType<LivingBloom>(), NPCType<BloatedGhoul>(), NPCType<HazmatZombie>(), NPCType<MutatedLivingBloom>(), NPCType<SicklyPenguin>(), NPCType<BloatedFaceMonster>(), NPCType<Balvath_DHN>(), NPCType<ElderBalvath_DHN>(), NPCType<Android>(), NPCType<PrototypeSilver>(), NPCType<SpacePaladin>(), NPCType<BalvathBouncer>(), NPCType<WarImp>(), NPCType<HollowfireDemon>(), NPCType<ElderBalvath_Gatekeeper>() };

        #region Undead

        public static List<int> Undead = new() { 3, 132, 186, 187, 188, 189, 200, 223, 161, 254, 255, 52, 53, 536, 319, 320, 321, 332, 436, 431, 432, 433, 434, 435, 331, 430, 590, NPCID.TorchZombie, NPCID.ArmedTorchZombie, NPCID.MaggotZombie, NPCID.Mummy, NPCID.BloodMummy, NPCID.DarkMummy, NPCID.DesertGhoul, NPCID.DesertGhoulCorruption, NPCID.DesertGhoulCrimson, NPCID.DesertGhoulHallow, NPCID.BloodZombie, NPCID.ZombieMerman, NPCID.SandsharkCorrupt, NPCID.SandsharkCrimson, NPCID.Eyezor, NPCID.Frankenstein, NPCID.Vampire, NPCID.VampireBat, NPCID.HeadlessHorseman, NPCID.ZombieElf, NPCID.HeadlessHorseman, NPCID.HeadlessHorseman, NPCID.HeadlessHorseman, NPCType<JollyMadman>(), NPCType<Keeper>(), NPCType<SkullDigger>(), NPCType<Fallen>(), NPCType<BlisteredScientist>(), NPCType<OozingScientist>(), NPCType<BloatedScientist>(), NPCType<HazmatZombie>(), NPCType<BloatedGhoul>(), NPCType<IrradiatedBehemoth>(), NPCType<EmeraldKnight>(), NPCType<Thorn>() };

        #endregion

        #region Spirit

        public static List<int> Spirit = new() { NPCID.EnchantedSword, NPCID.CrimsonAxe, NPCID.CursedHammer, NPCID.DesertDjinn, NPCID.DungeonSpirit, NPCID.FloatyGross, NPCID.Ghost, NPCID.PossessedArmor, NPCID.Wraith, NPCID.Reaper, NPCID.Poltergeist, NPCID.PirateGhost, NPCType<SkullDigger>(), NPCType<VagrantSpirit>(), NPCType<KeeperSpirit>(), NPCType<ErhanSpirit>(), NPCType<LostSoulNPC>(), NPCType<NuclearShadow>(), NPCType<WraithSlayer_Samurai>(), NPCType<EpidotrianSkeleton_SS>(), NPCType<ForestNymph_SS>(), NPCType<SkeletonAssassin_SS>(), NPCType<SkeletonFlagbearer_SS>(), NPCType<SkeletonNoble_SS>(), NPCType<SkeletonWarden_SS>(), NPCType<Demon_SS>(), NPCType<SkeletonDuelist_SS>(), NPCType<SkeletonWanderer_SS>(), NPCType<Asher_SS>(), NPCType<AncientGladestoneGolem_SS>(), NPCType<MossyGoliath_SS>(), NPCType<HeadlessChicken>(), NPCType<GhostfireChicken>(), NPCType<BloodskullGhost>(), NPCType<RedDevil_SS>(), NPCType<EmeraldKnight_Spirit>(), NPCType<TimeBubble>(), NPCType<DemonSpirit>(), NPCType<SunkenCaptain_SS>(), NPCType<SunkenDeckhand_SS>(), NPCType<SunkenParrot_SS>(), NPCType<SpiritZealot>(), NPCType<CorpseWalkerPriest_SS>(), NPCType<MoonflareSkeleton_SS>(), NPCType<SpiritTemplar>(), NPCType<HollowfireDemon>(), NPCType<HollowfireSmith>(), NPCType<CinderWitness>(), NPCType<SpiritAssassin>(), NPCType<SpiritAutomaton>(), NPCType<SpiritCommonGuard>(), NPCType<SpiritDruid>(), NPCType<SpiritGathicMan>(), NPCType<SpiritJoe>(), NPCType<SpiritNiricLady>(), NPCType<SpiritScribeAutomaton>(), NPCType<SpiritWalkerMan>(), NPCType<CloakedSpectre>(), NPCType<HazmatCorpse_Ghost>(), NPCType<SunkenCaptain>(), NPCType<MurotanSpirit>(), NPCType<GarethGhost>(), NPCType<LostLight>(), NPCType<VagrantSpirit_Ferryman>() };

        #endregion

        #region Plantlike

        public static List<int> Plantlike = new() { NPCID.FungiBulb, NPCID.AnomuraFungus, NPCID.MushiLadybug, NPCID.ManEater, NPCID.Snatcher, NPCID.AngryTrapper, NPCID.FungoFish, NPCID.GiantFungiBulb, NPCID.HoppinJack, NPCID.Dandelion, NPCID.Plantera, NPCID.MourningWood, NPCID.Splinterling, NPCID.Pumpking, NPCID.Everscream, NPCID.PlanterasTentacle, NPCID.Scarecrow1, NPCID.Scarecrow2, NPCID.Scarecrow3, NPCID.Scarecrow4, NPCID.Scarecrow5, NPCID.Scarecrow6, NPCID.Scarecrow7, NPCID.Scarecrow8, NPCID.Scarecrow9, NPCID.Scarecrow10, NPCType<LivingBloom>(), NPCType<DevilsTongue>(), NPCType<Thorn>(), NPCType<TreebarkDryad>(), NPCType<MutatedLivingBloom>(), NPCType<ForestNymph>(), NPCType<Akka>(), NPCType<ForestNymph_Friendly>(), NPCType<ForestNymph_SS>(), NPCType<BrambleTrap>() };

        #endregion

        #region Demon
        public static List<int> Demon = new() { NPCID.Demon, NPCID.VoodooDemon, NPCID.FireImp, NPCID.RedDevil, NPCID.WallofFlesh, NPCID.WallofFleshEye, NPCID.Krampus, NPCType<BloodskullGhost>(), NPCType<BloodAmalgam>(), NPCType<BloodBludgeon>(), NPCType<SpineTentacle_Large>(), NPCType<SpineTentacle_Small>(), NPCType<BloodSkeleton>(), NPCType<Demon_SS>(), NPCType<RedDevil_SS>(), NPCType<PalebatImp>(), NPCType<DemonSpirit>(), NPCType<BloodGoober>(), NPCType<CoffinSkeleton>(), NPCType<Balvath_DHN>(), NPCType<ElderBalvath_DHN>(), NPCType<Skivix>(), NPCType<BalvathBouncer>(), NPCType<DemonBartender>(), NPCType<DemonDealer>(), NPCType<Noza_Sitting>(), NPCType<DemonBarGoer>(), NPCType<ShadyDemon>(), NPCType<WarImp>(), NPCType<HollowfireDemon>(), NPCType<DemonPortal>(), NPCType<Noza>(), NPCType<HollowfireSmith>(), NPCType<DemonShopkeeper>(), NPCType<ImpTailor>(), NPCType<Skivix>(), NPCType<Whiskey>(), NPCType<DemonYapper>(), NPCType<ElderBalvath_Gatekeeper>(), NPCType<SmokerDemon>(), NPCType<Viv>(), NPCType<CinderWitness>(), NPCType<ObsidianWatcher>() };
        #endregion

        #region Cold
        public static List<int> Cold = new() { NPCID.ZombieEskimo, NPCID.ArmedZombieEskimo, NPCID.IceBat, NPCID.IceSlime, NPCID.SpikedIceSlime, NPCID.SnowFlinx, NPCID.IceElemental, NPCID.IceMimic, NPCID.IceTortoise, NPCID.IcyMerman, NPCID.MisterStabby, NPCID.Wolf, NPCID.IceGolem, NPCID.SnowBalla, NPCID.SnowmanGangsta, NPCID.Flocko, NPCID.Yeti, NPCID.IceQueen, NPCID.Deerclops, NPCType<SneezyFlinx>(), NPCType<SicklyPenguin>(), NPCType<SicklyWolf>() };
        #endregion

        #region Hot
        public static List<int> Hot = new() { NPCID.Antlion, NPCID.FlyingAntlion, NPCID.GiantFlyingAntlion, NPCID.GiantWalkingAntlion, NPCID.LarvaeAntlion, NPCID.WalkingAntlion, NPCID.FireImp, NPCID.Hellbat, NPCID.LavaSlime, NPCID.MeteorHead, NPCID.SandSlime, NPCID.TombCrawlerHead, NPCID.TombCrawlerBody, NPCID.TombCrawlerTail, NPCID.Vulture, NPCID.DesertBeast, NPCID.DuneSplicerHead, NPCID.DuneSplicerBody, NPCID.DuneSplicerTail, NPCID.DesertGhoul, NPCID.DesertGhoulCorruption, NPCID.DesertGhoulCrimson, NPCID.DesertGhoulHallow, NPCID.DesertDjinn, NPCID.HellArmoredBones, NPCID.HellArmoredBonesMace, NPCID.HellArmoredBonesSpikeShield, NPCID.HellArmoredBonesSword, NPCID.HoppinJack, NPCID.Lavabat, NPCID.DesertLamiaDark, NPCID.DesertLamiaLight, NPCID.Mummy, NPCID.BloodMummy, NPCID.DarkMummy, NPCID.LightMummy, NPCID.Tumbleweed, NPCID.SandShark, NPCID.SandsharkCorrupt, NPCID.SandsharkCrimson, NPCID.SandsharkHallow, NPCID.SandElemental, NPCID.SolarCorite, NPCID.SolarCrawltipedeTail, NPCID.SolarDrakomire, NPCID.SolarDrakomireRider, NPCID.SolarSolenian, NPCID.SolarSpearman, NPCID.SolarSroller, NPCID.DD2Betsy, NPCID.Pumpking, NPCID.MourningWood, NPCID.LunarTowerSolar, NPCType<CorpseWalkerPriest>(), NPCType<DevilsTongue>(), NPCType<BloatedGhoul>(), NPCType<BloatedSwarmer>(), NPCType<CorpseWalkerPriest_SS>(), NPCType<HollowfireDemon>(), NPCType<VolcanoMinion>(), NPCType<HollowfireSmith>(), NPCType<CinderWitness>(), NPCType<DemonSeal>() };
        #endregion

        #region Wet
        public static List<int> Wet = new() { NPCID.BlueJellyfish, NPCID.PinkJellyfish, NPCID.Piranha, NPCID.Shark, NPCID.SeaSnail, NPCID.Squid, NPCID.AnglerFish, NPCID.Arapaima, NPCID.BloodJelly, NPCID.BloodFeeder, NPCID.FungoFish, NPCID.FloatyGross, NPCID.GreenJellyfish, NPCID.IcyMerman, NPCID.PigronCorruption, NPCID.PigronCrimson, NPCID.PigronHallow, NPCID.BloodSquid, NPCID.GoblinShark, NPCID.Drippler, NPCID.BloodZombie, NPCID.CorruptGoldfish, NPCID.CrimsonGoldfish, NPCID.ZombieMerman, NPCID.FlyingFish, NPCID.AngryNimbus, NPCID.CreatureFromTheDeep, NPCID.SwampThing, NPCID.DukeFishron, NPCID.Sharkron, NPCID.Sharkron2, NPCType<BlisteredFish>(), NPCType<BlisteredFish2>(), NPCType<Blisterface>(), NPCType<BloatedGoldfish>(), NPCType<RadioactiveJelly>(), NPCType<SunkenCaptain_SS>(), NPCType<SunkenDeckhand_SS>(), NPCType<SunkenParrot_SS>(), NPCType<AbyssLevi>(), NPCType<AbyssStingerNPC>() };
        #endregion

        #region Dragonlike
        public static List<int> Dragonlike = new() { NPCID.DD2Betsy, NPCID.DD2WyvernT1, NPCID.DD2WyvernT2, NPCID.DD2WyvernT3, NPCID.PigronCorruption, NPCID.PigronCrimson, NPCID.PigronHallow, NPCID.DukeFishron, NPCID.WyvernHead, NPCID.WyvernBody, NPCID.WyvernBody2, NPCID.WyvernBody3, NPCID.WyvernLegs, NPCID.WyvernTail, NPCID.CultistDragonHead, NPCID.CultistDragonBody1, NPCID.CultistDragonBody2, NPCID.CultistDragonBody3, NPCID.CultistDragonBody4, NPCID.CultistDragonTail, NPCType<Cockatrice>() };
        #endregion

        #region Inorganic
        public static List<int> Inorganic = new() { NPCID.GraniteFlyer, NPCID.GraniteGolem, NPCID.MeteorHead, NPCID.Mimic, NPCID.BigMimicCorruption, NPCID.BigMimicCrimson, NPCID.BigMimicHallow, NPCID.BigMimicJungle, NPCID.IceMimic, NPCID.PresentMimic, NPCID.CrimsonAxe, NPCID.CursedHammer, NPCID.EnchantedSword, NPCID.IceElemental, NPCID.MartianProbe, NPCID.PossessedArmor, NPCID.Pixie, NPCID.Paladin, NPCID.RockGolem, NPCID.ChatteringTeethBomb, NPCID.AngryNimbus, NPCID.IceGolem, NPCID.Tumbleweed, NPCID.MisterStabby, NPCID.SnowmanGangsta, NPCID.SnowBalla, NPCID.DeadlySphere, NPCID.MartianDrone, NPCID.MartianWalker, NPCID.MartianTurret, NPCID.Flocko, NPCID.GingerbreadMan, NPCID.Nutcracker, NPCID.NutcrackerSpinning, NPCID.SolarCorite, NPCID.Golem, NPCID.GolemFistLeft, NPCID.GolemFistRight, NPCID.GolemHead, NPCID.GolemHeadFree, NPCID.SkeletronPrime, NPCID.PrimeCannon, NPCID.PrimeLaser, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.TheDestroyer, NPCID.TheDestroyerBody, NPCID.TheDestroyerTail, NPCID.Spazmatism, NPCID.Retinazer, NPCID.PirateShipCannon, NPCID.IceQueen, NPCID.SantaNK1, NPCID.MartianSaucer, NPCID.MartianSaucerCannon, NPCID.MartianSaucerCore, NPCID.MartianSaucerTurret, NPCID.Probe, NPCID.ChaosElemental, NPCID.Scarecrow1, NPCID.Scarecrow2, NPCID.Scarecrow3, NPCID.Scarecrow4, NPCID.Scarecrow5, NPCID.Scarecrow6, NPCID.Scarecrow7, NPCID.Scarecrow8, NPCID.Scarecrow9, NPCID.Scarecrow10, NPCID.TargetDummy, NPCType<AncientGladestoneGolem>(), NPCType<EaglecrestGolem>(), NPCType<EaglecrestGolem_Sleep>(), NPCType<EaglecrestRockPile>(), NPCType<KS3>(), NPCType<KS3_Clone>(), NPCType<KS3_Magnet>(), NPCType<KS3_MissileDrone>(), NPCType<KS3_ScannerDrone>(), NPCType<SpaceKeeper>(), NPCType<Wielder>(), NPCType<OmegaCleaver>(), NPCType<JanitorBot>(), NPCType<ProtectorVolt>(), NPCType<MACEProject>(), NPCType<Gigapora>(), NPCType<Gigapora_BodySegment>(), NPCType<Gigapora_ShieldCore>(), NPCType<OO>(), NPCType<Android>(), NPCType<PrototypeSilver>(), NPCType<SpacePaladin>(), NPCType<Akka>(), NPCType<Ukko>(), NPCType<EaglecrestGolem2>(), NPCType<EaglecrestRockPile2>(), NPCType<TreebarkDryad>(), NPCType<AncientAutomaton>(), NPCType<BloodBludgeon>(), NPCType<KeepPicket>(), NPCType<EntombedAutomaton>(), NPCType<KeepGuardian>(), NPCType<SlateBug>(), NPCType<EvergoldCentipede>(), NPCType<HikariteGem>(), NPCType<LabSentryDrone>(), NPCType<VolcanoMinion>(), NPCType<CinderWitness>(), NPCType<ShadowBlob_Player>(), NPCType<Handyman>(), NPCType<DemonSeal>(), NPCType<OS>(), NPCType<ChurchAutomaton>(), NPCType<OS_Radian>() };
        #endregion

        #region Robotic
        public static List<int> Robotic = new() { NPCID.MartianProbe, NPCID.DeadlySphere, NPCID.MartianDrone, NPCID.MartianWalker, NPCID.MartianTurret, NPCID.Golem, NPCID.GolemFistLeft, NPCID.GolemFistRight, NPCID.GolemHead, NPCID.GolemHeadFree, NPCID.SkeletronPrime, NPCID.PrimeCannon, NPCID.PrimeLaser, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.TheDestroyer, NPCID.TheDestroyerBody, NPCID.TheDestroyerTail, NPCID.Spazmatism, NPCID.Retinazer, NPCID.SantaNK1, NPCID.MartianSaucer, NPCID.MartianSaucerCannon, NPCID.MartianSaucerCore, NPCID.MartianSaucerTurret, NPCID.Probe, NPCType<AncientGladestoneGolem>(), NPCType<KS3>(), NPCType<KS3_Clone>(), NPCType<KS3_Magnet>(), NPCType<KS3_MissileDrone>(), NPCType<KS3_ScannerDrone>(), NPCType<SpaceKeeper>(), NPCType<Wielder>(), NPCType<OmegaCleaver>(), NPCType<JanitorBot>(), NPCType<ProtectorVolt>(), NPCType<MACEProject>(), NPCType<Gigapora>(), NPCType<Gigapora_BodySegment>(), NPCType<Gigapora_ShieldCore>(), NPCType<OO>(), NPCType<Android>(), NPCType<PrototypeSilver>(), NPCType<SpacePaladin>(), NPCType<TBot>(), NPCType<CraneOperator>(), NPCType<AncientAutomaton>(), NPCType<KeepPicket>(), NPCType<EntombedAutomaton>(), NPCType<KeepGuardian>(), NPCType<LabSentryDrone>(), NPCType<OS>(), NPCType<ChurchAutomaton>(), NPCType<OS_Radian>() };
        #endregion

        #region Infected
        public static List<int> Infected = new() { NPCType<BlisteredScientist>(), NPCType<BloatedScientist>(), NPCType<OozingScientist>(), NPCType<OozeBlob>(), NPCType<SeedGrowth>(), NPCType<SoI>(), NPCType<HazmatZombie>(), NPCType<BobTheBlob>(), NPCType<RadioactiveSlime>(), NPCType<NuclearSlime>(), NPCType<IrradiatedBehemoth>(), NPCType<Blisterface>(), NPCType<BlisteredFish>(), NPCType<BlisteredFish2>(), NPCType<SickenedDemonEye>(), NPCType<SickenedBunny>(), NPCType<MutatedLivingBloom>(), NPCType<SneezyFlinx>(), NPCType<SicklyPenguin>(), NPCType<SicklyWolf>(), NPCType<PZ>(), NPCType<PZ_Kari>(), NPCType<BloatedGhoul>(), NPCType<BloatedGoldfish>(), NPCType<RadioactiveJelly>(), NPCType<BloatedSwarmer>(), NPCType<BloatedGrub>(), NPCType<BloatedFaceMonster>(), NPCType<BloatedDiggerHead>(), NPCType<BloatedDiggerBody>(), NPCType<BloatedDiggerTail>(), NPCType<BloatedClinger>() };
        #endregion

        #region Armed
        public static List<int> Armed = new() { NPCID.RedDevil, NPCID.Paladin, NPCID.GoblinThief, NPCID.DD2GoblinT1, NPCID.DD2GoblinT2, NPCID.DD2GoblinT3, NPCID.MisterStabby, NPCID.PirateCorsair, NPCID.PirateGhost, NPCID.Butcher, NPCID.Psycho, NPCID.Reaper, NPCID.SolarDrakomireRider, NPCID.SolarSolenian, NPCID.SolarSpearman, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.DD2OgreT2, NPCID.DD2OgreT3, NPCID.Pumpking, NPCID.BlueArmoredBonesMace, NPCID.BlueArmoredBonesSword, NPCID.HellArmoredBonesMace, NPCID.HellArmoredBones, NPCID.HellArmoredBonesSword, NPCID.RustyArmoredBonesAxe, NPCID.RustyArmoredBonesFlail, NPCID.RustyArmoredBonesSword, NPCID.RustyArmoredBonesSwordNoArmor, NPCType<SkullDigger>(), NPCType<JollyMadman>(), NPCType<SkeletonAssassin>(), NPCType<SkeletonDuelist>(), NPCType<SkeletonNoble>(), NPCType<SkeletonWanderer>(), NPCType<WraithSlayer_Samurai>(), NPCType<SpacePaladin>(), NPCType<SoullessWanderer>(), NPCType<Calavia>(), NPCType<SoullessAssassin>(), NPCType<EmeraldKnight>(), NPCType<EmeraldKnight_Spirit>(), NPCType<FoolBoss>(), NPCType<FoolBoss_P2>(), NPCType<Balvath_DHN>(), NPCType<ElderBalvath_DHN>(), NPCType<Eymen>(), NPCType<Noza>(), NPCType<ElderBalvath_Gatekeeper>(), NPCType<EntombedAutomaton>(), NPCType<KeepGuardian>(), NPCType<ObsidianWatcher>() };
        #endregion

        #region Soulless
        public static List<int> Soulless = new() { NPCType<ShadesoulNPC>(), NPCType<Shadebug>(), NPCType<LaughingMaskBig>(), NPCType<LaughingMaskMedium>(), NPCType<LaughingMaskSmall>(), NPCType<SoullessMarionette_Cross>(), NPCType<SoullessMarionette_Doll>(), NPCType<Echo>(), NPCType<SoullessWanderer>(), NPCType<SoullessDuelist>(), NPCType<TwinfaceSoulless>(), NPCType<SoullessAssassin>(), NPCType<Keeper_Soulless>(), NPCType<Warden>(), NPCType<Warden_Fake>(), NPCType<VoidVentriloquist>(), NPCType<VoidVentriloquist_Hand>(), NPCType<VV_PuppetCross>(), NPCType<VV_KingPuppet>(), NPCType<Puppetina_NPC>(), NPCType<AbyssLevi>() };
        #endregion

        #region Hallowed
        public static List<int> Hallowed = new() { NPCID.ChaosElemental, NPCID.DesertGhoulHallow, NPCID.EnchantedSword, NPCID.BigMimicHallow, NPCID.IlluminantBat, NPCID.IlluminantSlime, NPCID.LightMummy, NPCID.Pixie, NPCID.Paladin, NPCID.Unicorn, NPCID.RainbowSlime, NPCID.SandsharkHallow, NPCID.HallowBoss, NPCID.QueenSlimeBoss, NPCID.QueenSlimeMinionBlue, NPCID.QueenSlimeMinionPink, NPCID.QueenSlimeMinionPurple, NPCType<Erhan>(), NPCType<ErhanSpirit>(), NPCType<Eymen>() };
        #endregion

        #region Dark
        public static List<int> Dark = new() { NPCID.DarkCaster, NPCID.DungeonSlime, NPCID.EaterofSouls, NPCID.DevourerBody, NPCID.DevourerHead, NPCID.DevourerTail, NPCID.Clinger, NPCID.BigMimicCorruption, NPCID.CorruptSlime, NPCID.Corruptor, NPCID.CursedHammer, NPCID.DarkMummy, NPCID.DesertDjinn, NPCID.Necromancer, NPCID.NecromancerArmored, NPCID.RaggedCaster, NPCID.RaggedCasterOpenCoat, NPCID.PossessedArmor, NPCID.DesertGhoulCorruption, NPCID.Slimer, NPCID.Wraith, NPCID.SeekerHead, NPCID.SeekerBody, NPCID.SeekerTail, NPCID.CorruptBunny, NPCID.CorruptGoldfish, NPCID.CorruptPenguin, NPCID.SandsharkCorrupt, NPCID.GoblinSummoner, NPCID.ShadowFlameApparition, NPCID.Reaper, NPCID.ThePossessed, NPCID.Vampire, NPCID.Hellhound, NPCID.HeadlessHorseman, NPCID.Splinterling, NPCID.Krampus, NPCID.EaterofWorldsBody, NPCID.EaterofWorldsHead, NPCID.EaterofWorldsTail, NPCID.DD2DarkMageT1, NPCID.DD2DarkMageT3, NPCID.MourningWood, NPCID.Pumpking, NPCType<BloatedClinger>(), NPCType<CorruptChicken>(), NPCType<AbyssStingerNPC>() };
        #endregion

        #region Blood
        public static List<int> Blood = new() { NPCID.BloodCrawler, NPCID.BloodCrawlerWall, NPCID.Crimera, NPCID.EyeballFlyingFish, NPCID.CataractEye, NPCID.DemonEye, NPCID.DemonEyeOwl, NPCID.DemonEyeSpaceship, NPCID.DialatedEye, NPCID.GreenEye, NPCID.PurpleEye, NPCID.WanderingEye, NPCID.FaceMonster, NPCID.BloodMummy, NPCID.BloodJelly, NPCID.BloodFeeder, NPCID.Crimslime, NPCID.CrimsonAxe, NPCID.BigMimicCrimson, NPCID.FloatyGross, NPCID.Herpling, NPCID.IchorSticker, NPCID.DesertGhoulCrimson, NPCID.BloodEelBody, NPCID.BloodEelHead, NPCID.BloodEelTail, NPCID.BloodSquid, NPCID.BloodZombie, NPCID.BloodNautilus, NPCID.Drippler, NPCID.GoblinShark, NPCID.CrimsonBunny, NPCID.CrimsonGoldfish, NPCID.CrimsonPenguin, NPCID.SandsharkCrimson, NPCID.Vampire, NPCID.BrainofCthulhu, NPCID.EyeofCthulhu, NPCID.WallofFlesh, NPCID.WallofFleshEye, NPCID.Creeper, NPCID.LeechBody, NPCID.LeechHead, NPCID.LeechTail, NPCID.TheHungry, NPCID.TheHungryII, NPCID.ServantofCthulhu, NPCType<BloatedFaceMonster>(), NPCType<BloodskullGhost>(), NPCType<BloodAmalgam>(), NPCType<BloodBludgeon>(), NPCType<SpineTentacle_Large>(), NPCType<SpineTentacle_Small>(), NPCType<BloodSkeleton>(), NPCType<ViciousChicken>(), NPCType<SlateBug>(), NPCType<BloodGoober>(), NPCType<CoffinSkeleton>() };
        #endregion

        public static List<int> IsSlime = new() { NPCID.BlueSlime, NPCID.IceSlime, NPCID.SandSlime, NPCID.SpikedIceSlime, NPCID.SpikedJungleSlime, NPCID.MotherSlime, NPCID.LavaSlime, NPCID.DungeonSlime, NPCID.GoldenSlime, NPCID.KingSlime, NPCID.SlimeSpiked, NPCID.UmbrellaSlime, NPCID.SlimeMasked, NPCID.SlimeRibbonGreen, NPCID.SlimeRibbonRed, NPCID.SlimeRibbonWhite, NPCID.SlimeRibbonYellow, NPCID.ToxicSludge, NPCID.CorruptSlime, NPCID.Slimer, NPCID.Crimslime, NPCID.Gastropod, NPCID.IlluminantSlime, NPCID.RainbowSlime, NPCID.QueenSlimeBoss, NPCID.QueenSlimeMinionBlue, NPCID.QueenSlimeMinionPink, NPCID.QueenSlimeMinionPurple, NPCID.HoppinJack, NPCType<Blobble>(), NPCType<SeedGrowth>(), NPCType<OozeBlob>(), NPCType<BobTheBlob>(), NPCType<RadioactiveSlime>(), NPCType<NuclearSlime>(), NPCType<IrradiatedBehemoth>() };

        public static List<int> IsBunny = new()
        {
            NPCID.Bunny,
            NPCID.GoldBunny,
            NPCID.BunnySlimed,
            NPCID.BunnyXmas,
            NPCID.PartyBunny
        };

        #endregion
    }

    public static class ProjectileLists
    {
        #region Projectile Lists

        public static List<int> IsTechnicallyMelee = new() { ProjectileID.EnchantedBoomerang, ProjectileID.Flamarang, ProjectileID.BallOHurt, ProjectileID.BlueMoon, ProjectileID.ThornChakram, ProjectileID.Sunfury, ProjectileID.DarkLance, ProjectileID.Trident, ProjectileID.Spear, ProjectileID.WoodenBoomerang, ProjectileID.TheDaoofPow, ProjectileID.CobaltChainsaw, ProjectileID.CobaltDrill, ProjectileID.MythrilChainsaw, ProjectileID.MythrilDrill, ProjectileID.AdamantiteChainsaw, ProjectileID.AdamantiteDrill, ProjectileID.MythrilHalberd, ProjectileID.AdamantiteGlaive, ProjectileID.CobaltNaginata, ProjectileID.Gungnir, ProjectileID.LightDisc, ProjectileID.Hamdrax, ProjectileID.IceBoomerang, ProjectileID.MushroomSpear, ProjectileID.TheRottedFork, ProjectileID.TheMeatball, ProjectileID.PossessedHatchet, ProjectileID.PalladiumPike, ProjectileID.PalladiumDrill, ProjectileID.PalladiumChainsaw, ProjectileID.OrichalcumHalberd, ProjectileID.OrichalcumDrill, ProjectileID.OrichalcumChainsaw, ProjectileID.TitaniumTrident, ProjectileID.TitaniumDrill, ProjectileID.TitaniumChainsaw, ProjectileID.ChlorophytePartisan, ProjectileID.ChlorophyteDrill, ProjectileID.ChlorophyteChainsaw, ProjectileID.FlowerPow, ProjectileID.ChlorophyteJackhammer, ProjectileID.GolemFist, ProjectileID.PaladinsHammerFriendly, ProjectileID.BloodyMachete, ProjectileID.FruitcakeChakram, ProjectileID.NorthPoleWeapon, ProjectileID.ObsidianSwordfish, ProjectileID.Swordfish, ProjectileID.SawtoothShark, ProjectileID.Anchor, ProjectileID.Flairon, ProjectileID.ChainKnife, ProjectileID.ChainGuillotine, ProjectileID.ButchersChainsaw, ProjectileID.Code1, ProjectileID.WoodYoyo, ProjectileID.CorruptYoyo, ProjectileID.CrimsonYoyo, ProjectileID.JungleYoyo, ProjectileID.Cascade, ProjectileID.Chik, ProjectileID.Code2, ProjectileID.Rally, ProjectileID.Yelets, ProjectileID.RedsYoyo, ProjectileID.ValkyrieYoyo, ProjectileID.Amarok, ProjectileID.HelFire, ProjectileID.Kraken, ProjectileID.TheEyeOfCthulhu, ProjectileID.BlackCounterweight, ProjectileID.BlueCounterweight, ProjectileID.GreenCounterweight, ProjectileID.PurpleCounterweight, ProjectileID.RedCounterweight, ProjectileID.YellowCounterweight, ProjectileID.FormatC, ProjectileID.Gradient, ProjectileID.Valor, ProjectileID.MechanicWrench, ProjectileID.Arkhalis, ProjectileID.Terrarian, ProjectileID.SolarWhipSword, ProjectileID.MonkStaffT1, ProjectileID.MonkStaffT2, ProjectileID.MonkStaffT3, ProjectileID.MonkStaffT3_Alt, ProjectileID.ThunderSpear, ProjectileID.Terragrim, ProjectileID.DripplerFlail, ProjectileID.GladiusStab, ProjectileID.BlandWhip, ProjectileID.RulerStab, ProjectileID.SwordWhip, ProjectileID.MaceWhip, ProjectileID.ScytheWhip, ProjectileID.RulerStab, ProjectileID.BouncingShield, ProjectileID.Shroomerang, ProjectileID.JoustingLance, ProjectileID.ShadowJoustingLance, ProjectileID.HallowJoustingLance, ProjectileID.CombatWrench, ProjectileID.CoolWhip, ProjectileID.FireWhip, ProjectileID.ThornWhip, ProjectileID.RainbowWhip, ProjectileID.CopperShortswordStab, ProjectileID.TinShortswordStab, ProjectileID.IronShortswordStab, ProjectileID.LeadShortswordStab, ProjectileID.SilverShortswordStab, ProjectileID.TungstenShortswordStab, ProjectileID.GoldShortswordStab, ProjectileID.PlatinumShortswordStab, ProjectileID.Mace, ProjectileID.FlamingMace, ProjectileID.BoneWhip, ProjectileID.NightsEdge, ProjectileID.LightsBane, ProjectileID.BloodButcherer, ProjectileID.Muramasa, ProjectileID.Excalibur, ProjectileID.TrueExcalibur, ProjectileID.TerraBlade2, ProjectileID.TheHorsemansBlade, ProjectileID.HiveFive, ProjectileID.Trimarang };

        public static bool[] ProjSpear = ProjectileID.Sets.Factory.CreateBoolSet(ProjectileID.Harpoon, ProjectileID.UnholyTridentFriendly, ProjectileID.HallowJoustingLance, ProjectileID.JoustingLance, ProjectileID.ShadowJoustingLance, ProjectileID.PygmySpear, ProjectileID.EatersBite, ProjectileID.NorthPoleSpear, ProjectileID.JavelinFriendly, ProjectileID.JavelinHostile, ProjectileID.UnholyTridentHostile, ProjectileID.BoneJavelin, ProjectileID.Daybreak, ProjectileID.DD2JavelinHostile, ProjectileID.DD2JavelinHostileT3);

        public static List<int> NoElement = new() { ProjectileID.CorruptSpray, ProjectileID.CrimsonSpray, ProjectileID.HallowSpray, ProjectileID.MushroomSpray, ProjectileID.PureSpray, ProjectileID.RocketI, ProjectileID.RocketII, ProjectileID.RocketIII, ProjectileID.RocketIV, ProjectileID.DirtSpray, ProjectileType<BleachedSolution_Proj>() };
        #endregion
    }
    public static class ItemLists
    {
        public static readonly bool[] HasPhysChain = ItemID.Sets.Factory.CreateBoolSet();

        #region Item Lists

        public static List<int> CustomAcorn = new();

        public static List<int> IsFigurine = new();

        public static List<int> BluntSwing = new()
        { ItemID.BreathingReed, ItemID.ZombieArm, ItemID.PurpleClubberfish, ItemID.TaxCollectorsStickOfDoom, ItemID.SlapHand, ItemID.Keybrand, ItemID.HamBat, ItemID.BatBat, ItemID.StaffofRegrowth, ItemID.WaffleIron, ItemID.TentacleSpike };

        public static List<int> NoElement = new()
        { ItemID.BlueSolution, ItemID.DarkBlueSolution, ItemID.GreenSolution, ItemID.PurpleSolution, ItemID.RedSolution, ItemID.RocketI, ItemID.RocketII, ItemID.RocketIII, ItemID.RocketIV, ItemID.DirtSolution, ItemType<BleachedSolution>() };

        public static List<int> AlignmentInterest = new()
        { ItemType<HeartOfThorns>(), ItemType<DemonScroll>(), ItemType<WeddingRing>(), ItemType<SorrowfulEssence>(), ItemType<AbandonedTeddy>(), ItemType<CyberTech>(), ItemType<SlayerShipEngine>(), ItemType<MemoryChip>(), ItemType<AnglonicMysticBlossom>(), ItemType<KingsOakStaff>(), ItemType<CosmicLocket>() };

        #endregion
    }
}