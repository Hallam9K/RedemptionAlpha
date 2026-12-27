using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Usable;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.OmegaOverseer
{
    public class OmegaJellyfishDrone : ModProjectile
    {
        // Code ported from 1.3 MoR, by OS (the coder)

        public float speed;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjThunder[Type] = true;
        }
        public static void LookAt(Vector2 lookTarget, Entity c, int lookType = 0, float rotAddon = 0f, float rotAmount = 0.1f, bool flipSpriteDir = false)
        {
            int spriteDirection = c is NPC nPC ? nPC.spriteDirection : c is Projectile projectile ? projectile.spriteDirection : 0;
            float rotation = c is NPC nPC1 ? nPC1.rotation : c is Projectile projectile1 ? projectile1.rotation : 0f;
            LookAt(lookTarget, c.Center, ref rotation, ref spriteDirection, lookType, rotAddon, rotAmount, flipSpriteDir);
            if (c is NPC nPC2)
            {
                nPC2.spriteDirection = spriteDirection;
                nPC2.rotation = rotation;
            }
            else
            if (c is Projectile projectile2)
            {
                projectile2.spriteDirection = spriteDirection;
                projectile2.rotation = rotation;
            }
        }
        public static void LookAt(Vector2 lookTarget, Vector2 center, ref float rotation, ref int spriteDirection, int lookType = 0, float rotAddon = 0f, float rotAmount = 0.075f, bool flipSpriteDir = false)
        {
            if (lookType == 0)
            {
                if (lookTarget.X > center.X) { spriteDirection = -1; } else { spriteDirection = 1; }
                if (flipSpriteDir) { spriteDirection *= -1; }
                float rotX = lookTarget.X - center.X;
                float rotY = lookTarget.Y - center.Y;
                rotation = -((float)Math.Atan2(rotX, rotY) - 1.57f + rotAddon);
                if (spriteDirection == 1) { rotation -= (float)Math.PI; }
            }
            else
            if (lookType == 1)
            {
                if (lookTarget.X > center.X) { spriteDirection = -1; } else { spriteDirection = 1; }
                if (flipSpriteDir) { spriteDirection *= -1; }
            }
            else
            if (lookType == 2)
            {
                float rotX = lookTarget.X - center.X;
                float rotY = lookTarget.Y - center.Y;
                rotation = -((float)Math.Atan2(rotX, rotY) - 1.57f + rotAddon);
            }
            else
            if (lookType == 3 || lookType == 4)
            {
                int oldDirection = spriteDirection;
                if (lookType == 3 && lookTarget.X > center.X) { spriteDirection = -1; } else { spriteDirection = 1; }
                if (lookType == 3 && flipSpriteDir) { spriteDirection *= -1; }
                if (oldDirection != spriteDirection)
                {
                    rotation += (float)Math.PI * spriteDirection;
                }
                float pi2 = (float)Math.PI * 2f;
                float rotX = lookTarget.X - center.X;
                float rotY = lookTarget.Y - center.Y;
                float rot = (float)Math.Atan2(rotY, rotX) + rotAddon;
                if (spriteDirection == 1) { rot += (float)Math.PI; }
                if (rot > pi2) { rot -= pi2; } else if (rot < 0) { rot += pi2; }
                if (rotation > pi2) { rotation -= pi2; } else if (rotation < 0) { rotation += pi2; }
                if (rotation < rot)
                {
                    if ((double)(rot - rotation) > (float)Math.PI) { rotation -= rotAmount; } else { rotation += rotAmount; }
                }
                else
                if (rotation > rot)
                {
                    if ((double)(rotation - rot) > (float)Math.PI) { rotation += rotAmount; } else { rotation -= rotAmount; }
                }
                if (rotation > rot - rotAmount && rotation < rot + rotAmount) { rotation = rot; }
            }
        }
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.timeLeft = 18000;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public bool iLoveRedemption;
        public float distance = 1000;
        public float speed1 = 2;
        public int projecc;

        public bool detect;
        public float absorb;

        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Player player = Main.player[Projectile.owner];
            if (Projectile.ai[1] == 0)
            {
                projecc = 0;
                speed1 = 4;
                Projectile.ai[0] += 0.08f;
                Projectile.rotation -= Projectile.rotation / 20f;
                Projectile.velocity.Y += (float)Math.Sin(Projectile.ai[0]) / 10;
                Move(new Vector2(30, -30), player.Center, 20, speed1);
            }
            if (Vector2.Distance(Projectile.Center, player.Center) > 300)
            {
                Projectile.ai[1] = 1;
            }
            else if (!iLoveRedemption && projecc % 2 == 0 && projecc != 0)
            {
                Projectile.ai[1] = 0;
            }
            if (iLoveRedemption && Projectile.ai[1] == 1)
            {
                speed1 = 1;
                Projectile.velocity *= 0.982f;
                if (Magnitude(Projectile.velocity) < 5)
                {
                    projecc++;
                    iLoveRedemption = false;
                }
            }
            if (!iLoveRedemption && Projectile.ai[1] == 1)
            {
                LookAt(Projectile.Center + Projectile.velocity, Projectile, 4, -(float)Math.PI / 2);
                speed1 += 0.9f;
                Move(new Vector2(30, -30), player.Center, 30, speed1);
                if (speed1 >= 26 + (Vector2.Distance(Projectile.Center, player.Center) / 50))
                {
                    projecc++;
                    iLoveRedemption = true;
                }
            }
            if (Vector2.Distance(Projectile.Center, player.Center) > 2000)
            {
                Projectile.position = player.Center + new Vector2(30, 30);
                Projectile.alpha = 255;
            }
            else
            {
                Projectile.alpha -= 5;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }

            detect = false;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item spirit = Main.item[i];
                if (!spirit.active || spirit.ModItem is not RitSpirit)
                    continue;

                if (Projectile.DistanceSQ(spirit.Center) < 600 * 600)
                {
                    Projectile.Move(spirit.Center, 20, 30);
                    detect = true;
                }

                if (Projectile.DistanceSQ(spirit.Center) < 300 * 300 && absorb < 50)
                {
                    if (succAmount <= 0)
                        succAmount = 1;

                    SoundEngine.PlaySound(SoundID.Grab, player.position);

                    player.GetModPlayer<RitualistPlayer>().SpiritGauge += 100 * spirit.scale;

                    if (player.GetModPlayer<RitualistPlayer>().spiritualRemedy)
                        player.Heal(1);

                    absorb += spirit.scale;
                    spirit.active = false;
                }
            }

            if (absorb > 0)
            {
                if (Projectile.alpha < 255 && Projectile.localAI[0] % 3 == 0)
                {
                    int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Firework_Red, 0, 0, 0, default, 1f);
                    Main.dust[dust].noGravity = true;
                }

                if (++Projectile.localAI[0] % 10 == 0 && Projectile.OwnedLocally)
                {
                    foreach (NPC npc in Main.ActiveNPCs)
                    {
                        if (npc.friendly || !npc.CanBeChasedBy())
                            continue;

                        if (npc.DistanceSQ(Projectile.Center) > 300 * 300)
                            continue;

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Zap2 with { Volume = .5f }, Projectile.position);

                        Vector2 pos = Projectile.Center;
                        Vector2 vel = pos.DirectionTo(npc.Center);
                        ParticleSystem.NewParticle(pos, vel * (pos - npc.Center).Length(), new ElectricParticle(40, 60, 1), Color.IndianRed.WithAlpha(0), 1);
                        ParticleSystem.NewParticle(pos, vel * (pos - npc.Center).Length(), new ElectricParticle(20, 80, 1), Color.IndianRed.WithAlpha(0), 1);

                        int hitDirection = npc.RightOfDir(Projectile);
                        BaseAI.DamageNPC(npc, 40 * (player.GetModPlayer<RitualistPlayer>().SpiritLevel + 1), Projectile.knockBack, hitDirection, Projectile, crit: Projectile.HeldItemCrit());

                        if (absorb-- < 0)
                        {
                            absorb = 0;
                            break;
                        }
                    }
                }
            }

            succAmount -= .08f;
            succAmount = MathHelper.Max(succAmount, 0);
            if (circleTimer-- < 0)
                circleTimer = 60;

            RitualistPlayer modPlayer = player.GetModPlayer<RitualistPlayer>();
            if (player.dead || !modPlayer.omegaOverseerBonus)
                Projectile.Kill();
            if (modPlayer.omegaOverseerBonus)
                Projectile.timeLeft = 2;

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }

        public void Move(Vector2 offset, Vector2 moveTo1, float resistance, float speed2)
        {
            speed = speed2;
            Vector2 moveTo = moveTo1 + offset; // Gets the point that the npc will be moving to.
            Vector2 move = moveTo - Projectile.Center;
            float magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }
            float turnResistance = resistance; // The larget the number the slower the npc will turn.
            move = (Projectile.velocity * turnResistance + move) / (turnResistance + 1f);
            magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }
            Projectile.velocity = move;
        }
        private static float Magnitude(Vector2 mag)
        {
            return (float)Math.Sqrt(mag.X * mag.X + mag.Y * mag.Y);
        }
        public override bool MinionContactDamage()
        {
            return false;
        }
        private float succAmount;
        private float circleTimer;
        Asset<Texture2D> glowTex;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glowTex ??= Request<Texture2D>(Texture + "_Glow");
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture.Value, position, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glowTex.Value, position, rect, Projectile.GetAlpha(RedeColor.RedPulse), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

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

            Main.EntitySpriteDraw(circle, position, null, Color.IndianRed * .2f, Projectile.rotation - MathHelper.PiOver2, circle.Size() / 2, 0.36f * 4f, 0, 0);
            Main.EntitySpriteDraw(circle, position, null, Color.IndianRed * .2f * opacity, Projectile.rotation - MathHelper.PiOver2, circle.Size() / 2, 0.37f * scale * 4f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            if (succAmount > 0)
            {
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
                Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
                Main.EntitySpriteDraw(glow, position, null, Color.Red with { A = 0 } * (1 - succAmount) * .5f, 0, glow.Size() / 2, Projectile.scale * succAmount * 4f, 0, 0);
                Main.EntitySpriteDraw(shockwave, position, null, Color.Red with { A = 0 } * (1 - succAmount) * .3f, 0, shockwave.Size() / 2, Projectile.scale * succAmount * .6f * 2, 0, 0);
            }
            return false;
        }
    }
}