using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Items.Materials.HM;
using Redemption.Particles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class TacticalKnife : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 34;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 10);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 12;
            Item.useTime = 12;
            Item.UseSound = CustomSounds.ChainHit with { Volume =.5f };
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().SpiritScale = 100;
            Item.Redemption().RitDagger = true;
            Item.damage = 55;
            Item.knockBack = 3;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 15f;
            Item.shoot = ProjectileType<TacticalKnife_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ProjectileType<TacticalKnife_Chain>();
            velocity += velocity.RotatedByRandom(0.2f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<CorruptedXenomite>(), 4)
                .AddIngredient(ItemType<CarbonMyofibre>(), 4)
                .AddIngredient(ItemType<Plating>())
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class TacticalKnife_Chain : ModProjectile
    {
        public Player Player => Main.player[Projectile.owner];

        public ref float Timer => ref Projectile.ai[2];

        public Vector2 positionVector;

        public float progress;

        public int maxTime;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if(maxTime <= 0)
            {
                maxTime = Player.HeldItem.useTime;
                Player.itemRotation = MathHelper.ToRadians(-90f * Player.direction);
            }
            Projectile.timeLeft = 2;

            if (Player.noItems || Player.CCed || Player.dead || !Player.active)
                Projectile.Kill();

            Player.itemRotation -= MathHelper.ToRadians(-15f * Player.direction);

            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            Projectile.Center = playerCenter + positionVector;

            progress = Timer / maxTime;
            float modifiedProgress = progress < 0.5f ? progress * 2 : 2 - 2 * progress;
            positionVector = Projectile.velocity.SafeNormalize(Vector2.Zero) * 260 * modifiedProgress;

            if (progress > 0.5f)
            {
                if (Projectile.localAI[0]++ == 0)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<TacticalKnife_Slash>(), Projectile.damage * 130 / 100, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
                    Projectile.localAI[0] = 1;
                }
            }
            if (progress > 1)
                Projectile.Kill();

            Projectile.rotation = positionVector.ToRotation() + MathHelper.PiOver2;
            Timer++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/HM/Ritualist/TacticalKnife").Value;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawPos = Projectile.Center;
            float rotation = Projectile.rotation - MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override bool PreDrawExtras()
        {
            Texture2D chainTexture = Request<Texture2D>("Redemption/Items/Weapons/PreHM/Melee/ChompingChains_Proj_Chain").Value;

            Player player = Main.player[Projectile.owner];
            Vector2 handleCenter = player.Center;
            Vector2 center = Projectile.Center;
            Vector2 directionToHandle = handleCenter - Projectile.Center;
            float chainRotation = directionToHandle.ToRotation() - MathHelper.PiOver2;
            float distanceToHandle = directionToHandle.Length();

            while (distanceToHandle > 20f && !float.IsNaN(distanceToHandle))
            {
                directionToHandle /= distanceToHandle; //get unit vector
                directionToHandle *= chainTexture.Height; //multiply by chain link length

                center += directionToHandle; //update draw position
                directionToHandle = handleCenter - center; //update distance
                distanceToHandle = directionToHandle.Length();

                Color drawColor = Lighting.GetColor((int)center.X / 16, (int)(center.Y / 16));

                //Draw chain
                Main.EntitySpriteDraw(chainTexture, center - Main.screenPosition,
                    chainTexture.Bounds, drawColor, chainRotation,
                    chainTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
    public class TacticalKnife_Slash : RitDaggerProjectile
    {

        private Player Player => Main.player[Projectile.owner];
        public Vector2 startPoint;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.Redemption().SpiritScaleMult = 1.5f;
            Projectile.width = Projectile.height = 32;
            Projectile.scale = 1.5f;
            Projectile.alpha = 255;
            slicePitch = -.1f;
            slashLength = 60;
        }
        public override void OnSpawnLocal()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Player.direction;
        }
        public override void BasicDaggerAI()
        {
            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame > 1)
                    Projectile.friendly = false;
                if (Projectile.frame++ >= maxFrames)
                    Projectile.Kill();
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.alpha = 0;
            squish += 0.08f;

            startPoint = Player.RotatedRelativePoint(Player.MountedCenter) + Projectile.velocity.SafeNormalize(Vector2.Zero) * 260;
            Vector2 positionVector = Vector2.Normalize(Projectile.velocity) * slashLength;
            Projectile.Center = startPoint + positionVector;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
        public override bool DaggerCollision(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(startPoint, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(startPoint, Projectile.Center, 1);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                RedeParticleManager.CreateDaggerSlashParticle(drawPos, Vector2.Zero, 1.5f, Color.DarkSlateGray, 307);
                RedeParticleManager.CreateSlashParticle(drawPos, Projectile.velocity * 4, 1f, Color.DarkSlateGray, 8);
                return true;
            }
            return false;
        }
    }
}
