using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Items.Materials.PreHM;
using Redemption.Projectiles.Melee;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PreHM
{
    public class WaraxeOfGabra : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 60;
            Item.DamageType = DamageClass.Melee;
            Item.width = 76;
            Item.height = 76;
            Item.useTime = 38;
            Item.useAnimation = 38;
            Item.axe = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 11;
            Item.value = 15800;
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = null;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.channel = true;
            Item.shootSpeed = 5f;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<WaraxeOfGabra_Proj>();
            Item.Redemption().TechnicallyAxe = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<WaraxeFragment1>())
                .AddIngredient(ItemType<WaraxeFragment2>())
                .AddIngredient(ItemID.Bone, 14)
                .AddCondition(RedeConditions.RepairedByFallen)
                .Register();
        }
        private static readonly int[] unwantedPrefixes = new int[] { PrefixID.Terrible, PrefixID.Dull, PrefixID.Shameful, PrefixID.Annoying, PrefixID.Broken, PrefixID.Damaged, PrefixID.Shoddy, PrefixID.Weak, PrefixID.Slow, PrefixID.Sluggish, PrefixID.Lazy, PrefixID.Annoying, PrefixID.Tiny, PrefixID.Terrible, PrefixID.Small, PrefixID.Unhappy };
        public override bool MeleePrefix() => true;
        public override bool AllowPrefix(int pre)
        {
            if (Array.IndexOf(unwantedPrefixes, pre) > -1)
                return false;
            return true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.WaraxeOfGabra.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line);
            }
            else
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line);
            }
        }
    }
    public class WaraxeOfGabra_Proj : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Tools/PreHM/WaraxeOfGabra";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override bool? CanHitNPC(NPC target) => !target.friendly && progress >= 0.25f ? null : false;
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 76;
            Projectile.height = 76;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 1;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.usesOwnerMeleeHitCD = true;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;

            Length = 96;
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
        private Player Owner => Main.player[Projectile.owner];
        private Vector2 startVector;
        private Vector2 positionVector;
        public ref float Glow => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public ref float Length => ref Projectile.localAI[0];
        public ref float Rot => ref Projectile.localAI[1];
        private int maxTime;
        public int pauseTimer;
        public float progress;
        public float speedBonus;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                speedBonus = 38f / maxTime;
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
                Length *= Projectile.scale;
                Projectile.spriteDirection = Owner.direction;
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            maxTime = Owner.TotalUseTime;
            speedBonus = 38f / maxTime;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);

            progress = Timer / (maxTime * 2);
            if (--pauseTimer <= 0)
            {
                if (Timer++ == 0)
                {
                    startVector = Vector2.Normalize(Projectile.velocity.RotatedBy((MathHelper.PiOver2 + 0.5f) * -Projectile.spriteDirection));
                    Projectile.netUpdate = true;
                }
                if (Timer == (int)(maxTime * 0.5f))
                {
                    SoundEngine.PlaySound(CustomSounds.Slice5 with { Volume = .5f, Pitch = -1f }, Owner.position);
                    if (Projectile.OwnedLocally)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), armCenter, RedeHelper.PolarVector(12, Projectile.velocity.ToRotation()), ProjectileType<UkonvasaraSword_Wave>(), 0, 0, Projectile.owner, 0.7f);
                }
                if (progress < 0.25f)
                {
                    Rot = MathHelper.ToRadians(120 * progress) * Projectile.spriteDirection;
                    positionVector = startVector.RotatedBy(-Rot) * Length;
                }
                else
                {
                    Rot = BaseUtility.MultiLerp(EaseFunction.EaseQuinticOut.Ease((progress - 0.25f) * 1), MathHelper.ToRadians(-30), MathHelper.ToRadians(250));
                    positionVector = startVector.RotatedBy(Rot * Projectile.spriteDirection) * Length;
                }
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
                if (progress >= 1)
                    Projectile.Kill();
            }
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);

            if (Timer > 1)
                Projectile.alpha = 0;

            Projectile.Center = armCenter + positionVector;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = positionVector.ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = positionVector.ToRotation() - MathHelper.Pi - MathHelper.PiOver4;

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldRot[0] = Projectile.rotation;
            oldPos[0] = positionVector;
        }
        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 lineEnd = Projectile.Center;
            float height = Projectile.height * Projectile.scale;
            Utils.PlotTileLine(lineStart, lineEnd, height, cut);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 lineStart = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 lineEnd = Projectile.Center;
            if (MiscHelper.CheckLinearCollision(lineStart, lineEnd, targetHitbox, out Vector2 _))
                return true;
            return false;
        }
        private bool paused;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            bool skele = NPCLists.SkeletonHumanoid.Contains(target.type);
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit, skele ? 20 : 80);

            SoundEngine.PlaySound(CustomSounds.Slash1 with { Volume = .5f, Pitch = -.1f }, Projectile.position);
            SoundEngine.PlaySound(CustomSounds.BoneHit with { Pitch = -.4f }, Projectile.position);

            if (!paused)
            {
                Owner.RedemptionScreen().ScreenShakeIntensity += 9;
                pauseTimer = (int)(9 / speedBonus);
                paused = true;
                Projectile.netUpdate = true;
            }

            Vector2 directionTo = Owner.Center.DirectionTo(target.Center);
            for (int i = 0; i < 4; i++)
            {
                Vector2 pos = target.Center + directionTo * 10;
                Vector2 vel = directionTo.RotateRandom(1) * Main.rand.NextFloat(4f, 5f) + (Owner.velocity / 2);
                Dust.NewDustPerfect(pos, DustType<DustSpark2>(), vel, 0, new Color(214, 239, 243) * .8f, 2f);
            }
            if (Projectile.OwnedLocally)
            {
                int rand = Main.rand.Next(2, 5);
                for (int i = 0; i < rand; i++)
                    Projectile.NewProjectile(Owner.GetSource_FromThis(), target.Center, directionTo.RotatedBy(Main.rand.NextFloat(-0.5f, 0.5f)) * Main.rand.NextFloat(9f, 15f) + (Owner.velocity / 2) - new Vector2(0, 5), ProjectileType<Bone_Proj>(), Projectile.damage / 2, 4, Projectile.owner, target.whoAmI);
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (NPCLists.Skeleton.Contains(target.type))
                modifiers.FinalDamage *= 1.5f;
        }
        public float[] oldRot = new float[8];
        public Vector2[] oldPos = new Vector2[8];
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector.SafeNormalize(default) * 60 * Projectile.scale;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos2 = armCenter + oldPos[k].SafeNormalize(default) * 60 * Projectile.scale;
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos2, null, color * Glow * .5f, oldRot[k], drawOrigin, Projectile.scale, spriteEffects, 0);
            }
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
