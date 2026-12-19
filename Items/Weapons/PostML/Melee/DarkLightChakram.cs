using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class DarkLightChakram : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<OmegaGrenadeLauncher>();

            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);
        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.DamageType = DamageClass.Melee;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.rare = RarityType<GirusRarity>();
            Item.UseSound = SoundID.Item15;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.shoot = ProjectileType<DarkLightChakram_Proj>();
            Item.shootSpeed = 18;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
                Projectile.NewProjectile(source, position, velocity, ProjectileType<DarkLightChakram_Proj>(), damage, knockback, player.whoAmI);
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<DarkLightChakram_Proj>(), damage, knockback, player.whoAmI, 0, 0, 1);
            return false;
        }
    }
    public class DarkLightChakram_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/DarkLightChakram";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjThunder[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
            Projectile.light = 0.5f;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
        }
        Player Player => Main.player[Projectile.owner];
        ref float Timer => ref Projectile.localAI[0];
        public override void OnSpawn(IEntitySource source)
        {
            cooldown = (int)Main.rand.NextFloat(20, 40);
            dirLock = Player.direction;
            Projectile.velocity *= MathF.Sqrt(Player.GetTotalAttackSpeed(DamageClass.Melee)) / Player.GetTotalAttackSpeed(DamageClass.Melee);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.Zap2 with { Volume = .5f }, Projectile.position);
            Projectile.localNPCImmunity[target.whoAmI] = 20;
            target.immune[Projectile.owner] = 0;
            for (int i = 0; i < 3; i++)
                MakeParticle(target);
        }
        public void MakeParticle(NPC target)
        {
            float randomRotation = Main.rand.NextFloat(-.5f, .5f);
            float randomVel = Main.rand.NextFloat(1.5f, 3);
            Vector2 direction = target.Center.DirectionFrom(Player.Center);
            Vector2 position = Vector2.Lerp(target.Center, Projectile.Center, 0.1f);
            Vector2 resultVel1 = direction.RotatedBy(MathHelper.PiOver2 * dirLock + randomRotation) * randomVel * 5;
            Vector2 resultVel2 = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedBy(randomRotation) * randomVel * 5;

            if (Projectile.ai[2] == 0)
                RedeParticleManager.CreateSpeedParticle(position, resultVel2, 1, Color.Salmon.WithAlpha(0));
            else
                RedeParticleManager.CreateSpeedParticle(position, resultVel1, 1, Color.Salmon.WithAlpha(0));
        }
        public int dirLock;
        public int cooldown;
        public float distance;
        public void Loop()
        {
            Projectile.rotation += 0.3f;

            if (Projectile.timeLeft <= 45)
                distance *= 0.94f;
            else
                distance = Timer * 4;
            distance = MathHelper.Clamp(distance, 20, 180);

            float offset = dirLock == 1 ? -MathHelper.Pi : 0;
            float angle = offset + Timer / 10;
            Projectile.Center = Player.Center + RedeHelper.PolarVector(distance, angle * dirLock);
            if (Timer % cooldown == 0 && distance >= 150)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + Vector2.UnitX * dirLock * 16, Vector2.Zero, ProjectileType<DarkLightChakram_Holo>(), Projectile.damage, 0, Main.myPlayer, Projectile.rotation, Projectile.direction);
                cooldown = (int)Main.rand.NextFloat(20, 40);
            }

            if (Projectile.owner == Main.myPlayer)
            {
                Rectangle rectangle = Projectile.Hitbox;
                Rectangle value = Player.getRect();
                if (rectangle.Intersects(value) && Timer > 30)
                    Projectile.Kill();
            }
        }
        public void Launch()
        {
            BaseAI.AIBoomerang(Projectile, ref Projectile.ai, Player.position, Player.width, Player.height, false, 30f, 30, 1f, 2f, false);
        }
        public override void AI()
        {
            Timer++;
            if (Projectile.ai[2] == 0)
                Launch();
            else
                Loop();
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.localAI[0] >= 35)
                modifiers.Knockback *= 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D holo = Request<Texture2D>(Texture + "_Holo").Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Color.White * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(holo, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
    public class DarkLightChakram_Holo : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 180;
            Projectile.light = 0.5f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.noEnchantmentVisuals = true;
            Projectile.alpha = 150;
        }
        public override bool? CanCutTiles() => false;
        Player Player => Main.player[Projectile.owner];
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.rotation = Projectile.ai[0];
            Projectile.localAI[0] = .6f;
        }
        public override void AI()
        {
            Projectile.rotation += Projectile.localAI[0] * Projectile.ai[1];

            if (Projectile.localAI[1] == 0)
            {
                Projectile.velocity *= 0;
                if (Player.HeldItem.type == ItemType<DarkLightChakram>() && Player.altFunctionUse == 2)
                    Launch();
            }

            if (isHit)
                FadeOut();
            else
            {
                if (Projectile.velocity.Length() > 0)
                    Projectile.alpha -= 10;
            }
            Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);
        }
        public void Launch()
        {
            Projectile.localAI[1] = 1;
            Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld) * 40;
        }
        public bool isHit;
        public void FadeOut()
        {
            Projectile.friendly = false;
            Projectile.localAI[0] *= .9f;
            Projectile.velocity *= 0.8f;
            Projectile.alpha += 20;
            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            isHit = true;
            SoundEngine.PlaySound(CustomSounds.Zap2 with { Volume = .5f }, Projectile.position);
            Projectile.localNPCImmunity[target.whoAmI] = 20;
            target.immune[Projectile.owner] = 0;
            MakeParticle(target);
        }
        public override void OnKill(int timeLeft)
        {
            if (!isHit)
            {
                for (int i = 0; i < 3; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Main.rand.NextVector2Square(-2, 2), 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 1f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 0;
                    Color dustColor = new(255, 176, 70) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
        }
        public void MakeParticle(NPC target)
        {
            float randomRotation = Main.rand.NextFloat(-.5f, .5f);
            float randomVel = Main.rand.NextFloat(1.5f, 3);
            Vector2 position = Vector2.Lerp(target.Center, Projectile.Center, 0.1f);
            Vector2 resultVel = Projectile.velocity.SafeNormalize(Vector2.One).RotatedBy(randomRotation) * randomVel * 5;
            RedeParticleManager.CreateSpeedParticle(position, resultVel, 1, Color.Salmon.WithAlpha(0));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Color.White * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
