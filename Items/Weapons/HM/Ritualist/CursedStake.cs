using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class CursedStake : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 46;
            Item.height = 42;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(0, 6, 76);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 36;
            Item.useTime = 36;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 100;
            Item.damage = 75;
            Item.crit = 20;
            Item.knockBack = 7;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 15f;
            Item.shoot = ProjectileType<CursedStake_Stake>();
        }
        public override bool WeaponPrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.ownedProjectileCounts[Item.shoot] < 1)
            {
                Projectile.NewProjectile(source, position + Vector2.UnitY * -10, velocity, type, damage, knockback, player.whoAmI, -1);
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<CursedStake_Mallet>(), damage, knockback, player.whoAmI);
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<WoodenStake>()
                .AddIngredient(ItemID.SpookyWood, 100)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
    public class CursedStake_Stake : ModProjectile
    {
        public Player Player => Main.player[Projectile.owner];
        public NPC TargetLocked => Main.npc[(int)TargetIndex];
        public ref float TargetIndex => ref Projectile.ai[0];
        public ref float AttackState => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public Vector2 positionLocked;
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;

            Projectile.tileCollide = true;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 20;
            Projectile.height = 20;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 600;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(positionLocked);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            positionLocked = reader.ReadVector2();
        }
        public override bool ShouldUpdatePosition() => AttackState == 0;
        public override void AI()
        {
            if (Timer == 0)
            {
                Projectile.spriteDirection = Player.direction;
                Projectile.velocity *= 15;
                Projectile.netUpdate = true;
            }
            switch (AttackState)
            {
                case 0:
                    if (Timer > 30)
                    {
                        Projectile.Kill();
                    }
                    break;
                case 1:
                    if (!RedeHelper.AttachToNPC(TargetLocked))
                        Projectile.Kill();

                    Projectile.Center = TargetLocked.Center + positionLocked;
                    CheckCollide();
                    break;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            Timer++;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (AttackState == 0)
            {
                AttackState = 1;
                TargetIndex = target.whoAmI;
                positionLocked = Projectile.Center - target.Center - Projectile.velocity;
                Projectile.tileCollide = false;
                Projectile.netUpdate = true;
            }
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            float rotation = Projectile.rotation + MathHelper.PiOver4;

            if (AttackState == 1)
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, new Rectangle?(rect), RedeColor.COLOR_GLOWPULSE * Projectile.Opacity, rotation, origin, Projectile.scale, 0);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (AttackState == 1)
            {
                if (RedeHelper.AttachToNPC(TargetLocked))
                {
                    if (TargetLocked.behindTiles)
                        behindNPCsAndTiles.Add(index);
                    else
                        behindNPCs.Add(index);
                    return;
                }
            }
            behindProjectiles.Add(index);
        }
        public override void OnKill(int timeLeft)
        {
            Vector2 usePos = Projectile.position;
            Vector2 rotVector = Projectile.rotation.ToRotationVector2();
            usePos += rotVector * 16f;
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustDirect(usePos, Projectile.width, Projectile.height, DustID.SpookyWood);
                dust.position = (dust.position + Projectile.Center) / 2f;
                dust.velocity += rotVector * 2f;
                dust.velocity *= 0.5f;
                dust.noGravity = true;
                usePos -= rotVector * 8f;
            }
        }
        public void CheckCollide()
        {
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (!proj.friendly || !(proj.type == ProjectileType<CursedStake_Mallet>()))
                    continue;

                Rectangle projHitbox = Projectile.getRect();
                Rectangle targetHitbox = proj.getRect();

                if (projHitbox.Intersects(targetHitbox))
                {
                    Colliding();
                    proj.Kill();
                }
            }
        }
        public void Colliding()
        {
            SoundEngine.PlaySound(CustomSounds.Slam2.WithVolumeScale(2), Projectile.position);
            if (RedeHelper.AttachToNPC(TargetLocked))
            {
                int hitDirection = TargetLocked.RightOfDir(Player);
                BaseAI.DamageNPC(TargetLocked, Projectile.damage * 10, Projectile.knockBack * 5, hitDirection, Projectile, crit: Projectile.HeldItemCrit());
            }

            Vector2 dir = Projectile.velocity.SafeNormalize(default);
            Color c = new(200, 100, 20, 255);
            RedeParticleManager.CreatePulseParticle(Projectile.Center + dir * 5, dir * 0.1f, dir.ToRotation(), new Vector2(0.35f, 0.6f) * 3f / 2, c, 10, 0.9f, 10);
            RedeParticleManager.CreatePulseParticle(Projectile.Center - dir * 5, dir * 0.1f, dir.ToRotation(), new Vector2(0.35f, 0.6f) * 2f / 2, c, 10, 0.9f, 10);
            RedeParticleManager.CreateImpactParticle(Projectile.Center + dir * 15, dir * 15, 0.75f, c, 6, 0f, 5);

            c = new(20, 20, 25, 255);
            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(2f, 4f);
                Vector2 pos = Projectile.Center;
                Vector2 vel = dir.RotatedBy(randomRotation) * randomVel * 12;
                RedeParticleManager.CreateSharpParticle(pos, vel, 1, c, 12);
            }

            RitualistPlayer.SpawnRitSpirit(Mod, TargetLocked, Player, 5f);
            Projectile.Kill();
        }
    }
    public class CursedStake_Mallet : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        public ref float AttackState => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public Vector2 positionVector;
        public Vector2 startVector;
        public float Rot;
        public float Length;
        public float progress;
        public float dirOffset;
        public int dirLock;
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;

            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.alpha = 255;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(startVector);
            writer.Write(Rot);
            writer.Write(Length);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            startVector = reader.ReadVector2();
            Rot = reader.ReadSingle();
            Length = reader.ReadSingle();
        }
        private int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.velocity *= 0;
                Length = 40;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            progress = Timer / (maxTime * Projectile.MaxUpdates);

            if (AttackState == 0)
            {
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Quarter, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);
                if (Projectile.OwnedLocally)
                {
                    Owner.ChangeDir(Main.MouseWorld.X < Owner.Center.X ? -1 : 1);
                    Owner.SyncControls();
                    Projectile.netUpdate = true;
                }
                Projectile.spriteDirection = Owner.direction;
                if (Projectile.spriteDirection == 1)
                {
                    dirOffset = 3 * MathHelper.PiOver4;
                    Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + MathHelper.PiOver4;
                }
                else
                {
                    dirOffset = -MathHelper.PiOver4;
                    Projectile.rotation = (Projectile.Center - armCenter).ToRotation() + 3 * MathHelper.PiOver4;
                }
                Projectile.Center = armCenter + positionVector + startVector * 10 * dirLock;

                if (Timer == 0)
                {
                    dirLock = Owner.direction;
                    startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() - (dirOffset + 0.6f) * Projectile.spriteDirection);
                }
                if (progress < 0.35f)
                {
                    Rot = -MathHelper.ToRadians(120 + 100f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(Rot) * Length * Projectile.spriteDirection;
                }
                else if (progress < 0.45f)
                {
                    Rot = MathHelper.ToRadians(120 + 100f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(Rot) * Length * Projectile.spriteDirection;
                }
                else
                {
                    Timer = 0;
                    AttackState = 1;
                    if (Projectile.OwnedLocally)
                        Projectile.velocity = Projectile.Center.DirectionTo(Main.MouseWorld).SafeNormalize(Vector2.Zero) * 24f;

                    SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.6f }, Owner.position);
                    Projectile.extraUpdates = 1;
                    Projectile.friendly = true;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                Projectile.rotation += 0.4f * Owner.direction;
                if (Timer > 20)
                {
                    Projectile.tileCollide = true;
                    Projectile.velocity.Y += 0.5f;
                    Projectile.velocity.X *= 0.98f;
                }
                else if (Timer > 30)
                    Projectile.Kill();
            }
            if (Timer > 2)
                Projectile.alpha = 0;

            Timer++;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(-Owner.direction * 4, -4);
            Vector2 drawPos = Projectile.Center + RedeHelper.PolarVector(10, (Projectile.Center - armCenter).ToRotation());
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale * 1.5f, spriteEffects, 0);
            return false;
        }
    }
}
