using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Globals.Hooks
{
    public class ShadowForestBG : HookGroup
    {
        public override void Load()
        {
            if (Main.dedServ)
                return;

            On_Main.DrawBackgroundBlackFill += DrawShadowBackground;
            On_Lighting.AddLight_int_int_float_float_float += DisableLight;
        }

        public override void Unload()
        {
            if (Main.dedServ)
                return;

            On_Main.DrawBackgroundBlackFill -= DrawShadowBackground;
            On_Lighting.AddLight_int_int_float_float_float -= DisableLight;
        }

        private void DisableLight(On_Lighting.orig_AddLight_int_int_float_float_float orig, int i, int j, float r, float g, float b)
        {
            if (!Redemption.Instance.IsModLoading && !Main.gameMenu && Main.BackgroundEnabled && Main.LocalPlayer != null && Main.LocalPlayer.RedemptionSubworld().inShadowForestLighting)
                return;

            orig(i, j, r, g, b);
        }
        private void DrawShadowBackground(On_Main.orig_DrawBackgroundBlackFill orig, Main self)
        {
            orig(self);

            if (Main.gameMenu || Main.dedServ)
                return;

            Player Player = Main.LocalPlayer;

            if (Player != null && Player.RedemptionSubworld().inShadowForest)
            {
                Vector2 basepoint = (SoullessArea.ShadowForestArea != default) ? SoullessArea.ShadowForestArea.TopLeft() + new Vector2(-2000, 0) : Vector2.Zero;

                Color color = RedeConfigClient.Instance.DarkenShadowForestBG ? Color.Gray : Color.LightGray;

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(default, default, SamplerState.PointClamp, default, RasterizerState.CullNone, default, Main.GameViewMatrix.TransformationMatrix);

                Main.spriteBatch.Draw(TextureAssets.BlackTile.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), color);

                for (int k = 4; k >= 0; k--)
                {
                    int off = 140 + (340 - k * 110);
                    if (k == 0)
                        off -= 100;
                    if (k == 1)
                        off -= 25;
                    if (k == 2)
                        off -= 100;
                    if (k == 3)
                        off += 150;

                    DrawLayer(basepoint + (k != 2 && k != 4 ? new Vector2(0, 600) : Vector2.Zero), Request<Texture2D>("Redemption/Backgrounds/ShadowForest" + k).Value, k + 1, Vector2.UnitY * off, color, false);
                }

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(default, default, SamplerState.PointClamp, default, RasterizerState.CullNone, default, Main.GameViewMatrix.TransformationMatrix);
            }
        }
        private static void DrawLayer(Vector2 basepoint, Texture2D texture, float parallax, Vector2 off = default, Color color = default, bool flip = false)
        {
            for (int k = 0; k <= 4; k++)
            {
                float x = basepoint.X + off.X + k * 640 * 4 + GetParallaxOffset(basepoint.X, parallax * 0.1f) - (int)Main.screenPosition.X;
                float y = basepoint.Y + off.Y - (int)Main.screenPosition.Y + GetParallaxOffsetY(basepoint.Y + SoullessArea.ShadowForestArea.Height / 2, parallax * 0.04f);

                if (x > -(texture.Width * 2.5f) && x < Main.screenWidth - 30)
                    Main.spriteBatch.Draw(texture, new Vector2(x, y), null, color, 0f, Vector2.Zero, 2.5f, flip ? SpriteEffects.FlipVertically : 0, 0);
            }
        }

        private static int GetParallaxOffset(float startpoint, float factor)
        {
            float vanillaParallax = 1 - (Main.caveParallax - 0.8f) / 0.2f;
            return (int)((Main.screenPosition.X + Main.screenWidth / 2 - startpoint) * factor * vanillaParallax);
        }

        private static int GetParallaxOffsetY(float startpoint, float factor)
        {
            return (int)((Main.screenPosition.Y + Main.screenHeight / 2 - startpoint) * factor);
        }
    }
    public class BlankBG : ModUndergroundBackgroundStyle
    {
        public override void FillTextureArray(int[] textureSlots)
        {
            for (int k = 0; k < textureSlots.Length; k++)
                textureSlots[k] = BackgroundTextureLoader.GetBackgroundSlot("Redemption/Backgrounds/Blank");
        }
    }
}