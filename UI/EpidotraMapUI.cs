using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.UI;
using Redemption.Tiles.Furniture.Paintings;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Redemption.UI
{
    public class EpidotraMapUI : UIState
    {
        public UIImage BgSprite = new(Request<Texture2D>("Redemption/Textures/Menu/EpidotraMap", ReLogic.Content.AssetRequestMode.ImmediateLoad));

        public Vector2 lastScreenSize;

        public override void OnInitialize()
        {
            lastScreenSize = new Vector2(Main.screenWidth, Main.screenHeight);

            BgSprite.Width.Set(5000, 0f);
            BgSprite.Height.Set(2500, 0f);
            BgSprite.Left.Set((Main.screenWidth / 2f) + 5000f / 2f, 0f);
            BgSprite.Top.Set((Main.screenHeight / 2f) + 2500f / 2f, 0f);
            BgSprite.ImageScale = 0.36f;

            Append(BgSprite);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!Main.LocalPlayer.releaseInventory || !Main.LocalPlayer.IsTileTypeInInteractionRange(TileType<EpidotraMapTile>(), TileReachCheckSettings.Simple))
                IngameFancyUI.Close();

            float speed = MathHelper.Lerp(8, 4, BgSprite.ImageScale);
            if (Main.MouseWorld.X - Main.screenPosition.X > Main.screenWidth - 50)
                BgSprite.Left.Pixels -= speed;
            else if (Main.MouseWorld.X - Main.screenPosition.X < 50)
                BgSprite.Left.Pixels += speed;
            if (Main.MouseWorld.Y - Main.screenPosition.Y > Main.screenHeight - 50)
                BgSprite.Top.Pixels -= speed;
            else if (Main.MouseWorld.Y - Main.screenPosition.Y < 50)
                BgSprite.Top.Pixels += speed;
            BgSprite.Left.Pixels = MathHelper.Clamp(BgSprite.Left.Pixels, -2320, -752);
            BgSprite.Top.Pixels = MathHelper.Clamp(BgSprite.Top.Pixels, -980, -392);
            BgSprite.Recalculate();
            if (Main.LocalPlayer.controlUp)
                BgSprite.ImageScale += .004f;
            else if (Main.LocalPlayer.controlDown)
                BgSprite.ImageScale -= .004f;
            BgSprite.ImageScale = MathHelper.Clamp(BgSprite.ImageScale, .36f, .7f);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            if (lastScreenSize != new Vector2(Main.screenWidth, Main.screenHeight))
            {
                lastScreenSize = new Vector2(Main.screenWidth, Main.screenHeight);
                BgSprite.Left.Pixels = (Main.screenWidth / 2f) - 5000f / 2f;
                BgSprite.Top.Pixels = (Main.screenHeight / 2f) - 2500f / 2f;
                BgSprite.Recalculate();
            }

            if (BgSprite.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;

            base.Draw(spriteBatch);

            //spriteBatch.Draw(ModContent.Request<Texture2D>("Redemption/UI/AMemory").Value, new Vector2(BgSprite.Left.Pixels, BgSprite.Top.Pixels), Color.White);

        }
    }
}