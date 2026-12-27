using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.HM.Ammo;
using Redemption.Projectiles.Ranged;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class SwarmerCannon_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Swarmer Cannon");
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 66;
            Projectile.height = 50;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
        }
        private float offset;
        private float shake;
        private int bullet = 1;
        private int hiveFrame;
        private float hiveScale = 0.01f;
        public Player Owner => Main.player[Projectile.owner];
        private int maxTime;
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++hiveFrame >= 4)
                    hiveFrame = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);

            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            offset -= 2;
            Vector2 gunPos = playerCenter + Projectile.velocity.SafeNormalize(default) * 10;

            if (!Owner.channel || Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
            {
                if (hiveScale >= 1 && Projectile.localAI[1] == 1)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath13, Projectile.position);
                    DustHelper.DrawCircle(gunPos + Projectile.velocity.SafeNormalize(default) * 20, DustID.GreenFairy, 2, dustSize: 1.5f, nogravity: true);

                    if (Projectile.OwnedLocally)
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            Vector2 gunSmokePos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * Main.rand.NextFloat(-8, 8) * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 10;
                            Dust smoke = Dust.NewDustPerfect(gunSmokePos, DustID.GreenFairy);
                            smoke.velocity = Projectile.velocity.SafeNormalize(default).RotateRandom(0.3f) * Main.rand.NextFloat(6, 10) * 2;
                            smoke.noGravity = true;
                            gunSmokePos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * Main.rand.NextFloat(-8, 8) * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 10;
                            smoke = Dust.NewDustPerfect(gunSmokePos, DustID.Clentaminator_Green);
                            smoke.velocity = Projectile.velocity.SafeNormalize(default).RotateRandom(0.3f) * Main.rand.NextFloat(6, 10) * 2;
                            smoke.noGravity = true;
                        }
                        for (int i = 0; i < (int)hiveScale; i++)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, RedeHelper.PolarVector(Main.rand.NextFloat(10, 20), (Main.MouseWorld - gunPos).ToRotation() + Main.rand.NextFloat(-0.3f, 0.3f)), ProjectileType<SwarmGrowth_Proj>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);

                        hiveScale = 0;
                    }
                }
                if (Projectile.localAI[1]++ >= 10)
                    Projectile.Kill();
            }
            else
            {
                if (Projectile.localAI[0]++ % maxTime == 0)
                {
                    if (Owner.PickAmmo(Owner.HeldItem, out bullet, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId))
                    {
                        if (bullet == ProjectileID.Bullet)
                            bullet = ProjectileType<BileBullet_Proj>();

                        for (int i = 0; i < 4; i++)
                        {
                            Vector2 gunSmokePos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * Main.rand.NextFloat(-8,8) * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 10;
                            Dust smoke = Dust.NewDustPerfect(gunSmokePos, DustID.GreenFairy);
                            smoke.velocity = Projectile.velocity.SafeNormalize(default).RotateRandom(0.1f) * Main.rand.NextFloat(6, 10) * 2;
                            smoke.noGravity = true;
                            gunSmokePos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * Main.rand.NextFloat(-8,8) * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 10;
                            smoke = Dust.NewDustPerfect(gunSmokePos, DustID.Clentaminator_Green);
                            smoke.velocity = Projectile.velocity.SafeNormalize(default).RotateRandom(0.1f) * Main.rand.NextFloat(6, 10) * 2;
                            smoke.noGravity = true;
                        }
                        offset = 14;
                        Owner.RedemptionScreen().ScreenShakeIntensity += 1;
                        SoundEngine.PlaySound(SoundID.Item38, Projectile.position);
                        if (Projectile.OwnedLocally)
                        {
                            for (int i = 0; i < Main.rand.Next(3, 6); i++)
                            {
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, Projectile.velocity.SafeNormalize(default).RotateRandom(0.08f) * shootSpeed, bullet, Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                            }
                        }
                    }
                }
                float oldHiveScale = hiveScale;
                hiveScale += 0.01f * (20f / maxTime);
                if (hiveScale >= 1 && (int)hiveScale > (int)oldHiveScale)
                {
                    DustHelper.DrawCircle(gunPos + Projectile.velocity.SafeNormalize(default) * 20, DustID.GreenFairy, 2, dustSize: 1.5f, nogravity: true);
                    SoundEngine.PlaySound(SoundID.NPCHit20, Projectile.position);
                }
                if (hiveScale >= 0.5f)
                    shake += 0.04f;
                Projectile.position += new Vector2(Main.rand.NextFloat(-shake, shake), Main.rand.NextFloat(-shake, shake));
            }
            float num = Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;
            shake = MathHelper.Min(shake, 0.8f);
            offset = MathHelper.Clamp(offset, 0, 20);
            hiveScale = MathHelper.Clamp(hiveScale, 0.01f, 12f);
            if (Projectile.ai[1]++ > 1)
                Projectile.alpha = 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D hive = Request<Texture2D>("Redemption/NPCs/Bosses/SeedOfInfection/SeedGrowth").Value;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            int height = hive.Height / 4;
            int y = height * hiveFrame;
            Rectangle hiveRect = new(0, y, hive.Width, height);
            Vector2 drawOrigin = new(rect.Width / 2, rect.Height / 2);
            Vector2 hiveOrigin = new(hive.Width / 2, height / 2);
            Vector2 v = RedeHelper.PolarVector(-20 + offset, Projectile.velocity.ToRotation());
            Vector2 hivePos = Projectile.Center + RedeHelper.PolarVector((44 - offset) * Projectile.spriteDirection, Projectile.rotation) + RedeHelper.PolarVector(2, Projectile.rotation + MathHelper.PiOver2);
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(hive, hivePos - Main.screenPosition, new Rectangle?(hiveRect), Projectile.GetAlpha(lightColor), Projectile.rotation, hiveOrigin, Projectile.scale * MathF.Min(1, hiveScale), spriteEffects, 0);

            Main.EntitySpriteDraw(texture, Projectile.Center - v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}