using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.Globals;
using System;
using Terraria;

namespace Redemption.Particles
{
    public class MistParticle : Particle
    {
        public int MaxTime;

        private float noiseOffset;

        private float progress;

        private float ReverseScalePower;

        private float VelocityChange;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public MistParticle(int maxTime = 30, float reverseScalePower = 0.2f, float velocityChange = 0.91f)
        {
            MaxTime = maxTime;
            ReverseScalePower = reverseScalePower;
            VelocityChange = velocityChange;
        }
        public override void Spawn()
        {
            TimeLeft = MaxTime;
            noiseOffset = Main.rand.NextFloat(0.25f, 0.75f);
        }
        public override void Update()
        {
            progress = Utils.GetLerpValue(MaxTime, 0, TimeLeft, true);
            Velocity *= VelocityChange;
            Rotation = Velocity.ToRotation();
        }
        public override void Draw(SpriteBatch spriteBatch, Vector2 location)
        {
            //Texture2D texture = Request<Texture2D>("Redemption/Textures/Flame").Value;
            //Texture2D texture = Request<Texture2D>("Redemption/Textures/TransitionTex").Value;
            Texture2D texture = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            Color color = Color * (1 - MathF.Pow(progress, ReverseScalePower));
            float scale = Scale;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            Effect effect = Request<Effect>("Redemption/Effects/Mist").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/crispyNoise").Value;

            effect.Parameters["uImageSize0"]?.SetValue(texture.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["noiseIntensity"]?.SetValue(0.25f);
            effect.Parameters["noiseOffset"]?.SetValue(new Vector2(noiseOffset));
            effect.Parameters["progress"]?.SetValue(progress);
            effect.Parameters["fadeoutFactor"]?.SetValue(20);

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            spriteBatch.Draw(texture, location, rect, color, Rotation, drawOrigin, scale, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}

