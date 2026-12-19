using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Natural;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class IrradiatedCorruptGrassTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileBrick[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;

            TileID.Sets.Conversion.Grass[Type] = true;
            TileID.Sets.CanBeDugByShovel[Type] = true;
            TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = false;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            //TileID.Sets.GrassNotKilledWhenSurrounded[Type] = true;
            TileID.Sets.Infectable[Type] = false;

            TileID.Sets.NeedsGrassFraming[Type] = true;
            TileID.Sets.NeedsGrassFramingDirt[Type] = TileType<IrradiatedDirtTile>();

            AddMapEntry(new Color(127, 93, 95));
            MinPick = 10;
            MineResist = 0.1f;
            DustType = DustID.Ash;
            RegisterItemDrop(ItemType<IrradiatedDirt>(), 0);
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
            Tile tile = Main.tile[i, j];
            int grassType = tile.TileType;

            Tile above = Main.tile[i, j - 1];
            if (!above.HasTile && WorldGen.genRand.NextBool(15))
            {
                WorldGen.PlaceTile(i, j - 1, TileType<CorruptionWastelandFoliage>(), mute: true);
                if (above.HasTile)
                {
                    above.CopyPaintAndCoating(tile);
                    above.TileFrameX = (short)(WorldGen.genRand.Next(22) * 18);
                }

                if (Main.netMode == NetmodeID.Server && above.HasTile)
                {
                    NetMessage.SendTileSquare(-1, i, j - 1);
                }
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
                    if (neighbor.TileType == TileType<IrradiatedDirtTile>())
                    {
                        WorldGen.SpreadGrass(i2, j2, TileType<IrradiatedDirtTile>(), grassType, repeat: false, tileColor);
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

            if (NPC.downedMechBossAny && !above.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(100))
            {
                int rand = Main.rand.Next(4);
                WorldGen.PlaceObject(i, j - 1, TileType<XenomiteCrystalTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<XenomiteCrystalTile>(), rand, 0, -1, -1);
            }
            if (NPC.downedMechBossAny && !above.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(600))
            {
                WorldGen.PlaceObject(i, j - 1, TileType<XenomiteCrystalBigTile>());
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<XenomiteCrystalBigTile>(), 0, 0, -1, -1);
            }
        }
        public override void FlowerBootsPlaceFlowers(int i, int j)
        {
            Tile above = Main.tile[i, j - 1];
            above.HasTile = true;
            above.TileType = (ushort)TileType<CorruptionWastelandFoliage>();
            above.TileFrameX = (short)(Main.rand.Next(6, 22) * 18);
            above.CopyPaintAndCoating(Main.tile[i, j]);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendTileSquare(-1, i, j - 1);
            }
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.08f;
            g = 0.02f;
            b = 0.1f;
        }
    }
}