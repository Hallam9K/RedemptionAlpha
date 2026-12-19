using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class HolyBible_Spirit_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 32;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.sentry = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Projectile.SentryLifeTime;
        }
        public Player Owner => Main.player[Projectile.owner];
        private Vector2 origPos;
        private Vector2 targetPos;
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
            origPos = Projectile.Center;
            if (Main.myPlayer == Projectile.owner)
            {
                Vector2 vel = Projectile.velocity.SafeNormalize(default);
                float dist = 0;
                Vector2 pos = origPos;
                for (int i = 0; i < 30; i++)
                {
                    if (!Collision.CanHitLine(pos, 2, 2, pos + vel * 16, 2, 2))
                    {
                        pos -= vel * 16;
                        break;
                    }
                    pos += vel * 16;
                    dist += vel.Length() * 16;
                    if (Owner.Center.Distance(Main.MouseWorld) < dist)
                    {
                        pos -= vel * 16;
                        break;
                    }
                }
                targetPos = pos;
            }
        }
        public override bool ShouldUpdatePosition() => AIState != 0;
        private float glowRot;
        public ref float Timer => ref Projectile.localAI[0];
        public ref float Timer2 => ref Projectile.localAI[1];
        public ref float AIState => ref Projectile.ai[2];
        public override void AI()
        {
            if (!Owner.active || Owner.dead || Owner.Center.Distance(Projectile.Center) > 1500 * 1500)
                Projectile.Kill();

            if (Timer < maxTime)
            {
                float p = EaseFunction.EaseQuadOut.Ease(MathF.Min(Timer / maxTime, 1));
                Projectile.Center = Vector2.Lerp(origPos, targetPos, p);
                Projectile.rotation += 0.2f * (1 - Timer / maxTime) * Projectile.spriteDirection;
                Timer2 = 10;
            }
            else
            {
                Projectile.velocity *= 0;
                Projectile.rotation += 0.1f * Projectile.spriteDirection;
            }
            glowRot += 0.04f;

            if (++Timer == maxTime)
            {
                SoundEngine.PlaySound(SoundID.Item122, Projectile.position);
                if (Projectile.owner == Main.myPlayer)
                {
                    for (int i = 0; i < 4; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(2, MathHelper.PiOver2 * i),
                            ProjectileType<HolyBible_Ray>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
                }
            }

            if (Timer >= Projectile.SentryLifeTime - 300 || AIState > 0)
            {
                Projectile.tileCollide = false;
                Projectile.Move(Owner.Center, Timer2++, 1);
                if (Projectile.DistanceSQ(Owner.Center) < 20 * 20)
                    Projectile.Kill();
            }
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D glowTex = Request<Texture2D>("Redemption/Textures/Star").Value;
            Rectangle rectGlow = new(0, 0, glowTex.Width, glowTex.Height);
            Vector2 drawOriginGlow = new(glowTex.Width / 2, glowTex.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (Timer >= 60 && AIState == 0)
            {
                Main.EntitySpriteDraw(glowTex, Projectile.Center - Main.screenPosition, new Rectangle?(rectGlow), Projectile.GetAlpha(Color.Yellow) * 0.6f, glowRot, drawOriginGlow, Projectile.scale, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(glowTex, Projectile.Center - Main.screenPosition, new Rectangle?(rectGlow), Projectile.GetAlpha(Color.Yellow) * 0.4f, -glowRot, drawOriginGlow, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}