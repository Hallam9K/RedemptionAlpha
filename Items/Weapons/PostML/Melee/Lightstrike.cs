using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class Lightstrike : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            ItemID.Sets.Spears[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 74;
            Item.height = 74;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 30);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.reuseDelay = 14;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.channel = true;

            // Weapon Properties
            Item.damage = 650;
            Item.knockBack = 5;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 3.7f;
            Item.shoot = ProjectileType<LightstrikeHoldout>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<StunnedDebuff>());
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BrokenArmorDebuff>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(12)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ProjectileType<LightstrikeHoldout>()] < 1;
        }
    }
    public class LightstrikeHoldout : TrueMeleeProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Length => ref Projectile.localAI[0];
        public ref float Timer => ref Projectile.localAI[1];
        private Vector2 startVector;
        private Vector2 positionVector;
        private bool rotRight;
        public float Timer2;
        public bool thrust = false;
        public Vector2 stabbedPos;
        public bool onHit;
        public NPC stabbed;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/Lightstrike";
        public override void SetStaticDefaults()
        {
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Melee;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.usesOwnerMeleeHitCD = true;

            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            Utils.WriteVector2(writer, startVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            startVector = Utils.ReadVector2(reader);
        }
        public override void AI()
        {
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Projectile.spriteDirection = Owner.direction;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            NPC target = stabbed;

            if (Main.myPlayer == Projectile.owner)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Timer++ < 10)
                        {
                            SoundEngine.PlaySound(SoundID.Item1, Owner.position);
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Slice3 with { Pitch = .2f, Volume = .6f }, Owner.position);
                            if (Projectile.OwnedLocally)
                            {
                                Projectile.velocity = armCenter.DirectionTo(Main.MouseWorld);
                                Owner.ChangeDir(Projectile.velocity.X >= 0 ? 1 : -1);
                                startVector = Projectile.velocity;
                                positionVector = startVector * (60 - Timer * 2);
                                Owner.SyncControls();
                                Projectile.netUpdate = true;
                            }
                        }
                        if (Timer > 1)
                        {
                            Projectile.alpha = 0;
                        }
                        if (Timer == 10)
                        {
                            Length = 100;
                            positionVector = startVector * 60;
                            Projectile.velocity = startVector;
                            Projectile.extraUpdates = 4;
                            Projectile.friendly = true;
                        }
                        if (Timer > 10 && Timer <= 15 * Projectile.MaxUpdates)
                        {
                            Owner.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 40;
                            Owner.velocity = Projectile.velocity * 40;

                            MakeDust();
                            if (Timer % 3 == 0)
                                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Owner.Hitbox), -Owner.velocity, .75f, Color.LightYellow.WithAlpha(0));
                        }
                        if (Timer > 15 * Projectile.MaxUpdates + 5)
                        {
                            Projectile.extraUpdates = 0;
                            Owner.velocity *= 0.1f;
                        }
                        if (Timer >= 15 * Projectile.MaxUpdates + 10)
                        {
                            Projectile.Kill();
                        }
                        if (onHit)
                        {
                            Projectile.timeLeft = 20;
                            Projectile.extraUpdates = 0;
                            Projectile.ai[0]++;
                            if (target.knockBackResist <= 0 || target.buffImmune[BuffType<Stunned2Debuff>()])
                            {
                                Owner.channel = false;
                                Owner.velocity *= 0f;
                                Timer2 = 6;
                                Timer = 1;
                                break;
                            }
                            Timer = 0;
                        }
                        break;
                    case 1:
                        if (Owner.channel)
                        {
                            Owner.velocity *= 0f;
                            Owner.velocity.Y -= Owner.gravity;
                        }
                        else
                        {
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 10);
                            Owner.velocity *= 0.9f;
                            Owner.velocity.Y -= Owner.gravity;
                        }
                        if (stabbed.active)
                            stabbed.AddBuff(BuffType<Stunned2Debuff>(), 2);

                        if (Owner.channel && Timer <= 60 && Timer2 == 0)
                        {
                            Projectile.timeLeft = 20;
                            if (Timer >= 60)
                                Projectile.Kill();
                            Timer++;
                        }
                        if (!Owner.channel && Timer > 0)
                        {
                            Projectile.timeLeft = 2000;
                            int end = target.knockBackResist <= 0 || target.buffImmune[BuffType<Stunned2Debuff>()] ? 10 : 20;
                            if (Timer2 < 6)
                            {
                                positionVector = startVector * (60 - 3 * Timer2);
                            }
                            else if (Timer2 < 8)
                            {
                                positionVector = startVector * (60 + (Timer2 - 5) * 10);
                            }
                            else if (Timer2 == 8 && stabbed.active)
                            {
                                int hitDirection = target.RightOfDir(Owner);
                                float point = 0f;
                                Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
                                Vector2 lineEnd = lineStart + positionVector * 2;
                                float height = Projectile.height * Projectile.scale;
                                if (Collision.CheckAABBvLineCollision(stabbed.Hitbox.TopLeft(), stabbed.Hitbox.Size(), lineStart, lineEnd, height, ref point))
                                {
                                    BaseAI.DamageNPC(target, Projectile.damage * 3, Projectile.knockBack * 10, hitDirection, Projectile, crit: Projectile.HeldItemCrit());
                                    RedeParticleManager.CreateSlashParticle(armCenter + positionVector * 0.75f, positionVector, 2, Color.LightYellow, 8);
                                    thrust = true;
                                }
                            }
                            else if (Timer2 < end)
                            {
                                positionVector = startVector * 60;
                            }
                            if (Timer2 >= end && thrust)
                                Projectile.ai[0]++;
                            if (Timer2++ >= end && !thrust)
                                Projectile.Kill();
                        }
                        break;
                    case 2:
                        Projectile.friendly = false;
                        if (target.Center.X < Owner.Center.X)
                            rotRight = true;

                        Owner.velocity = target.Center.DirectionTo(Owner.Center) * 10;
                        Owner.velocity.Y -= 8;
                        Owner.fullRotation = rotRight ? -1 : 1;
                        Owner.fullRotationOrigin = new Vector2(10, 20);

                        Projectile.ai[0]++;
                        break;
                    case 3:
                        if (Projectile.ai[1]++ < 20 && Owner.velocity.Y != 0)
                        {
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 10);

                            Owner.fullRotation += rotRight ? 0.05f : -0.05f;
                            Owner.fullRotationOrigin = new Vector2(10, 20);
                        }
                        else
                            Projectile.Kill();
                        break;
                }
            }

            Vector2 offsetVec = armCenter - Owner.MountedCenter;
            Vector2 rotationCenter = armCenter + offsetVec * -1 + new Vector2(Owner.direction * -4, -4);
            Projectile.Center = rotationCenter + positionVector * Owner.GetAdjustedItemScale(Owner.HeldItem);

            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - rotationCenter).ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - rotationCenter).ToRotation() + 3 * MathHelper.PiOver4;

            Owner.SetCompositeArmFront(true, Length >= 90 ? Player.CompositeArmStretchAmount.Full : Player.CompositeArmStretchAmount.Quarter, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.3f, Projectile.Opacity * 0.6f, Projectile.Opacity * 0.3f);
        }
        public override void OnKill(int timeLeft)
        {
            Owner.fullRotation = 0f;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 lineEnd = lineStart + positionVector * 1.5f;
            float height = Projectile.height * Projectile.scale;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, height, ref point))
                return true;
            return false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            target.AddBuff(BuffType<BrokenArmorDebuff>(), 1200);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            stabbed ??= target;
            if (Projectile.ai[0] == 0 && target.active)
            {
                onHit = true;
                Vector2 drawPos = Vector2.Lerp(target.Center, Projectile.Center, 0.5f);
                Vector2 vel = Vector2.One.RotateRandom(6.28f);
                RedeParticleManager.CreateSlashParticle(drawPos, vel * 20, 1, Color.Gold, 8);
                RedeParticleManager.CreateSlashParticle(drawPos, vel.RotatedBy(1.57f) * 20, 1, Color.Gold, 8);
                RedeParticleManager.CreateSlashParticle(drawPos, vel * 20, 1, Color.White, 8);
                RedeParticleManager.CreateSlashParticle(drawPos, vel.RotatedBy(1.57f) * 20, 1, Color.White, 8);
            }
            if (Projectile.ai[0] == 1 && Timer2 == 8)
            {
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .7f, Pitch = .3f }, Projectile.position);
                Owner.RedemptionScreen().ScreenShakeIntensity += 2;
                Vector2 oldVel = positionVector.SafeNormalize(default);
                for (int i = 0; i < 10; i++)
                {
                    Vector2 vel = oldVel.RotateRandom(0.5f) * 60;
                    Vector2 pos = Projectile.Center + vel;
                    Dust d = Dust.NewDustPerfect(pos, DustType<DustSpark2>(), vel * Main.rand.NextFloat(0.04f, 0.2f), 0, new Color(255, 230, 60), 2);
                    d.noGravity = true;
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 armCenter = Owner.MountedCenter + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector * Projectile.scale;
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            rect.Offset((int)(0f - Main.screenPosition.X), (int)(0f - Main.screenPosition.Y));
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, Color.White * 0f);
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
            SpriteEffects dir = SpriteEffects.None;
            float angle = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + MathHelper.PiOver4;
            if (Owner.direction > 0)
            {
                dir = SpriteEffects.FlipHorizontally;
                angle -= (float)Math.PI / 2f;
            }
            if (Owner.gravDir == -1f)
            {
                if (Projectile.direction == 1)
                {
                    dir = SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
                    angle -= (float)Math.PI / 2f;
                }
                else if (Projectile.direction == -1)
                {
                    dir = SpriteEffects.FlipVertically;
                    angle += (float)Math.PI / 2f;
                }
            }

            Vector2 value2 = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            float Hitbox = 1.2f;
            int end = 20;
            if (stabbed is not null)
                end = stabbed.knockBackResist <= 0 || stabbed.buffImmune[BuffType<Stunned2Debuff>()] ? 10 : 20;
            float num4 = Utils.Remap(Timer2, end, end / 3f, 0f, 1f);
            float num5 = Utils.Remap(num4, 0f, 0.3f, 0f, 1f) * Utils.Remap(num4, 0.3f, 1f, 1f, 0f);
            num5 = 1f - (1f - num5) * (1f - num5);
            Vector2 vector3 = Projectile.Center + new Vector2(0f, Projectile.gfxOffY);
            Vector2.Lerp(value2, vector3, 1.1f);
            Texture2D value3 = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Vector2 origin = value3.Size() / 2f;
            Color color = new(255, 231, 108, 0);
            float num6 = angle - (float)Math.PI / 4f * Projectile.spriteDirection;
            Vector2 vector2 = Projectile.Center + new Vector2(0f, Projectile.gfxOffY);
            if (Owner.gravDir < 0f)
            {
                num6 -= (float)Math.PI / 2f * Projectile.spriteDirection;
            }
        }
        public void MakeDust()
        {
            Vector2 unitVel = Projectile.velocity.SafeNormalize(default);
            Vector2 position = Projectile.Center + (unitVel * 50f);
            Dust dust = Main.dust[Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Sandnado)];
            dust.position = position;
            dust.velocity = (unitVel.RotatedBy(1.57f) * 6f) + (unitVel * 10f);
            dust.position -= dust.velocity;
            dust.fadeIn = 0.5f;
            dust.noGravity = true;
            dust = Main.dust[Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.Sandnado)];
            dust.position = position;
            dust.velocity = (unitVel.RotatedBy(-1.57f) * 6f) + (unitVel * 10f);
            dust.position -= dust.velocity;
            dust.fadeIn = 0.5f;
            dust.noGravity = true;

            if (Timer % 4 == 3)
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Owner.Hitbox), -unitVel * 30, 1, Color.LightYellow.WithAlpha(0), extension: 100);
        }
    }
}
