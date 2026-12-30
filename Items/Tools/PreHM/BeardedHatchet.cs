using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.Projectiles.Melee;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PreHM
{
    public class BeardedHatchet : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 11;
            Item.DamageType = DamageClass.Melee;
            Item.width = 36;
            Item.height = 36;
            Item.useTime = 25;
            Item.useAnimation = 18;
            Item.axe = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 5;
            Item.value = 6550;
            Item.rare = ItemRarityID.White;
            Item.UseSound = null;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.channel = true;
            Item.shootSpeed = 5f;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<BeardedHatchet_Proj>();
            Item.Redemption().TechnicallyAxe = true;
        }
        public override bool MeleePrefix() => true;
    }
    public abstract class BaseBeardedHatchet_Proj : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Tools/PreHM/BeardedHatchet";
        protected abstract Entity Owner { get; }
        protected abstract int NewLength { get; }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (Owner is Player)
                return !target.friendly && progress >= 0.5f ? null : false;
            return !target.friendly && target.type != NPCID.TargetDummy && progress >= 0.5f ? null : false;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.alpha = 255;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            if (Owner is Player)
            {
                Projectile.usesOwnerMeleeHitCD = true;
                Projectile.ownerHitCheck = true;
                Projectile.ownerHitCheckDistance = 300f;
            }
            else
                Projectile.npcProj = true;

            Length = NewLength;
            Projectile.Redemption().IsAxe = true;
            Rot = MathHelper.ToRadians(3);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Length);
            writer.Write(Rot);
            writer.Write(Timer);
            writer.Write(pauseTimer);
            writer.WriteVector2(startVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Length = reader.ReadSingle();
            Rot = reader.ReadSingle();
            Timer = reader.ReadSingle();
            pauseTimer = reader.ReadInt32();
            startVector = reader.ReadVector2();
        }
        private Vector2 startVector;
        private Vector2 positionVector;
        private float speedBonus;
        private int pauseTimer;
        public ref float Glow => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public ref float Length => ref Projectile.localAI[0];
        public ref float Rot => ref Projectile.localAI[1];
        private float progress;
        public override void AI()
        {
            Player player = Owner as Player;
            NPC npc = Owner as NPC;
            if (player != null && (player.noItems || player.CCed || player.dead || !player.active))
            {
                Projectile.Kill();
                return;
            }
            if (npc != null && (!npc.active || npc.type != NPCType<Fallen>() || npc.ai[1] <= 5))
            {
                Projectile.Kill();
                return;
            }

            if (player != null)
            {
                speedBonus = 18f / player.TotalUseTime;
                progress = Timer / player.TotalUseTime;

                player.heldProj = Projectile.whoAmI;
                player.itemTime = 2;
                player.itemAnimation = 2;
            }
            else
            {
                speedBonus = 1;
                progress = Timer / 40;
            }

            Projectile.spriteDirection = Owner.direction;

            if (--pauseTimer <= 0)
            {
                player?.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (player.Center - Projectile.Center).ToRotation() + MathHelper.PiOver2);
                if (Timer++ == 0)
                {
                    startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() - ((MathHelper.PiOver2 + 0.5f) * Projectile.spriteDirection));
                    Projectile.netUpdate = true;
                }
                if (Timer == (int)(17 / speedBonus))
                {
                    Vector2 vel = RedeHelper.PolarVector(8, Projectile.velocity.ToRotation());
                    if (player != null)
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Volume = .4f, Pitch = -.1f }, Projectile.position);
                    else if (npc != null)
                    {
                        vel = new(8 * npc.spriteDirection, 0);
                        SoundEngine.PlaySound(SoundID.Item71 with { Volume = .5f }, Owner.position);
                    }
                    if (Projectile.OwnedLocally)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, vel, ProjectileType<UkonvasaraSword_Wave>(), 0, 0, Projectile.owner, 0.3f);
                }

                if (progress < (npc != null ? 0.45f : 0.5f))
                {
                    Rot = -MathHelper.ToRadians(60 * progress) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(Rot) * Length;
                }
                else
                {
                    if (npc != null)
                        Timer++;
                    Rot = MathHelper.ToRadians(220f * (0.6f + 0.3f * MathF.Atan(5 * MathHelper.Pi * (progress - 0.75f)))) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(Rot) * Length;
                }
                if (player != null)
                {
                    if (progress <= 0.666f)
                    {
                        Glow += 0.06f / speedBonus;
                        Glow = MathHelper.Clamp(Glow, 0f, 1f);
                    }
                    else
                    {
                        Glow -= 0.06f / speedBonus;
                        Glow = MathHelper.Clamp(Glow, 0f, 1f);
                    }
                }
                if (progress >= 1)
                    Projectile.Kill();
            }
            if (Timer > 1)
                Projectile.alpha = 0;

            Projectile.Center = player != null ? player.RotatedRelativePoint(player.MountedCenter, true) + positionVector : Owner.Center + positionVector;

            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - Owner.Center).ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - Owner.Center).ToRotation() - MathHelper.Pi - MathHelper.PiOver4;

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldRot[0] = Projectile.rotation;
            oldPos[0] = positionVector;

            if (npc != null)
                v = RedeHelper.PolarVector(12, (Projectile.Center - npc.Center).ToRotation()) + RedeHelper.PolarVector(-12 * npc.spriteDirection, (Projectile.Center - npc.Center).ToRotation() - MathHelper.PiOver2);
        }
        private Vector2 v;
        private bool paused;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            bool skele = NPCLists.SkeletonHumanoid.Contains(target.type);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit, skele ? 20 : 80);
            SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .4f, Pitch = .2f }, Projectile.position);

            if (!paused)
            {
                paused = true;
                if (Owner is Player player)
                    player.RedemptionScreen().ScreenShakeIntensity += 3;
                pauseTimer = 4;
                Projectile.netUpdate = true;
            }

            Vector2 directionTo = target.DirectionTo(Owner.Center);
            Dust.NewDustPerfect(target.Center + directionTo * 5, DustType<DustSpark2>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.5f, 0.5f) + 3.14f) * Main.rand.NextFloat(4f, 5f) + (Owner.velocity / 2), 0, Color.White * .8f, 2.5f);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (NPCLists.Skeleton.Contains(target.type))
                modifiers.FinalDamage *= 1.75f;
        }
        private float[] oldRot = new float[6];
        private Vector2[] oldPos = new Vector2[6];
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin;
            if (Owner is NPC npc)
            {
                origin = new(texture.Width / 2f + (-15 * npc.spriteDirection), texture.Height / 2f - 13);
                Main.EntitySpriteDraw(texture, Projectile.Center - v - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            }
            else
            {
                origin = new(texture.Width / 2f, texture.Height / 2f);
                Vector2 drawPos = Owner.Center + positionVector.SafeNormalize(default) * (NewLength - 14) * Projectile.scale;
                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos2 = Owner.Center + oldPos[k].SafeNormalize(default) * (NewLength - 14) * Projectile.scale;
                    Color color = Color.GhostWhite * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(texture, drawPos2 - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, color * Projectile.Opacity * Glow * .4f, oldRot[k], origin, Projectile.scale, spriteEffects, 0);
                }
                Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            }
            return false;
        }
    }
    public class BeardedHatchet_Proj : BaseBeardedHatchet_Proj
    {
        protected override Entity Owner => Main.player[Projectile.owner];
        protected override int NewLength => 48;
    }
}
