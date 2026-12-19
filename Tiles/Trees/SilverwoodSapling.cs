using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Tiles;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Trees
{
    public class SilverwoodSapling : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorValidTiles = new[] { TileID.Grass, TileID.CorruptGrass, TileID.CrimsonGrass, TileID.GolfGrass, TileID.GolfGrassHallowed, TileID.HallowedGrass, TileType<AncientGrassTile>(), TileType<AncientLushGrassTile>(), TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>() };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.DrawFlipHorizontal = true;
            TileObjectData.newTile.WaterPlacement = LiquidPlacement.NotAllowed;
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.newTile.RandomStyleRange = 6;
            TileObjectData.newTile.StyleMultiplier = 6;

            TileObjectData.addTile(Type);
            AddMapEntry(new Color(203, 185, 151), Language.GetText("MapObject.Sapling"));

            TileID.Sets.TreeSapling[Type] = false;
            TileID.Sets.CommonSapling[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileSets.SaplingTreeGrowthType[Type] = TileType<SilverwoodTree>();

            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);

            DustType = DustID.t_PearlWood;
            AdjTiles = new int[] { TileID.Saplings };
        }

        public override void RandomUpdate(int i, int j)
        {
            bool onSurface = j < Main.worldSurface;
            if (!WorldGen.genRand.NextBool(onSurface ? 20 : 2))
                return;

            Tile tile = Framing.GetTileSafely(i, j);
            if (tile.TileFrameX < 54)
            {
                WorldGen.AttemptToGrowTreeFromSapling(i, j, j > (int)Main.worldSurface - 1);
            }
            else
            {
                WorldGen.TryGrowingTreeByType(TileType<SilverwoodTree2>(), i, j);
            }
        }

        public override void SetSpriteEffects(int i, int j, ref SpriteEffects effects)
        {
            if (i % 2 == 0)
            {
                effects = SpriteEffects.FlipHorizontally;
            }
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
}