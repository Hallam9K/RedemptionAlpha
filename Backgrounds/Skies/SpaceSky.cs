using Microsoft.Xna.Framework.Graphics;
using Redemption.WorldGeneration.Space;
using SubworldLibrary;
using System;
using Terraria;
using Terraria.Graphics.Effects;

namespace Redemption.Backgrounds.Skies
{
    public class SpaceSky : CustomSky
    {
        public bool Active;
        public float Intensity;
        public override void Update(GameTime gameTime)
        {
            if (Active)
            {
                Intensity = Math.Min(1f, 0.01f + Intensity);
            }
            else
            {
                Intensity = Math.Max(0f, Intensity - 0.01f);
            }
        }
        public override Color OnTileColor(Color inColor)
        {
            Vector4 value = inColor.ToVector4();
            return new Color(Vector4.Lerp(value, Vector4.One, Intensity * 0.5f));
        }
        private float sunAlpha = 0;
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (SubworldSystem.IsActive<SpaceSub>())
            {
                Main.sunModY = 300;
                Main.moonModY = 300;
                if (maxDepth >= 3E+38f && minDepth < 3E+38f)
                {
                    if (!Main.dayTime)
                        sunAlpha = 0;
                    if (Main.dayTime)
                    {
                        if (sunAlpha < 1f)
                            sunAlpha += 0.05f;
                        else if (sunAlpha > 1f)
                            sunAlpha = 1f;

                        Texture2D sunTexture = Request<Texture2D>("Redemption/Textures/Sun3").Value;
                        Texture2D sun2Texture = Request<Texture2D>("Redemption/Textures/Sun2").Value;
                        Texture2D sunFlareTexture = Request<Texture2D>("Redemption/Textures/BigFlare").Value;

                        double duration = 54000;

                        double bgTop = -(Main.LocalPlayer.Center.Y - Main.screenHeight / 2) / (Main.worldSurface * 16.0 - 600.0) * 200.0;

                        int timeX = (int)(Main.time / duration * (Main.screenWidth + sunTexture.Width * 2)) - sunTexture.Width;
                        double timeY = Main.time < duration / 2 ? //Gets the Y axis for the angle depending on the time
                            Math.Pow((Main.time / duration - 0.5) * 2.0, 2.0) : //AM
                            Math.Pow(1.0 - Main.time / duration * 2.0, 2.0); //PM

                        float Rotation = (float)(Main.time / duration) * 2f - 7.3f;
                        float Scale = (float)(1.2 - timeY * 0.4);
                        float flareOpacity = (float)MathHelper.Lerp(1f, .0001f, (float)timeY);

                        Color color = Color.White;
                        int angle = (int)(bgTop + timeY * 250.0 + 180.0);

                        Vector2 Position = new(timeX, angle + Main.sunModY);

                        spriteBatch.Draw(sunTexture, Position, new Rectangle?(new Rectangle(0, 0, sunTexture.Width, sunTexture.Height)), color * sunAlpha, Rotation, new Vector2(sunTexture.Width / 2, sunTexture.Height / 2), Scale + 0.5f, SpriteEffects.None, 0f);
                        spriteBatch.Draw(sun2Texture, Position + new Vector2(60, 10), new Rectangle?(new Rectangle(0, 0, sunTexture.Width, sunTexture.Height)), color * sunAlpha, Rotation, new Vector2(sunTexture.Width / 2, sunTexture.Height / 2), Scale - 0.25f, SpriteEffects.None, 0f);

                        spriteBatch.Draw(sunFlareTexture, Position, new Rectangle?(new Rectangle(0, 0, sunFlareTexture.Width, sunFlareTexture.Height)), new Color(255, 189, 145, 0) * sunAlpha * flareOpacity, 0, new Vector2(sunFlareTexture.Width / 2, sunFlareTexture.Height / 2), Scale + 0.5f, SpriteEffects.None, 0f);

                    }
                }
            }
        }
        public override float GetCloudAlpha()
        {
            return 1f - Intensity;
        }
        public override void Activate(Vector2 position, params object[] args)
        {
            Intensity = 0.002f;
            Active = true;
        }
        public override void Deactivate(params object[] args)
        {
            Active = false;
        }
        public override void Reset()
        {
            Active = false;
        }
        public override bool IsActive()
        {
            return Active || Intensity > 0.001f;
        }
    }
}