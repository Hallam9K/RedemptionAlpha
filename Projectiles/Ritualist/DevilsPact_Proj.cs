using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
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
}