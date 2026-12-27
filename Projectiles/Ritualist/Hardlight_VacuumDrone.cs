using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class Hardlight_VacuumDrone : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 800;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }

            if (Projectile.soundDelay == 0)
            {
                SoundEngine.PlaySound(SoundID.Item24 with { Volume = 1f }, Projectile.position);
                Projectile.soundDelay = 10;
            }

            Player player = Main.player[Projectile.owner];
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            if (Projectile.timeLeft > 120)
            {
                if (Projectile.OwnedLocally)
                {
                    NPC npc = null;
                    if (RedeHelper.ClosestNPC(ref npc, 400, Projectile.Center, true))
                        Projectile.Move(npc.Center, 14, 20);
                    else
                        Projectile.Move(Main.MouseWorld, 14, 20);

                    if (Projectile.localAI[1]++ >= 60 && Projectile.localAI[1] <= 720)
                    {
                        if (++mouthFrameCounter >= 10)
                        {
                            mouthFrameCounter = 0;
                            if (++mouthFrame >= 4)
                                mouthFrame = 3;
                        }
                        if (++Projectile.ai[1] >= 30)
                        {
                            SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -1f }, Projectile.Center);
                            succAmount = 1;
                            for (int n = 0; n < Main.maxNPCs; n++)
                            {
                                NPC target = Main.npc[n];
                                if (!target.active || !target.CanBeChasedBy() || target.type == NPCID.TargetDummy)
                                    continue;

                                if (!MiscHelper.CheckCircularCollision(Projectile.Center, 160, target.Hitbox))
                                    continue;

                                int steps = (int)Projectile.Distance(player.Center) / 8;
                                for (int i = 0; i < steps; i++)
                                {
                                    RedeParticleManager.CreateSpiritParticle(Vector2.Lerp(Projectile.Center, target.Center, (float)i / steps), Vector2.Zero, .6f, Main.rand.Next(20, 30));
                                }
                                SoundEngine.PlaySound(SoundID.Grab with { Volume = .5f, Pitch = -.2f }, player.position);
                                RitualistPlayer.SpawnRitSpirit(Mod, target, Main.LocalPlayer, 3f);
                            }
                            Projectile.ai[1] = 0;
                        }
                    }
                    else if (Projectile.localAI[1] > 720)
                        Projectile.timeLeft = 120;
                }
            }
            else
            {
                Projectile.velocity.Y -= 0.4f;
                Projectile.velocity.X *= 0.9f;
            }
            succAmount -= .08f;
            succAmount = MathHelper.Max(succAmount, 0);
            if (circleTimer-- < 0)
                circleTimer = 60;
        }
        private int mouthFrame;
        private int mouthFrameCounter;
        private float succAmount;
        private float circleTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D mouth = Request<Texture2D>(Texture + "_Mouth").Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(mouth, position, mouth.Frame(1, 4, 0, mouthFrame), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D circle = Request<Texture2D>("Redemption/Textures/RadialTelegraph3").Value;
            float scale;
            float opacity;

            if (circleTimer <= 30)
            {
                scale = circleTimer / 32;
                opacity = 1f;
            }
            else if (circleTimer < 60)
            {
                opacity = 1f - (circleTimer - 30) / 30;
                scale = 0.9375f + (circleTimer - 30) / 320;
            }
            else scale = opacity = 0f;

            Main.EntitySpriteDraw(circle, position, null, Color.LightCyan * .5f, Projectile.rotation - MathHelper.PiOver2, circle.Size() / 2, 0.36f * 2, 0, 0);
            Main.EntitySpriteDraw(circle, position, null, Color.LightCyan * .5f * opacity, Projectile.rotation - MathHelper.PiOver2, circle.Size() / 2, 0.37f * scale * 2, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            if (succAmount > 0)
            {
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
                Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
                Main.EntitySpriteDraw(glow, position, null, Color.White with { A = 0 } * (1 - succAmount) * .5f, 0, glow.Size() / 2, Projectile.scale * succAmount * 2, 0, 0);
                Main.EntitySpriteDraw(shockwave, position, null, Color.White with { A = 0 } * (1 - succAmount) * .3f, 0, shockwave.Size() / 2, Projectile.scale * succAmount * .6f, 0, 0);
            }
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 15; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Frost, 0f, 0f, 100, default, 2f);
                Main.dust[dustIndex].velocity *= 4.4f;
            }
        }
    }
}
