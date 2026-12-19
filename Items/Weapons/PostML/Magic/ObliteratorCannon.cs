using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.Particles;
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
    public class ObliteratorCannon : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<DarkLightChakram>();

            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.damage = 570;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 5;
            Item.width = 100;
            Item.height = 58;
            Item.useTime = 3;
            Item.useAnimation = 3;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 5;
            Item.value = Item.sellPrice(0, 30, 0, 0);
            Item.rare = RarityType<GirusRarity>();
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<OS_LaserBolt_F>();
        }
        public override bool AltFunctionUse(Player player) => true;
        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2)
                mult *= 5;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<ObliteratorCannon_Held>(), damage, knockback, player.whoAmI, 2);
            }
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<ObliteratorCannon_Held>(), damage, knockback, player.whoAmI);

            return false;
        }
    }
    public class ObliteratorCannon_Held : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];

        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 15;
            ProjectileID.Sets.NeedsUUID[Type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 58;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
        }
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
        }
        public override void AI()
        {
            RegularHold();

            bigGunFlareOpacity -= .05f;
            bigGunFlareOpacity = MathHelper.Clamp(bigGunFlareOpacity, 0, 5);
        }

        private float railgunSpinSpeed = RAILGUN_SPIN_MAX;
        private const float RAILGUN_SPIN_MAX = 10;

        public void RegularHold()
        {
            Vector2 rrp = Owner.RotatedRelativePoint(Owner.MountedCenter);

            UpdatePlayerVisuals(Owner, rrp);

            if (Projectile.owner == Main.myPlayer)
            {
                UpdateAim(rrp, Owner.HeldItem.shootSpeed);

                bool stillInUse = !Owner.noItems && !Owner.CCed;

                if (!stillInUse)
                    Projectile.Kill();
            }

            Vector2 gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 40, 20);
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
            int mana = Owner.inventory[Owner.selectedItem].mana;

            switch (Projectile.ai[0])
            {
                default:
                    railgunSpinSpeed = RAILGUN_SPIN_MAX;

                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 2)
                            Projectile.frame = 2;
                    }

                    if (Projectile.localAI[1]++ > 15)
                    {
                        if (!Owner.channel)
                        {
                            Projectile.Kill();
                            break;
                        }

                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-1f), Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.GigaLaserCharge.WithPitchOffset(1f), Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.VoidGate, Projectile.position);

                        Projectile.localAI[1] = 0;
                        Projectile.ai[0] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (++Projectile.frameCounter >= railgunSpinSpeed)
                    {
                        railgunSpinSpeed--;
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 14)
                            Projectile.frame = 3;
                    }
                    railgunSpinSpeed = MathHelper.Clamp(railgunSpinSpeed, 2, 10);

                    Projectile.localAI[1]++;

                    if (Main.myPlayer == Projectile.owner)
                    {
                        if (!Owner.channel || !Owner.CheckMana(mana / 2))
                        {
                            railgunSpinSpeed++;
                            if (Projectile.localAI[2]++ >= 30)
                                Projectile.Kill();
                        }
                        else
                        {
                            if (Projectile.localAI[1] >= 300)
                            {
                                AimResponsiveness = 0.1f;
                                bool hasMana = true;

                                if (++Projectile.localAI[0] >= maxTime + (railgunSpinSpeed - 2))
                                {
                                    hasMana = BasePlayer.ReduceMana(Owner, mana / 2);
                                    Projectile.localAI[0] = 0;
                                }

                                if (hasMana && Owner.ownedProjectileCounts[ProjectileType<OS_BigGun_Beam_F>()] <= 0)
                                {
                                    Owner.RedemptionScreen().ScreenShakeIntensity += 20;

                                    SoundEngine.PlaySound(CustomSounds.DecimatingBeam, Projectile.position);
                                    SoundEngine.PlaySound(CustomSounds.SparkBlast, Projectile.position);

                                    Vector2 position = gunPos;
                                    var spread = ((float)Math.Cos(Projectile.localAI[1] / 10f) / 4f) + Main.rand.NextFloat(-0.03f, 0.03f);
                                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), position, RedeHelper.PolarVector(10 * Projectile.spriteDirection, Projectile.rotation + spread), ProjectileType<OS_BigGun_Beam_F>(), Projectile.damage, 0, Owner.whoAmI, 0, 0, Projectile.whoAmI);
                                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), position, RedeHelper.PolarVector(10 * Projectile.spriteDirection, Projectile.rotation - spread), ProjectileType<OS_BigGun_Beam_F>(), Projectile.damage, 0, Owner.whoAmI, 1, 0, Projectile.whoAmI);
                                }
                                bigGunFlareOpacity += .17f;
                                bigGunFlareOpacity = MathHelper.Min(bigGunFlareOpacity, 1f);
                            }
                            else
                            {
                                AimResponsiveness = 0.2f;
                                if (++Projectile.localAI[0] >= maxTime + (railgunSpinSpeed - 2))
                                {
                                    if (BasePlayer.ReduceMana(Owner, mana / 2))
                                    {
                                        SoundEngine.PlaySound(CustomSounds.EnergyBeam.WithVolumeScale(.1f), Projectile.position);

                                        Vector2 position = gunPos;
                                        var spread = ((float)Math.Cos(Projectile.localAI[1] / 10f) / 4f) + Main.rand.NextFloat(-0.03f, 0.03f);
                                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), position, RedeHelper.PolarVector(20 * Projectile.spriteDirection, Projectile.rotation + spread), ProjectileType<OS_LaserBolt_F>(), (int)(Projectile.damage * .9f), 0, Owner.whoAmI);
                                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), position, RedeHelper.PolarVector(20 * Projectile.spriteDirection, Projectile.rotation - spread), ProjectileType<OS_LaserBolt_F>(), (int)(Projectile.damage * .9f), 0, Owner.whoAmI, 1);
                                    }
                                    bigGunFlareOpacity += .17f;
                                    Projectile.localAI[0] = 0;
                                }
                                bigGunFlareOpacity = MathHelper.Min(bigGunFlareOpacity, .7f);
                            }
                        }
                    }
                    break;
                case 2:
                    railgunSpinSpeed = RAILGUN_SPIN_MAX;

                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 2)
                            Projectile.frame = 2;
                    }

                    if (Projectile.localAI[1]++ > 15)
                    {
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-1f), Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.GigaLaserCharge.WithPitchOffset(1f), Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.VoidGate, Projectile.position);

                        Projectile.localAI[1] = 0;
                        Projectile.ai[0] = 3;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 3:
                    if (++Projectile.frameCounter >= railgunSpinSpeed)
                    {
                        railgunSpinSpeed--;
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 14)
                            Projectile.frame = 3;
                    }
                    railgunSpinSpeed = MathHelper.Clamp(railgunSpinSpeed, 2, 10);

                    AimResponsiveness = 0.2f;

                    if (Projectile.localAI[1]++ == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge2.WithPitchOffset(1.5f).WithVolumeScale(0.5f), Projectile.position);
                        if (Main.myPlayer == Projectile.owner)
                        {
                            gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 60, 20);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), gunPos, RedeHelper.PolarVector(30, Projectile.rotation), ProjectileType<OS_BallLightning_F>(), Projectile.damage * 2, Projectile.knockBack, Owner.whoAmI, 0, 0, Projectile.whoAmI);
                        }
                    }

                    if (Projectile.localAI[1] > 0)
                        if (Main.rand.NextBool(5))
                        {
                            gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 30, 12);
                            var pos = gunPos + RedeHelper.PolarVector(Main.rand.NextFloat(5, 45) * Projectile.spriteDirection, Projectile.rotation);
                            var vel = RedeHelper.PolarVector(20 * Projectile.spriteDirection, Projectile.rotation + 1.57f);
                            ParticleSystem.NewParticle(pos - vel / 2, vel, new ElectricParticle(8, 20, 1f), new Color(255, 100, 100, 0), 1);
                        }

                    if (Projectile.localAI[1] == 60)
                    {
                        SoundEngine.PlaySound(CustomSounds.ElectricNoise.WithVolumeScale(0.8f), Projectile.position);
                        Owner.velocity -= RedeHelper.PolarVector(8 * Owner.direction, Projectile.rotation);
                        bigGunFlareOpacity += 1f;
                    }

                    if (Projectile.localAI[1] >= 120)
                    {
                        if (Projectile.OwnedLocally && Main.mouseRight && BasePlayer.ReduceMana(Owner, mana * 5))
                        {
                            Projectile.localAI[1] = 0;
                            Projectile.netUpdate = true;
                            break;
                        }
                        Projectile.Kill();
                    }
                    break;
            }
        }
        private float AimResponsiveness = 0.2f;
        private void UpdatePlayerVisuals(Player player, Vector2 playerHandPos)
        {
            Projectile.Center = playerHandPos;
            Projectile.spriteDirection = Projectile.direction;

            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();

            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;
        }
        private void UpdateAim(Vector2 source, float speed)
        {
            Vector2 aim = Vector2.Normalize(Main.MouseWorld - source);
            if (aim.HasNaNs())
                aim = -Vector2.UnitY;

            aim = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(Projectile.velocity), aim, AimResponsiveness));
            aim *= speed;

            if (aim != Projectile.velocity)
                Projectile.netUpdate = true;
            Projectile.velocity = aim;
        }

        Asset<Texture2D> glowTex;
        float bigGunFlareOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glowTex ??= Request<Texture2D>(Texture + "_Glow");
            Rectangle rect = texture.Frame(1, 15, 0, Projectile.frame);
            Vector2 drawOrigin = new Vector2(rect.Size().X * (Owner.direction == 1 ? 0.1f : 0.9f), rect.Size().Y * 0.5f);
            Vector2 v = RedeHelper.PolarVector(10, Projectile.velocity.ToRotation()) + RedeHelper.PolarVector(-16 * Owner.direction, Projectile.velocity.ToRotation() + MathHelper.PiOver2);
            Vector2 pos = Projectile.Center - v;

            Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            Main.EntitySpriteDraw(glowTex.Value, pos - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);

            if (bigGunFlareOpacity > 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                var shakeAmt = RedeHelper.Spread(bigGunFlareOpacity * 2);
                Vector2 gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 40, 10) + shakeAmt;

                Main.EntitySpriteDraw(CommonTextures.RedEyeFlare.Value, gunPos - Main.screenPosition, null, Color.White * bigGunFlareOpacity * 2, 0, CommonTextures.RedEyeFlare.Size() / 2, 2f * bigGunFlareOpacity, 0, 0);
                Main.EntitySpriteDraw(CommonTextures.RedEyeFlare.Value, gunPos - Main.screenPosition, null, Color.Red * 0.4f * bigGunFlareOpacity * 2, 0, CommonTextures.RedEyeFlare.Size() / 2, 1f * bigGunFlareOpacity, 0, 0);
                Main.EntitySpriteDraw(CommonTextures.BigFlare.Value, gunPos - Main.screenPosition, null, Color.IndianRed * bigGunFlareOpacity * 2, 0, CommonTextures.BigFlare.Size() / 2, 1f * bigGunFlareOpacity, 0, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
    }
}