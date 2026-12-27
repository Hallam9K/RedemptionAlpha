using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Accessories.PostML;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class OOFingergun_Laser : OO_Laser
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO_Laser_Mono";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Omega Laser");
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
            Main.projFrames[Projectile.type] = 8;

            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.Redemption().friendlyHostile = false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Color glowmaskColor = Color.IndianRed;
            if (Projectile.ai[0] == -2)
            {
                glowmaskColor = Main.player[Projectile.owner].eyeColor;
                if (Main.player[Projectile.owner].team > 0)
                    glowmaskColor = Main.teamColor[Main.player[Projectile.owner].team];
            }
            RedeParticleManager.CreateSlashParticle(Projectile.Center + Projectile.velocity, Projectile.velocity, 2f, glowmaskColor, 10);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(Main.player[Projectile.owner].Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, 1f, glowmaskColor.WithAlpha(0));
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            if (Projectile.ai[0] == -2)
            {
                Color glowmaskColor = Main.player[Projectile.owner].eyeColor;
                if (Main.player[Projectile.owner].team > 0)
                    glowmaskColor = Main.teamColor[Main.player[Projectile.owner].team];

                return glowmaskColor.WithAlpha(0) * Projectile.Opacity;
            }
            return new Color(255, 146, 135, 0) * Projectile.Opacity;
        }
    }
    public class OOFingergun_Fingerflash : OO_Fingerflash
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO_Fingerflash_Mono";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Fingerflash");
            Main.projFrames[Projectile.type] = 9;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Magic;
        }
        public override bool ShouldUpdatePosition() => false;
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            // For Obliterator Drive mount
            if (Projectile.ai[0] == -2)
            {
                if (!player.mount.Active)
                    Projectile.Kill();

                Vector2 handPos = player.MountedCenter + new Vector2(player.direction == -1 ? -100 : 92, 6);
                if (++Projectile.frameCounter >= 2)
                {
                    Projectile.frameCounter = 0;
                    if (Projectile.frame == 6 && Projectile.OwnedLocally)
                    {
                        if (player.mount.Type == MountType<ObliterationDrive_Mount>())
                        {
                            player.mount._abilityDuration = 10;
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound((Main.remixWorld ? CustomSounds.POW : CustomSounds.Laser1) with { Pitch = 0.1f, Volume = 0.4f }, Projectile.position);

                        Vector2 vel = RedeHelper.PolarVector(16, (Main.MouseWorld - handPos).ToRotation());
                        if ((vel.X > 0 && player.direction == -1) || (vel.X <= 0 && player.direction == 1))
                            vel.X *= -1;

                        int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, vel, ProjectileType<OOFingergun_Laser>(), Projectile.damage, Projectile.knockBack, player.whoAmI, -2, 0, -1);
                        Main.projectile[p].DamageType = DamageClass.Generic;
                    }
                    if (++Projectile.frame >= 9)
                        Projectile.Kill();
                }
                Projectile.rotation = MathHelper.PiOver2 * player.direction;
                Projectile.Center = handPos;
                return false;
            }
            //


            Projectile gun = Main.projectile[(int)Projectile.ai[0]];
            float shootSpeed = player.inventory[player.selectedItem].shootSpeed;
            if (!gun.active || gun.type != ProjectileType<OOFingergun_Proj>())
                Projectile.Kill();

            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame == 6 && Projectile.OwnedLocally)
                {
                    if (Main.projectile[gun.whoAmI].ModProjectile is OOFingergun_Proj fingergun)
                    {
                        fingergun.offset = 10;
                        fingergun.rotOffset = -0.4f;
                    }

                    if (!Main.dedServ)
                        SoundEngine.PlaySound((Main.remixWorld ? CustomSounds.POW : CustomSounds.Laser1) with { Pitch = 0.1f, Volume = 0.4f }, Projectile.position);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, gun.velocity * shootSpeed, ProjectileType<OOFingergun_Laser>(), Projectile.damage, Projectile.knockBack, player.whoAmI);
                }
                if (++Projectile.frame >= 9)
                    Projectile.Kill();
            }
            Projectile.rotation = gun.velocity.ToRotation() + MathHelper.PiOver2;
            Vector2 gunPos = gun.Center + RedeHelper.PolarVector(-62, Projectile.rotation + MathHelper.PiOver2);
            Projectile.Center = gunPos;
            return false;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            if (Projectile.ai[0] == -2)
            {
                Color glowmaskColor = Main.player[Projectile.owner].eyeColor;
                if (Main.player[Projectile.owner].team > 0)
                    glowmaskColor = Main.teamColor[Main.player[Projectile.owner].team];

                return glowmaskColor;
            }
            return new Color(255, 146, 135);
        }
    }
}