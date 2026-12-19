/*using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Placeable.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Trees.ShadowTree
{
    public class ShadowTree : ModTile
    {
        //reminder:
        //X frame 0 = root segment
        //X frame 18 = normal tree segment
        //X frame 36 = top segment
        //X frame 54 = branches segment
        //X frame 72 = stubby top segment

        public override void SetStaticDefaults()
        {
            TileID.Sets.IsATreeTrunk[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileAxe[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileSolid[Type] = false;
            Main.tileLighted[Type] = false;
            Main.tileBlockLight[Type] = false;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(75, 76, 84), name);
            DustType = DustID.Wraith;
            HitSound = SoundID.Dig;
            RegisterItemDrop(ItemType<Onyxwood>());
        }
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            resetFrame = false;
            noBreak = true;
            return false;
        }
        public static bool SolidTile(int i, int j)
        {
            return Framing.GetTileSafely(i, j).HasTile && Main.tileSolid[Framing.GetTileSafely(i, j).TileType];
        }
        public static bool SolidTopTile(int i, int j)
        {
            return Framing.GetTileSafely(i, j).HasTile && (Main.tileSolidTop[Framing.GetTileSafely(i, j).TileType] ||
            Main.tileSolid[Framing.GetTileSafely(i, j).TileType]);
        }
        public static bool Grow(int i, int j, int minSize, int maxSize, bool saplingExists = false)
        {
            if (saplingExists)
            {
                WorldGen.KillTile(i, j, false, false, true);
                WorldGen.KillTile(i, j - 1, false, false, true);
            }

            int height = WorldGen.genRand.Next(minSize, maxSize);
            for (int k = 1; k < height; ++k)
            {
                if (SolidTile(i, j - k))
                {
                    height = k - 2;
                    break;
                }
            }

            //if the trees height is too short, dont let it grow
            if (height < minSize)
            {
                return false;
            }

            //make sure the block is valid for the tree to place on
            if ((SolidTopTile(i, j + 1) || SolidTile(i, j + 1)) && !Framing.GetTileSafely(i, j).HasTile)
            {
                WorldGen.PlaceTile(i, j, TileType<ShadowTree>(), true);
                Framing.GetTileSafely(i, j).TileFrameY = (short)(WorldGen.genRand.Next(4) * 18);
            }
            //otherwise dont allow the tree to grow
            else
                return false;

            for (int numSegments = 1; numSegments < height; numSegments++)
            {
                //place tree segments
                WorldGen.PlaceTile(i, j - numSegments, TileType<ShadowTree>(), true);
                Framing.GetTileSafely(i, j - numSegments).TileFrameY = (short)(WorldGen.genRand.Next(3) * 18);

                if (numSegments >= 1 && numSegments < height - 1)
                {
                    if (Main.rand.NextBool(4))
                    {
                        Framing.GetTileSafely(i, j - numSegments).TileFrameX = 54;
                        Framing.GetTileSafely(i, j - numSegments).TileFrameY = (short)(WorldGen.genRand.Next(6) * 18);
                    }
                    else
                    {
                        Framing.GetTileSafely(i, j - numSegments).TileFrameX = 18;
                    }
                }

                //place the tree top at the top of the tree
                if (numSegments == height - 1)
                {
                    Framing.GetTileSafely(i, j - numSegments).TileFrameX = 36;
                }
            }
            return true;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            //kill the tree if there are no tiles below it
            if (!Framing.GetTileSafely(i, j + 1).HasTile)
                WorldGen.KillTile(i, j, false, false, false);
        }

        private void CheckEntireTree(ref int x, ref int y)
        {
            while (Main.tile[x, y].TileType == Type)
                y--;

            y++;
        }

        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail && !effectOnly && !noItem)
            {
                (int x, int y) = (i, j);
                CheckEntireTree(ref x, ref y);
            }

            if (fail)
            {
                return;
            }

            int belowFrame = Framing.GetTileSafely(i, j + 1).TileFrameX;

            //if theres any remaining segments below, turn it into a stub top segment
            if (belowFrame < 72)
            {
                Framing.GetTileSafely(i, j + 1).TileFrameX = 72;
            }
        }

        public static Vector2 TileOffset => Lighting.LegacyEngine.Mode > 1 && Main.GameZoomTarget == 1 ? Vector2.Zero : Vector2.One * 12;

        public static Vector2 TileCustomPosition(int i, int j, Vector2? off = null)
        {
            return ((new Vector2(i, j) + TileOffset) * 16) - Main.screenPosition - (off ?? new Vector2(0, -2));
        }

        public static void DrawTreeStuff(int i, int j, Texture2D tex, Rectangle? source, Vector2? offset = null, Vector2? origin = null)
        {
            Vector2 drawPos = new Vector2(i, j).ToWorldCoordinates() - Main.screenPosition + (offset ?? new Vector2(0, -2));
            Color color = Lighting.GetColor(i, j);

            Main.spriteBatch.Draw(tex, drawPos, source, color, 0, origin ?? source.Value.Size() / 3f, 1f, SpriteEffects.None, 0f);
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            Color col = Lighting.GetColor(i, j);

            int frameSize = 16;
            int frameOff = 0;
            int frameSizeY = 16;

            Vector2 pos = TileCustomPosition(i, j);

            //draw the actual tree
            Texture2D treeTex = Request<Texture2D>(Texture).Value;

            spriteBatch.Draw(treeTex, pos, new Rectangle(tile.TileFrameX + frameOff, tile.TileFrameY, frameSize, frameSizeY),
            new Color(col.R, col.G, col.B, 255), 0f, new Vector2(0, 0), 1f, SpriteEffects.None, 0f);

            //X frame 0 = root segment
            //X frame 18 = normal tree segment
            //X frame 36 = top segment
            //X frame 54 = branches segment
            //X frame 72 = stubby top segment

            //draw the tree tops
            if (Framing.GetTileSafely(i, j).TileFrameX == 36)
            {
                Texture2D topsTex = Request<Texture2D>(Texture + "Top").Value;
                int frame = tile.TileFrameY / 18;

                Vector2 treeOffset = new(16, 46);

                //draw tree tops
                DrawTreeStuff(i - 1, j - 1, topsTex, new Rectangle(48 * frame, 0, 48, 48), TileOffset.ToWorldCoordinates(), treeOffset);
            }
            //draw tree roots
            if (Framing.GetTileSafely(i, j).TileFrameX == 0)
            {
                Texture2D rootTex = Request<Texture2D>(Texture + "Roots").Value;
                Vector2 offset = new(16, -2);
                DrawTreeStuff(i - 1, j - 1, rootTex, new Rectangle(0, Framing.GetTileSafely(i, j).TileFrameY, 50, 16), TileOffset.ToWorldCoordinates(), offset);
            }

            //draw branches
            if (Framing.GetTileSafely(i, j).TileFrameX == 54)
            {
                switch (Framing.GetTileSafely(i, j).TileFrameY / 18)
                {
                    //left branches
                    default:
                        Texture2D branchTex = Request<Texture2D>(Texture + "Branch1").Value;
                        Vector2 offset = new(34, 12);
                        DrawTreeStuff(i - 1, j - 1, branchTex, new Rectangle(0, 0, 36, 30), TileOffset.ToWorldCoordinates(), offset);
                        break;
                    case 1:
                        branchTex = Request<Texture2D>(Texture + "Branch2").Value;
                        offset = new(26, 8);
                        DrawTreeStuff(i - 1, j - 1, branchTex, new Rectangle(0, 0, 28, 24), TileOffset.ToWorldCoordinates(), offset);
                        break;
                    case 2:
                        branchTex = Request<Texture2D>(Texture + "Branch3").Value;
                        offset = new(26, 8);
                        DrawTreeStuff(i - 1, j - 1, branchTex, new Rectangle(0, 0, 28, 24), TileOffset.ToWorldCoordinates(), offset);
                        break;
                    //right branches
                    case 3:
                        branchTex = Request<Texture2D>(Texture + "Branch4").Value;
                        offset = new(-14, 12);
                        DrawTreeStuff(i - 1, j - 1, branchTex, new Rectangle(0, 0, 36, 30), TileOffset.ToWorldCoordinates(), offset);
                        break;
                    case 4:
                        branchTex = Request<Texture2D>(Texture + "Branch5").Value;
                        offset = new(-14, 8);
                        DrawTreeStuff(i - 1, j - 1, branchTex, new Rectangle(0, 0, 28, 24), TileOffset.ToWorldCoordinates(), offset);
                        break;
                    case 5:
                        branchTex = Request<Texture2D>(Texture + "Branch6").Value;
                        offset = new(-14, 8);
                        DrawTreeStuff(i - 1, j - 1, branchTex, new Rectangle(0, 0, 28, 24), TileOffset.ToWorldCoordinates(), offset);
                        break;
                }
            }
            return false;
        }
    }
}*/