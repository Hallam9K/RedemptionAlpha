using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class DevilsPact_Proj : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[3];
        public float[] oldRot = new float[3];

        public Player Player => Main.player[Projectile.owner];
        public ref float DirectionY => ref Projectile.ai[0];
        public ref float Level => ref Projectile.ai[1];
        public ref float AttackState => ref Projectile.ai[2];

        public int moveDir;
        public Vector2 locked;

        public NPC targetToChase;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;

            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;

            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.hide = true;

            Projectile.penetrate = 3;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 480;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if(Projectile.timeLeft == 480)
            {
                if (Level >= 2)
                {
                    Projectile.penetrate += 3;
                    Projectile.ArmorPenetration += 5;
                }

                moveDir = Player.direction;
                moveDirection = new Vector2(Player.direction, DirectionY);
                rotationDir = moveDirection.X * moveDirection.Y;
            }
            if (Projectile.timeLeft < 400)
            {
                Projectile.frameCounter++;
                if (Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;

                    if (Projectile.frame >= 4)
                        Projectile.frame = 0;
                }
            }
            else
                Projectile.frame = 4;

            if (Projectile.penetrate <= 0 || Projectile.timeLeft <= 2)
            {
                Projectile.timeLeft = 2;
                Projectile.alpha += 15;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            } 

            switch (AttackState)
            {
                case 0:
                    Projectile.rotation += 0.25f * rotationDir;
                    Projectile.velocity.Y += -DirectionY * 0.05f;
                    break;
                case 1:
                    if (Level >= 4 && RedeHelper.ClosestNPC(ref targetToChase, 200, Projectile.Center))
                    {
                        Projectile.Move(targetToChase.Center, 10, 2);
                    }
                    else
                    {
                        if (Level > 0)
                            SlidingAI(); // attached to tile
                        else
                            Projectile.rotation += 0.25f * rotationDir;

                    }
                    break;
                case 2:
                    Projectile.rotation += 0.25f * rotationDir;
                    Projectile.tileCollide = false;
                    Projectile.localAI[1]++;
                    Projectile.Center = nommed.Center + locked; // attached to npc
                    if (Projectile.localAI[1] >= 300 || !nommed.active)
                    {
                        Projectile.Kill();
                    }
                    break;
            }
            Lighting.AddLight(Projectile.Center, 0.2f * 255 / 255, 0.2f * 146 / 255, 0.2f * 245 / 255);

            if (Projectile.timeLeft % 15 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldRot[k] = oldRot[k - 1];
                }
                oldPos[0] = Projectile.Center;
                oldRot[0] = Projectile.rotation;
            }
        }
        #region Tile sliding code from Starlight River
        public Vector2 moveDirection;
        public Vector2 newVelocity = Vector2.Zero;
        public float rotationDir;
        bool collideX = false;
        bool collideY = false;
        public int speedTimer;
        public float Speed => MathHelper.Lerp(2.5f, 6f, speedTimer / 80f);
        public void SlidingAI()
        {
            if (speedTimer < 80) //speed timer to give the speed easing
                speedTimer++;

            if (Projectile.tileCollide)
            {
                moveDirection = new Vector2(moveDir, Projectile.velocity.Y > 0 ? 1 : -1);
                rotationDir = moveDirection.X * moveDirection.Y;
            }
            Projectile.tileCollide = false;

            newVelocity = Collision.noSlopeCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height, true, true);
            if (Math.Abs(newVelocity.X) < 0.5f)
                collideX = true;
            else
                collideX = false;

            if (Math.Abs(newVelocity.Y) < 0.5f)
                collideY = true;
            else
                collideY = false;

            if (Projectile.localAI[1] == 0f)
            {
                Projectile.rotation += (float)(moveDirection.X * moveDirection.Y) * 0.25f;
                if (collideY)
                    Projectile.localAI[0] = 2f;

                if (!collideY && Projectile.localAI[0] == 2f)
                {
                    moveDirection.X = -moveDirection.X;
                    Projectile.localAI[1] = 1f;
                    Projectile.localAI[0] = 1f;
                }

                if (collideX)
                {
                    moveDirection.Y = -moveDirection.Y;
                    Projectile.localAI[1] = 1f;
                }
            }
            else
            {
                Projectile.rotation -= (float)(moveDirection.X * moveDirection.Y) * 0.45f;
                if (collideX)
                    Projectile.localAI[0] = 2f;

                if (!collideX && Projectile.localAI[0] == 2f)
                {
                    moveDirection.Y = -moveDirection.Y;
                    Projectile.localAI[1] = 0f;
                    Projectile.localAI[0] = 1f;
                }

                if (collideY)
                {
                    moveDirection.X = -moveDirection.X;
                    Projectile.localAI[1] = 0f;
                }
            }

            Projectile.velocity = Speed * moveDirection;
            Projectile.velocity = Collision.noSlopeCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height, true, true);

            if (Projectile.timeLeft % 2 == 0)
            {
                if (Projectile.timeLeft % 10 == 0)
                    SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(.5f + (Math.Abs(Projectile.velocity.X) / 10)).WithVolumeScale(.3f), Projectile.Bottom);

                if(speedTimer > 20)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Vector2 pos = Projectile.Center + Projectile.velocity + moveDirection.RotatedBy(MathF.PI / 2f * rotationDir) * Projectile.width / 2f;
                        int d = Dust.NewDust(pos, 2, 2, DustType<DustSpark2>(), -Projectile.velocity.X, -Projectile.velocity.Y, 0, Color.Purple, Scale: 1);
                        if (Projectile.velocity.Y != 0)
                            Main.dust[d].velocity.X *= .5f;
                        else
                            Main.dust[d].velocity.Y *= .5f;
                        Main.dust[d].noGravity = true;
                    }
                }
            }
        }
        #endregion
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (AttackState == 0)
            {
                AttackState = 1;
                if (Level is 0)
                    Projectile.velocity *= 0;
            }
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            if (Level >= 2)
                width = height = 20;
            else
                width = height = 10;
            return true;
        }
        NPC nommed;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (AttackState != 2)
            {
                nommed = target;
                locked = Projectile.Center - target.Center - Projectile.velocity;
                AttackState = 2;
            }
            SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 1f, Volume = 1f }, Projectile.position);
            Vector2 drawPos = (Projectile.Center + target.Center) * 0.5f + Main.rand.NextVector2Square(0, 5);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2, new(236, 79, 226, 0), 242);
        }
        public override void OnKill(int timeLeft)
        {
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            SpriteEffects spriteEffects = rotationDir == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(Color.Purple) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, rect, color.WithAlpha(0) * .7f, oldRot[k], drawOrigin, Projectile.scale, spriteEffects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class DevilsPact_Blaze_Proj : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[4];
        public float[] oldRot = new float[4];

        public Player Player => Main.player[Projectile.owner];
        public ref float DirectionY => ref Projectile.ai[0];
        public ref float Level => ref Projectile.ai[1];
        public ref float AttackState => ref Projectile.ai[2];

        public int moveDir;
        public Vector2 locked;
        public ref float Timer => ref Projectile.localAI[2];
        public NPC targetToChase;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;

            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;

            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.hide = true;

            Projectile.penetrate = 3;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 500;

            SetFlameParticles();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (Projectile.timeLeft == 480)
            {
                if (Level >= 2)
                {
                    Projectile.penetrate += 3;
                    Projectile.ArmorPenetration += 5;
                }

                moveDir = Player.direction;
                moveDirection = new Vector2(Player.direction, DirectionY);
                rotationDir = moveDirection.X * moveDirection.Y;
            }
            if (Projectile.timeLeft < 400)
            {
                Projectile.frameCounter++;
                if (Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;

                    if (Projectile.frame >= 3)
                        Projectile.frame = 0;
                }
            }

            if (Projectile.penetrate <= 0 || Projectile.timeLeft <= 2)
            {
                Projectile.timeLeft = 2;
                Projectile.alpha += 15;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }

            switch (AttackState)
            {
                case 0:
                    Projectile.rotation += 0.25f * rotationDir;
                    Projectile.velocity.Y += -DirectionY * 0.05f;
                    break;
                case 1:
                    if (Level >= 4 && RedeHelper.ClosestNPC(ref targetToChase, 200, Projectile.Center))
                    {
                        Projectile.Move(targetToChase.Center, 10, 2);
                    }
                    else
                    {
                        if (Level > 0)
                            SlidingAI(); // attached to tile
                        else
                            Projectile.rotation += 0.25f * rotationDir;

                    }
                    break;
                case 2:
                    Projectile.rotation += 0.25f * rotationDir;
                    Projectile.tileCollide = false;
                    Projectile.localAI[1]++;
                    Projectile.Center = nommed.Center + locked; // attached to npc
                    if (Projectile.localAI[1] >= 300 || !nommed.active)
                    {
                        Projectile.Kill();
                    }
                    break;
            }
            Lighting.AddLight(Projectile.Center, 0.2f, 0, 0);

            if (Projectile.timeLeft % 5 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldRot[k] = oldRot[k - 1];
                }
                oldPos[0] = Projectile.Center;
                oldRot[0] = Projectile.rotation;
            }

            for (int i = 0; i < _Flame.Length; i++)
            {
                if (_Flame[i].DrawProgress >= 0.5f)
                    _Flame[i].DrawProgress = 0;

                _Flame[i].DrawProgress += 0.01f;
            }
        }
        #region Tile sliding code from Starlight River
        public Vector2 moveDirection;
        public Vector2 newVelocity = Vector2.Zero;
        public float rotationDir;
        bool collideX = false;
        bool collideY = false;
        public int speedTimer;
        public float Speed => MathHelper.Lerp(2.5f, 6f, speedTimer / 80f);
        public void SlidingAI()
        {
            if (speedTimer < 80) //speed timer to give the speed easing
                speedTimer++;

            if (Projectile.tileCollide)
            {
                moveDirection = new Vector2(moveDir, Projectile.velocity.Y > 0 ? 1 : -1);
                rotationDir = moveDirection.X * moveDirection.Y;
            }
            Projectile.tileCollide = false;

            newVelocity = Collision.noSlopeCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height, true, true);
            if (Math.Abs(newVelocity.X) < 0.5f)
                collideX = true;
            else
                collideX = false;

            if (Math.Abs(newVelocity.Y) < 0.5f)
                collideY = true;
            else
                collideY = false;

            if (Projectile.localAI[1] == 0f)
            {
                Projectile.rotation += (float)(moveDirection.X * moveDirection.Y) * 0.25f;
                if (collideY)
                    Projectile.localAI[0] = 2f;

                if (!collideY && Projectile.localAI[0] == 2f)
                {
                    moveDirection.X = -moveDirection.X;
                    Projectile.localAI[1] = 1f;
                    Projectile.localAI[0] = 1f;
                }

                if (collideX)
                {
                    moveDirection.Y = -moveDirection.Y;
                    Projectile.localAI[1] = 1f;
                }
            }
            else
            {
                Projectile.rotation -= (float)(moveDirection.X * moveDirection.Y) * 0.45f;
                if (collideX)
                    Projectile.localAI[0] = 2f;

                if (!collideX && Projectile.localAI[0] == 2f)
                {
                    moveDirection.Y = -moveDirection.Y;
                    Projectile.localAI[1] = 0f;
                    Projectile.localAI[0] = 1f;
                }

                if (collideY)
                {
                    moveDirection.X = -moveDirection.X;
                    Projectile.localAI[1] = 0f;
                }
            }

            Projectile.velocity = Speed * moveDirection;
            Projectile.velocity = Collision.noSlopeCollision(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height, true, true);

            if (Projectile.timeLeft % 2 == 0)
            {
                if (Projectile.timeLeft % 10 == 0)
                    SoundEngine.PlaySound(SoundID.Item22.WithPitchOffset(.5f + (Math.Abs(Projectile.velocity.X) / 10)).WithVolumeScale(.3f), Projectile.Bottom);

                if (speedTimer > 20 && Projectile.alpha < 150)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 pos = Projectile.Center + Projectile.velocity * (1 + i) + moveDirection.RotatedBy(MathF.PI / 2f * rotationDir) * Projectile.width / 2f;
                        Vector2 vel = Projectile.velocity;
                        Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Yellow, Color.Red);
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, -Projectile.velocity.RotateRandom(0.2f), new(0.55f, 0.1f), c, 24, 0.99f);
                    }
                }
            }
        }
        #endregion
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (AttackState == 0)
            {
                AttackState = 1;
                if (Level is 0)
                    Projectile.velocity *= 0;
            }
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            if (Level >= 2)
                width = height = 20;
            else
                width = height = 10;
            return true;
        }
        NPC nommed;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (AttackState != 2)
            {
                nommed = target;
                locked = Projectile.Center - target.Center - Projectile.velocity;
                AttackState = 2;
            }
            SoundEngine.PlaySound(SoundID.Item45 with { Volume = 1f }, Projectile.position);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.1f) + RedeHelper.Spread(1, 5);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2, new(236, 226, 79, 0), DustID.Flare);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            SpriteEffects spriteEffects = rotationDir == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(Color.Red) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, rect, color.WithAlpha(0) * .7f, oldRot[k], drawOrigin, Projectile.scale * 1.3f, spriteEffects, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale * 1.3f, spriteEffects, 0);
        
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            for (int k = 0; k < _Flame.Length; k++)
            {
                Vector2 dir = RedeHelper.PolarVector(15, k / (float)_Flame.Length * 6.28f + Projectile.rotation);
                float rot = dir.ToRotation() + MathF.PI * 3 / 4f;
                DrawFlame(_Flame[k].DrawProgress, dir, rot, 1);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        Vector2 noiseOffset;
        private void DrawFlame(float progress, Vector2 offset, float rotation, float opacity = 1)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/Flame").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2f;
            Color color = BaseUtility.MultiLerpColor(EaseFunction.EaseQuarticOut.Ease(progress), Color.Yellow, Color.OrangeRed);
            float scale = 0.05f + 0.01f * EaseFunction.EaseQuadOut.Ease(progress);

            Effect effect = Request<Effect>("Redemption/Effects/Flame").Value;
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/crispyNoise").Value;

            effect.Parameters["uImageSize0"].SetValue(texture.Size());
            effect.Parameters["uSourceRect"].SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["noiseIntensity"].SetValue(0.5f);
            effect.Parameters["noiseOffset"].SetValue(noiseOffset);
            effect.Parameters["progress"].SetValue(progress);
            effect.Parameters["fadeoutFactor"].SetValue(20);
            effect.Parameters["opacityFactor"].SetValue(0);
            effect.Parameters["visibleRatio"].SetValue(1);

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] + offset;
                Main.spriteBatch.Draw(texture, drawPos - Main.screenPosition, rect, Projectile.GetAlpha(color) * opacity * ((oldPos.Length - k) / (float)oldPos.Length), rotation, drawOrigin, scale, 0, 0f);
            }
            Main.spriteBatch.Draw(texture, Projectile.Center + offset - Main.screenPosition, rect, Projectile.GetAlpha(color) * opacity, rotation, drawOrigin, scale, 0, 0f);

        }
        public struct Flame
        {
            public Vector2 NoiseOffset;
            public float DrawProgress;
        }
        public Flame[] _Flame;
        private void SetFlameParticles()
        {
            _Flame = new Flame[10];
            for (int i = 0; i < _Flame.Length; i++)
            {
                _Flame[i].NoiseOffset = new(Main.rand.NextFloat(0.25f, 0.75f), Main.rand.NextFloat(0.25f, 0.75f));
                _Flame[i].DrawProgress = Main.rand.NextFloat();
            }
        }
    }
}