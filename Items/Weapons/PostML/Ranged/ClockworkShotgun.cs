using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class ClockworkShotgun : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 380;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 44;
            Item.height = 24;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.useAmmo = AmmoID.Bullet;
            Item.shootSpeed = 10;
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 4;
            return true;
        }
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanConsumeAmmo(Item ammo, Player player) => player.ItemUsesThisAnimation != 0;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
                Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkShotgun_Proj>(), damage / 2, knockback, player.whoAmI, 0, 0, 3);
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<ClockworkShotgun_Proj>(), damage, knockback, player.whoAmI);
            return false;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-2, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(5)
                .AddIngredient<AncientAlloy>(12)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
    public class ClockworkShotgun_Proj : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];

        private float offset;

        private float rotOffset;

        private int bullet = 1;

        private float Timer;

        private bool rotRight;

        public float rotation;

        public float delay;

        public Vector2 origDir;

        public bool rotated = false;

        public bool shoot = false;

        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 56;
            Projectile.height = 32;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 1;
            Projectile.frame = 6;
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.direction = Owner.direction;
            }
            Projectile.timeLeft = 2;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            Vector2 gunPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -4 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;

            if (Projectile.OwnedLocally)
            {
                int weaponDamage;
                float weaponKnockback;
                float shootSpeed;
                int usedAmmoId;

                switch (Projectile.ai[2])
                {
                    case 0:
                        Projectile.alpha = 0;

                        rotation = 0f + Projectile.ai[1] * 0.3f * Owner.direction;
                        rotation = MathHelper.Clamp(rotation, -MathHelper.Pi * 2, MathHelper.Pi * 2);

                        if (Timer++ >= maxTime && Owner.ownedProjectileCounts[ProjectileType<ClockworkShotgun_Chain>()] <= 0 && shoot)
                            Projectile.Kill();

                        if (Owner.ownedProjectileCounts[ProjectileType<ClockworkShotgun_Chain>()] <= 0 && !shoot)
                        {
                            shoot = true;
                            origDir = Main.MouseWorld - playerCenter;
                            if (Owner.PickAmmo(Owner.HeldItem, out bullet, out shootSpeed, out weaponDamage, out weaponKnockback, out usedAmmoId, true))
                            {
                                SoundEngine.PlaySound(CustomSounds.ChainSwing, Projectile.position);

                                Vector2 pos = Projectile.Center;
                                Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero) * 30;
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<ClockworkShotgun_Chain>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, Projectile.whoAmI);
                                for (int i = 0; i < 10; i++)
                                {
                                    Dust d = Dust.NewDustPerfect(pos, DustID.SandSpray);
                                    d.position += Projectile.velocity.SafeNormalize(Vector2.Zero) * 12;
                                    d.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(0.5f) * Main.rand.NextFloat(4, 8);
                                    d.color = new Color(255, 230, 60) * 0.8f;
                                    d.scale = 1;
                                    d.noGravity = true;
                                }
                            }
                        }

                        if (Owner.ownedProjectileCounts[ProjectileType<ClockworkShotgun_Chain>()] >= 1)
                        {
                            if (Projectile.ai[1] >= 1)
                            {
                                if (++Projectile.frameCounter >= 3 && !rotated)
                                {
                                    Projectile.frameCounter = 0;
                                    if (--Projectile.frame < 2)
                                    {
                                        Projectile.frame = 2;
                                        rotated = true;
                                    }
                                }
                            }
                        }

                        break;
                    case 1:
                        if (Owner.PickAmmo(Owner.HeldItem, out bullet, out shootSpeed, out weaponDamage, out weaponKnockback, out usedAmmoId, Main.rand.NextBool(3)))
                        {
                            SoundEngine.PlaySound(CustomSounds.Gun3 with { Volume = 1f }, Projectile.position);
                            Owner.RedemptionScreen().ScreenShakeIntensity += 5;

                            gunPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -4 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;
                            Vector2 vel = Projectile.velocity.SafeNormalize(default) * shootSpeed;
                            for (int i = 0; i < 8; i++)
                            {
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, vel.RotatedByRandom(0.25f) * Main.rand.NextFloat(0.9f, 1.1f), bullet, (int)(Projectile.damage * (1 + Projectile.ai[1] / 29f)), Projectile.knockBack, Owner.whoAmI);
                            }
                            for (int i = 0; i < 10; i++)
                            {
                                int d = Dust.NewDust(Owner.Bottom + RedeHelper.PolarVector(50, (playerCenter - Main.MouseWorld).ToRotation() + MathHelper.Pi), 2, 2, DustType<DustSpark2>(),
                                Projectile.velocity.X * 4f, Projectile.velocity.Y * 4f, 0, new Color(255, 230, 60) * 0.8f, Scale: 2);
                                Main.dust[d].noGravity = true;
                            }
                            for (int i = 0; i < 10; i++)
                            {
                                Dust d = Dust.NewDustPerfect(gunPos, DustID.SandSpray);
                                d.position += Projectile.velocity.SafeNormalize(Vector2.Zero) * 24;
                                d.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(0.5f) * Main.rand.NextFloat(4, 8);
                                d.color = new Color(255, 230, 60) * 0.8f;
                                d.scale = 1;
                                d.noGravity = true;
                            }
                        }
                        Projectile.friendly = false;
                        Owner.velocity = (playerCenter - Main.MouseWorld).SafeNormalize(Vector2.UnitX * Owner.direction) * 10;
                        Owner.velocity.Y -= 8;

                        Vector2 mouseWorld = Main.MouseWorld;
                        Vector2 value3 = playerCenter.DirectionTo(mouseWorld).SafeNormalize(Vector2.UnitX * Owner.direction);
                        if (value3.X > 0f)
                            rotRight = false;
                        else
                            rotRight = true;

                        Projectile.ai[2]++;
                        Projectile.frame = 2;
                        rotation = 0;
                        Timer = 0;
                        break;
                    case 2:
                        if (Timer++ < 20 && Owner.velocity.Y != 0)
                        {
                            Owner.fullRotation += rotRight ? 0.3f : -0.3f;
                            Owner.fullRotationOrigin = new Vector2(10, 20);
                        }
                        else
                            Projectile.Kill();
                        break;
                    case 3:
                        Projectile.frame = 2;
                        if (Owner.ownedProjectileCounts[ProjectileType<ClockworkShotgun_Proj>()] <= 0)
                        {
                            if (Owner.PickAmmo(Owner.HeldItem, out bullet, out shootSpeed, out weaponDamage, out weaponKnockback, out usedAmmoId, Main.rand.NextBool(3)))
                            {
                                offset = 15;
                                rotOffset = -0.4f;
                                SoundEngine.PlaySound(CustomSounds.Gun3 with { Volume = 1f }, Projectile.position);

                                gunPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -4 * Projectile.direction;
                                Vector2 vel = Projectile.velocity.SafeNormalize(default) * shootSpeed;
                                for (int i = 0; i < 8; i++)
                                {
                                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, vel.RotatedByRandom(0.25f) * Main.rand.NextFloat(0.9f, 1.1f), bullet, Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                                }
                                for (int i = 0; i < 16; i++)
                                {
                                    Dust d = Dust.NewDustPerfect(gunPos, DustID.SandSpray);
                                    d.position += Projectile.velocity.SafeNormalize(Vector2.Zero) * 32;
                                    d.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(0.5f) * Main.rand.NextFloat(4, 12);
                                    d.color = new Color(255, 230, 60) * 0.8f;
                                    d.scale = 1;
                                    d.noGravity = true;
                                }
                            }
                        }
                        if (Timer > 0)
                            Projectile.alpha = 0;

                        if (Timer++ >= Owner.itemAnimationMax)
                            Projectile.Kill();

                        offset -= 5;
                        rotOffset += 0.06f;
                        break;
                }
            }

            Projectile.Center = Owner.MountedCenter;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.rotation = (Projectile.velocity * Owner.direction).ToRotation();

            offset = MathHelper.Clamp(offset, 0, 20);
            rotOffset = MathHelper.Clamp(rotOffset, -1, 0f);
        }
        public override void OnKill(int timeLeft)
        {
            Owner.fullRotation = 0f;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 7, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            if (Projectile.ai[2] != 0)
            {
                drawOrigin = new Vector2(rect.Size().X * (Owner.direction == 1 ? 0.2f : 0.8f), rect.Size().Y * 0.5f);
            }
            float offset2 = offset + Projectile.ai[2] == 3 ? 10 : 0;
            Vector2 pos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * (offset2);
            float rot = Owner.fullRotation + Projectile.rotation + rotation + (rotOffset * Projectile.spriteDirection);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), rot, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class ClockworkShotgun_Chain : ModProjectile
    {
        private static Asset<Texture2D> chainTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTexture = Request<Texture2D>("Redemption/Items/Weapons/PreHM/Melee/ChompingChains_Proj_Chain");
        }
        public override void Unload()
        {
            chainTexture = null;
        }
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2400;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;

            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
        }
        NPC nommed;
        Vector2 locked;
        public float charge;
        public override void AI()
        {
            Player Owner = Main.player[Projectile.owner];
            Projectile handle = Main.projectile[(int)Projectile.ai[0]];
            if (!handle.active)
                Projectile.Kill();

            if (Projectile.localAI[0] == 1)
                Owner.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 30;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            handle.velocity = Owner.Center.DirectionTo(Projectile.Center).SafeNormalize(Vector2.Zero);
            if (handle.direction == 1)
                handle.rotation = playerCenter.DirectionTo(Projectile.Center).ToRotation();
            else
                handle.rotation = playerCenter.DirectionTo(Projectile.Center).ToRotation() + MathHelper.Pi;

            Projectile.timeLeft = 2;
            float num = Projectile.spriteDirection == -1 ? MathHelper.ToRadians(180f) : MathHelper.ToRadians(0f);
            if (Projectile.owner == Main.myPlayer)
            {
                switch (Projectile.localAI[0])
                {
                    case 0:
                        Projectile.rotation = Projectile.velocity.ToRotation() + num;
                        Projectile.spriteDirection = Projectile.direction;
                        if (Projectile.DistanceSQ(handle.Center) >= 1000 * 1000)
                            Projectile.localAI[0] = 2;
                        break;
                    case 1:
                        Projectile.tileCollide = false;
                        Projectile.Center = nommed.Center + locked;
                        Projectile.localAI[1]++;
                        Projectile.localAI[1] = MathHelper.Min(Projectile.localAI[1], 30);

                        if (Projectile.localAI[1] == 29)
                            SoundEngine.PlaySound(CustomSounds.Gun2 with { Volume = 0.5f }, Owner.position);

                        if (Projectile.localAI[1] <= 29)
                        {
                            if (Projectile.localAI[1] % 5 == 0)
                                SoundEngine.PlaySound(CustomSounds.ChainHit with { Volume = 0.5f }, Owner.position);

                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 30);
                        }

                        Vector2 v = playerCenter.DirectionTo(Projectile.Center);
                        if (Owner.Center.Distance(Projectile.Center) < 5)
                        {
                            Owner.velocity *= 0.5f;
                            Projectile.Kill();
                        }
                        else
                            Owner.Move(Projectile.Center, Projectile.localAI[1], 0);

                        handle.ai[1] = Projectile.localAI[1];

                        if (Owner.releaseUseItem || !nommed.active)
                        {
                            handle.ai[2] = 1;
                            Projectile.Kill();
                        }
                        break;
                    case 2:
                        Projectile.friendly = false;
                        Projectile.tileCollide = false;
                        Projectile.Move(handle.Center, 60, 1);
                        if (Projectile.DistanceSQ(handle.Center) < 20 * 20)
                            Projectile.Kill();
                        break;
                }
            }
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.localAI[0] == 1)
                return target == nommed ? null : false;
            return null;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.localAI[0] == 0)
            {
                nommed = target;
                locked = Projectile.Center - target.Center - Projectile.velocity;
                Projectile.localAI[0] = 1;
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.friendly = false;
                Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
                SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
                Projectile.localAI[0] = 2;
            }
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 2;
            return true;
        }
        public override bool PreDrawExtras()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 handleCenter = player.RotatedRelativePoint(player.MountedCenter, true);
            Vector2 center = Projectile.Center;
            Vector2 directionToHandle = handleCenter - Projectile.Center;
            float chainRotation = directionToHandle.ToRotation() - MathHelper.PiOver2;
            float distanceToHandle = directionToHandle.Length();

            while (distanceToHandle > 20f && !float.IsNaN(distanceToHandle))
            {
                directionToHandle /= distanceToHandle; //get unit vector
                directionToHandle *= chainTexture.Height(); //multiply by chain link length

                center += directionToHandle; //update draw position
                directionToHandle = handleCenter - center; //update distance
                distanceToHandle = directionToHandle.Length();

                Color drawColor = Lighting.GetColor((int)center.X / 16, (int)(center.Y / 16));

                //Draw chain
                Main.EntitySpriteDraw(chainTexture.Value, center - Main.screenPosition,
                    chainTexture.Value.Bounds, drawColor, chainRotation,
                    chainTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
}