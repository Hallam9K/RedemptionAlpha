using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Ranged;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ranged
{
    public class CorruptedDoubleRifle_Proj : TrueMeleeProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/HM/Ranged/CorruptedDoubleRifle";
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 76;
            Projectile.height = 32;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        public override bool ShouldUpdatePosition() => false;
        private float offset;
        private float rotOffset;
        private float heatOpacity;
        private int bullet = 1;
        public int maxTime;
        public override void AI()
        {
            Player Owner = Main.player[Projectile.owner];
            maxTime = Owner.TotalUseTime;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);

            Projectile.timeLeft = 2;
            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            Vector2 gunPos1 = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * 8 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;
            Vector2 gunPos2 = playerCenter + Projectile.velocity.SafeNormalize(default).RotatedBy(1.57f) * -2 * Projectile.direction + Projectile.velocity.SafeNormalize(default) * 20;

            offset -= 3;

            if (Projectile.OwnedLocally)
            {
                if (Owner.HeldItem.ModItem is CorruptedDoubleRifle rifle)
                    heatOpacity = rifle.Count / 40f;

                if (Projectile.localAI[1]++ % (int)(Owner.HeldItem.useTime / Owner.GetTotalAttackSpeed(DamageClass.Ranged)) == 0)
                {
                    if (!Owner.channel)
                    {
                        Projectile.Kill();
                        return;
                    }
                    if (Owner.PickAmmo(Owner.HeldItem, out bullet, out float shootSpeed, out int weaponDamage, out float weaponKnockback, out int usedAmmoId, Main.rand.NextBool(3)))
                    {
                        if (bullet == ProjectileID.Bullet)
                            bullet = ProjectileID.BulletHighVelocity;

                        offset = 12;
                        float bonus = 1;
                        if (Owner.HeldItem.ModItem is CorruptedDoubleRifle rifle3)
                            bonus = 1 + rifle3.Count * 0.01f;

                        SoundEngine.PlaySound(SoundID.Item36, Projectile.position);
                        Projectile proj1 = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), gunPos1, Projectile.velocity.SafeNormalize(default) * shootSpeed, bullet, (int)(Projectile.damage * bonus), Projectile.knockBack, Owner.whoAmI);
                        proj1.GetGlobalProjectile<CorruptedDoubleRifleGlobal>().ShotFrom = true;
                        proj1.rotation = Projectile.velocity.ToRotation() + 1.57f;
                        Projectile proj2 = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), gunPos2, Projectile.velocity.SafeNormalize(default) * shootSpeed, bullet, (int)(Projectile.damage * bonus), Projectile.knockBack, Owner.whoAmI);
                        proj2.GetGlobalProjectile<CorruptedDoubleRifleGlobal>().ShotFrom = true;
                        proj2.rotation = Projectile.velocity.ToRotation() + 1.57f;
                    }
                }
                if (Main.mouseRight && Main.mouseRightRelease)
                {
                    if (Owner.HeldItem.ModItem is CorruptedDoubleRifle rifle2 && rifle2.Charged && EnergyPlayer.HasEnergy(Owner, 6))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.PlasmaShot, Owner.position);

                        EnergyPlayer.ConsumeEnergy(Owner, 6);

                        Vector2 Offset = Projectile.velocity.SafeNormalize(default) * 76;
                        Vector2 pos = playerCenter;
                        if (Collision.CanHit(pos, 16, 16, pos + Offset, 16, 16))
                            pos += Offset;

                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, Projectile.velocity.SafeNormalize(default), ProjectileType<CorruptedDoubleRifle_Beam>(), Projectile.damage * 3, Projectile.knockBack, Owner.whoAmI);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, Projectile.velocity.SafeNormalize(default), ProjectileType<CorruptedDoubleRifle_Beam>(), Projectile.damage * 3, Projectile.knockBack, Owner.whoAmI);

                        offset = 12;
                        rifle2.Count = 0;
                        rifle2.Charged = false;
                        rifle2.Ready = false;
                    }
                }
            }
            Vector2 v = RedeHelper.PolarVector(-26 + offset, Projectile.velocity.ToRotation());
            if (heatOpacity >= .5f)
            {
                int dustIndex = Dust.NewDust(Projectile.position - v, Projectile.width, Projectile.height, DustID.Smoke);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity.X = 0f;
                Main.dust[dustIndex].velocity.Y = -2f;
            }
            if (heatOpacity >= 1f)
            {
                int dustIndex = Dust.NewDust(Projectile.position - v, Projectile.width, Projectile.height, DustID.Torch, Scale: 2);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity.X = 0f;
                Main.dust[dustIndex].velocity.Y = -2f;
            }
            Projectile.Center = playerCenter;
            Projectile.spriteDirection = Projectile.direction;
            float num = Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;

            offset = MathHelper.Clamp(offset, 0, 20);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            Vector2 shake = RedeHelper.Spread(heatOpacity);
            Vector2 v = RedeHelper.PolarVector(-26 + offset, Projectile.velocity.ToRotation()) + shake;
            Vector2 pos = Projectile.Center;
            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;

            Main.EntitySpriteDraw(texture, pos - v - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);
            Main.EntitySpriteDraw(glow, pos - v - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            Main.EntitySpriteDraw(texture, pos - v + RedeHelper.Spread(heatOpacity) - Main.screenPosition, null, Projectile.GetAlpha(Color.Orange) * (heatOpacity / 2), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            return false;
        }
    }
}