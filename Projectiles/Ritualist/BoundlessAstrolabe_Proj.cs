using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using Redemption.Textures;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class BoundlessAstrolabe_MainStar : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private ref float Level => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private ref float BurstTimer => ref Projectile.ai[2];

        private Vector2 originalPos;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;
        }
        public override void AI()
        {
            Projectile.timeLeft = 2;
            if (BurstTimer > 0)
            {
                FakeKill();
            }
            else
            {
                if (Timer++ == 0)
                    Level = Player.GetModPlayer<RitualistPlayer>().SpiritLevel;

                CheckEnemyCollide();
                if (!Player.active || Player.dead || !Player.channel || Projectile.ai[1] >= 180 || enemyCollide)
                    FakeKill();

                float maxDetectRadius = Level < 4 ? 5 : 10;
                Projectile.scale = MathF.Min(Projectile.scale + 0.05f, maxDetectRadius);
                Projectile.width = (int)(36 * Projectile.scale);
                Projectile.height = (int)(36 * Projectile.scale);

                Projectile.rotation += 0.4f;
                Projectile.velocity.Y += 0.2f;

                float dir = Main.MouseWorld.X > Projectile.Center.X ? 1 : -1;
                Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, dir * 4, 0.05f);

                if (Timer % 8 == 0)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<BoundlessAstrolabe_Spark>(), Projectile.damage / 4, Projectile.knockBack, Projectile.owner, Level);
                }

                if (Timer % 5 == 0)
                    RedeParticleManager.CreateRainbowParticle(Projectile.Center, Vector2.UnitX.RotateRandom(6.28f), 0.2f, new Color(255, 148, 245));

            }
                Lighting.AddLight(Projectile.Center, 1f, 0.6f, 0.9f);
        }
        public bool enemyCollide;
        public void CheckEnemyCollide()
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.dontTakeDamage || npc.friendly || npc.lifeMax <= 5 || npc.Redemption().invisible || npc.immortal)
                    continue;

                Rectangle hitbox = npc.Hitbox;
                enemyCollide = hitbox.Intersects(Projectile.Hitbox);
                if (enemyCollide)
                    break;
            }
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = 32;
            height = 32;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
        private void FakeKill()
        {
            Projectile.friendly = false;
            Projectile.timeLeft = 2;
            Projectile.rotation += 0.2f;
            if (BurstTimer++ == 0)
            {
                originalPos = Projectile.Center;
            }
            if (BurstTimer < 30)
            {
                Projectile.velocity *= 0f;
                Vector2 shake = Vector2.UnitX.RotatedByRandom(3.14f) * MathF.Sin(BurstTimer);
                Projectile.Center = originalPos + shake * 3;
                Projectile.scale += 0.02f;
            }
            else
            {
                Player.channel = false;
                Projectile.Kill();
            }
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<BoundlessAstrolabe_Explosion>(), Projectile.damage * 2, Projectile.knockBack, Projectile.owner, Level < 3 ? 3 : Level);

            if (!enemyCollide)
                return;

            if (Level >= 5)
            {
                float randomRotation = Main.rand.NextFloat(360);
                for (int i = 0; i < 5; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(30, MathHelper.ToRadians(randomRotation + 72 * i)), ProjectileType<BoundlessAstrolabe_SubStar>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner, Level);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 v = Projectile.Center - Main.screenPosition;
            Color baseColor = Projectile.GetAlpha(Color.White);
            Color mainColor = Color.Lerp(baseColor, Color.Transparent, BurstTimer / 40f);
            Color detonatingColor = Color.White with { A = 0 };

            Main.EntitySpriteDraw(texture, v, new Rectangle?(rect), mainColor, Projectile.rotation, origin, 1, spriteEffects, 0);
            Main.EntitySpriteDraw(texture, v, new Rectangle?(rect), detonatingColor * (BurstTimer / 20f), Projectile.rotation, origin, 1, spriteEffects, 0);
            DrawHitbox();
            DrawDetonating();
            return false;
        }
        public void DrawDetonating()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D flare = Request<Texture2D>("Redemption/Particles/RainbowParticle3").Value;
            Rectangle rect = flare.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 position = Projectile.Center - Main.screenPosition;

            float progress = BurstTimer / 30f;
            float rotation = progress * 0.25f;
            float scale = 0.75f;
            Color color = BaseUtility.MultiLerpColor(EaseFunction.EaseQuadOut.Ease(progress), Color.Transparent, RedeColor.NebColour);

            Main.EntitySpriteDraw(flare, position, new Rectangle?(rect), color, rotation, origin, scale, 0, 0);

            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle glowRect = glow.Frame();
            Vector2 glowOrigin = glowRect.Size() * 0.5f;
            Color glowColor = Color.Lerp(Color.Transparent, Color.White, EaseFunction.EaseQuadOut.Ease(progress));

            Main.EntitySpriteDraw(glow, position, null, glowColor, 0, glowOrigin, 3, 0, 0f);
            Main.EntitySpriteDraw(glow, position, null, glowColor, 0, glowOrigin, 3, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public void DrawHitbox()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D glow = Request<Texture2D>("Redemption/Textures/Spotlight").Value;
            Rectangle glowRect = glow.Frame();
            Vector2 glowOrigin = glowRect.Size() * 0.5f;

            float progress = 1 - BurstTimer / 20f;
            float rotation = Main.LocalPlayer.miscCounter * 0.01f;
            float scale = Projectile.scale * 0.3f;
            float pulse = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1, 2, 1);
            Color color = BaseUtility.MultiLerpColor(EaseFunction.EaseQuadOut.Ease(progress), Color.Transparent, RedeColor.NebColour);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.EntitySpriteDraw(glow, position, new Rectangle?(glowRect), color * 0.35f * pulse, rotation, glowOrigin, scale, 0, 0);

            Texture2D texture = CommonTextures.Shockwave2.Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            scale = Projectile.scale * 0.08f;

            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), color * 0.25f * pulse, rotation, origin, scale, 0, 0);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), color * 0.25f * pulse, -rotation, origin, scale * 0.5f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class BoundlessAstrolabe_Explosion : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];

        private float GlowTimer;

        private float scale;

        private Vector2 origPos;
        public override string Texture => Redemption.EMPTY_TEXTURE;

        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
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
            if (GlowTimer == 0)
            {
                origPos = Projectile.Center;
                Projectile.width = Projectile.height = 200 + (int)(Level * 150);
                Projectile.Center = origPos;

                scale = 1 + Level;

                SoundEngine.PlaySound(CustomSounds.PlasmaBlast with { Volume = 1f, Pitch = 0.1f }, Projectile.Center);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2 + Level;
            }
            GlowTimer += 3;
            Lighting.AddLight(Projectile.Center, 1f, 0.6f, 0.9f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Confused, 600);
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
            Color edge = RedeColor.NebColour * (4f / (GlowTimer + 1)) * opacity;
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
    public class BoundlessAstrolabe_SubStar : ModProjectile
    {
        private ref float Level => ref Projectile.ai[0];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 120;
        }
        public override void AI()
        {
            Projectile.rotation += 0.01f + MathF.Abs(Projectile.velocity.X * 0.1f);
            if (Projectile.timeLeft < 116)
            {
                Projectile.friendly = true;

                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                    Projectile.Move(target.Center, 20, 10);
                else
                    Projectile.velocity *= 0.945f;
            }

            if (++Projectile.localAI[0] % 5 == 0 && Projectile.velocity.Length() > 1)
                RedeParticleManager.CreateRainbowParticle(Projectile.Center, Vector2.Zero, 0.2f, new Color(255, 148, 245), 1, 30);

            Lighting.AddLight(Projectile.Center, 1f, 0.6f, 0.9f);
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<BoundlessAstrolabe_Explosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
           
            if(Level >= 6)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<BoundlessAstrolabe_Spark>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner, -1);
        }
    }
    public class BoundlessAstrolabe_Spark : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 60;
        }
        public override void AI()
        {
            if (Projectile.ai[0]== -1)
            {
                Projectile.penetrate = -1;
            }
            else
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                {
                    Projectile.Move(target.Center, 12, 30);
                }
            }
            Lighting.AddLight(Projectile.Center, 1f, 0.6f, 0.9f);
            for (int i = 0; i < 10; i++)
            {
                Vector2 drawPos = Projectile.Center + Main.rand.NextVector2Square(-4, 4);
                Vector2 dir = Vector2.UnitX.RotateRandom(6.28f) * 4;
                Dust d = Dust.NewDustPerfect(drawPos, DustID.HallowedTorch, dir.RotatedByRandom(0.5f));
                d.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                d.noGravity = true;
            }
            if (Projectile.timeLeft % 3 == 0)
            {
                Vector2 vel = Vector2.UnitX.RotatedByRandom(6.28f);
                RedeParticleManager.CreateSpeedParticle(Projectile.Center, vel, 1, new Color(200, 100, 210).WithAlpha(0), 0.1f, 12, 0, 80);
                RedeParticleManager.CreateSpeedParticle(Projectile.Center, vel.RotatedBy(MathF.Tau * 0.333f), 1, new Color(200, 100, 210).WithAlpha(0), 0.1f, 12, 0, 80);
                RedeParticleManager.CreateSpeedParticle(Projectile.Center, vel.RotatedBy(MathF.Tau * 0.666f), 1, new Color(200, 100, 210).WithAlpha(0), 0.1f, 12, 0, 80);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, new Vector2(1f, 1f), new Color(200, 100, 210), 12);
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 drawPos = Projectile.Center + Main.rand.NextVector2Square(-4, 4);
                Vector2 dir = Vector2.UnitX.RotateRandom(6.28f) * 4;
                Dust d = Dust.NewDustPerfect(drawPos, DustID.HallowedTorch, dir.RotatedByRandom(0.5f));
                d.fadeIn = 0.4f + Main.rand.NextFloat() * 0.15f;
                d.noGravity = true;
            }
            Vector2 vel = Vector2.UnitX.RotatedByRandom(6.28f);
            RedeParticleManager.CreateSpeedParticle(Projectile.Center, vel, 1, new Color(200, 100, 210).WithAlpha(0), 0.1f, 12, 0, 80);
            RedeParticleManager.CreateSpeedParticle(Projectile.Center, vel.RotatedBy(MathF.Tau * 0.333f), 1, new Color(200, 100, 210).WithAlpha(0), 0.1f, 12, 0, 80);
            RedeParticleManager.CreateSpeedParticle(Projectile.Center, vel.RotatedBy(MathF.Tau * 0.666f), 1, new Color(200, 100, 210).WithAlpha(0), 0.1f, 12, 0, 80);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, new Vector2(1f, 1f), new Color(200, 100, 210), 12);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}