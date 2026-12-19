using Redemption.Base;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class AncientLushGrassTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileBrick[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            TileID.Sets.Conversion.Grass[Type] = true;
            TileID.Sets.CanBeDugByShovel[Type] = true;
            TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = false;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            TileID.Sets.GrassNotKilledWhenSurrounded[Type] = true;
            TileID.Sets.Infectable[Type] = false;

            TileID.Sets.NeedsGrassFraming[Type] = true;
            TileID.Sets.NeedsGrassFramingDirt[Type] = TileType<AncientLushDirtTile>();

            AddMapEntry(new Color(69, 119, 38));
            MinPick = 10;
            MineResist = 0.1f;
            DustType = DustID.GrassBlades;
            RegisterItemDrop(ItemType<AncientLushDirt>());
        }
        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(3);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            int grassType = tile.TileType;

            GrowAncientFoliage(Type, i, j);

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
                    if (neighbor.TileType == TileType<AncientLushDirtTile>())
                    {
                        WorldGen.SpreadGrass(i2, j2, TileType<AncientLushDirtTile>(), grassType, repeat: false, tileColor);
                        if (neighbor.TileType == grassType)
                        {
                            WorldGen.SquareTileFrame(i2, j2);
                            grassHasSpread = true;
                        }
                    }
                }
            }

            if (Main.netMode == NetmodeID.Server && grassHasSpread)
            {
                NetMessage.SendTileSquare(-1, i, j, 3);
            }
        }

        public static void GrowAncientFoliage(int type, int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            Tile tileAbove2 = Framing.GetTileSafely(i + 1, j - 1);
            Tile tile = Framing.GetTileSafely(i, j);

            bool onSurface = j < Main.worldSurface;
            int chanceDivide = onSurface ? 1 : 5;
            if (Main.rand.NextBool(15 / chanceDivide) && !tileAbove.HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(11);
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub>(), rand, 0, -1, -1);
                tileAbove.TileColor = tile.TileColor;
            }
            if (Main.rand.NextBool(15 / chanceDivide) && !tileAbove.HasTile && !Framing.GetTileSafely(i, j - 2).HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(10);
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub2>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub2>(), rand, 0, -1, -1);
                tileAbove.TileColor = tile.TileColor;
                Framing.GetTileSafely(i, j - 2).TileColor = tile.TileColor;
            }
            if (Main.rand.NextBool(30 / chanceDivide) && Framing.GetTileSafely(i + 1, j).TileType == type && !tileAbove.HasTile && !tileAbove2.HasTile && !Framing.GetTileSafely(i, j - 2).HasTile && !Framing.GetTileSafely(i + 1, j - 2).HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(8);
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub3>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub3>(), rand, 0, -1, -1);
                if (BaseTile.IsType(i, j - 2, 2, 2, TileType<AncientShrub3>()))
                {
                    tileAbove.TileColor = tile.TileColor;
                    Framing.GetTileSafely(i, j - 2).TileColor = tile.TileColor;
                    tileAbove2.TileColor = tile.TileColor;
                    Framing.GetTileSafely(i + 1, j - 2).TileColor = tile.TileColor;
                }
            }
            if (Main.rand.NextBool(30 / chanceDivide) && Framing.GetTileSafely(i + 1, j).TileType == type && !tileAbove.HasTile && !tileAbove2.HasTile && !Framing.GetTileSafely(i, j - 2).HasTile && !Framing.GetTileSafely(i + 1, j - 2).HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(3);
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub4>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub4>(), rand, 0, -1, -1);
                if (BaseTile.IsType(i, j - 2, 3, 2, TileType<AncientShrub4>()))
                {
                    tileAbove.TileColor = tile.TileColor;
                    Framing.GetTileSafely(i, j - 2).TileColor = tile.TileColor;
                    tileAbove2.TileColor = tile.TileColor;
                    Framing.GetTileSafely(i + 1, j - 2).TileColor = tile.TileColor;
                    tileAbove2.TileColor = tile.TileColor;
                    Framing.GetTileSafely(i - 1, j - 2).TileColor = tile.TileColor;
                    tileAbove2.TileColor = tile.TileColor;
                    Framing.GetTileSafely(i - 1, j - 1).TileColor = tile.TileColor;
                }
            }
            if (!tileAbove.HasTile && tile.HasTile && Main.rand.NextBool(150 / chanceDivide) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(2);
                if (Main.rand.NextBool())
                {
                    WorldGen.PlaceObject(i, j - 1, TileType<SilverwoodShrubTile>(), true, rand);
                    NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<SilverwoodShrubTile>(), rand, 0, -1, -1);
                }
                else
                {
                    WorldGen.PlaceObject(i, j - 1, TileType<SilverwoodShrub2Tile>(), true, rand);
                    NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<SilverwoodShrub2Tile>(), rand, 0, -1, -1);
                }
            }
            if (!tileAbove.HasTile && tile.HasTile && Main.rand.NextBool(400 / chanceDivide) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && !tileAbove2.HasTile && tile.HasTile && Main.rand.NextBool(400 / chanceDivide) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(3);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile2>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile2>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && tile.HasTile && Main.rand.NextBool(5000 / chanceDivide) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<ToxicAngelTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<ToxicAngelTile>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && !tileAbove2.HasTile && tile.HasTile && Main.rand.NextBool(5000 / chanceDivide) && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(3);
                WorldGen.PlaceObject(i, j - 1, TileType<ToxicAngelBigTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<ToxicAngelBigTile>(), rand, 0, -1, -1);
            }
        }
        public override void FlowerBootsPlaceFlowers(int i, int j)
        {
            Tile above = Main.tile[i, j - 1];
            above.HasTile = true;
            above.TileType = (ushort)TileType<AncientFlowers>();
            above.TileFrameX = (short)(Main.rand.Next(5) * 18);
            above.CopyPaintAndCoating(Main.tile[i, j]);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendTileSquare(-1, i, j - 1);
            }
        }
    }
}