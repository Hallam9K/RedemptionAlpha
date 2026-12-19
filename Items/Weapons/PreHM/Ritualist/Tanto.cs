using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using System;
using System.Runtime.InteropServices;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class Tanto : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 34;
            Item.height = 32;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(gold: 1);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 24;
            Item.useTime = 24;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 25;
            Item.damage = 16;
            Item.knockBack = 4;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<Tanto_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity += velocity.RotatedByRandom(0.2f);
            Vector2 Offset = Vector2.Normalize(velocity) * 50f;
            position += Offset;
        }
    }
    public class Tanto_Slash : RitDaggerProjectile
    {
        public bool slash;

        public bool lunge;

        public ref float Timer => ref Projectile.ai[0];
        public Player Player => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = false;
            slashLength = 140;
            particleColor = Color.DimGray;
            particleScale = 1;
            dustType = 228;
        }
        public override void BasicDaggerAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Player.direction = directionLock;
            Player.itemRotation -= MathHelper.ToRadians(-15f * Player.direction);

            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (Projectile.frame > 1)
                    Projectile.friendly = false;
                if (Projectile.frame++ > 4)
                    Projectile.Kill();
            }

            Projectile.spriteDirection = Player.direction;
            Projectile.alpha = 0;
            squish += 0.04f;

            Vector2 positionVector = Vector2.Normalize(Projectile.velocity) * slashLength * Projectile.scale;
            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            Projectile.Center = playerCenter + positionVector;

            if (lunge)
            {
                Player.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 30;
                Player.velocity = Projectile.velocity * 10;
                Player.immune = true;
                Player.AddImmuneTime(ImmunityCooldownID.General, 30);
                Player.SyncControls();
                
                lunge = false;

                RedeParticleManager.CreatePulseParticle(playerCenter, Projectile.velocity * -2f, Projectile.velocity.ToRotation() + 1.57f, new Vector2(1, 0.3f) * .35f, Color.DimGray, 5, 0.3f, 10);
            }
        }
        public void ChargeManager()
        {
            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            Projectile.Center = playerCenter + Vector2.UnitX * -4 * Player.direction + Vector2.UnitY * 8;

            if (Main.myPlayer == Player.whoAmI)
            {
                Player.direction = Main.MouseWorld.X > Player.Center.X ? 1 : -1;
                Player.SyncControls();
            }

            Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(-70 * Player.direction));

            float extraRotation = MathF.Min(Timer / 120, 0.4f);
            Projectile.spriteDirection = Player.direction;
            Projectile.rotation = Player.direction == 1 ? MathHelper.Pi + 0.1f + extraRotation : MathHelper.Pi - 0.1f - extraRotation;

            if (Player.controlUseItem)
            {
                Player.heldProj = Projectile.whoAmI;

                if (!lunge)
                {
                    if (Timer >= 30)
                    {
                        SoundEngine.PlaySound(CustomSounds.Slice1 with { Volume = 1 }, Projectile.position);
                        lunge = true;
                    }
                }
                Timer += Owner.GetWeaponAttackSpeed(Owner.HeldItem);
                Timer = MathHelper.Clamp(Timer, 0, 30);

                Player.SyncControls();
            }
            else if (!slash)
            {
                directionLock = Player.direction;
                if (Main.myPlayer == Player.whoAmI)
                {
                    Projectile.velocity = playerCenter.DirectionTo(Main.MouseWorld);
                    Projectile.netUpdate = true;
                }

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = slicePitch, MaxInstances = 0 }, Projectile.position);
                    SoundEngine.PlaySound(SoundID.Item1 with { Volume = 1 }, Projectile.position);
                }
                Player.itemRotation = MathHelper.ToRadians(-90f * Player.direction);
                Projectile.alpha = 255;
                Projectile.friendly = true;
                slash = true;
            }
        }
        public override void AI()
        {
            Player.itemTime = 2;
            Player.itemAnimation = 2;

            if (!slash)
                ChargeManager();
            else
                BasicDaggerAI();
        }
        public float damageReduction;
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1 + (Timer / 30f);
            modifiers.FinalDamage *= 1 - damageReduction;
            damageReduction += 0.1f;

            if (Player.direction == target.spriteDirection)
            {
                modifiers.FinalDamage *= 2f;
                RitualistPlayer.SpawnRitSpirit(Mod, target, Player, 1f);
                SoundEngine.PlaySound(SoundID.NPCHit18, Projectile.position);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
        public void DrawCharge(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/PreHM/Ritualist/Tanto").Value;
            Rectangle rect = texture.Frame();
            Vector2 drawOrigin = rect.Size() * 0.5f;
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
        public override bool PreDraw(ref Color lightColor)
        {
            if (slash)
                DaggerDraw(ref lightColor, Color.White);
            else
                DrawCharge(ref lightColor);
            return false;
        }
    }
}

