using Redemption.Base;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Ores;
using Redemption.Tiles.Tiles;
using Redemption.Walls;
using Redemption.WorldGeneration;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace Redemption
{
    class ConversionHandler
    {
        public static bool GenningWasteland;
        public static Vector2 WastelandCenter;
        public static int Radius;
        public static void ConvertWasteland(Vector2 Center, int radius = 287, bool crater = true)
        {
            if (crater)
            {
                Tile tile = Framing.GetTileSafely((int)Center.X / 16, BaseWorldGen.GetFirstTileFloor((int)Center.X / 16, (int)Center.Y / 16));
                int tileType = tile.TileType;

                TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Crater");
                TexGenData texSnow = TexGen.GetTextureForGen("Redemption/WorldGeneration/CraterSnow");
                TexGenData texWall = TexGen.GetTextureForGen("Redemption/WorldGeneration/CraterWalls");

                Point16 pos = new((int)(Center.X / 16) - 50, (int)(Center.Y / 16) - 46);
                GenUtils.ClearTrees(new Point16(100, 100), pos);

                if (tile.HasTile && (TileID.Sets.Conversion.Ice[tileType] || tileType == TileID.SnowBlock))
                {
                    Dictionary<Color, int> colorToTile = new()
                    {
                        [new Color(0, 255, 255)] = TileType<PlutoniumTile>(),
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };
                    Dictionary<Color, int> colorToWall = new()
                    {
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };

                    TexGen gen = TexGen.GetTexGenerator(texSnow, colorToTile, texWall, colorToWall);
                    gen.Generate(pos.X, pos.Y, true, true);

                }
                else if (tile.HasTile && (TileID.Sets.Conversion.Sand[tileType] || TileID.Sets.Conversion.Sandstone[tileType] || TileID.Sets.Conversion.HardenedSand[tileType]))
                {
                    Dictionary<Color, int> colorToTile = new()
                    {
                        [new Color(0, 255, 255)] = TileType<PlutoniumTile>(),
                        [new Color(0, 0, 255)] = TileType<IrradiatedSandstoneTile>(),
                        [new Color(255, 0, 0)] = TileID.Glass,
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };
                    Dictionary<Color, int> colorToWall = new()
                    {
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };
                    TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWall, colorToWall);
                    gen.Generate(pos.X, pos.Y, true, true);

                }
                else
                {
                    Dictionary<Color, int> colorToTile = new()
                    {
                        [new Color(0, 255, 255)] = TileType<PlutoniumTile>(),
                        [new Color(0, 0, 255)] = TileType<IrradiatedDirtTile>(),
                        [new Color(255, 0, 0)] = TileID.Ash,
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };
                    Dictionary<Color, int> colorToWall = new()
                    {
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };
                    TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWall, colorToWall);
                    gen.Generate(pos.X, pos.Y, true, true);

                }
            }

            int radiusLeft = (int)(Center.X / 16f - radius);
            int radiusRight = (int)(Center.X / 16f + radius);
            int radiusUp = (int)(Center.Y / 16f - radius);
            int radiusDown = (int)(Center.Y / 16f + radius);
            if (radiusLeft < 15) { radiusLeft = 15; }
            if (radiusRight > Main.maxTilesX - 15) { radiusRight = Main.maxTilesX - 15; }
            if (radiusUp < 15) { radiusUp = 15; }
            if (radiusDown > Main.maxTilesY - 15) { radiusDown = Main.maxTilesY - 15; }

            GenningWasteland = true;
            WastelandCenter = Center;
            Radius = radius;
            RadiusUp = radiusUp;
        }
        private static int RadiusUp;
        public static void GenWasteland(int radiusLeft, int radiusRight, int radiusDown, Vector2 Center, int radius)
        {
            if (!GenningWasteland || RadiusUp > radiusDown)
            {
                if (RadiusUp > radiusDown)
                {
                    GenningWasteland = false;
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(-1, (int)(Center.X / 16f), (int)(Center.Y / 16f), (radius * 2) + 2);
                }
                return;
            }

            RadiusUp++;
            for (int x1 = radiusLeft; x1 <= radiusRight; x1++)
            {
                double dist = Vector2.Distance(new Vector2(x1 * 16f + 8f, RadiusUp * 16f + 8f), Center);
                if (!WorldGen.InWorld(x1, RadiusUp, 0))
                    continue;

                Tile tile = Framing.GetTileSafely(x1, RadiusUp);
                if (dist < radius * 16f && (tile.HasTile || tile.WallType > WallID.None) && tile != null)
                    WorldGen.Convert(x1, RadiusUp, BleachedSolution_Proj.ConversionType, 1);
            }
        }
        public static void ConvertTile(int i, int j, ushort type)
        {
            if (Main.tile[i, j].TileType != type)
            {
                Main.tile[i, j].TileType = type;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j, 1);
            }
        }

        public static void ConvertWall(int i, int j, ushort type)
        {
            if (Main.tile[i, j].WallType != type)
            {
                Main.tile[i, j].WallType = type;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j, 1);
            }
        }
    }
}