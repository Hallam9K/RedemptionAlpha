using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Items.Placeable.Plants;
using Redemption.Tiles.Tiles;
using System;
using Terraria;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Plants
{
    public class NooserootVines : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileCut[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileLighted[Type] = true;

            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileID.Sets.IsVine[Type] = true;
            TileID.Sets.ReplaceTileBreakDown[Type] = true;
            TileID.Sets.VineThreads[Type] = true;

            AddMapEntry(new Color(10, 14, 23));

            HitSound = SoundID.Grass;
            DustType = DustType<VoidFlame>();

            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
            RegisterItemDrop(ItemType<Nooseroot>());
        }
        public override bool CanDrop(int i, int j)
        {
            return Main.rand.NextBool(30);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.2f;
            g = 0.1f;
            b = 0.35f;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Main.instance.TilesRenderer.CrawlToTopOfVineAndAddSpecialPoint(j, i);
            return false;
        }
        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            offsetY = -2;
        }
        public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
        {
            if (i % 2 == 0)
                spriteEffects = SpriteEffects.FlipHorizontally;
        }
    }
    public class NooserootVineGlobalTile : GlobalTile
    {
        private int Vine;
        private int MossyStone;
        private int MossyBrick;
        private int MossyBrickSafe;

        public override void SetStaticDefaults()
        {
            Vine = TileType<NooserootVines>();
            MossyStone = TileType<ShadestoneMossyTile>();
            MossyBrick = TileType<ShadestoneBrickMossyTile>();
            MossyBrickSafe = TileType<ShadestoneBrickMossyTileSafe>();
        }

        private bool ValidTile(int tile) => tile == MossyStone || tile == MossyBrick || tile == MossyBrickSafe;
        public void VineUpdate(int i, int j, bool growCheck = true)
        {
            Tile tile = Main.tile[i, j];
            if (!tile.HasUnactuatedTile)
                return;

            if ((tile.TileType == Vine || ValidTile(tile.TileType)) && (!growCheck || WorldGen.GrowMoreVines(i, j)))
            {
                int growChance = 70;
                if (tile.TileType == Vine)
                    growChance = 7;

                int below = j + 1;
                Tile tileBelow = Main.tile[i, below];
                if (WorldGen.genRand.NextBool(growChance) && !tileBelow.HasTile && tileBelow.LiquidType != LiquidID.Lava)
                {
                    bool vineIsHangingOffValidTile = false;
                    for (int above = j; above > j - 10; above--)
                    {
                        Tile tileAbove = Main.tile[i, above];
                        if (tileAbove.BottomSlope)
                        {
                            return;
                        }

                        if (tileAbove.HasTile && ValidTile(tileAbove.TileType) && !tileAbove.BottomSlope)
                        {
                            vineIsHangingOffValidTile = true;
                            break;
                        }
                    }

                    if (vineIsHangingOffValidTile)
                    {
                        tileBelow.TileType = (ushort)Vine;
                        tileBelow.HasTile = true;
                        tileBelow.CopyPaintAndCoating(tile);
                        WorldGen.SquareTileFrame(i, below);
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendTileSquare(-1, i, below);
                    }
                }
            }
        }
        public override void RandomUpdate(int i, int j, int type)
        {
            VineUpdate(i, j);
        }

        public override bool TileFrame(int i, int j, int type, ref bool resetFrame, ref bool noBreak)
        {
            if (!TileID.Sets.IsVine[type])
                return true;

            Tile tile = Main.tile[i, j];
            Tile tileAbove = Main.tile[i, j - 1];

            int aboveTileType = tileAbove.HasUnactuatedTile && !tileAbove.BottomSlope ? tileAbove.TileType : -1;

            if (type != aboveTileType)
            {
                if ((ValidTile(aboveTileType) || aboveTileType == Vine) && type != Vine)
                {
                    tile.TileType = (ushort)Vine;
                    WorldGen.SquareTileFrame(i, j);
                    return true;
                }

                if (type == Vine && !ValidTile(aboveTileType))
                {
                    if (aboveTileType == -1)
                        WorldGen.KillTile(i, j);
                    else
                        tile.TileType = TileID.Vines;
                }
            }

            return true;
        }
    }
}