using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;

namespace Redemption.Globals.Tiles;

/// <summary> Tile Sets for special behavior of some Tiles, useful for crossmod. </summary>
[ReinitializeDuringResizeArrays]
internal class TileSets
{
    /// <summary> The Tree Tile type, different from <see cref="TileID.Trees"/>, that this tile grows into. Used for custom saplings. </summary>
    public static int[] SaplingTreeGrowthType { get; } = TileID.Sets.Factory.CreateNamedSet(nameof(SaplingTreeGrowthType)).Description("The Tree Tile type, different from TileID.Trees, that this tile grows into. Used for custom saplings.").RegisterIntSet(defaultState: -1);

    /// <summary> Tile types with custom <see cref="TreePaintingSettings"/> </summary>
    public static TreePaintingSettings[] PaintingSettings { get; } = TileID.Sets.Factory.CreateNamedSet(nameof(PaintingSettings)).Description("Tile types with custom TreePaintingSettings").RegisterCustomSet<TreePaintingSettings>(defaultState: null);

    public static readonly bool[] SavannaCanClear = TileID.Sets.Factory.CreateNamedSet("SpiritReforged/SavannaCanClear")
        .Description("Which tiles the Savanna can clear.")
        .RegisterBoolSet();
}
