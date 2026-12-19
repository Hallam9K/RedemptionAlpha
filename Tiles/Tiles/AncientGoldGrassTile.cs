using Redemption.Base;
using Redemption.Dusts.Tiles;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ID;

namespace Redemption.Tiles.Tiles
{
    public class AncientGoldGrassTile : AncientLushGrassTile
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

            AddMapEntry(new Color(195, 179, 7));
            MinPick = 10;
            MineResist = 0.1f;
            DustType = DustType<AncientGoldGrassDust>();
            RegisterItemDrop(ItemType<AncientLushDirt>());
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            int grassType = tile.TileType;

            GrowAncientGoldFoliage(Type, i, j);

            // Attempt to spread grass to neighboring "dirt" tiles.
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

        public static void GrowAncientGoldFoliage(int type, int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            Tile tileAbove2 = Framing.GetTileSafely(i + 1, j - 1);
            Tile tile = Framing.GetTileSafely(i, j);

            bool onSurface = j < Main.worldSurface;
            int chanceDivide = onSurface ? 1 : 5;
            if (Main.rand.NextBool(15 / chanceDivide) && !tileAbove.HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(11);
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub_Gold>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub_Gold>(), rand, 0, -1, -1);
                tileAbove.TileColor = tile.TileColor;
            }
            if (Main.rand.NextBool(15 / chanceDivide) && !tileAbove.HasTile && !Framing.GetTileSafely(i, j - 2).HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(10);
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub2_Gold>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub2_Gold>(), rand, 0, -1, -1);
                tileAbove.TileColor = tile.TileColor;
                Framing.GetTileSafely(i, j - 2).TileColor = tile.TileColor;
            }
            if (Main.rand.NextBool(30 / chanceDivide) && Framing.GetTileSafely(i + 1, j).TileType == type && !tileAbove.HasTile && !tileAbove2.HasTile && !Framing.GetTileSafely(i, j - 2).HasTile && !Framing.GetTileSafely(i + 1, j - 2).HasTile && tileAbove.LiquidAmount == 0)
            {
                int rand = Main.rand.Next(8);
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub3_Gold>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub3_Gold>(), rand, 0, -1, -1);
                if (BaseTile.IsType(i, j - 2, 2, 2, TileType<AncientShrub3_Gold>()))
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
                WorldGen.PlaceObject(i, j - 1, TileType<AncientShrub4_Gold>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<AncientShrub4_Gold>(), rand, 0, -1, -1);
                if (BaseTile.IsType(i, j - 2, 3, 2, TileType<AncientShrub4_Gold>()))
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
            above.TileType = (ushort)TileType<AncientFlowers_Gold>();
            above.TileFrameX = (short)(Main.rand.Next(5) * 18);
            above.CopyPaintAndCoating(Main.tile[i, j]);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendTileSquare(-1, i, j - 1);
            }
        }
    }
    public class AncientGoldGrassTile2 : AncientGoldGrassTile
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

            AddMapEntry(new Color(133, 149, 22));
            MinPick = 10;
            MineResist = 0.1f;
            DustType = DustType<AncientGoldGrassDust>();
            RegisterItemDrop(ItemType<AncientLushDirt>());
        }
    }
}