using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Placeable.Tiles;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class HalogenLampTile : ModTile
    {
        private Asset<Texture2D> glowTexture;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileLighted[Type] = true;
            Main.tileMerge[Type][TileType<HalogenLampOffTile>()] = true;
            Main.tileMerge[TileType<HalogenLampOffTile>()][Type] = true;
            TileID.Sets.CanPlaceNextToNonSolidTile[Type] = true;
            RegisterItemDrop(ItemType<HalogenLamp>());
            DustType = DustID.Electric;
            MinPick = 10;
            MineResist = 3f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(193, 255, 219));
            if (!Main.dedServ)
                glowTexture = Request<Texture2D>("Redemption/Tiles/Tiles/HalogenLampTile_Glow");
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
        public override void HitWire(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            tile.TileType = (ushort)TileType<HalogenLampOffTile>();
            WorldGen.SquareTileFrame(i, j);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j);
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(glowTexture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.4f;
            g = 0.4f;
            b = 0.6f;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class HalogenLampOffTile : HalogenLampTile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void HitWire(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            tile.TileType = (ushort)TileType<HalogenLampTile>();
            WorldGen.SquareTileFrame(i, j);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j);
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch) { }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) { }
    }
}