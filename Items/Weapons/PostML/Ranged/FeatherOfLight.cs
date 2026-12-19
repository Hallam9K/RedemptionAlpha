using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class FeatherOfLight : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
            ElementID.ItemHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 48;
            Item.value = Item.sellPrice(0, 8, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();

            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            Item.DamageType = DamageClass.Ranged;
            Item.damage = 500;
            Item.knockBack = 2f;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 12f;
            Item.shoot = ProjectileType<FeatherOfLight_Proj>();
        }
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ProjectileType<FeatherOfLight_Proj>()] == 0;
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(16)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
    }
    public class FeatherOfLight_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Ranged/FeatherOfLight";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;

            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;

            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;

            Projectile.penetrate = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 4;
            Projectile.timeLeft = 1800;
        }
        private Vector2[] oldPos = new Vector2[20];
        private float[] oldRot = new float[20];
        public override void OnSpawn(IEntitySource source)
        {
            for (int k = oldPos.Length - 1; k >= 0; k--)
            {
                oldPos[k] = Projectile.Center;
                oldRot[k] = Projectile.rotation;
            }
        }
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float AttackState => ref Projectile.ai[1];
        public override void AI()
        {
            Color c = new Color(255, 155, 100);
            if (Projectile.timeLeft < 1796)
            {
                Vector2 pos = Projectile.Center - Projectile.velocity * 2;
                if (Main.rand.NextBool(4))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, Projectile.velocity, new(2, 0.1f), c, 24);
                    }
                }
                if(Projectile.penetrate == 10)
                {
                    if (Main.rand.NextBool(25))
                    {
                        Vector2 vel = Vector2.One.RotateRandom(6.28f) * 3;
                        Dust.NewDustPerfect(Projectile.Center, DustType<Eymen_FeatherDust>(), vel, Scale: 1.5f);
                    }
                }
            }
            switch (AttackState)
            {
                case 0:
                    Projectile.friendly = true;
                    if (Timer++ == 16)
                    {
                        AttackState = 1;
                        Timer = 0;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (Timer++ == 16)
                    {
                        Projectile.penetrate--;
                        if (Projectile.penetrate <= 0)
                            return;

                        Vector2 vel = Vector2.One.RotateRandom(6.28f);
                        RedeParticleManager.CreateSlashParticle(Projectile.Center, vel * 10, 0.4f, c, 12);
                        RedeParticleManager.CreateSlashParticle(Projectile.Center, vel.RotatedBy(3.14f / 3) * 10, 0.4f, c, 12);
                        RedeParticleManager.CreateSlashParticle(Projectile.Center, vel.RotatedBy(6.28f / 3) * 10, 0.4f, c, 12);

                        Dust.NewDustPerfect(Projectile.Center, DustType<Eymen_FeatherDust>(), vel * 3, Scale: 1.5f);

                        if (Projectile.OwnedLocally)
                        {
                            Vector2 pos = targetted == null ? Main.MouseWorld : targetted.Center;
                            Projectile.Center = pos + RedeHelper.Spread(100, 200);
                            Projectile.ResetLocalNPCHitImmunity();
                            Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld) * Projectile.velocity.Length();
                        }

                        RedeParticleManager.CreateSlashParticle(Projectile.Center, vel * 10, 0.4f, c, 12);
                        RedeParticleManager.CreateSlashParticle(Projectile.Center, vel.RotatedBy(3.14f / 3) * 10, 0.4f, c, 12);
                        RedeParticleManager.CreateSlashParticle(Projectile.Center, vel.RotatedBy(6.28f / 3) * 10, 0.4f, c, 12);

                        Dust.NewDustPerfect(Projectile.Center, DustType<Eymen_FeatherDust>(), vel * 3, Scale: 1.5f);

                        AttackState = 0;
                        Timer = 0;
                        Projectile.tileCollide = false;
                        Projectile.netUpdate = true;
                    }
                    break;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return projHitbox.Intersects(targetHitbox);
        }
        private NPC targetted;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 vel = Vector2.One.RotateRandom(6.28f);
            Color c = new Color(255, 155, 100);

            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Saint1.WithVolumeScale(.5f).WithPitchOffset(-0.2f), Projectile.position);

            Projectile.tileCollide = false;
            if (AttackState == 0)
            {
                targetted = target;
                Timer = 0;
                AttackState = 1;
            }
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 8;
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            Vector2 vel = Vector2.One.RotateRandom(6.28f);
            Color c = new Color(255, 155, 100);
            RedeParticleManager.CreateSlashParticle(Projectile.Center, vel * 10, 0.75f, c, 12);
            RedeParticleManager.CreateSlashParticle(Projectile.Center, vel.RotatedBy(1.57f) * 10, 0.75f, c, 12);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, vel.RotateRandom(6.28f) * 3, 0.2f, c.WithAlpha(0), 1, 0.9f, 30);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, vel.RotateRandom(6.28f) * 3, 0.2f, c.WithAlpha(0), 1, 0.9f, 30);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, vel.RotateRandom(6.28f) * 3, 0.2f, c.WithAlpha(0), 1, 0.9f, 30);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Color c = new Color(255, 155, 100);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < oldPos.Length; k++)
            {
                Color color = Projectile.GetAlpha(c) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, oldPos[k] - Main.screenPosition, null, color, oldRot[k], drawOrigin, Projectile.scale, 0, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
}