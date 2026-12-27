using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Bosses.OmegaSlayer;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class OmegaTechPistols_Held : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 24;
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

            bool playerBuff = Owner.HasBuff<OmegaPistolTossBuff>() || Owner.HasBuff<OmegaPistolTossBuff2>() || Owner.HasBuff<OmegaPistolTossBuff3>();
            if (Owner.HasBuff<OmegaPistolTossDebuff>() && !playerBuff)
            {
                if (Projectile.ai[0] == 1)
                {
                    Projectile.Kill();
                    return;
                }
            }
            if (Owner.HasBuff<RevolverTossDebuff>() && Owner.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Held>()] == 2)
            {
                Projectile.Kill();
                return;
            }
            if (!Owner.HasBuff<OmegaPistolTossDebuff>() && Owner.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Held>()] == 1 && Owner.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Proj>()] == 0)
            {
                Projectile.Kill();
                return;
            }
            if (Owner.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Proj>()] > 0)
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
            if (Owner.HasBuff<OmegaPistolTossBuff>())
                maxTime = (int)(Owner.HeldItem.useTime * 0.8f);
            else if (Owner.HasBuff<OmegaPistolTossBuff2>())
                maxTime = (int)(Owner.HeldItem.useTime * 0.6f);
            else if (Owner.HasBuff<OmegaPistolTossBuff3>())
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
                            bullet = ProjectileType<OS_PistolBoolet_F>();

                        Projectile.frame = 1;

                        float speedInc = shootSpeed * (1 + (Projectile.localAI[1] / 240f));
                        if (speedInc > shootSpeed * 1.5f)
                            speedInc = shootSpeed * 1.5f;

                        offset = 15;
                        rotOffset = -0.3f;
                        SoundEngine.PlaySound(CustomSounds.NormalShot.WithVolumeScale(.5f), Projectile.position);

                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), gunPos, Projectile.velocity.SafeNormalize(default).RotatedByRandom(0.1f) * speedInc, bullet, Projectile.damage, Projectile.knockBack, Owner.whoAmI).rotation = Projectile.velocity.ToRotation() + 1.57f;
                    }
                }
                swap = !swap;
            }
            if (Main.mouseRight && Main.mouseRightRelease)
            {
                if (Owner.ownedProjectileCounts[ProjectileType<OmegaTechPistols_Proj>()] == 0 && Projectile.ai[0] == 1)
                {
                    SoundEngine.PlaySound(SoundID.Item7, Owner.Center);
                    float dir = Owner.velocity.X > 0 ? 1 : -1;
                    float speed = MathF.Abs(Owner.velocity.X);
                    float velX = speed < 3 ? Main.rand.NextFloat(-3, 3) : Main.rand.NextFloat(3, 3 + speed * 0.2f) * dir;
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), playerCenter, new Vector2(velX, -10), ProjectileType<OmegaTechPistols_Proj>(), 0, 0, Owner.whoAmI, -Owner.direction);
                    Projectile.Kill();
                }
            }
            offset = MathHelper.Clamp(offset, 0, 20);
            rotOffset = MathHelper.Clamp(rotOffset, -1, 0);
            if (Projectile.ai[1] > 1)
                Projectile.alpha = 0;

            if (Projectile.frame != 0 && ++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 2)
                    Projectile.frame = 0;
            }
        }
        Asset<Texture2D> glow;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 drawOrigin = Projectile.spriteDirection == 1 ? new(0, rect.Height / 2) : new(rect.Width, rect.Height / 2);
            Vector2 v = RedeHelper.PolarVector(offset, Projectile.velocity.ToRotation());
            Vector2 pos = Projectile.Center;
            if (Projectile.ai[0] == 1)
                pos = Projectile.Center - new Vector2(6 * Projectile.spriteDirection, 6);

            Main.EntitySpriteDraw(texture.Value, pos - v - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);
            Main.EntitySpriteDraw(glow.Value, pos - v - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation + (rotOffset * Projectile.spriteDirection), drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class OmegaTechPistols_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Ranged/OmegaTechPistols_Held";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1, 1, 1);

            Player player = Main.player[Projectile.owner];
            Projectile.rotation += 0.3f * Projectile.ai[0];
            Projectile.velocity.Y += 0.2f;
            if (Projectile.OwnedLocally)
            {
                if (Projectile.localAI[0]++ >= 30)
                {
                    Rectangle newHitbox = Projectile.Hitbox;
                    newHitbox.Inflate(30, 30);
                    if (player.Hitbox.Intersects(newHitbox))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ShootChange, Projectile.Center);
                        if (player.HasBuff<OmegaPistolTossBuff2>())
                            player.AddBuff(BuffType<OmegaPistolTossBuff2>(), 600);
                        else if (player.HasBuff<OmegaPistolTossBuff3>())
                            player.AddBuff(BuffType<OmegaPistolTossBuff3>(), 600);
                        else
                            player.AddBuff(BuffType<OmegaPistolTossBuff>(), 600);
                        Projectile.localAI[0] = 1;
                        Projectile.Kill();
                    }
                }
            }
            if (Projectile.timeLeft <= 200)
                Projectile.tileCollide = true;
        }
        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.localAI[0] != 1)
            {
                player.AddBuff(BuffType<OmegaPistolTossDebuff>(), 300);
                player.ClearBuff(BuffType<OmegaPistolTossBuff3>());
                player.ClearBuff(BuffType<OmegaPistolTossBuff2>());
                player.ClearBuff(BuffType<OmegaPistolTossBuff>());
            }
            else
            {
                for (int g = 0; g < Main.maxProjectiles; ++g)
                {
                    if (Main.projectile[g].active && Main.projectile[g].owner == player.whoAmI && Main.projectile[g].type == ProjectileType<OmegaTechPistols_Held>())
                    {
                        Main.projectile[g].Kill();
                        break;
                    }
                }
            }
        }
    }
}