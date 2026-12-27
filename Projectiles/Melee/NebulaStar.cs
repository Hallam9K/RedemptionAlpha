using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Melee
{
    public class NebulaStar : ModProjectile, ITrailProjectile
    {
        public override string Texture => "Redemption/Textures/Sparkle1";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 360;
            Projectile.scale = Main.rand.NextFloat(1f, 1.2f);
            Projectile.localAI[0] = Main.rand.NextFloat(-0.3f, 0.3f);
        }

        public void DoTrailCreation(TrailManager tManager)
        {
            tManager.CreateTrail(Projectile, new RainbowTrail(5f, 0.002f, 1f, .75f), new RoundCap(), new DefaultTrailPosition(), 100f, 300f, new ImageShader(CommonTextures.Trail_4.Value, 0.01f, 1f, 1f));
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.rotation += Projectile.localAI[0];
            if (Projectile.timeLeft > 340)
                Projectile.velocity *= 0.98f;
            else
            {
                if (Main.rand.NextBool(30) && Projectile.OwnedLocally)
                {
                    SoundEngine.PlaySound(SoundID.Item9 with { Volume = .5f }, Projectile.position);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(8, RedeHelper.RandomRotation()), ProjectileType<NebulaSpark>(), Projectile.damage, 1, player.whoAmI);
                }
                Vector2 move = Vector2.Zero;
                float distance = 900f;
                bool targetted = false;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC target = Main.npc[i];
                    if (!target.CanBeChasedBy() || target.Redemption().invisible)
                        continue;

                    Vector2 newMove = target.Center - Projectile.Center;
                    float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                    if (distanceTo < distance)
                    {
                        move = target.Center;
                        distance = distanceTo;
                        targetted = true;
                    }
                }
                if (targetted)
                    Projectile.Move(move, 5, 80);
                else
                    Projectile.velocity *= 0.98f;
            }
            if (Main.rand.NextBool(20))
                RedeParticleManager.CreateRainbowParticle(Projectile.Center, RedeHelper.Spread(2), 0.15f);
        }

        public override bool? CanHitNPC(NPC target) => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Main.DiscoColor * 0.5f, -Projectile.rotation, drawOrigin, Projectile.scale * 2f, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 2; i++)
                RedeParticleManager.CreateRainbowParticle(Projectile.Center, RedeHelper.Spread(6), 0.2f);
        }
    }
    public class NebulaSpark : ModProjectile, ITrailProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteFlare";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 180;
            Projectile.scale = Main.rand.NextFloat(0.3f, 0.5f);
        }

        public void DoTrailCreation(TrailManager tManager)
        {
            Color c = RedeColor.NebColour;
            c.A = 0;
            Color c2 = Color.LightPink;
            c.A = 0;
            tManager.CreateTrail(Projectile, new GradientTrail(c, c2), new RoundCap(), new DefaultTrailPosition(), 20f, 160f, new ImageShader(CommonTextures.Trail_4.Value, 0.01f, 1f, 1f));
        }

        public override void AI()
        {
            if (Projectile.timeLeft > 160)
                Projectile.velocity *= 0.98f;
            else
            {
                Vector2 move = Vector2.Zero;
                float distance = 900f;
                bool targetted = false;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC target = Main.npc[i];
                    if (!target.CanBeChasedBy() || target.Redemption().invisible)
                        continue;

                    Vector2 newMove = target.Center - Projectile.Center;
                    float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                    if (distanceTo < distance)
                    {
                        move = target.Center;
                        distance = distanceTo;
                        targetted = true;
                    }
                }
                if (targetted)
                    Projectile.Move(move, Projectile.timeLeft > 50 ? 30 : 50, 50);
                else
                    Projectile.velocity *= 0.98f;
            }
        }

        public override bool? CanHitNPC(NPC target) => !target.friendly && Projectile.timeLeft <= 150 ? null : false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, RedeColor.NebColour, Projectile.rotation, drawOrigin, Projectile.scale * 0.8f, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            Dust dust = Dust.NewDustPerfect(Projectile.Center, DustType<GlowDust>(), Vector2.Zero, 1);
            dust.noGravity = true;
            Color dustColor = new(RedeColor.NebColour.R, RedeColor.NebColour.G, RedeColor.NebColour.B) { A = 0 };
            dust.color = dustColor;
        }
    }
}
