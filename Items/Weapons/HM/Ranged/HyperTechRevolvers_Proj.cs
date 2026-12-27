using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ranged
{
    public class HyperTechRevolvers_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Hyper-Tech Revolver");
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 56;
            Projectile.height = 30;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.hide = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.ai[0] == 1)
                behindNPCs.Add(index);
        }
        private float offset;
        private float rotOffset;
        private int bullet = 1;
        private bool swap;
        private bool reset;
        private int maxTime;
        public override void AI()
        {
            Player Owner = Main.player[Projectile.owner];
            if (Projectile.ai[1]++ == 0 && Projectile.ai[0] == 1)
                swap = true;

            bool playerBuff = Owner.HasBuff<RevolverTossBuff>() || Owner.HasBuff<RevolverTossBuff2>() || Owner.HasBuff<RevolverTossBuff3>();
            if (Owner.HasBuff<RevolverTossDebuff>() && !playerBuff)
            {
                if (Projectile.ai[0] == 1)
                {
                    Projectile.Kill();
                    return;
                }
            }
            if (Owner.HasBuff<RevolverTossDebuff>() && Owner.ownedProjectileCounts[ProjectileType<HyperTechRevolvers_Proj>()] == 2)
            {
                Projectile.Kill();
                return;
            }
            if (!Owner.HasBuff<RevolverTossDebuff>() && Owner.ownedProjectileCounts[ProjectileType<HyperTechRevolvers_Proj>()] == 1 && Owner.ownedProjectileCounts[ProjectileType<HyperTechRevolvers_Proj2>()] == 0)
            {
                Projectile.Kill();
                return;
            }
            if (Owner.ownedProjectileCounts[ProjectileType<HyperTechRevolvers_Proj2>()] > 0)
            {
                if (playerBuff)
                    reset = true;
            }
            else if (reset)
            {
                Projectile.Kill();
                return;
            }

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);
            maxTime = Owner.TotalUseTime;

            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            float num = 0;
            if (Projectile.spriteDirection == -1)
                num = MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;

            Vector2 gunPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -4 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;
            if (Projectile.ai[0] == 1)
                gunPos = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -14 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;

            offset -= 5;
            rotOffset += 0.05f;
            if (Owner.HasBuff<RevolverTossBuff>())
                maxTime = (int)(Owner.HeldItem.useTime * 0.8f);
            else if (Owner.HasBuff<RevolverTossBuff2>())
                maxTime = (int)(Owner.HeldItem.useTime * 0.6f);
            else if (Owner.HasBuff<RevolverTossBuff3>())
                maxTime = (int)(Owner.HeldItem.useTime * 0.4f);

            if (Projectile.localAI[1]++ % maxTime == 0)
            {
                if (!Owner.channel)
                {
                    Projectile.Kill();
                    return;
                }
                if (!swap)
                {
                    if (Owner.PickAmmo(Owner.HeldItem, out bullet, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId))
                    {
                        if (bullet == ProjectileID.Bullet)
                            bullet = ProjectileID.NanoBullet;

                        offset = 15;
                        rotOffset = -0.3f;
                        SoundEngine.PlaySound(SoundID.Item41, Projectile.position);

                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), gunPos, Projectile.velocity.SafeNormalize(default) * shootSpeed, bullet, Projectile.damage, Projectile.knockBack, Owner.whoAmI).rotation = Projectile.velocity.ToRotation() + 1.57f;
                    }
                }
                swap = !swap;
            }
            if (Main.mouseRight && Main.mouseRightRelease)
            {
                if (Owner.ownedProjectileCounts[ProjectileType<HyperTechRevolvers_Proj2>()] == 0 && Projectile.ai[0] == 1)
                {
                    SoundEngine.PlaySound(SoundID.Item7, Owner.Center);
                    float dir = Owner.velocity.X > 0 ? 1 : -1;
                    float speed = MathF.Abs(Owner.velocity.X);
                    float velX = speed < 3 ? Main.rand.NextFloat(-3, 3) : Main.rand.NextFloat(3, 3 + speed * 0.2f) * dir;
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), playerCenter, new Vector2(velX, -10), ProjectileType<HyperTechRevolvers_Proj2>(), 0, 0, Owner.whoAmI, -Owner.direction);
                    Projectile.Kill();
                }
            }
            offset = MathHelper.Clamp(offset, 0, 20);
            rotOffset = MathHelper.Clamp(rotOffset, -1, 0);
            if (Projectile.ai[1] > 1)
                Projectile.alpha = 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Vector2 drawOrigin = Projectile.spriteDirection == 1 ? new(0, texture.Height / 2) : new(texture.Width, texture.Height / 2);
            Vector2 v = RedeHelper.PolarVector(offset, Projectile.velocity.ToRotation());
            Vector2 pos = Projectile.Center;
            if (Projectile.ai[0] == 1)
                pos = Projectile.Center - new Vector2(6 * Projectile.spriteDirection, 6);

            Main.EntitySpriteDraw(texture, pos - v - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);
            Main.EntitySpriteDraw(glow, pos - v - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}