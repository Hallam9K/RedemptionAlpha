using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Helpers;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Redemption.Projectiles.Hostile
{
    public class SilverwoodHourglass_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 46;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 400;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            SoundEngine.PlaySound(CustomSounds.TemporalGears, target.position);
            target.AddBuff(BuffType<TimeFrozenDebuff>(), 60);
            Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.TemporalGears, target.position);
            target.GetGlobalNPC<TimeStopNPC>().ResetRotation();
            target.AddBuff(BuffType<TimeFrozenDebuff>(), 60);
        }
        public override void AI()
        {
            Entity attacker;
            if (Projectile.ai[0] >= 0)
                attacker = HostAttacker();
            else
            {
                Projectile.Kill();
                return;
            }
            switch (Projectile.ai[1])
            {
                default:
                    scale += .03f;
                    if (scale >= .4f)
                        Projectile.rotation += MathHelper.Pi / 40;
                    else
                    {
                        if (Projectile.timeLeft % 4 == 0)
                        {
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Keybrand, new ParticleOrchestraSettings
                            {
                                PositionInWorld = Projectile.Center,
                                MovementVector = Vector2.Zero
                            });
                        }
                    }

                    scale = MathHelper.Min(scale, 1);
                    if (Projectile.rotation >= MathHelper.Pi)
                    {
                        SoundEngine.PlaySound(SoundID.Item28 with { Volume = .3f }, Projectile.position);
                        Projectile.rotation = MathHelper.Pi;
                        scale = 1;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (Projectile.localAI[0]++ <= 10)
                        scale += .01f;
                    else
                        scale -= .01f;
                    scale = MathHelper.Max(scale, 1);

                    if (Projectile.localAI[0] >= 60)
                    {
                        SoundEngine.PlaySound(SoundID.Item106, Projectile.position);
                        scale = 1;
                        Projectile.velocity = Projectile.DirectionTo(attacker.Center) * Main.rand.Next(12, 17);
                        Projectile.ai[1] = 2;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    if (!Projectile.tileCollide && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height) && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, attacker.position, attacker.width, attacker.height))
                        Projectile.tileCollide = true;

                    Projectile.LookByVelocity();
                    Projectile.rotation += Projectile.velocity.Length() / 50 * Projectile.spriteDirection;
                    for (int p = 0; p < Main.maxProjectiles; p++)
                    {
                        Projectile proj = Main.projectile[p];
                        if (!proj.active || !proj.friendly || proj.hostile || proj.type == Type || proj.Redemption().TechnicallyMelee)
                            continue;

                        if (Projectile.Colliding(Projectile.Hitbox, proj.Hitbox))
                            Projectile.Kill();
                    }
                    break;
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 30; i++)
            {
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                {
                    PositionInWorld = Projectile.Center,
                    MovementVector = RedeHelper.Spread(4)
                });
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Keybrand, new ParticleOrchestraSettings
                {
                    PositionInWorld = Projectile.Center,
                    MovementVector = Vector2.Zero
                });
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileType<Hourglass_Blast>(), Projectile.damage, 0, Main.myPlayer, 0, 0, Main.npc[(int)Projectile.ai[0]].whoAmI);
            SoundEngine.PlaySound(SoundID.Item107, Projectile.position);
            SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, Projectile.position);
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Sandnado, -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f);
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Glass, -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f);
        }
        float scale = .01f;
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawOrigin = new(TextureAssets.Projectile[Type].Value.Width / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale * scale, 0, 0);
            }
            Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, drawOrigin, Projectile.scale * scale, 0, 0);
            return false;
        }
    }
    public class Hourglass_Blast : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/BubbleShield2";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 192;
            Projectile.height = 192;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            SoundEngine.PlaySound(CustomSounds.TemporalGears, target.position);
            target.AddBuff(BuffType<TimeFrozenDebuff>(), 60);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.TemporalGears, target.position);
            target.GetGlobalNPC<TimeStopNPC>().ResetRotation();
            target.AddBuff(BuffType<TimeFrozenDebuff>(), 60);
        }
        public override void AI()
        {
            if (Projectile.frameCounter++ >= 3)
            {
                Projectile.frameCounter = 0;
                bubbleFrameX++;
                if (bubbleFrameX > 4)
                {
                    bubbleFrameX = 0;
                    if (bubbleFrameY >= 4)
                        Projectile.Kill();
                    else
                        bubbleFrameY++;
                }
            }
            for (int p = 0; p < Main.maxProjectiles; p++)
            {
                Projectile proj = Main.projectile[p];
                if (!proj.active || !proj.friendly || proj.hostile || proj.type == Type || proj.Redemption().TechnicallyMelee)
                    continue;

                if (bubbleFrameY < 1 && MiscHelper.CheckCircularCollision(Projectile.Center, 74, proj.Hitbox))
                {
                    if (!proj.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune && proj.Distance(Projectile.Center) < 800)
                    {
                        if (proj.GetGlobalProjectile<TimeStopProjectile>().TimeFrozen <= 0)
                            SoundEngine.PlaySound(CustomSounds.TemporalGears, proj.position);
                        proj.GetGlobalProjectile<TimeStopProjectile>().TimeFrozen = 60;
                    }
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (bubbleFrameY < 1 && MiscHelper.CheckCircularCollision(Projectile.Center, 74, targetHitbox))
                return true;
            return false;
        }
        int bubbleFrameX;
        int bubbleFrameY;
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Asset<Texture2D> radial = TextureAssets.Projectile[Type];
            Rectangle radialRect = radial.Frame(5, 5, bubbleFrameX, bubbleFrameY);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radialRect, new Color(241, 215, 108, 200), Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}