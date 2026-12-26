using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class TrickOTreater_Candy : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private ref float AttackStatus => ref Projectile.ai[2];

        private int candyVariant;

        private Vector2 targetPos;

        private float rotateDir;

        private float homingAdjustmentTimer;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 3;
            ElementID.ProjPsychic[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
            Projectile.extraUpdates = 1;
            candyVariant = Main.rand.Next(3);
            Projectile.frame = Main.rand.Next(3);
            Projectile.rotation = Main.rand.NextFloat(6.28f);
            rotateDir = Main.rand.NextBool() ? 1 : -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (Level >= 4)
                Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Fire] = 1;
        }
        public override void AI()
        {
            Projectile.rotation += 0.025f * rotateDir;

            if (AttackStatus is 0)
            {
                Projectile.velocity.X *= 0.96f;
                Projectile.velocity.Y *= 0.94f;
                if (Timer < 30)
                {
                    Projectile.velocity.Y += 0.25f;
                }
                if (Timer++ > 60)
                {
                    Projectile.velocity *= 0;
                    Timer = 0;
                    AttackStatus = 1;
                    targetPos = Main.MouseWorld;
                    Projectile.velocity = Projectile.Center.DirectionTo(targetPos) * 10;

                    if (Level >= 2)
                        Projectile.velocity *= 1.3f;
                }
            }
            else if (AttackStatus is 1)
            {
                if (Level >= 3)
                {
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center))
                    {
                        homingAdjustmentTimer++;
                        Projectile.UniformMotion(target.Center, Projectile.velocity.Length(), 0.02f + Utils.GetLerpValue(0, 60, homingAdjustmentTimer, true) * 0.3f);
                    }
                }

            }
            if (AttackStatus is not 2)
            {
                Color c = Color.Transparent;
                int dust = 0;
                switch (candyVariant)
                {
                    case 0:
                        dust = 296;
                        c = Color.Magenta;
                        break;
                    case 1:
                        dust = 173;
                        c = Color.Cyan;
                        break;
                    case 2:
                        dust = 298;
                        c = Color.Yellow;
                        break;
                }
                for (int i = 0; i < 4; i++)
                {
                    int dust2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dust, 0, 0, Scale: 1f);
                    Main.dust[dust2].velocity *= 0f;
                    Main.dust[dust2].noGravity = true;
                }
                if (Level >= 4)
                {
                    Vector2 vel = Projectile.velocity.SafeNormalize(default).RotateRandom(0.25f) * 6;
                    if (AttackStatus is 0)
                        vel = Vector2.UnitY.RotateRandom(6.28f) * 1;

                    if (Timer > 40 || AttackStatus is 1)
                    {
                        if(Timer % 2 == 0)
                        {
                            Vector2 pos = Projectile.Center + Projectile.velocity;
                            ParticleSystem.NewParticle(Projectile.Center + Projectile.velocity, vel, new FlameParticle2(20, 0.1f, 0.91f, 0.25f, 0.5f), c, 0.05f);
                        }
                    }
                }
            }

            if (fakeTimer > 0)
                FakeKill();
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
            if (fakeTimer > 0)
                return;

            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            int dust = 0;
            switch (candyVariant)
            {
                case 0:
                    dust = 296;
                    break;
                case 1:
                    dust = 173;
                    break;
                case 2:
                    dust = 298;
                    break;
            }
            for (int i = 0; i < 12; i++)
            {
                int dust2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dust, 0, 0, Scale: 1.5f);
                Main.dust[dust2].velocity *= 10f;
                Main.dust[dust2].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Level >= 5)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<TrickOTreater_Explosion>(), Projectile.damage / 2, Projectile.knockBack, Main.myPlayer, candyVariant);

            if (Level >= 4)
            {
                switch (candyVariant)
                {
                    case 0:
                        target.AddBuff(BuffID.ShadowFlame, 120);
                        break;
                    case 1:
                        target.AddBuff(BuffID.Frostburn2, 120);
                        break;
                    case 2:
                        target.AddBuff(BuffID.OnFire3, 120);
                        break;
                }
            }
            FakeKill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(3, 3, candyVariant, Projectile.frame);
            Vector2 origin = rect.Size() / 2f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            float rotation = Projectile.rotation;
            float opacity = Projectile.Opacity;
            Main.EntitySpriteDraw(texture.Value, drawPos, rect, new Color(255, 255, 255, 50) * opacity, rotation, origin, Projectile.scale * 1.2f, spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, drawPos, rect, Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, spriteEffects, 0);
            //Main.EntitySpriteDraw(texture.Value, drawPos, rect, new Color(255, 255, 255, 100) * opacity, rotation, origin, Projectile.scale * 1.1f, spriteEffects, 0);
            return false;
        }
        private int fakeTimer;
        private void FakeKill()
        {
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            AttackStatus = 2;

            if (fakeTimer == 0)
            {
                SoundEngine.PlaySound(SoundID.Tink, Projectile.position);
                int dust = 0;
                switch (candyVariant)
                {
                    case 0:
                        dust = 296;
                        break;
                    case 1:
                        dust = 173;
                        break;
                    case 2:
                        dust = 298;
                        break;
                }
                for (int i = 0; i < 12; i++)
                {
                    int dust2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dust, 0, 0, Scale: 1.5f);
                    Main.dust[dust2].velocity *= 5f;
                    Main.dust[dust2].noGravity = true;
                }
            }
            if (fakeTimer++ >= 30)
                Projectile.Kill();
        }
    }
    public class TrickOTreater_Explosion : ModProjectile
    {
        private ref float Candy => ref Projectile.ai[0];

        private Color c;

        private float GlowTimer;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 30;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            if(Projectile.timeLeft == 30)
            {
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 0.25f;
                switch (Candy)
                {
                    case 0:
                        c = Color.Magenta;
                        break;
                    case 1:
                        c = Color.Cyan;
                        break;
                    case 2:
                        c = Color.Yellow;
                        break;
                }
            }
            if (Projectile.timeLeft > 24)
            {
                Vector2 vel = Vector2.UnitY.RotateRandom(0.5f) * -3;
                ParticleSystem.NewParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), vel, new FlameParticle2(30, .4f, .8f), c, 0.072f);
            }
            Lighting.AddLight(Projectile.Center, 0.2f, 0.2f, 0.2f);
            GlowTimer += 2;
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
            Color edge = c * (4f / (GlowTimer + 1)) * opacity;
            Color core = Color.White * (4f / (GlowTimer + 1)) * opacity;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            float glowScale = 1;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge, 0, origin2, glowScale * 2, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core, 0, origin2, glowScale, 0, 0);
            }
            float shockwaveScale = EaseFunction.EaseQuadOut.Ease(1 - opacity) * glowScale * 0.25f;
            for (int i = 0; i < 3; i++)
                Main.spriteBatch.Draw(shockwave, position, new Rectangle?(rect), edge, 0, origin, shockwaveScale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
