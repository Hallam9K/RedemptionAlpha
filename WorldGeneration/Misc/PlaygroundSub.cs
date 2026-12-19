using Redemption.Globals;
using SubworldLibrary;
using System.Collections.Generic;
using Terraria;
using Terraria.IO;
using Terraria.WorldBuilding;

namespace Redemption.WorldGeneration.Misc
{
    public class PlaygroundSub : Subworld
    {
        public override void CopyMainWorldData()
        {
            SubworldSystem.CopyWorldData(nameof(RedeWorld.Alignment), RedeWorld.Alignment);
        }
        public override void ReadCopiedMainWorldData()
        {
            RedeWorld.SetAlignment(SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeWorld.Alignment)), Color.Transparent, sync: false);
        }
        public override void CopySubworldData()
        {
            SubworldSystem.CopyWorldData(nameof(RedeWorld.Alignment), RedeWorld.Alignment);
        }
        public override void ReadCopiedSubworldData()
        {
            RedeWorld.SetAlignment(SubworldSystem.ReadCopiedWorldData<int>(nameof(RedeWorld.Alignment)), Color.Transparent, sync: false);
        }
        public override int Width => 2000;
        public override int Height => 2000;
        public override bool NormalUpdates => false;
        public override bool ShouldSave => false;
        public override bool NoPlayerSaving => false;
        public override List<GenPass> Tasks => new()
        {
            new ThingPass1("Loading", 1)
        };
        public override void Load()
        {
            Main.cloudAlpha = 0;
            Main.numClouds = 0;

            Main.dayTime = false;
            Main.time = 0;
            Main.rainTime = 0;
            Main.raining = false;
            Main.maxRaining = 0f;
        }
    }
    public class ThingPass1 : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Loading";
            Main.spawnTileY = 1000;
            Main.spawnTileX = 1000;
            Main.worldSurface = 1040; // Where underground starts
            Main.rockLayer = 1200; // Where rock layer starts
        }
        public ThingPass1(string name, float loadWeight) : base(name, loadWeight)
        {
        }
    }
}