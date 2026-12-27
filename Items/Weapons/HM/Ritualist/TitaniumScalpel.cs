using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.Cooldowns;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class TitaniumScalpel : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 30;
            Item.height = 32;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 3, 22);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 70;
            Item.damage = 30;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<TitaniumScalpel_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player)
        {
            return !player.HasBuff(BuffType<TitaniumScalpelBuff>()) && !player.HasBuff(BuffType<TitaniumScalpelCooldown>()) && player.GetModPlayer<RitualistPlayer>().UsableSpiritGauge() >= 3;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<TitaniumScalpel_SelfStab>(), damage, knockback, player.whoAmI);
            }
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<TitaniumScalpel_Slash>(), damage, knockback, player.whoAmI, 0);
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.2f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.TitaniumBar, 13)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class TitaniumScalpel_Slash : RitDaggerProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 2f;
            slashLength = 240;
            slicePitch = .1f;
            particleColor = Color.LightSteelBlue;
            particleScale = 1;
            dustType = 158;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
    }
    public class TitaniumScalpel_SelfStab : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float SwingType => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.ai[2];

        private float progress;

        private float startRotation;

        private float swingProgress;

        private Vector2 positionVector;

        private bool stabbed;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/TitaniumScalpel";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.spriteDirection = Owner.direction;
        }
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + positionVector;
            Projectile.spriteDirection = Owner.direction;
            if (Projectile.OwnedLocally)
            {
                switch (SwingType)
                {
                    case 0:
                        progress = Timer / (Owner.HeldItem.useTime * Projectile.MaxUpdates);
                        if (Timer == 0)
                        {
                            startRotation = MathHelper.ToRadians(0);
                        }
                        else if (progress <= 1)
                        {
                            swingProgress = MathF.Pow(progress, 0.2f) * 0.25f;
                            float angle = -1 * swingProgress * MathHelper.TwoPi;
                            Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Projectile.spriteDirection;
                            positionVector = ellipse;
                        }
                        else
                        {
                            SwingType = 1;
                            Timer = -1;
                        }
                        break;
                    case 1:
                        progress = Timer / (Owner.HeldItem.useTime * Projectile.MaxUpdates * 2);
                        if (progress <= 1)
                        {
                            swingProgress = MathF.Min(progress * 4, 1);
                            float angle = (-0.25f + swingProgress * 0.25f) * MathHelper.TwoPi;
                            Vector2 ellipse = new(50 * MathF.Cos(angle), 50 * MathF.Sin(angle));
                            ellipse = ellipse.RotatedBy(startRotation);
                            ellipse.X *= Projectile.spriteDirection;
                            positionVector = ellipse;
                        }
                        if (progress >= 1)
                        {
                            Projectile.Kill();
                        }
                        if (swingProgress >= 1 && !stabbed)
                        {
                            stabbed = true;
                            SelfStab();
                        }
                        break;
                }
            }
            Projectile.rotation = positionVector.ToRotation();
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Timer++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 handleOffset = positionVector.SafeNormalize(default).RotatedBy(MathHelper.PiOver2 * Owner.direction) * 6;

            float length = SwingType == 0 ? 20 : 5 + 15 * (1 - swingProgress);
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * length;

            float dir = SwingType == 0 ? 4 * MathHelper.PiOver4 : 5 * MathHelper.PiOver4;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + dir : Projectile.rotation + MathHelper.Pi - dir;
            Color alphaColor = Timer >= 1f ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void SelfStab()
        {
            Vector2 direction = positionVector.SafeNormalize(default);
            Vector2 drawPos = Owner.RotatedRelativePoint(Owner.MountedCenter);
            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(2f, 4f);
                Vector2 pos = drawPos - direction.RotatedBy(randomRotation) * 10;
                Vector2 vel = direction.RotatedBy(randomRotation) * randomVel * 24;
                RedeParticleManager.CreateSpeedParticle(pos, vel, 1, new(50, 10, 20, 255), 0.81f, 14);
            }
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustPerfect(drawPos, DustID.Blood, Scale: 2f);
                d.velocity = direction.RotateRandom(1) * Main.rand.NextFloat(1, 6);
            }
            SoundEngine.PlaySound(SoundID.NPCDeath19, Projectile.position);

            Owner.AddBuff(BuffType<TitaniumScalpelBuff>(), 300);
            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-3f);
        }
    }
}