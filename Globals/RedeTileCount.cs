using Redemption.Tiles.Tiles;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Globals
{
    public class RedeTileCount : ModSystem
    {
        public int LabTileCount;
        public int SlayerShipTileCount;
        public int WastelandTileCount;
        public int WastelandSnowTileCount;
        public int WastelandDesertTileCount;
        public int WastelandCorruptTileCount;
        public int WastelandCrimsonTileCount;
        public int SoullessTileCount;
        public int KingdomTileCount;
        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            Main.SceneMetrics.SandTileCount += tileCounts[TileType<IrradiatedSandTile>()] + tileCounts[TileType<IrradiatedSandstoneTile>()];
            Main.SceneMetrics.SnowTileCount += tileCounts[TileType<IrradiatedIceTile>()] + tileCounts[TileType<IrradiatedSnowTile>()];
            Main.SceneMetrics.EvilTileCount += tileCounts[TileType<IrradiatedCorruptGrassTile>()] + tileCounts[TileType<IrradiatedEbonstoneTile>()];
            Main.SceneMetrics.BloodTileCount += tileCounts[TileType<IrradiatedCrimsonGrassTile>()] + tileCounts[TileType<IrradiatedCrimstoneTile>()];
            Main.SceneMetrics.JungleTileCount += tileCounts[TileType<IrradiatedJungleGrassTile>()];

            LabTileCount = tileCounts[TileType<LabPlatingTileUnsafe>()] + tileCounts[TileType<LabPlatingTileUnsafe2>()];
            SlayerShipTileCount = tileCounts[TileType<SlayerShipPanelTile>()];
            WastelandTileCount = tileCounts[TileType<IrradiatedStoneTile>()] + tileCounts[TileType<IrradiatedGrassTile>()] + tileCounts[TileType<IrradiatedSandTile>()] + tileCounts[TileType<IrradiatedSandstoneTile>()] + tileCounts[TileType<IrradiatedIceTile>()] + tileCounts[TileType<IrradiatedCorruptGrassTile>()] + tileCounts[TileType<IrradiatedCrimsonGrassTile>()] + tileCounts[TileType<IrradiatedCrimstoneTile>()] + tileCounts[TileType<IrradiatedEbonstoneTile>()] + tileCounts[TileType<IrradiatedSnowTile>()] + tileCounts[TileType<IrradiatedDirtTile>()] + tileCounts[TileType<IrradiatedMudTile>()] + tileCounts[TileType<IrradiatedJungleGrassTile>()];
            WastelandSnowTileCount = tileCounts[TileType<IrradiatedIceTile>()] + tileCounts[TileType<IrradiatedSnowTile>()];
            WastelandDesertTileCount = tileCounts[TileType<IrradiatedSandTile>()] + tileCounts[TileType<IrradiatedSandstoneTile>()];
            WastelandCorruptTileCount = tileCounts[TileType<IrradiatedCorruptGrassTile>()] + tileCounts[TileType<IrradiatedEbonstoneTile>()];
            WastelandCrimsonTileCount = tileCounts[TileType<IrradiatedCrimsonGrassTile>()] + tileCounts[TileType<IrradiatedCrimstoneTile>()];
            SoullessTileCount = tileCounts[TileType<ShadestoneTile>()] + tileCounts[TileType<ShadestoneBrickTile>()] + tileCounts[TileType<ShadestoneMossyTile>()] + tileCounts[TileType<ShadestoneBrickMossyTile>()] + tileCounts[TileType<ShadowMatterTile>()];
            KingdomTileCount = tileCounts[TileType<AncientSlateTile>()] + tileCounts[TileType<AncientSlateBrickTile>()] + tileCounts[TileType<OvergrownAncientSlateBrickTile>()] + tileCounts[TileType<OvergrownAncientSlateBrickTile2>()] + tileCounts[TileType<OvergrownAncientSlateBrickTile3>()];
        }
    }
}