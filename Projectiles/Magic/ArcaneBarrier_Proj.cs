using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class ArcaneBarrier_Proj : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.tileCollide = false;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.timeLeft = 600;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                {
                    Projectile.frame = 0;
                }
            }

            Lighting.AddLight(Projectile.Center, .7f * Projectile.Opacity, .9f * Projectile.Opacity, 1f * Projectile.Opacity);


            if ((Projectile.ai[0]++ % 10 == 0 && !Owner.CheckMana(10, true)) || Owner.dead || !Owner.active || !Owner.channel || Owner.noItems || Owner.CCed)
            {
                Projectile.velocity *= 0;
                Owner.channel = false;
                Projectile.localAI[0] += 1 / 60f;
                scaleIn = MathHelper.Lerp(1f, 0f, EaseFunction.EaseCubicOut.Ease(Projectile.localAI[0]));

                if (Projectile.localAI[0] >= 0.6f)
                    Projectile.Kill();

                return;
            }

            if (scaleIn < 1)
            {
                Projectile.ai[1] += 1 / 60f;
                scaleIn = MathHelper.Lerp(0.1f, 1f, EaseFunction.EaseCubicOut.Ease(Projectile.ai[1]));
            }

            Projectile.timeLeft = 60;
            Owner.itemTime = 40;
            Owner.itemAnimation = 40;

            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 3f) * .5f;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            ProjHelper.HoldOutProj_SlowTurn(Projectile, Owner, playerCenter, 0.8f);
            Projectile.Center = playerCenter + Projectile.velocity * (1 + (offset));
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.spriteDirection = Projectile.direction;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemRotation = MathF.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            Owner.AddBuff(BuffType<ArcaneBarrierBuff>(), 10);

            if (Projectile.ai[1] >= .5f)
            {
                foreach (Projectile target in Main.ActiveProjectiles)
                {
                    if (target.velocity.Length() == 0 || !ProjReflect.FriendlyReflectCheck(Projectile, target, 1000) || ProjReflect.ProjBlockBlacklist(target) || !Projectile.Hitbox.Intersects(target.Hitbox))
                        continue;

                    SoundEngine.PlaySound(SoundID.Item29, Projectile.position);
                    RedeDraw.SpawnExplosion(target.Center, new Color(170, 237, 254), shakeAmount: 0, scale: .5f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");

                    target.Kill();
                }
            }
        }

        private float drawTimer;
        private float scaleIn = .1f;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2 + new Vector2(0, 16);

            Vector2 pos = Projectile.Center - Main.screenPosition;

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, pos, rect, Color.White, Projectile.rotation, drawOrigin, Projectile.scale * scaleIn, 0, Projectile.Opacity * .1f * scaleIn);
            Main.EntitySpriteDraw(texture.Value, pos, rect, Projectile.GetAlpha(Color.White) * scaleIn, Projectile.rotation, drawOrigin, Projectile.scale * scaleIn, 0, 0);

            if (Owner == null)
                return false;

            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.1f, .2f, 0.1f);
            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 3f) * .05f;

            Asset<Texture2D> magicCircle = CommonTextures.magic_01;
            Main.EntitySpriteDraw(magicCircle.Value, Owner.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(170, 237, 254).WithAlpha(0)) * scaleIn * scale, Main.GlobalTimeWrappedHourly / 2, magicCircle.Size() / 2, Projectile.scale * scaleIn * .3f + offset, 0, 0);

            Asset<Texture2D> glow = CommonTextures.TransitionTex;
            Main.EntitySpriteDraw(glow.Value, Owner.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(170, 237, 254).WithAlpha(0)) * .5f * scaleIn * scale, 0, glow.Size() / 2, Projectile.scale * .4f * scaleIn + offset, 0, 0);

            return false;
        }
    }
}