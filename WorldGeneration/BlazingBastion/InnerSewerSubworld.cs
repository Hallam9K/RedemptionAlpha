using Humanizer;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs.Bastion.Sewers;
using Redemption.NPCs.Soulless;
using Redemption.NPCs.Templar;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.Tiles.Furniture.Misc;
using Redemption.Tiles.Natural;
using Redemption.Tiles.Ores;
using Redemption.UI.LoadingScreens;
using SubworldLibrary;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Redemption.WorldGeneration
{
    public class InnerSewerSubworld : RedeSubworld
    {
        public override int Width => 800;
        public override int Height => 422;
        public override bool NormalUpdates => false;
        public override bool ShouldSave => false;
        public override bool NoPlayerSaving => false;

        public override bool ChangeAudio()
        {
            if (Main.gameMenu)
            {
                Main.newMusic = MusicID.Hell;
                return true;
            }
            return false;
        }
        public override bool GetLight(Tile tile, int x, int y, ref FastRandom rand, ref Vector3 color)
        {
            color.X = 0.004f;
            color.Y = 0.004f;
            color.Z = 0.004f;
            return false;
        }
        public override Dictionary<MapColorType, Color> MapColors => new()
        {
            {MapColorType.SkyUpper, Color.Black},
            {MapColorType.SkyLower, Color.Black},
            {MapColorType.UndergroundUpper, Color.Black},
            {MapColorType.UndergroundLower, Color.Black},
            {MapColorType.CavernUpper, Color.Black},
            {MapColorType.CavernLower, Color.Black},
            {MapColorType.Underworld,  Color.Black}
        };

        public override void CopyMainWorldData()
        {
            SubworldSystem.CopyWorldData(nameof(RedeWorld.Alignment), RedeWorld.Alignment);
            SubworldSystem.CopyWorldData(nameof(RedeWorld.alignmentGiven), RedeWorld.alignmentGiven);
            SubworldSystem.CopyWorldData(nameof(RedeWorld.routeLockedGood), RedeWorld.routeLockedGood);
            SubworldSystem.CopyWorldData(nameof(RedeQuest.eymenVar), RedeQuest.eymenVar);
        }
        public override void ReadCopiedMainWorldData()
        {
            RedeWorld.SetAlignment(SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeWorld.Alignment)), Color.Transparent, sync: false);
            RedeWorld.alignmentGiven = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeWorld.alignmentGiven));
            RedeWorld.routeLockedGood = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeWorld.routeLockedGood));
            RedeQuest.eymenVar = SubworldSystem.ReadCopiedWorldData<byte>(nameof(RedeQuest.eymenVar));
        }
        public override void CopySubworldData()
        {
            SubworldSystem.CopyWorldData(nameof(RedeQuest.eymenVar), RedeQuest.eymenVar);
        }
        public override void ReadCopiedSubworldData()
        {
            RedeQuest.eymenVar = SubworldSystem.ReadCopiedWorldData<byte>(nameof(RedeQuest.eymenVar));
        }

        public InnerSewerSubworld()
        {
            LoadingScreen = new EmptyLoadingScreen();
        }
        public override List<GenPass> Tasks => new()
        {
            new InnerSewerPass1("Loading", 1),
        };

        public override void OnLoad()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.NewNPC(new EntitySource_WorldGen(), (244 + 100) * 16, (110 + 80) * 16, NPCType<DemonSeal>());
            }

            FadeEffect.ResetFade();
            FadeEffect.StartFadeIn(0.04, selfDraw: true);

            Main.cloudAlpha = 0;
            Main.numClouds = 0;
            Main.rainTime = 0;
            Main.raining = false;
            Main.maxRaining = 0f;
            Main.slimeRain = false;

            Main.dayTime = true;
            Main.time = 40000;
        }

        public override void Update()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // Francis Spawn
            if (RedeQuest.eymenVar == 13 && !NPC.AnyNPCs(NPCType<TemplarPriest>()))
            {
                Point Pos = new((30 + 100) * 16, (36 + 80) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<TemplarPriest>());
            }
        }

        public override void OnUnload()
        {
            Main.LocalPlayer.RedemptionSubworld().useReturnSpawnPoint = true;
        }
    }

    public class InnerSewerPass1 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Loading";
            Main.spawnTileX = 30 + 100;
            Main.spawnTileY = 36 + 80;
            Main.worldSurface = 0;
            Main.rockLayer = 0;

            for (int x = 0; x < 800; x++)
            {
                for (int y = 0; y < 422; y++)
                {
                    WorldGen.PlaceTile(x, y, TileType<ShinkiteTile2>());
                }
            }

            Mod mod = Redemption.Instance;
            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/InnerSewer", new Point16(100, 80), mod);

            for (int i = 100; i < 700; i++)
            {
                for (int j = 100; j < 322; j++)
                {
                    if (Framing.GetTileSafely(i, j).TileType == TileID.ObsidianBrick && WorldGen.genRand.NextBool(10))
                        PlaceGarbage(i, j - 1);

                    if (WorldGen.genRand.NextBool(10) && WorldGen.SolidTile(i, j) && WorldGen.SolidTile(i + 1, j))
                        WorldGen.PlacePot(i, j - 1, 28, Main.rand.Next(13, 16));
                }
            }
        }
        private static void PlaceGarbage(int i, int j)
        {
            switch (WorldGen.genRand.Next(7))
            {
                default:
                    GenUtils.ObjectPlace(i, j, TileType<SewerTrashTile1>());
                    break;
                case 1:
                    GenUtils.ObjectPlace(i, j, TileType<SewerTrashTile2>());
                    break;
                case 2:
                    GenUtils.ObjectPlace(i, j, TileType<SewerTrashTile3>());
                    break;
                case 3:
                    GenUtils.ObjectPlace(i, j, TileType<SewerTrashTile4>());
                    break;
                case 4:
                    GenUtils.ObjectPlace(i, j, TileType<SewerTrashTile5>());
                    break;
                case 5:
                    GenUtils.ObjectPlace(i, j, TileType<SewerTrashTile6>());
                    break;
                case 6:
                    GenUtils.ObjectPlace(i, j, TileType<SewerTrashTile7>());
                    break;
            }
        }

        public InnerSewerPass1(string name, float loadWeight) : base(name, loadWeight)
        {
        }
    }
}