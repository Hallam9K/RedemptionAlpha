using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Textures;
using System;
using Terraria;

namespace Redemption.Particles
{
    public class FlameParticle : Particle
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public int MaxTime;

        public Vector2 noiseOffset;

        public float progress;

        public float ReverseScalePower;

        public float VelocityChange;

        public float StartRatio;

        public float EndRatio;

        public int Afterimage;

        public Vector2[] oldPos;
        public FlameParticle(int maxTime = 30, float reverseScalePower = 0.2f, float velocityChange = 0.91f, float startRatio = 1, float endRatio = 0, int afterimage = 0)
        {
            MaxTime = maxTime;
            ReverseScalePower = reverseScalePower;
            VelocityChange = velocityChange;
            StartRatio = startRatio;
            EndRatio = endRatio;
            Afterimage = afterimage;
            oldPos = new Vector2[Afterimage + 1];
        }
        public override void Spawn()
        {
            TimeLeft = MaxTime;
            Rotation = Velocity.ToRotation() + MathHelper.ToRadians(135);
            noiseOffset = new(Main.rand.NextFloat(0.25f, 0.75f), Main.rand.NextFloat(0.25f, 0.75f));
        }
        public override void Update()
        {
            progress = 1 - (float)TimeLeft / MaxTime;
            Velocity *= VelocityChange;

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Position;
        }
        public override void Draw(SpriteBatch spriteBatch, Vector2 location)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Flame").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            Color color = BaseUtility.MultiLerpColor(EaseFunction.EaseQuarticOut.Ease(progress), Color.Lerp(Color.White, Color, 0.25f), Color);
            float scale = Scale * (0.5f + 2 * MathF.Pow(progress, ReverseScalePower));

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            Effect effect = Request<Effect>("Redemption/Effects/Flame").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/crispyNoise").Value;

            effect.Parameters["uImageSize0"]?.SetValue(texture.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["noiseIntensity"]?.SetValue(0.5f);
            effect.Parameters["noiseOffset"]?.SetValue(noiseOffset);
            effect.Parameters["progress"]?.SetValue(progress);
            effect.Parameters["fadeoutFactor"]?.SetValue(20);
            effect.Parameters["opacityFactor"]?.SetValue(0.25f);
            effect.Parameters["visibleRatio"]?.SetValue(MathHelper.Clamp(BaseUtility.MultiLerp(progress, StartRatio, EndRatio), 0, 1));

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            for (int i = 0; i < oldPos.Length; i++)
                spriteBatch.Draw(texture, oldPos[i] - Main.screenPosition, rect, color, Rotation, drawOrigin, scale, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class FlameParticle2 : FlameParticle
    {
        public FlameParticle2(int maxTime = 30, float reverseScalePower = 0.2f, float velocityChange = 0.91f, float startRatio = 1, float endRatio = 0, int afterimage = 0)
        {
            MaxTime = maxTime;
            ReverseScalePower = reverseScalePower;
            VelocityChange = velocityChange;
            StartRatio = startRatio;
            EndRatio = endRatio;
            Afterimage = afterimage;
        }
        public override void Draw(SpriteBatch spriteBatch, Vector2 location)
        {
            DrawLight(spriteBatch, location);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Flame").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            Color color = BaseUtility.MultiLerpColor(EaseFunction.EaseQuarticOut.Ease(progress), Color.Lerp(Color.White, Color, 0.25f), Color);
            float scale = Scale * (0.5f + 2 * MathF.Pow(progress, ReverseScalePower));

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            Effect effect = Request<Effect>("Redemption/Effects/Flame").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/crispyNoise").Value;

            effect.Parameters["uImageSize0"]?.SetValue(texture.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["noiseIntensity"]?.SetValue(0.5f);
            effect.Parameters["noiseOffset"]?.SetValue(noiseOffset);
            effect.Parameters["progress"]?.SetValue(progress);
            effect.Parameters["fadeoutFactor"]?.SetValue(20);
            effect.Parameters["opacityFactor"]?.SetValue(0.25f);
            effect.Parameters["visibleRatio"]?.SetValue(MathHelper.Clamp(BaseUtility.MultiLerp(progress, StartRatio, EndRatio), 0, 1));

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            spriteBatch.Draw(texture, location, rect, color, Rotation, drawOrigin, scale, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        private void DrawLight(SpriteBatch spriteBatch, Vector2 location)
        {
            Texture2D texture = CommonTextures.SoftGlow.Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            float opacity = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(progress), 1, 0, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            spriteBatch.Draw(texture, location, rect, Color * opacity * .75f, Rotation, drawOrigin, 20 * Scale, 0, 0f);
            spriteBatch.Draw(texture, location, rect, Color * opacity * .25f, Rotation, drawOrigin, 40 * Scale, 0, 0f);
        }
    }
    public class FlameParticle3 : FlameParticle
    {
        private Entity entity;
        private bool entityActive;
        private int entityID;
        private Vector2 positionVector;
        public FlameParticle3(Entity e, int maxTime = 30, float reverseScalePower = 0.2f, float velocityChange = 0, float startRatio = 1, float endRatio = 0, int afterimage= 0)
        {
            MaxTime = maxTime;
            ReverseScalePower = reverseScalePower;
            StartRatio = startRatio;
            EndRatio = endRatio;
            VelocityChange = velocityChange;

            entity = e;
            entityID = e.whoAmI;
            entityActive = true;

            Afterimage = afterimage;
            oldPos = new Vector2[Afterimage + 1];
        }
        public override void Spawn()
        {
            TimeLeft = MaxTime;
            Rotation = Velocity.ToRotation() + MathHelper.ToRadians(135);
            noiseOffset = new(Main.rand.NextFloat(0.25f, 0.75f), Main.rand.NextFloat(0.25f, 0.75f));
            positionVector = Position - entity.Center;
            oldPos[0] = positionVector;
        }
        public override void Update()
        {
            progress = 1 - (float)TimeLeft / MaxTime;
            Velocity *= VelocityChange;

            //attempt to prevent the particle following wrong entity (it still occasionally happens...)
            if (entityActive && entity.active && entity.whoAmI == entityID)
                entityActive = true;
            else
                entityActive = false;

            if (entityActive)
            {
                Vector2 vel = entity.position - entity.oldPosition;
                positionVector += Velocity;
                Position = entity.Center + positionVector + vel;

                for (int k = oldPos.Length - 1; k > 0; k--)
                    oldPos[k] = oldPos[k - 1];
                oldPos[0] = positionVector + vel;
            }
        }
        public override void Draw(SpriteBatch spriteBatch, Vector2 location)
        {
            DrawLight(spriteBatch);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Flame").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            Color color = BaseUtility.MultiLerpColor(EaseFunction.EaseQuarticOut.Ease(progress), Color.Lerp(Color.White, Color, 0.25f), Color);
            float scale = Scale * (0.5f + 2 * MathF.Pow(progress, ReverseScalePower));

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);

            Effect effect = Request<Effect>("Redemption/Effects/Flame").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/crispyNoise").Value;

            effect.Parameters["uImageSize0"]?.SetValue(texture.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["noiseIntensity"]?.SetValue(0.5f);
            effect.Parameters["noiseOffset"]?.SetValue(noiseOffset);
            effect.Parameters["progress"]?.SetValue(progress);
            effect.Parameters["fadeoutFactor"]?.SetValue(20);
            effect.Parameters["opacityFactor"]?.SetValue(0.25f);
            effect.Parameters["visibleRatio"]?.SetValue(MathHelper.Clamp(BaseUtility.MultiLerp(progress, StartRatio, EndRatio), 0, 1));

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 pos = entityActive ? entity.Center + oldPos[i] : Position;
                spriteBatch.Draw(texture, pos - Main.screenPosition, rect, color * ((oldPos.Length - i) / (float)oldPos.Length), Rotation, drawOrigin, scale, 0, 0f);
                spriteBatch.Draw(texture, pos - Main.screenPosition, rect, color * ((oldPos.Length - i) / (float)oldPos.Length), Rotation, drawOrigin, scale, 0, 0f);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        private void DrawLight(SpriteBatch spriteBatch)
        {
            Texture2D texture = CommonTextures.SoftGlow.Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            float opacity = BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(progress), 1, 0, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int i = 0; i < oldPos.Length; i++)
            {
                Vector2 pos = entityActive ? entity.Center + oldPos[i] : Position;
                spriteBatch.Draw(texture, pos - Main.screenPosition, rect, Color * opacity * .75f * ((oldPos.Length - i) / (float)oldPos.Length), Rotation, drawOrigin, 20 * Scale, 0, 0f);
                spriteBatch.Draw(texture, pos - Main.screenPosition, rect, Color * opacity * .25f * ((oldPos.Length - i) / (float)oldPos.Length), Rotation, drawOrigin, 40 * Scale, 0, 0f);
            }
        }
    }

}
