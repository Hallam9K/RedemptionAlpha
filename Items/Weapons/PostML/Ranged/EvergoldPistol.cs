using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PostML.Ammo;
using Redemption.Rarities;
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
    public class EvergoldPistol : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 1000;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 58;
            Item.height = 24;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<EvergoldPistol_Proj>();
            Item.useAmmo = AmmoID.Bullet;
            Item.shootSpeed = 7;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<StunnedDebuff>());
        }
        public override bool CanConsumeAmmo(Item ammo, Player player) => player.ItemUsesThisAnimation != 0;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, ProjectileType<EvergoldPistol_Proj>(), damage, knockback, player.whoAmI);
            return false;
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-2, 0);
        }
    }
    public class EvergoldPistol_Proj : TrueMeleeProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Case => ref Projectile.ai[0];
        public ref float shot => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.localAI[0];
        public ref float Timer2 => ref Projectile.localAI[1];
        public ref float Charge => ref Projectile.localAI[2];

        private float offset;

        private float rotOffset;

        private int bullet = 1;

        public override string Texture => "Redemption/Items/Weapons/PostML/Ranged/EvergoldPistol";
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 58;
            Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 1;
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
            }

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);
            Projectile.timeLeft = 2;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
            maxTime = (int)MathF.Min(Owner.TotalUseTime, maxTime);

            Vector2 gunPos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 21, -6);
            if (Projectile.OwnedLocally)
            {
                switch (Case)
                {
                    case 0:
                        if (++Projectile.frameCounter >= 5)
                        {
                            Projectile.frameCounter = 0;
                            if (++Projectile.frame >= 2)
                                Projectile.frame = 0;
                        }

                        if (++Charge % maxTime == 0 && !Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.WindUp, Projectile.position);
                            shot++;
                        }
                        if (Charge >= maxTime * 6)
                        {
                            Case = 1;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.ShootChange, Projectile.position);
                        }
                        if (!Owner.channel)
                        {
                            Case = 1;
                        }
                        break;
                    case 1:
                        offset -= 5;
                        rotOffset += 0.1f;
                        if (Timer++ == 0)
                        {
                            if (Projectile.localAI[1]++ % (maxTime / 6) == 0 && shot > 0)
                            {
                                shot--;
                                if (Owner.PickAmmo(Owner.HeldItem, out bullet, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId, Main.rand.NextBool(3)))
                                {
                                    if (bullet == ProjectileID.Bullet)
                                        bullet = ProjectileType<EvergoldBullet_Proj>();

                                    offset = 5;
                                    rotOffset = -0.35f;
                                    SoundEngine.PlaySound(CustomSounds.Gun1 with { Volume = .75f }, Projectile.position);

                                    Vector2 pos = Projectile.Center + RedeHelper.PolarVector(8, (Owner.Center - Main.MouseWorld).ToRotation() + MathHelper.PiOver2 * Owner.direction);
                                    Vector2 vel = RedeHelper.PolarVector(shootSpeed, (Main.MouseWorld - gunPos).ToRotation());
                                    int a = Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, vel, bullet, Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                                    Main.projectile[a].usesLocalNPCImmunity = true;

                                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.Center + RedeHelper.PolarVector(50, (Owner.Center - Main.MouseWorld).ToRotation() + MathHelper.Pi), vel, ProjectileType<EvergoldPistolBlankShot>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, Projectile.whoAmI);
                                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.UnitY.RotateRandom(0.25f) * -3, Find<ModGore>("Redemption/AncientCoinGore").Type, 1);

                                    for (int i = 0; i < 16; i++)
                                    {
                                        Dust d = Dust.NewDustPerfect(pos, DustID.SandSpray);
                                        d.position += Projectile.velocity.SafeNormalize(Vector2.Zero) * 32;
                                        d.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(0.5f) * Main.rand.NextFloat(4, 12);
                                        d.color = new Color(255, 230, 60) * 0.8f;
                                        d.scale = 1;
                                        d.noGravity = true;
                                    }
                                }
                            }
                        }
                        if (Timer >= 2 && shot > 0)
                        {
                            Timer = 0;
                        }
                        if (Timer >= 10)
                            Projectile.Kill();
                        break;
                }
            }

            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;
            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;

            offset = MathHelper.Clamp(offset, 0, 20);
            rotOffset = MathHelper.Clamp(rotOffset, -1, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();

            Vector2 drawOrigin = new Vector2(rect.Size().X * (Owner.direction == 1 ? 0.2f : 0.8f), rect.Size().Y * 0.5f);
            Vector2 pos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * offset;

            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class EvergoldPistolBlankShot : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Textures/GunFlash";
        private Player player => Main.player[Projectile.owner];

        public override void SetSafeDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.timeLeft = 8;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            target.AddBuff(BuffType<BrokenArmorDebuff>(), 1200);
            if (target.knockBackResist <= 0)
                target.AddBuff(BuffType<Stunned2Debuff>(), 10);
            else
                target.AddBuff(BuffType<StunnedDebuff>(), 60);
            target.RedemptionGuard().GuardPoints = 0;
            modifiers.FinalDamage *= 3;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(CustomSounds.Gun3 with { Volume = 0.5f }, Projectile.position);
            player.RedemptionScreen().ScreenShakeIntensity += 5;
            player.immune = true;
            player.immuneTime = (int)MathHelper.Max(player.immuneTime, 30);
            player.velocity -= RedeHelper.PolarVector(2, (Main.MouseWorld - player.Center).ToRotation());
            Vector2 dir = target.Center.DirectionFrom(player.Center).SafeNormalize(default);
            for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(target.Center, 2, 2, DustType<DustSpark2>(), dir.X * 3f, dir.Y * 3f, 0, new Color(255, 230, 60) * 0.8f, Scale: 2);
                Main.dust[d].noGravity = true;
            }
        }

        private bool parried;
        public override void AI()
        {
            Projectile pistol = Main.projectile[(int)Projectile.ai[0]];
            if (parried)
                pistol.ai[1] = 6;
            bool parryActive = true;
            ProjHelper.SwordClashFriendly(Projectile, player, ref parried);
            player.Redemption().CreateParryWindow(Projectile.Redemption().swordHitbox, ref parryActive);
            Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, true);
            Projectile.Center = vector + new Vector2(0, -4) + RedeHelper.PolarVector(80 * Projectile.spriteDirection, (vector + new Vector2(0, -4)).DirectionTo(Main.MouseWorld).ToRotation()); ;
        }

        public float rotation;
        public Vector2 firePos;
        public override void OnSpawn(IEntitySource source)
        {
            Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, true);
            Projectile.Center = vector + new Vector2(0, -4) + RedeHelper.PolarVector(80 * Projectile.spriteDirection, (vector + new Vector2(0, -4)).DirectionTo(Main.MouseWorld).ToRotation()); ;
            Projectile.velocity *= 0;
            rotation = vector.DirectionTo(Main.MouseWorld).ToRotation();
            firePos = vector + new Vector2(0, -8) + RedeHelper.PolarVector(60 * Projectile.spriteDirection, (vector + new Vector2(0, -8)).DirectionTo(Main.MouseWorld).ToRotation());
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rectangle = texture.Frame(1, 4);
            Vector2 origin = new(0, rectangle.Size().Y / 2);
            Vector2 pos = firePos;
            float num = MathHelper.Max(Projectile.timeLeft - 4, 0);
            Vector2 scale = new(1 + 0.5f * num / 4, 2f * num / 4);
            Main.spriteBatch.Draw(texture.Value, pos - Main.screenPosition, texture.Frame(1, 4, 0, 3), Color.LightYellow, rotation, origin, scale, spriteEffects, 0f);

            Color color = Color.White with { A = 0 } * .25f;
            Main.spriteBatch.Draw(texture.Value, pos - Main.screenPosition, texture.Frame(1, 4, 0, 0), color, rotation, origin, scale * 1.1f, spriteEffects, 0f);
            Main.spriteBatch.Draw(texture.Value, pos - Main.screenPosition, texture.Frame(1, 4, 0, 0), color, rotation, origin, scale, spriteEffects, 0f);
            Main.spriteBatch.Draw(texture.Value, pos - Main.screenPosition, texture.Frame(1, 4, 0, 1), color, rotation, origin, scale, spriteEffects, 0f);
            Main.spriteBatch.Draw(texture.Value, pos - Main.screenPosition, texture.Frame(1, 4, 0, 2), color, rotation, origin, scale, spriteEffects, 0f);

            return false;
        }
    }
}