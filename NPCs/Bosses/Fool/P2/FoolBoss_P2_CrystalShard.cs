using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_CrystalShard : ModRedeProjectile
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
            Projectile.alpha = 255;
            Projectile.hide = true;

            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 400;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 2;

            InitializeTrail();
        }
        public override bool ShouldUpdatePosition() => timeStopTimer == 0;
        int timeStopTimer;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not FoolBoss_P2 || fakeTimer > 0)
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.ai[0] == 0)
            {
                if (!Projectile.reflected)
                    Projectile.hostile = Projectile.alpha <= 0;
                if (Projectile.alpha > 0)
                    Projectile.alpha -= 25;
                Projectile.tileCollide = Projectile.alpha <= 200;

                if (Projectile.velocity.LengthSquared() < 10 * 10)
                    Projectile.velocity *= 1.02f;

                timeStopTimer = 0;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<FoolBoss_P2_TimeBubble>())
                        continue;

                    if (!Projectile.Hitbox.Intersects(proj.Hitbox))
                        continue;

                    Projectile.hostile = false;
                    Projectile.timeLeft++;
                    timeStopTimer = 1;

                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 25;

                    if (Projectile.velocity.LengthSquared() < 15 * 15)
                        Projectile.velocity *= 1.02f;
                }
            }
            if (Projectile.ai[0] == 2 && npc.HasValidTarget)
            {
                Projectile.penetrate = -1;
                if (Projectile.ai[1]-- <= 0)
                {
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 6;
                }
                if (Projectile.timeLeft > 240)
                {
                    Projectile.hostile = false;
                    Vector2 targetDir = Projectile.Center.DirectionTo(HostAttacker().Center) * 0.1f;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, targetDir, Utils.GetLerpValue(360, 240, Projectile.timeLeft) * 0.08f);
                }
                if (Projectile.timeLeft == 240)
                {
                    if (!Projectile.reflected)
                        Projectile.hostile = true;
                    Projectile.velocity *= 300;
                }
                if (Projectile.timeLeft < 230)
                {
                    Vector2 pos = Projectile.Center;
                    Vector2 vel = Projectile.velocity;
                    RedeParticleManager.CreateImpactParticle(pos - vel * 2, vel * 0.5f, 1, Color.White, 8, -0.25f, 5, 2f);
                    Projectile.Kill();
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (npc.ai[0] >= (float)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && npc.ai[0] <= (float)FoolBoss_P2.ActionState.Desperation_TimeBubble)
                modifiers.FinalDamage *= FoolBoss_P2.DesperationDamageReduction(target);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.ai[0] != 2)
                FakeKill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.Redemption().spiritSummon)
                target.Redemption().spiritSummonHitCD = 0;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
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
            if (Main.netMode != NetmodeID.Server && !Main.gamePaused)
            {
                if (timeStopTimer == 0)
                {
                    TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                    ManageTrail();
                }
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
            if (fakeTimer == 0)
            {
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, texture.Size() / 2, Projectile.scale * 0.9f, spriteEffects);
                Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);
            }
            return false;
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
            Projectile.velocity *= 0;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= 60)
                Projectile.Kill();
        }
    }
}