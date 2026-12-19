using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Tiles.Plants;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class MagmaSlateTile : ModTile
    {
        private Asset<Texture2D> glowTexture;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.TouchDamageHot[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 11f;
            HitSound = CustomSounds.StoneHit;
            AddMapEntry(new Color(120, 57, 59));
            if (!Main.dedServ)
                glowTexture = Request<Texture2D>(Texture + "_Glow");
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(glowTexture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), RedeColor.FadeColour1, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .5f;
            g = .1f;
            b = .1f;
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tileAbove = Framing.GetTileSafely(i, j - 1);
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(800) && Main.tile[i, j - 1].LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(1200) && Main.tile[i, j - 1].LiquidAmount == 0)
            {
                int rand = Main.rand.Next(3);
                WorldGen.PlaceObject(i, j - 1, TileType<PaleBrittlecapTile2>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<PaleBrittlecapTile2>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(6000) && Main.tile[i, j - 1].LiquidAmount == 0)
            {
                int rand = Main.rand.Next(5);
                WorldGen.PlaceObject(i, j - 1, TileType<ToxicAngelTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<ToxicAngelTile>(), rand, 0, -1, -1);
            }
            if (!tileAbove.HasTile && Main.tile[i, j].HasTile && Main.rand.NextBool(10000) && Main.tile[i, j - 1].LiquidAmount == 0)
            {
                int rand = Main.rand.Next(3);
                WorldGen.PlaceObject(i, j - 1, TileType<ToxicAngelBigTile>(), true, rand);
                NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<ToxicAngelBigTile>(), rand, 0, -1, -1);
            }
        }
    }
}