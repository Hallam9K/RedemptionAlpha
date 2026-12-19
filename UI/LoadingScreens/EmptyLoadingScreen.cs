using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.UI.Chat;
using Terraria;
using static Redemption.DrawHelper;
using System;
using Terraria.Localization;

namespace Redemption.UI.LoadingScreens
{
    public class EmptyLoadingScreen : LoadingScreen
    {
        public EmptyLoadingScreen()
        {
        }

        public override LocalizedColorScaleText Title => null;

        public override void Setup()
        {
            NoStatusText = true;
            ResetAnimation();
        }

        private SpriteBatchState state;
        public override void PostDraw(SpriteBatch spriteBatch)
        {
            state = spriteBatch.SaveState();

            spriteBatch.End();
            spriteBatch.Begin(BlendState.NonPremultiplied, state);

            spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black);

            spriteBatch.End();
            spriteBatch.Begin(state);
        }
    }
}