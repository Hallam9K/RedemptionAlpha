using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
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
    public class PalladiumMisericorde : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 1, 84);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 12;
            Item.useTime = 12;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 38;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<PalladiumMisericorde_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 70;
            Item.Redemption().TechnicallySkewer = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.1f);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.PalladiumBar, 12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class PalladiumMisericorde_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[0];
        public ref float Length => ref Projectile.ai[1];

        public Vector2 positionVector;

        public Vector2 aimVector;

        public float startRotation;

        public float progress;

        public float squish;

        public float maxLength = 210;
        public override bool ShouldUpdatePosition() => false;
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

            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.alpha = 255;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 100;
            Projectile.noEnchantmentVisuals = true;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            progress = Timer / (maxTime * Projectile.MaxUpdates);
            if (progress == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);

                aimVector = Projectile.velocity.SafeNormalize(Vector2.Zero);
                Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
            }
            else if (progress <= 1)
            {
                float x = (progress - 0.1f) * 3;
                float modifiedProgress = 1 / (1 + x * x);
                Projectile.scale = MathHelper.Lerp(1, 2, modifiedProgress);

                Length = maxLength * modifiedProgress;
                Length = MathHelper.Clamp(Length, 25, maxLength);
                positionVector = aimVector * Length;

                if (Length > maxLength - 1 && Projectile.localAI[0]++ is 0)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + aimVector * 5, Projectile.velocity, ProjectileType<PalladiumMisericorde_Tip>(),
                        Projectile.damage, Projectile.knockBack, Projectile.owner);
                }

                Owner.itemRotation -= MathHelper.ToRadians(-15f / Projectile.MaxUpdates * Owner.direction);
            }
            else
            {
                Projectile.Kill();
            }
            if (Timer++ > 1)
                Projectile.alpha = 0;

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = playerCenter + positionVector;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                return true;
            }
            return false;
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= (1 - damageReduction);
            damageReduction += 0.05f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SlashDraw();
            DaggerDraw(ref lightColor);
            return false;
        }
        public void SlashDraw()
        {
            Texture2D texture = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle rect = texture.Frame(1, 1);
            Vector2 origin = rect.Size() / 2;
            Color slashColor = Color.Salmon;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (float i = 0; i <= 1f; i += 0.025f)
            {
                Vector2 startPos = Projectile.Center - positionVector * 0.75f;
                Vector2 drawPos = Vector2.Lerp(startPos, startPos + positionVector * 0.8f, MathF.Pow(i, 1.5f));

                float fadeOut = MathF.Min(1, 1 - progress * 2);
                Vector2 scale = new Vector2(0.25f, 0.5f) * Projectile.scale;

                Main.spriteBatch.Draw(texture, drawPos - Main.screenPosition, null, slashColor * fadeOut * 0.3f, Projectile.rotation + MathHelper.PiOver2, origin, scale * 2, 0, 0);
                Main.spriteBatch.Draw(texture, drawPos - Main.screenPosition, null, slashColor * fadeOut, Projectile.rotation + MathHelper.PiOver2, origin, scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        public void DaggerDraw(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/HM/Ritualist/PalladiumMisericorde").Value;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawPos = Projectile.Center - positionVector * 0.4f - Main.screenPosition;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
        }
    }
    public class PalladiumMisericorde_Tip : ModProjectile
    {
        public Player Player => Main.player[Projectile.owner];
        public override string Texture => Redemption.EMPTY_TEXTURE;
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

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.alpha = 255;

            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
        }
        public override void OnSpawn(IEntitySource source)
        {
            RedeParticleManager.CreateDaggerSlashParticle(Projectile.Center, Vector2.Zero, 1, Color.Salmon, 228);
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= (1 - damageReduction);
            damageReduction += 0.05f;
            modifiers.FinalDamage *= 1.5f;
            modifiers.SetCrit();

            Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.5f) + Main.rand.NextVector2Square(0, 10);
            RedeParticleManager.CreateDaggerSlashParticle(drawPos, Vector2.Zero, 1.5f, Color.Salmon, 228);
            RedeParticleManager.CreateSlashParticle(drawPos, Projectile.velocity.RotatedByRandom(0.2f) * 3, 1f, Color.Salmon, 8);
            for (int i = 0; i < 4; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.3f, 0.3f);
                float randomVel = Main.rand.NextFloat(2f, 4f);
                Vector2 direction = target.DirectionFrom(Player.Center);
                RedeParticleManager.CreateSpeedParticle(drawPos - direction * 20, direction.RotatedBy(randomRotation) * randomVel * 16, 0.5f, Color.Salmon.WithAlpha(0), 0.91f, 14);
            }
        }
    }
}