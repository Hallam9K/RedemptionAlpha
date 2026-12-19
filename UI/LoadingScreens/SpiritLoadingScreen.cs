using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.UI.Chat;
using static Redemption.DrawHelper;

namespace Redemption.UI.LoadingScreens
{
    public class SpiritLoadingScreen : LoadingScreen
    {
        private readonly Texture2D PortalTex;

        public SpiritLoadingScreen()
        {
            PortalTex = Request<Texture2D>("Redemption/Textures/SpiritPortalTex", AssetRequestMode.ImmediateLoad).Value;
        }
            
        public override LocalizedColorScaleText Title => null;

        public override void Setup()
        {
            NoStatusText = true;
            ResetAnimation();
        }
        public static double AnimationTimer2 = 0;
        public override void UpdateAnimation()
        {
            AnimationTimer2 += 0.025;
            if (AnimationTimer <= 5)
                AnimationTimer += 0.025;
        }
        private SpriteBatchState state;
        public override void PreDraw(SpriteBatch spriteBatch)
        {
            state = spriteBatch.SaveState();

            spriteBatch.End();

            spriteBatch.Begin(BlendState.Additive, state);
            spriteBatch.Draw(PortalTex, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), null, Color.White * (float)(AnimationTimer / 5) * 0.4f, (float)AnimationTimer2 / 2, new Vector2(PortalTex.Width / 2, PortalTex.Height / 2), 20, 0, 0);
            spriteBatch.Draw(PortalTex, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), null, Color.White * (float)(AnimationTimer / 5) * 0.3f, (float)AnimationTimer2 * 0.75f, new Vector2(PortalTex.Width / 2, PortalTex.Height / 2), 16, 0, 0);
            spriteBatch.Draw(PortalTex, new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), null, Color.White * (float)(AnimationTimer / 5) * 0.2f, (float)AnimationTimer2, new Vector2(PortalTex.Width / 2, PortalTex.Height / 2), 12, 0, 0);

            spriteBatch.End();
            spriteBatch.Begin(BlendState.NonPremultiplied, state);

            string text = Language.GetTextValue("Mods.Redemption.Subworlds.Memory");
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.DeathText.Value, text, new Vector2(Main.screenWidth, Main.screenHeight - 100f + ((float)Math.Sin(AnimationTimer2) * 10f)) / 2f - FontAssets.DeathText.Value.MeasureString(text) / 2f, Color.LightBlue * ((float)AnimationTimer / 5f), 0f, Vector2.Zero, Vector2.One);

            spriteBatch.End();
            spriteBatch.Begin(state);
        }
    }
}