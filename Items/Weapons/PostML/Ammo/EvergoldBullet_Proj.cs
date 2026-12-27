using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;


namespace Redemption.Items.Weapons.PostML.Ammo
{
    public class EvergoldBullet_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;

            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.timeLeft = 3000;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 10;
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (Projectile.timeLeft == 3000)
            {
                Projectile.velocity *= 0.5f;
                Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
            }
            if (Projectile.OwnedLocally)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                        for (int i = 0; i < Main.maxProjectiles; i++)
                        {
                            Projectile proj = Main.projectile[i];
                            if (!proj.active || !(proj.ai[0] == 1) || !(proj.type == ProjectileType<EvergoldBullet_Proj>()))
                                continue;

                            Rectangle bullet = new((int)Projectile.Center.X - 10, (int)Projectile.Center.Y - 10, 20, 20);
                            if (bullet.Intersects(proj.Hitbox))
                            {
                                Projectile.ai[0] = 2;
                                proj.Kill();
                            }
                        }
                        break;
                    case 1:
                        Projectile.tileCollide = false;
                        Projectile.Center = nommed.Center + locked;
                        if (!nommed.active)
                        {
                            Projectile.Kill();
                        }
                        break;
                    case 2:
                        Vector2 oldVel = Projectile.velocity.SafeNormalize(default);
                        for (int i = 0; i < 10; i++)
                        {
                            Vector2 vel = oldVel.RotateRandom(0.5f) * 40;
                            Vector2 pos = Projectile.Center + vel;
                            Dust d = Dust.NewDustPerfect(pos, DustType<DustSpark2>(), vel * Main.rand.NextFloat(0.04f, 0.2f), 0, new Color(255, 230, 60) * 0.8f, 2);
                            d.noGravity = true;
                            d.fadeIn = 5;
                        }
                        RedeParticleManager.CreateImpactParticle(Projectile.Center, Projectile.velocity, 0.2f, new Color(255, 230, 60) * 0.8f);

                        int a = Gore.NewGore(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Projectile.velocity.RotateRandom(MathHelper.PiOver4) * 0.8f, Find<ModGore>("Redemption/EvergoldPotGore3").Type, 1);
                        Main.gore[a].timeLeft = 30;
                        a = Gore.NewGore(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Projectile.velocity.RotateRandom(MathHelper.PiOver4) * 0.8f, Find<ModGore>("Redemption/EvergoldPotGore2").Type, 1);
                        Main.gore[a].timeLeft = 30;

                        RedeHelper.NPCRadiusDamage(Projectile.Center + oldVel * 20, 50, Projectile, Projectile.damage * 2, Projectile.knockBack, Projectile.CritChance, -1, false);
                        SoundEngine.PlaySound(CustomSounds.Gun2KS with { Volume = 1f }, Projectile.position);
                        SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, Projectile.position);
                        Owner.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                        Owner.RedemptionScreen().ScreenShakeIntensity += 1;
                        Projectile.Kill();
                        break;
                }
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width / 2, Projectile.height / 2);
            return true;
        }
        NPC nommed;
        Vector2 locked;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 0;
            if (Projectile.ai[0] == 0)
            {
                nommed = target;
                locked = Projectile.Center - target.Center - Projectile.velocity;
                Projectile.ai[0] = 1;
            }
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.ai[0] == 1)
                return false;
            return null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D tex2 = Request<Texture2D>("Redemption/Items/Weapons/PostML/Ammo/EvergoldBullet").Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(Projectile.width / 2, Projectile.height / 2);

            Rectangle rect2 = new(0, 0, tex2.Width, tex2.Height);
            Vector2 drawOrigin2 = new(tex2.Width / 2, Projectile.height / 2);

            if (Projectile.ai[0] != 1)
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            else
                Main.EntitySpriteDraw(tex2, Projectile.Center - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin2, Projectile.scale, SpriteEffects.None, 0);


            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Color.White * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                if (Projectile.ai[0] != 1)
                    Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            return false;
        }
    }
}
