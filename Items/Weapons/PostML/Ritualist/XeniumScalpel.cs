using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Tiles.Furniture.Lab;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class XeniumScalpel : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 36;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(0, 15);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 80;
            Item.damage = 100;
            Item.knockBack = 1;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<XeniumScalpel_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BileDebuff>());
        }
        public override bool WeaponPrefix() => true;

        public bool alt;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!alt)
            {
                alt = true;
                Projectile.NewProjectile(source, position, velocity, ProjectileType<XeniumScalpel_Slash>(), damage, knockback, player.whoAmI, -1);
            }
            else
            {
                alt = false;
                Projectile.NewProjectile(source, position, velocity, ProjectileType<XeniumScalpel_Slash>(), damage, knockback, player.whoAmI, 1);
            }

            return false;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.05f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<XeniumAlloy>(12)
                .AddTile<XeniumRefineryTile>()
                .Register();
        }
    }
    public class XeniumScalpel_Slash : RitDaggerProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.scale = 2f;
            squishSpeed = 0.08f;
            slicePitch = -.1f;
            slashLength = 400;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<BileDebuff>(), 300);

            Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, Vector2.Zero, ProjectileType<XeniumScalpel_Proj>(), Projectile.damage / 2, 0, Main.myPlayer);
        }
        public override bool DaggerCollision(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Player player = Main.player[Projectile.owner];

            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(player.Center, Projectile.Center, 0);
            Vector2 lineEnd = Vector2.Lerp(player.Center, Projectile.Center, 1.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                RedeParticleManager.CreateDevilsPactParticle(drawPos + Main.rand.NextVector2Square(0, 10), Vector2.Zero, 1.5f, Color.LightGreen.WithAlpha(0), 298);
                return true;
            }
            return false;
        }
        public override void DaggerDraw(ref Color lightColor, Color color)
        {
            var effects = Projectile.spriteDirection * Projectile.ai[0] == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2f;
            Vector2 scale = new Vector2(1.25f + squish, 0.5f - squish * 0.5f) * Projectile.scale;
            Vector2 drawPos = Projectile.Center - Vector2.Normalize(Projectile.velocity) * rect.Size().X / 2f * Projectile.scale - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, scale, effects, 0);
        }
    }
    public class XeniumScalpel_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Xenium Spark");
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.penetrate = 8;
            Projectile.alpha = 255;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            DustHelper.DrawParticleElectricity(new Vector2(target.position.X, target.position.Y + Main.rand.Next(0, target.height)), new Vector2(target.TopRight.X, target.TopRight.Y + Main.rand.Next(0, target.height)), .5f, 10, 0.2f, 5);
            DustHelper.DrawParticleElectricity(new Vector2(target.TopRight.X, target.TopRight.Y + Main.rand.Next(0, target.height)), new Vector2(target.position.X, target.position.Y + Main.rand.Next(0, target.height)), .5f, 10, 0.2f, 5);

            Projectile.localNPCImmunity[target.whoAmI] = 7;
            target.immune[Projectile.owner] = 0;

            target.AddBuff(BuffType<ElectrifiedDebuff>(), 240);
        }
        public override void AI()
        {
            if (Main.rand.NextBool(6))
            {
                for (int i = 0; i < 2; i++)
                {
                    DustHelper.DrawParticleElectricity(Projectile.Center, Projectile.Center + RedeHelper.PolarVector(Main.rand.Next(30, 61), RedeHelper.RandomRotation()), .5f, 10, 0.2f, 5);
                }
            }
        }
    }
}
