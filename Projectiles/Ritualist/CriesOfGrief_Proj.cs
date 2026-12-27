using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class CriesOfGrief_Proj1 : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private ref float Level => ref Projectile.ai[0];
        private ref float TImer => ref Projectile.ai[2];

        private NPC target;

        private Vector2 targetSpot;
        public override string Texture => "Redemption/Projectiles/Ritualist/AggressiveShadeSoul";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.alpha = 255;

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 120;
            Projectile.penetrate = -1;
            Projectile.MaxUpdates = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (TImer == 0)
            {
                targetSpot = Player.Center + Player.Center.DirectionTo(Main.MouseWorld) * 600;
                if (Level >= 4)
                {
                    Projectile.timeLeft = 180;
                    targetSpot = Player.Center + Player.Center.DirectionTo(Main.MouseWorld) * 1200;
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if(TImer++ > 4)
            {
                if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center, true, -1, target => Projectile.localNPCImmunity[target.whoAmI] == 0))
                {
                    Projectile.Move(target.Center, 7, 30);
                }
                else
                {
                    Projectile.Move(targetSpot, 7, 30);
                }
            }

            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Projectile.velocity, new Vector2(1f, 0.5f), Color.White * 0.5f, 12);
            RedeParticleManager.CreateShadowParticle(Projectile.Center, Projectile.velocity, new Vector2(0.15f), 12, .1f, .98f);
            Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
            RedeParticleManager.CreateSpeedParticle(spawnPos, Projectile.velocity, 0.75f, Color.Black * 0.8f, 0.95f);
            Lighting.AddLight(Projectile.Center, .3f, .3f, .3f);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<VoidFlame>(), Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
    public class CriesOfGrief_Proj2 : ModProjectile
    {
        public Vector2[] oldPos = new Vector2[6];
        public override string Texture => "Redemption/Projectiles/Ritualist/AggressiveShadeSoul";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.scale = 1.5f;

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;

            Projectile.timeLeft = 360;
            Projectile.MaxUpdates = 5;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            RedeParticleManager.CreateShadowParticle(Projectile.Center, Projectile.velocity, new Vector2(0.2f), 6, .1f, .99f);

            if (++Projectile.frameCounter >= 5)
            {
                Vector2 spawnPos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                RedeParticleManager.CreateSpeedParticle(spawnPos, Projectile.velocity, 2f, Color.Black, 0.98f, 12, extension: 60);

                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 8)
                    Projectile.frame = 0;
            }
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;

            Lighting.AddLight(Projectile.Center, .5f, .5f, .5f);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<VoidFlame>(), Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SetCrit();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 8, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f;

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(Color.Black) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rect), color * .5f, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.Black), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.Black) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class CriesOfGrief_Proj3 : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];

        private NPC target;

        private Vector2 targetPosition;
        public override string Texture => "Redemption/Projectiles/Ritualist/AggressiveShadeSoul";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;

            Projectile.timeLeft = 100;
            Projectile.extraUpdates = 10;
        }
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                Player.GetModPlayer<RitualistPlayer>().SpiritGauge = 0;
                if (Projectile.OwnedLocally)
                    targetPosition = Main.MouseWorld;
            }
            if (RedeHelper.ClosestNPC(ref target, 600, Main.MouseWorld, true))
            {
                targetPosition = target.Center;
                Projectile.UniformMotion(targetPosition, 10, 0.1f);
            }
            else
            {
                Projectile.UniformMotion(targetPosition, 10, 0.1f);
            }
            if (Projectile.Distance(targetPosition) < 4)
                Projectile.Kill();

            RedeParticleManager.CreateLaserParticle(Projectile.Center, Projectile.velocity, 2, Color.White);
            RedeParticleManager.CreateShadowParticle(Projectile.Center, Vector2.Zero, new Vector2(0.25f), 18, .99f, .94f);
            Lighting.AddLight(Projectile.Center, .5f, .5f, .5f);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SetCrit();
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<VoidFlame>(), Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<CriesOfGrief_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 1);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
    public class CriesOfGrief_Explosion : ModProjectile
    {    
        //custom explosion sprite animation needed. example : purgatory explosion from binding of issac 

        public float glowTimer;

        public float glowScale = 3.5f;

        public Vector2 origCenter;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 300;
            Projectile.height = 300;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 30;
        }
        public override void AI()
        {
            if(glowTimer== 0)
            {
                SoundEngine.PlaySound(SoundID.Zombie53, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;

                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                    Main.dust[dust].velocity *= 3;
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].color = Color.GhostWhite with { A = 0 };
                }
            }
            if (glowTimer < 20)
            {
                Vector2 pos = Projectile.Center;
                ParticleSystem.NewParticle(pos, Vector2.One.RotateRandom(6.28f), new FlameParticle(30, 0.75f, 0.9f), Color.White, 0.4f);
            }
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
            glowTimer += 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 30f;
            Color edge = Color.GhostWhite * (4f / (glowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (glowTimer + 1)) * opacity;

            Vector2 position = Projectile.Center - Main.screenPosition;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge with { A = 0 }, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core with { A = 0 }, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.15f;
            Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge with { A = 0 }, 0, origin, shockwaveScale, 0, 0);
            return false;
        }
    }
}
