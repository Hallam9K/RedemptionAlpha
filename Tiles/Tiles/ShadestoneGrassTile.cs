using Redemption.Dusts;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class ShadestoneGrassTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileBrick[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = false;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            //TileID.Sets.GrassNotKilledWhenSurrounded[Type] = true;
            TileID.Sets.Infectable[Type] = false;

            TileID.Sets.NeedsGrassFraming[Type] = true;
            TileID.Sets.NeedsGrassFramingDirt[Type] = TileType<ShadestoneTile>();

            DustType = DustType<VoidFlame>();
            RegisterItemDrop(ItemType<Shadestone>());
            MinPick = 350;
            MineResist = 11f;
            HitSound = CustomSounds.StoneHit;
            AddMapEntry(new Color(33, 33, 33));
        }

        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(3);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override void RandomUpdate(int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            Tile tileAbove2 = Framing.GetTileSafely(i, j - 2);
            Tile tileAbove3 = Framing.GetTileSafely(i, j - 3);
            Tile tile = Framing.GetTileSafely(i, j);
            int grassType = tile.TileType;

            if (!tileAbove.HasTile && WorldGen.genRand.NextBool(15))
            {
                WorldGen.PlaceTile(i, j - 1, TileType<GraspingGrassFoliage>(), mute: true);
                if (tileAbove.HasTile)
                {
                    tileAbove.CopyPaintAndCoating(tile);
                    tileAbove.TileFrameX = (short)(WorldGen.genRand.Next(6) * 18);
                }

                if (Main.netMode == NetmodeID.Server && tileAbove.HasTile)
                {
                    NetMessage.SendTileSquare(-1, i, j - 1);
                }
            }

            if (Main.rand.NextBool(15) && !tileAbove.HasTile && !tileAbove2.HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(6);
                WorldGen.PlaceObject(i, j - 1, TileType<GraspingGrassFoliage2>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<GraspingGrassFoliage2>(), rand, 0, -1, -1);
                tileAbove.TileColor = tile.TileColor;
                tileAbove2.TileColor = tile.TileColor;
            }
            if (Main.rand.NextBool(15) && !tileAbove.HasTile && !tileAbove2.HasTile  && !tileAbove3.HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(6);
                WorldGen.PlaceObject(i, j - 1, TileType<GraspingGrassFoliage3>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<GraspingGrassFoliage3>(), rand, 0, -1, -1);
                tileAbove.TileColor = tile.TileColor;
                tileAbove2.TileColor = tile.TileColor;
                tileAbove3.TileColor = tile.TileColor;
            }
            TileColorCache tileColor = tile.BlockColorAndCoating();
            bool grassHasSpread = false;
            for (int i2 = i - 1; i2 <= i + 1; i2++)
            {
                for (int j2 = j - 1; j2 <= j + 1; j2++)
                {
                    Tile neighbor = Main.tile[i2, j2];
                    if (i == i2 && j == j2 || !neighbor.HasTile)
                    {
                        continue;
                    }
                    if (neighbor.TileType == TileType<ShadestoneTile>())
                    {
                        WorldGen.SpreadGrass(i2, j2, TileType<ShadestoneTile>(), grassType, repeat: false, tileColor);
                        if (neighbor.TileType == grassType)
                        {
                            WorldGen.SquareTileFrame(i2, j2);
                            grassHasSpread = true;
                        }
                    }
                }
            }
            if (Main.netMode == NetmodeID.Server && grassHasSpread)
                NetMessage.SendTileSquare(-1, i, j, 3);
        }
    }
}