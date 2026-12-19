using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Particles;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class SunderMaracas : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS, ElementID.ExplosiveS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
            ElementID.ItemFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 38;
            Item.value = Item.sellPrice(0, 20, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();

            Item.DamageType = DamageClass.Ranged;
            Item.damage = 300;
            Item.knockBack = 5f;
            Item.useAnimation = 16;
            Item.useTime = 16;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.autoReuse = true;

            Item.shootSpeed = 10f;
            Item.shoot = ProjectileType<SunderMaracas_Proj>();

            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DemonFlameDebuff>());
        }
    }
    public class SunderMaracas_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.rotation = Main.rand.NextFloat(6.28f);

            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.tileCollide = true;

            Projectile.penetrate = 3;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override void AI()
        {
            Projectile.rotation += 0.2f;
            if (Projectile.ai[0]++ >= 30)
                Projectile.velocity.Y += 0.1f;

            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;

            Projectile.velocity *= 0.98f;
            Projectile.ai[0] = 30;
            Projectile.penetrate--;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.velocity = -Projectile.Center.DirectionTo(target.Center) * Projectile.velocity.Length();
            Projectile.velocity *= 0.9f;
            Projectile.ai[0] = 30;
            if (Projectile.penetrate != 0)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotateRandom(.5f) * -5, ProjectileType<SunderMaracas_Firework>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotateRandom(.5f) * -6, ProjectileType<SunderMaracas_Firework>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotateRandom(.5f) * -7, ProjectileType<SunderMaracas_Firework>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            for (int i = 0; i < 8; i++)
                RedeParticleManager.CreateImpactParticle(Projectile.Center, RedeHelper.Spread(10, 20), .05f, BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Red, Color.PaleVioletRed), 8);

            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotateRandom(.5f) * -5, ProjectileType<SunderMaracas_Firework>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotateRandom(.5f) * -6, ProjectileType<SunderMaracas_Firework>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.UnitY.RotateRandom(.5f) * -7, ProjectileType<SunderMaracas_Firework>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
        private Vector2[] oldPos = new Vector2[6];
        private float[] oldRot = new float[6];
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 v = oldPos[k];
                float rot = oldRot[k];
                Color col = Projectile.GetAlpha(lightColor) * (1 - k / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, v - Main.screenPosition, rect, col * .5f, rot, drawOrigin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
    public class SunderMaracas_Firework : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;

            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.timeLeft = Main.rand.Next(35, 45);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        private Color baseColor;
        public override void AI()
        {
            if (Projectile.timeLeft > 10)
            {
                Projectile.velocity.Y += 0.4f;
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Projectile.velocity.RotateRandom(6.28f), new(0.45f, 0.15f), BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Red, Color.PaleVioletRed), 8, entity: Projectile);
            }
            else
            {
                Projectile.friendly = true;
                Projectile.velocity *= 0;
                baseColor = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Red, Color.PaleVioletRed);

                if (Projectile.localAI[0]++ == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.15f, Volume = .3f, MaxInstances = 30 }, Projectile.position);

                    for (int i = 0; i < 8; i++)
                        RedeParticleManager.CreateImpactParticle(Projectile.Center, RedeHelper.Spread(10, 20), .15f, BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Red, Color.PaleVioletRed), 8);

                    for (int i = 0; i < 10; i++)
                    {
                        Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.FireworksRGB);
                        d.color = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Red, Color.PaleVioletRed);
                        d.velocity = RedeHelper.Spread(5);
                    }
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 120);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 10f;
            Color edge = baseColor * opacity;
            Color core = baseColor * 2 * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            float glowScale = 1;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.25f;
            for (int i = 0; i < 3; i++)
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
