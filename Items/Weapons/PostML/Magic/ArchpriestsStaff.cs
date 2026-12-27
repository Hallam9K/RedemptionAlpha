using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class ArchpriestsStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 90;
            Item.useTime = 90;
            Item.knockBack = 4;
            Item.width = 70;
            Item.height = 70;
            Item.damage = 600;
            Item.UseSound = CustomSounds.Saint2;
            Item.mana = 10;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(5);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.autoReuse = true;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ProjectileType<ArchpriestFeather_Proj>();
            Item.shootSpeed = 10f;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ArchpriestFeatherDebuff>());
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ProjectileType<ArchpriestsStaff_HoldOut>()] <= 0;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, ProjectileType<ArchpriestsStaff_HoldOut>(), damage, knockback, player.whoAmI);
            return false;
        }
    }
    public class ArchpriestsStaff_HoldOut : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Magic/ArchpriestsStaff";
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ownerHitCheck = true;
            Projectile.ignoreWater = true;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        private Vector2 vector;
        int shotAmt;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            Projectile.timeLeft = 2;
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            vector = new Vector2(-8 * player.direction, 0);

            Vector2 playerCenter = player.MountedCenter;
            Vector2 handVector = playerCenter + new Vector2(12 * player.direction, -10);
            Projectile.Center = playerCenter + vector;

            Projectile.spriteDirection = player.direction;
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (playerCenter - handVector).ToRotation() + MathHelper.PiOver2 + Projectile.rotation);

            int dustIndex = Dust.NewDust(new Vector2(player.position.X, player.Bottom.Y - 2), player.width, 2, DustID.GoldFlame);
            Main.dust[dustIndex].velocity.Y = -Main.rand.Next(3, 7);
            Main.dust[dustIndex].velocity.X = 0;
            Main.dust[dustIndex].noGravity = true;

            Projectile.rotation = ((float)Math.Sin(Projectile.localAI[0]++ / 20) / 6) + (player.direction == -1 ? .5f : -.5f);
            Projectile.position.Y += (float)Math.Sin(Projectile.localAI[0] / 18) * 3;

            float a = player.inventory[player.selectedItem].useTime / 90f;
            float shootingSpeed = 1f / player.GetTotalAttackSpeed<MagicDamageClass>() / a;

            if (Projectile.ai[1]++ == 0 && !Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.Saint2.WithPitchOffset(shootingSpeed - .5f).WithVolumeScale(.4f), playerCenter);
                if (Main.rand.NextBool())
                    SoundEngine.PlaySound(CustomSounds.Ghost1.WithPitchOffset(1f).WithVolumeScale(.4f), playerCenter);
            }

            int useTime = (int)(player.inventory[player.selectedItem].useTime * shootingSpeed);
            if (Projectile.ai[1] > useTime / 2.75f && Projectile.OwnedLocally)
            {
                Projectile.extraUpdates = 0;

                if (!player.channel && Projectile.ai[1] >= useTime * 1.1f)
                    Projectile.Kill();
                else
                {
                    if (Projectile.ai[1] % (useTime / 14) == 0 && shotAmt < 6)
                    {
                        if (BasePlayer.ReduceMana(player, player.inventory[player.selectedItem].mana))
                        {
                            Vector2 position = Projectile.Center + RedeHelper.PolarVector(Main.rand.Next(70, 141), RedeHelper.RandomRotation());
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), position, RedeHelper.Spread(2), ProjectileType<ArchpriestFeather_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);

                            shotAmt++;
                            flareSize = 1;
                        }
                    }
                    if (Projectile.ai[1] >= useTime * 1.1f)
                    {
                        shotAmt = 0;
                        Projectile.ai[1] = 0;
                    }
                }
            }
            else
            {
                Projectile.extraUpdates = 1;

                Vector2 staffTip = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 44, -44);
                for (int k = 0; k < 3; k++)
                {
                    Vector2 vector2;
                    double angle2 = Main.rand.NextDouble() * 2d * Math.PI;
                    vector2.X = (float)(Math.Sin(angle2) * 60);
                    vector2.Y = (float)(Math.Cos(angle2) * 60);
                    Dust dust = Main.dust[Dust.NewDust(staffTip + vector2, 2, 2, DustType<DustSpark2>(), newColor: new Color(242, 245, 191, 0), Scale: 1f)];
                    dust.noGravity = true;
                    dust.velocity = dust.position.DirectionTo(staffTip) * 2f;
                }
            }
            flareSize -= .1f;
            flareSize = MathHelper.Max(flareSize, 0);
        }

        float flareSize;
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Asset<Texture2D> texture = CommonTextures.WhiteFlare;
            float scale = Projectile.scale * Main.rand.NextFloat(0.9f, 1.1f);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 44, -44) - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(Color.LightGoldenrodYellow.WithAlpha(0)) * scale, 0, texture.Size() / 2, scale, spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 44, -44) - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(Color.White.WithAlpha(0)) * scale, 0, texture.Size() / 2, scale * 0.5f, spriteEffects, 0);

            texture = TextureAssets.Projectile[Type];
            Vector2 origin = new(texture.Width() / 2f - (31 * player.direction), texture.Height() / 2f + 31);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            texture = CommonTextures.BigFlare;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 44, -44) - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(new Color(242, 245, 191).WithAlpha(0)), 0, texture.Size() / 2, flareSize * .3f, spriteEffects, 0);
            return false;
        }
    }
}