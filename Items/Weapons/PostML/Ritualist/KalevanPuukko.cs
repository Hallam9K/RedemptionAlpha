using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class KalevanPuukko : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<BranchOfRauni>();
            Item.staff[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 20);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 6;
            Item.useLimitPerAnimation = 3;
            Item.UseSound = CustomSounds.ChainCurrents.WithVolumeScale(0.3f) with { MaxInstances = 5, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest};
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 250;
            Item.knockBack = 3;
            Item.noUseGraphic = false;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<KalevanPuukko_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 150;
            Item.Redemption().TechnicallySkewer = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ElectrifiedDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override bool MeleePrefix() => false;
    }
    public class KalevanPuukko_Slash : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        private Player Player => Main.player[Projectile.owner];

        public Vector2 anchorVector;

        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().IsSpear = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.penetrate = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.timeLeft = 10;
        }

        private bool spawned;
        public override void AI()
        {
            if (!spawned)
            {
                var playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
                Projectile.Center = playerCenter + Projectile.velocity * 50;

                if (Projectile.OwnedLocally)
                {
                    Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld).RotateRandom(0.01f);
                    Projectile.netUpdate = true;
                }

                anchorVector = playerCenter;
                Color c = new(161, 255, 253, 0);
                RedeParticleManager.CreateDevilsPactParticle(Projectile.Center, Projectile.velocity, 2f, c, duration: 18);

                spawned = true;
            }
            
            if(Projectile.timeLeft % 3 == 0)
            {
                int maxTime = Main.rand.Next(8, 12) * 2;
                ParticleSystem.NewParticle(Projectile.Center, Projectile.velocity.SafeNormalize(default) * 430, new ElectricParticle(maxTime, 60, 1), Color.LightCyan, 1);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 60);

            Color c = new(161, 255, 253, 0);
            Vector2 intersect = Vector2.Lerp(target.Center, Projectile.Center, 0.01f);
            RedeParticleManager.CreateDevilsPactParticle(intersect, Vector2.Zero, 2f, c);
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = anchorVector;
            Vector2 lineEnd = anchorVector + Projectile.velocity.SafeNormalize(default) * 480;
            Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = anchorVector;
            Vector2 lineEnd = anchorVector + Projectile.velocity.SafeNormalize(default) * 480;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
    }
}

