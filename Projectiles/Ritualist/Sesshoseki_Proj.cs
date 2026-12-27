using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class Sesshoseki_Proj : ModProjectile
    {
        public Player Player => Main.player[Projectile.owner];
        public Projectile Host => Main.projectile[(int)Projectile.ai[0]];
        private ref float MaxTime => ref Projectile.ai[1];
        public ref float SL => ref Projectile.ai[2];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 10;
        }
        public override void AI()
        {
            if (Host.ai[2] == 0)
                Projectile.Center = Main.MouseWorld;

            Lighting.AddLight(Projectile.Center, 0.1f, 0.1f, 0.9f);

            Vector2 vel = Vector2.UnitY.RotatedByRandom(0.25f) * -1;
            Vector2 pos = Projectile.Center;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));
            ParticleSystem.NewParticle(pos, Vector2.One.RotateRandom(6.28f), new FlameParticle(20, 0.5f, 0.91f, 1, 1), c * 0.3f, 0.15f);
            RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(3, 3), c, 20);
        }
        public bool onHit;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<FoxFireDebuff>(), 600);
            if (!onHit)
            {
                if (SL >= 2)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Sesshoseki_Flame>(), Projectile.damage / 3, Projectile.knockBack, Projectile.owner, Host.whoAmI, Host.ai[1], MaxTime);
                onHit = true;
                Host.ai[1]++;
            }
        }
    }
    public class Sesshoseki_Explosion : ModProjectile
    {
        private ref float ChargeCount => ref Projectile.ai[0];
        private ref float GlowTimer => ref Projectile.ai[1];
        private ref float SL => ref Projectile.ai[2];

        private float scale;

        private Vector2 origPos;
        public override string Texture => Redemption.EMPTY_TEXTURE;

        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();

            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 20;
        }
        public override void AI()
        {
            if(GlowTimer== 0)
            {
                Projectile.damage *= (int)(1 + ChargeCount);

                origPos = Projectile.Center;
                Projectile.width = Projectile.height = SL >= 4 ? 300 : 200;
                Projectile.Center = origPos;

                scale = SL >= 4 ? 3 : 2;

                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact with { Volume = 1f, Pitch = -0.25f }, Projectile.position);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;
            }
            GlowTimer += 3;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<FoxFireDebuff>(), 600);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Projectile.timeLeft / 20f;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));
            Color edge = c * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (GlowTimer + 1)) * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge, 0, origin2, scale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, scale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuinticOut.Ease(1 - opacity) * scale * 0.3f;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), core, 0, origin, shockwaveScale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class Sesshoseki_FireWall : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 200;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public Player Owner => Main.player[Projectile.owner];
        bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                Projectile.timeLeft = 60 * (int)(1 + Projectile.ai[0]);
                if (Owner.ownedProjectileCounts[Type] >= 3)
                {
                    int num = 9999999;
                    int oldestMine = -1;
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type != Type)
                            continue;

                        if (proj.timeLeft < num)
                        {
                            oldestMine = proj.whoAmI;
                            num = proj.timeLeft;
                        }
                    }
                    if (oldestMine > -1)
                        Main.projectile[oldestMine].Kill();
                }
            }
            Vector2 vel = Vector2.UnitY * -6;
            Vector2 pos = Projectile.Bottom;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));
            if (Projectile.timeLeft % 4 == 0)
            {
                ParticleSystem.NewParticle(pos + vel * 0, vel.RotatedByRandom(0.2f), new FlameParticle(40, 0.9f, 0.91f, 0.25f, 0, 2), c, 0.25f);
                ParticleSystem.NewParticle(pos + vel * 6, vel.RotatedByRandom(0.2f), new FlameParticle(40, 0.9f, 0.91f, 0.25f, 0, 2), c, 0.25f);
                ParticleSystem.NewParticle(pos + vel * 12, vel.RotatedByRandom(0.2f), new FlameParticle(40, 0.9f, 0.91f, 0.25f, 0, 2), c, 0.25f);
            }
            RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(.5f, 1f), c, 20);
            RedeParticleManager.CreateAdditiveGlowParticle(pos + vel * 6, vel, new Vector2(4, 2), c * 0.5f, 20);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<FoxFireDebuff>(), 600);
        }
    }
    public class Sesshoseki_Flame : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public Projectile Host => Main.projectile[(int)Projectile.ai[0]];
        private ref float ChargeCount => ref Projectile.ai[1];
        private ref float Timer => ref Projectile.localAI[0];
        private ref float MaxTime => ref Projectile.ai[2];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.hostile = false;
            Projectile.friendly = false;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 1;
        }
        public bool detonate;
        public Vector2 burstPos;
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                detonate = true;

            float angle = (Main.LocalPlayer.miscCounter / 300f + ChargeCount / 9f) * 6.28f;
            Vector2 circle = new Vector2(MathF.Cos(angle), MathF.Sin(angle));

            if (!detonate)
            {
                Vector2 targetPos = Host.Center + circle * 80;

                Timer++;
                Projectile.Move(targetPos, 60, 0);
                Projectile.timeLeft = 240;

                if (Host.ai[2] >= MaxTime * 2)
                {
                    detonate = true;
                    Projectile.velocity = circle * 24;
                }
            }
            else
            {
                Vector2 vel = Projectile.velocity.SafeNormalize(default).RotateRandom(0.25f) * 6 - Vector2.UnitY;
                Vector2 pos = Projectile.Center + Projectile.velocity;
                Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));

                ParticleSystem.NewParticle(pos, -vel, new FlameParticle(20, 0.1f, 0.91f, 0.25f, 0.5f), c, 0.04f);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, -vel, Vector2.One * 0.6f, c, 20, 0.91f);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, Vector2.One * 0.6f, c, 20, 0.91f);

                Projectile.friendly = Projectile.timeLeft < 200;

                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 800, Projectile.Center))
                {
                    Projectile.Move(target.Center, 16, 40);
                }
                else
                {
                    Projectile.velocity *= 0.94f;
                    if (Projectile.timeLeft < 220)
                        Projectile.Kill();
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<FoxFireDebuff>(), 600);

            Vector2 vel = Vector2.UnitY * -1;
            Vector2 pos = Projectile.Center;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));

            ParticleSystem.NewParticle(pos, vel, new FlameParticle(20, 0.1f, 0.91f, 0.25f, 0.5f), c, 0.06f);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, vel, Vector2.One * 0.75f, c, 20, 0.91f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Utils.GetLerpValue(0, 20, Timer, true);
            float scale = 0.5f;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));
            Color edge = c;
            Color core = Color.White;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 1; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge * opacity, 0, origin2, 2 * scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core * opacity, 0, origin2, 1 * scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core * opacity, 0, origin2, 1 * scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }

    }
}