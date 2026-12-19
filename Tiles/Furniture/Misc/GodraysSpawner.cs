using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Misc
{
    public class GodraysSpawner : ModTile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileFrameImportant[Type] = true;
            MinPick = 5000;
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
        private float timer;
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            if (drawData.tileFrameX == 0 && drawData.tileFrameY == 0)
            {
                Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
            }
        }
        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            if (!TileDrawing.IsVisible(tile))
                return;
            Texture2D beam = Request<Texture2D>("Redemption/Textures/Godray").Value;
            Vector2 origin = new(beam.Height / 2 + 106, beam.Width / 2 - 146);
            timer += .07f;
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            for (int b = 0; b < 10; b++)
            {
                float offsetX = (float)Math.Sin((timer + (b * 40)) / 5) * 35;
                float offsetY = (float)Math.Sin((timer + (b * 15)) / 6) * 30;
                float offsetRot = (float)Math.Sin((timer + (b * 40)) / 10) / 2;
                spriteBatch.Draw(beam, new Vector2(((i + 2) * 16) + Math.Abs(offsetX) - (int)Main.screenPosition.X, ((j - 2) * 16) + offsetY - (int)Main.screenPosition.Y) + zero, null, Color.Gold * .3f, 0 + (offsetRot / 2), origin, new Vector2(1.3f, 1.3f - Math.Abs(offsetY / 100)), SpriteEffects.FlipHorizontally, 1f);
            }
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
        }
    }
    public class GodraysSpawnerItem : PlaceholderTile
    {
        public override string Texture => "Redemption/Placeholder";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<GodraysSpawner>();
        }
    }
}
