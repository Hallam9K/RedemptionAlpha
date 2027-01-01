using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.CrossMod;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using ReLogic.Utilities;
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
    public class OverclockOperandi : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;

            ThoriumHelper.AddMartianItemID(Type);
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 40;
            Item.height = 38;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 10);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 100;
            Item.damage = 100;
            Item.crit = 20;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<OverclockOperandi_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
                Projectile.NewProjectile(source, position, velocity, ProjectileType<OverclockOperandi_Slash>(), damage, knockback, player.whoAmI, 1);
            else if (player.ownedProjectileCounts[ProjectileType<OverclockOperandi_Slash>()] <= 0)
                Projectile.NewProjectile(source, position, velocity, ProjectileType<OverclockOperandi_Slash>(), damage, knockback, player.whoAmI, 0);
            return false;
        }
        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Item.noUseGraphic);
        }
        public override void NetReceive(BinaryReader reader)
        {
            Item.noUseGraphic = reader.ReadBoolean();
        }
    }
    public class OverclockOperandi_Slash : RitDaggerProjectile
    {
        private bool slash;
        private SlotId loop;
        private ActiveSound sound;
        public ref float Timer => ref Projectile.ai[2];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = false;
            slicePitch = -.1f;
            slashLength = 150;
        }
        private int maxTime;
        private float speedBonus;
        public override void OnSpawnLocal()
        {
            maxTime = Owner.TotalUseTime;
            speedBonus = 24f / maxTime;

            if (Projectile.ai[0] == 1)
            {
                Owner.itemRotation = MathHelper.ToRadians(-60f * Owner.direction);
                if (sound == null && !Main.dedServ)
                    loop = SoundEngine.PlaySound(CustomSounds.ElectricLoop with { Volume = 1f, Pitch = 0.1f }, Projectile.position);
            }
        }
        public override void BasicDaggerAI()
        {
            Owner.direction = directionLock;
            Owner.itemRotation -= MathHelper.ToRadians(-15f * directionLock);

            Projectile.spriteDirection = Owner.direction;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.scale = MathF.Min(MathHelper.Lerp(1, 3, Timer / 60f), 3);
            Projectile.width = (int)(28 * Projectile.scale);
            Projectile.height = Projectile.width / 4;
            Projectile.alpha = 0;

            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame > 1)
                    Projectile.friendly = false;
                if (Projectile.frame++ > 4)
                    Projectile.Kill();
            }

            squish += 0.04f;

            Vector2 positionVector = Vector2.Normalize(Projectile.velocity) * slashLength * Projectile.scale;
            Projectile.Center = Owner.MountedCenter + positionVector;
        }
        public void AltFunctionManager()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            if (Main.myPlayer == Owner.whoAmI)
            {
                if (Main.mouseRight)
                {
                    SoundEngine.TryGetActiveSound(loop, out sound);

                    Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter);
                    Projectile.spriteDirection = Owner.direction;
                    Projectile.netUpdate = true;

                    Owner.heldProj = Projectile.whoAmI;
                    Owner.itemTime = 2;
                    Owner.itemAnimation = 2;
                    Owner.itemRotation = MathHelper.ToRadians(-90f * directionLock);
                    Owner.SyncControls();
                    Owner.GetModPlayer<RitualistPlayer>().SpiritGaugeCD = Owner.GetModPlayer<RitualistPlayer>().SpiritGaugeCDMax;
                    Owner.GetModPlayer<RitualistPlayer>().SpiritGauge += 30;
                    Owner.AddBuff(BuffType<OverclockDebuff>(), 2);
                }
                else
                    Projectile.Kill();
            }
        }
        private bool charge;
        public void ChargeManager()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + Vector2.UnitX * -4 + Vector2.UnitY * 5;

            if (Main.myPlayer == Owner.whoAmI)
            {
                Owner.direction = Main.MouseWorld.X > Owner.Center.X ? 1 : -1;
                Owner.SyncControls();
            }

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(-70 * Owner.direction));

            float extraRotation = MathF.Min(Timer / 120, 0.4f);
            Projectile.spriteDirection = Owner.direction;
            Projectile.rotation = Owner.direction == 1 ? MathHelper.Pi + 0.1f + extraRotation : MathHelper.Pi - 0.1f - extraRotation;

            if (Owner.controlUseItem)
            {
                Owner.heldProj = Projectile.whoAmI;

                Vector2 dir = Vector2.UnitX.RotateRandom(6.28f);
                Vector2 spawnPos = Projectile.Center + dir * Main.rand.NextFloat(80, 90);
                Vector2 endPos = Projectile.Center + dir * 40;
                if (Timer < 60)
                    RedeParticleManager.CreateChargeParticle(spawnPos, endPos, 2, new(100, 255, 255), 16, Owner, 30);

                if (!charge)
                {
                    if (Timer >= 60)
                        charge = true;

                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.Item15 with { Volume = 1 }, Projectile.position);
                }
                Timer += speedBonus;
                Timer = MathHelper.Clamp(Timer, 0, 60);

                Owner.SyncControls();
            }
            else if (!slash)
            {
                directionLock = Owner.direction;
                if (Main.myPlayer == Owner.whoAmI)
                {
                    Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                    Projectile.netUpdate = true;
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = slicePitch, MaxInstances = 0 }, Projectile.position);

                Owner.itemRotation = MathHelper.ToRadians(-90f * directionLock);
                Projectile.alpha = 255;
                Projectile.friendly = true;
                slash = true;
            }
        }
        public override void AI()
        {
            if (Projectile.ai[0] == 1)
            {
                AltFunctionManager();
            }
            else
            {
                if (!slash)
                    ChargeManager();
                else
                    BasicDaggerAI();
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 1 + (Timer / 10f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 180);

        }
        public override bool DaggerCollision(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1 + Projectile.scale * 0.05f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                RedeParticleManager.CreateDaggerSlashParticle(drawPos, Vector2.Zero, 1 + 0.25f * Projectile.scale, Color.LightSteelBlue, 156);
                RedeParticleManager.CreateSlashParticle(drawPos, Projectile.velocity * 60 * Projectile.scale, (1 + Projectile.scale) * 0.5f, Color.LightSteelBlue, 12);
                RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2f, new(161, 255, 253, 255));
                for (int i = 0; i < 3; i++)
                {
                    int maxTime = Main.rand.Next(20, 30);
                    float maxDist = 100 + 50 * (Timer / 60f);
                    Vector2 direction = Owner.Center.DirectionTo(Projectile.Center).RotateRandom(0.5f);
                    ParticleSystem.NewParticle(drawPos, direction * maxDist, new ElectricParticle(maxTime, 60, 0.5f), Color.LightCyan, 1);
                }
                return true;
            }
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (sound != null)
            {
                sound.Stop();
                loop = SlotId.Invalid;
            }
        }
        public void DrawCharge(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/HM/Ritualist/OverclockOperandi").Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
        }
        public override void DaggerDraw(ref Color lightColor, Color color)
        {
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2f;
            Vector2 scale = new Vector2(1 + squish, 0.75f - squish) * Projectile.scale;
            Vector2 drawPos = Projectile.Center - Vector2.Normalize(Projectile.velocity) * rect.Size().X / 2f * Projectile.scale - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, scale, effects, 0);
        }
        private void DrawDaggerHolding(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/HM/Ritualist/OverclockOperandi").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawPos = Projectile.Center + new Vector2(Projectile.spriteDirection * 20, -20) - Main.screenPosition;
            drawPos.X = (int)drawPos.X;
            drawPos.Y = (int)drawPos.Y;
            Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, 1, effects, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[0] == 0)
            {
                if (slash)
                    DaggerDraw(ref lightColor, Color.White);
                else
                    DrawCharge(ref lightColor);
            }
            else
                DrawDaggerHolding(ref lightColor);
            return false;
        }
    }
}
