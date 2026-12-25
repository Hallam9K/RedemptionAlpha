using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_CrystalShard : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = 1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 800;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.rotation = RedeHelper.RandomRotation();
            Projectile.hide = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;

            InitializeTrail();
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            FakeKill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.Redemption().spiritSummon)
                target.Redemption().spiritSummonHitCD = 0;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        private readonly int NUMPOINTS = 10;
        public Color baseColor = Color.LightSeaGreen;
        public Color endColor = Color.LightSeaGreen;
        public Color edgeColor = Color.LightSeaGreen;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 7f;
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault();

            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            if (fakeTimer <= 0)
            {
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, texture.Size() / 2, Projectile.scale * 0.9f, spriteEffects);

                Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);
            }
            return false;
        }

        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not FoolBoss || !npc.HasValidTarget)
            {
                Projectile.Kill();
                return;
            }

            Entity attacker = (npc.ModNPC as ModRedeNPC).Attacker();

            switch (Projectile.ai[0])
            {
                case 0:
                    Projectile.velocity *= .95f;
                    if (Projectile.localAI[0]++ >= 20 + (Projectile.ai[1] * 4))
                    {
                        Projectile.localAI[0] = 0;
                        Projectile.ai[0] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    Projectile.rotation.SlowRotation((npc.Center - Projectile.Center).ToRotation() - MathHelper.PiOver2, (float)Math.PI / 20);
                    Vector2 move = npc.Center + Vector2.One.RotatedBy((attacker.Center - npc.Center).ToRotation() - MathHelper.PiOver2 + MathHelper.ToRadians(15 * Projectile.ai[1])) * 80;
                    Projectile.Move(move, 20, 20 / (1 + Projectile.localAI[0]));
                    if (Projectile.localAI[0]++ >= 50)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport1 with { Pitch = 0.4f }, Projectile.position);

                        Projectile.velocity = RedeHelper.PolarVector(7, Projectile.rotation - MathHelper.PiOver2);
                        Projectile.ai[0] = 2;
                        for (int i = 0; i < 8; i++)
                        {
                            int dust = Dust.NewDust(Projectile.Center - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 2f);
                            Main.dust[dust].noGravity = true;
                            Main.dust[dust].velocity *= 0;
                            Color dustColor = Color.LightGreen with { A = 0 };
                            Main.dust[dust].color = dustColor;
                        }
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    Projectile.extraUpdates = 1;
                    Projectile.hostile = true;
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                    Projectile.velocity *= 1.03f;
                    break;
            }

            if (Projectile.timeLeft <= 1 || Projectile.penetrate <= 0)
                FakeKill();

            if (fakeTimer > 0)
                FakeKill();
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 3 * mult * Projectile.Opacity;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X * Projectile.Opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(4),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 2 * mult * Projectile.Opacity;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
            trail2.SetPositions(cache2.ToArray(), Projectile.Center + Projectile.velocity);
        }

        public int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
                for (int i = 0; i < 3; i++)
                {
                    Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(3, 6), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                    float scale = Main.rand.NextFloat(0.15f, 0.3f);
                    float opacity = Main.rand.NextFloat(0.7f, 8f);
                    float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                    int maxTime = Main.rand.Next(20, 30);
                    RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, direction.RotateRandom(0.1f), scale, Color.LightSeaGreen.WithAlpha(0), opacity, slowdown, maxTime);
                }
                for (int i = 0; i < 12; i++)
                {
                    Vector2 vel = Projectile.velocity.RotateRandom(.25f) * 0.5f;
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, vel.X, vel.Y, Scale: 1);
                    Main.dust[d].noGravity = true;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= 60)
                Projectile.Kill();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] > 1)
                FakeKill();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            for (int i = 0; i < 3; i++)
            {
                Vector2 direction = RedeHelper.PolarVector(Main.rand.Next(3, 6), MathHelper.ToRadians(Main.rand.Next(0, 360)));
                float scale = Main.rand.NextFloat(0.15f, 0.3f);
                float opacity = Main.rand.NextFloat(0.7f, 8f);
                float slowdown = Main.rand.NextFloat(0.89f, 0.92f);
                int maxTime = Main.rand.Next(20, 30);
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, direction.RotateRandom(0.1f), scale, Color.LightSeaGreen.WithAlpha(0), opacity, slowdown, maxTime);
            }
            for (int i = 0; i < 12; i++)
            {
                Vector2 vel = Projectile.velocity.RotateRandom(.25f) * 0.5f;
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, vel.X, vel.Y, Scale: 1);
                Main.dust[d].noGravity = true;
            }
        }
    }
    public class FoolBoss_CrystalShard2 : FoolBoss_CrystalShard
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 18;
            Projectile.height = 18;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}