using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_EmeraldGreatblade : ModRedeProjectile
    {
        private ref float Timer => ref Projectile.ai[0];
        private ref float AttackState => ref Projectile.ai[1];

        private Vector2 anchorPoint;

        private Vector2 positionVector;

        private float progress;

        private float startRotation;
        public override bool ShouldUpdatePosition() => AttackState == 3;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;

            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.rotation = MathHelper.ToRadians(-90);
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 2;

            Projectile.Redemption().TechnicallyMelee = true;
            trailVector = new Vector2[trailLength];
            noiseOffset = Main.rand.NextFloat(0.25f, 0.75f);
            shaderTimer = 40;
            swingCount = Main.rand.Next(2);

            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;
        }
        private float shaderTimer;
        private float shaderProgress;
        private float noiseOffset;
        private void FadeInOut(bool fadeIn, float maxTime = 60)
        {
            shaderProgress = EaseFunction.Linear.Ease(shaderTimer / maxTime);
            if (fadeIn)
                shaderTimer++;
            else
                shaderTimer--;
        }
        private int swingCount;
        private ref float NearbyTarget => ref Projectile.localAI[0];
        private ref float MaxTime => ref Projectile.localAI[1];
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2  || host.ai[0] == (float)FoolBoss_P2.ActionState.Defeat)
            {
                Projectile.Kill();
                return;
            }
            if (host.ModNPC is FoolBoss_P2 fool)
            {
                if (fool.phase < 2)
                    NormalBehavior(host, fool.phase);
                else
                    DesperationBehavior(host);
            }
        }
        private void NormalBehavior(NPC host, int phase)
        {
            if (AttackState == 0)
            {
                Projectile.rotation = MathHelper.ToRadians(-90) + host.rotation;
                Projectile.spriteDirection = host.spriteDirection;

                FadeInOut(true, 60 * Projectile.MaxUpdates);
                Projectile.Center = host.Center + new Vector2(host.direction * 15, -70).RotatedBy(host.rotation);

                if (shaderTimer < 40 * Projectile.MaxUpdates)
                {
                    if (shaderTimer % 12 == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                        {
                            PositionInWorld = Projectile.Center,
                            MovementVector = Vector2.Zero
                        });
                    }
                }
                if (host.ai[0] == (int)FoolBoss_P2.ActionState.EmeraldGreatblade && host.ai[2] == 3)
                {
                    (host.ModNPC as FoolBoss_P2).greatBlade = true;
                    AttackState = 2;
                    MaxTime = 30;
                    shaderTimer = 0;
                    Timer = 0;
                    return;
                }
            }
            if (AttackState == 1)
            {
                anchorPoint = host.Center;
                progress = Timer / ((int)MaxTime * Projectile.MaxUpdates);
                if (Timer == 0)
                {
                    Projectile.spriteDirection = host.direction;
                    startRotation = host.Center.DirectionTo(HostAttacker().Center).ToRotation();
                }
                if (progress <= 1f)
                {
                    float swingProgress = EaseFunction.EaseQuinticInOut.Ease(progress);
                    if (swingCount % 2 == 1)
                        swingProgress = EaseFunction.EaseQuinticInOut.Ease(1 - progress);

                    float start = MathHelper.ToRadians(-150) * Projectile.spriteDirection;
                    float end = MathHelper.ToRadians(150) * Projectile.spriteDirection;
                    Projectile.rotation = startRotation + BaseUtility.MultiLerp(swingProgress, start, end);

                    positionVector = Projectile.rotation.ToRotationVector2() * 70;
                }
                else
                {
                    NearbyTarget = 0;
                    AttackState = 2;

                    if (++swingCount >= 3)
                        Projectile.Kill();

                    return;
                }
                if (Timer == (int)MaxTime / 2 * Projectile.MaxUpdates)
                {
                    SoundEngine.PlaySound(CustomSounds.Swoosh1, Projectile.position);
                    CreateSplittingSlash(phase);
                }
                if (NearbyTarget == 1)
                {
                    TrailSetUp();
                    Timer++;
                }
                Projectile.Center = anchorPoint;
                Projectile.hostile = progress >= 0.2f && progress <= 0.8f;
            }
            if (AttackState == 2)
            {
                if (host.ai[0] == (int)FoolBoss_P2.ActionState.EmeraldGreatblade && host.ai[2] == 4)
                {
                    AttackState = 1;
                    MaxTime = 30;
                    shaderTimer = 0;
                    Timer = 0;
                    return;
                }
                anchorPoint = host.Center;
                Projectile.spriteDirection = host.direction;
                startRotation = host.Center.DirectionTo(HostAttacker().Center).ToRotation();

                float swingProgress = 0;
                if (swingCount % 2 == 1)
                    swingProgress = 1;

                float start = MathHelper.ToRadians(-150) * Projectile.spriteDirection;
                float end = MathHelper.ToRadians(150) * Projectile.spriteDirection;
                Projectile.rotation.SlowRotation(startRotation + BaseUtility.MultiLerp(swingProgress, start, end), 0.1f);

                positionVector = Projectile.rotation.ToRotationVector2() * 70;
                Projectile.Center = anchorPoint;
            }
            Vector2 hitboxPos = Projectile.Center + positionVector;
            Rectangle clashHitbox = new((int)hitboxPos.X - 80, (int)hitboxPos.Y - 80, 160, 160);
            Projectile.Redemption().swordHitbox = clashHitbox;

        }
        private void DesperationBehavior(NPC host)
        {
            Projectile.Opacity = host.Opacity;
            if (AttackState == 0)
            {
                Projectile.rotation = MathHelper.ToRadians(-90);
                Projectile.spriteDirection = host.spriteDirection;

                FadeInOut(true, 60 * Projectile.MaxUpdates);
                Projectile.Center = host.Center + new Vector2(host.direction * (27 - 12), -50);

                if (shaderTimer < 40 * Projectile.MaxUpdates)
                {
                    if (shaderTimer % 12 == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                        {
                            PositionInWorld = Projectile.Center,
                            MovementVector = Vector2.Zero
                        });
                    }
                }
                if (host.ai[0] == (int)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && host.ai[2] == 3)
                {
                    swingCount = 6;
                    AttackState = 2;
                    MaxTime = 30;
                    shaderTimer = 0;
                    Timer = 0;
                    return;
                }
            }
            if (AttackState == 1)
            {
                anchorPoint = host.Center;
                progress = Timer / ((int)MaxTime * Projectile.MaxUpdates);
                if (Timer == 0)
                {
                    Projectile.spriteDirection = host.direction;
                    startRotation = host.Center.DirectionTo(HostAttacker().Center).ToRotation();
                }
                if (progress <= 1f)
                {
                    float swingProgress = EaseFunction.EaseQuinticInOut.Ease(progress);
                    if (swingCount % 2 == 1)
                        swingProgress = EaseFunction.EaseQuinticInOut.Ease(1 - progress);

                    float start = MathHelper.ToRadians(-150) * Projectile.spriteDirection;
                    float end = MathHelper.ToRadians(150) * Projectile.spriteDirection;
                    Projectile.rotation = startRotation + BaseUtility.MultiLerp(swingProgress, start, end);

                    positionVector = Projectile.rotation.ToRotationVector2() * 80;
                }
                else
                {
                    NearbyTarget = 0;
                    AttackState = 2;
                    return;
                }
                if (Timer == (int)MaxTime / 2 * Projectile.MaxUpdates)
                {
                    SoundEngine.PlaySound(CustomSounds.Swoosh1, Projectile.position);
                    CreateSplittingSlash(2);
                }
                if (NearbyTarget == 1)
                {
                    TrailSetUp();
                    Timer++;
                }
                Projectile.Center = anchorPoint;
                Projectile.hostile = progress >= 0.2f && progress <= 0.8f;
            }
            if (AttackState == 2)
            {
                if (host.ai[0] == (int)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && host.ai[2] == 4)
                {
                    AttackState = 1;
                    MaxTime = 30;
                    shaderTimer = 0;
                    Timer = 0;
                    return;
                }
                anchorPoint = host.Center;
                Projectile.spriteDirection = host.direction;

                Vector2 dir = host.velocity;
                startRotation = dir.ToRotation() + (Projectile.spriteDirection == 1 ? 0 : 3.14f);

                float swingProgress = 0;
                if (swingCount % 2 == 1)
                    swingProgress = 1;

                float start = MathHelper.ToRadians(-150) * Projectile.spriteDirection;
                float end = MathHelper.ToRadians(150) * Projectile.spriteDirection;
                Projectile.rotation.SlowRotation(startRotation + BaseUtility.MultiLerp(swingProgress, start, end), 0.1f);

                positionVector = Projectile.rotation.ToRotationVector2() * 80;
                Projectile.Center = anchorPoint;
            }
            if(AttackState == 3)
            {
                if(swingCount++ == 5)
                {
                    for (int k = oldPos.Length - 1; k > 0; k--)
                    {
                        oldPos[k] = Projectile.Center;
                        oldRot[k] = Projectile.rotation;
                    }
                    oldPos[0] = Projectile.Center;
                    oldRot[0] = Projectile.rotation;
                }
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldRot[k] = oldRot[k - 1];
                }
                oldPos[0] = Projectile.Center;
                oldRot[0] = Projectile.rotation;

                Projectile.tileCollide = true;
                Projectile.hostile = true;
                Projectile.rotation += 0.4f;
            }
            Vector2 hitboxPos = Projectile.Center + positionVector;
            Rectangle clashHitbox = new((int)hitboxPos.X - 80, (int)hitboxPos.Y - 80, 160, 160);
            Projectile.Redemption().swordHitbox = clashHitbox;
        }
        private void CreateSplittingSlash(int phase)
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            float rand = Main.rand.NextFloat(6.28f);

            int num = Main.rand.Next(1, 4);
            if (phase == 1)
                num = Main.rand.Next(2, 5);
            if (phase >= 2)
                num = Main.rand.Next(3, 5);

            int dir = Main.rand.NextBool() ? 1 : -1;
            for (int i = 0; i < num; i++)
            {
                Vector2 pos = Projectile.Center;
                Vector2 vel = Vector2.UnitX.RotatedBy(3.14f / num * i + rand);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<FoolBoss_P2_SplittingSlash_Proj>(), Projectile.damage, Projectile.knockBack, -1, dir, ai2: host.whoAmI);
            }
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            Vector2 hitboxPos = Projectile.Center + positionVector;
            hitbox = new((int)hitboxPos.X - 40, (int)hitboxPos.Y - 40, 80, 80);
        }
        public override bool CanHitPlayer(Player target) => true;
        public override bool? SafeCanHitNPC(NPC target) => Projectile.hostile ? null : false;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (npc.ai[0] >= (float)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && npc.ai[0] <= (float)FoolBoss_P2.ActionState.Desperation_TimeBubble)
                modifiers.FinalDamage *= FoolBoss_P2.DesperationDamageReduction(target);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(CustomSounds.CrystalSmash, Projectile.position);

            for (int i = 0; i < 12; i++)
                RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.LightGreen);
          
            if (Main.netMode != NetmodeID.Server)
            {
                for (int i = 0; i < 6; i++)
                {
                    int d = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 20), Main.rand.NextVector2Unit().ToRotation()), Find<ModGore>("Redemption/EmeraldGreatbladeGore4").Type);
                    Main.gore[d].timeLeft = 30;
                }
                for (int i = 0; i < 3; i++)
                {
                    int d = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotateRandom(MathHelper.PiOver4) * 0.3f, Find<ModGore>("Redemption/EmeraldGreatbladeGore" + (i + 1)).Type);
                    Main.gore[d].timeLeft = 30;
                }
            }
            return base.OnTileCollide(oldVelocity);
        }
        public override void OnKill(int timeLeft)
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            (host.ModNPC as FoolBoss_P2).greatBlade = false;

            SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
            {
                PositionInWorld = Projectile.Center + positionVector,
                MovementVector = Vector2.Zero
            });
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawBlade(lightColor);
            return false;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
        }
        private Vector2[] oldPos = new Vector2[24];
        private float[] oldRot = new float[24];
        private void DrawBlade(Color lightColor)
        {
            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoise").Value;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 2);
            Vector2 drawOrigin = rect.Size() / 2;
            Vector2 pos = Projectile.Center;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (AttackState == 0 && Projectile.ai[2] >= 0)
            {
                NPC host = Main.npc[(int)Projectile.ai[2]];
                if (host.ModNPC is FoolBoss_P2 fool)
                {
                    Main.spriteBatch.End();
                    Main.spriteBatch.BeginDefault(true);

                    Effect effect = Request<Effect>("Redemption/Effects/NoisyFade").Value;

                    Color outline = Color.LightSeaGreen;
                    effect.Parameters["outlineColor"].SetValue(outline.ToVector4());
                    effect.Parameters["uImageSize0"].SetValue(rect.Size());
                    effect.Parameters["uSourceRect"].SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
                    effect.Parameters["uImageSize1"].SetValue(new Vector2(.5f, .5f));
                    effect.Parameters["progress"].SetValue(shaderProgress);
                    effect.Parameters["noiseOffset"].SetValue(Vector2.One * noiseOffset);
                    effect.Parameters["outlineWidth"].SetValue(0.1f);
                    effect.Parameters["colorBorder"].SetValue(0.5f);

                    Main.graphics.GraphicsDevice.Textures[1] = noise;
                    effect.CurrentTechnique.Passes[0].Apply();
                    Main.EntitySpriteDraw(texture, pos - Main.screenPosition, texture.Frame(1, 2, 0, fool.phase > 0 ? 1 : 0), lightColor, rotation, drawOrigin, Projectile.scale, spriteEffects, 0);

                    Main.spriteBatch.End();
                    Main.spriteBatch.BeginDefault();
                }
            }
            if (AttackState >= 1 && shaderTimer++ >= 2)
            {
                if (AttackState != 3)
                {
                    Main.EntitySpriteDraw(texture, pos + Projectile.rotation.ToRotationVector2() * 80 - Main.screenPosition, texture.Frame(1, 2, 0, 1), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
                }
                else
                {
                    for (int i = oldPos.Length - 1; i >= 0; i--)
                    {
                        Color col = Projectile.GetAlpha(lightColor) * (1 - i / (float)oldPos.Length);
                        Main.EntitySpriteDraw(texture, oldPos[i] - Main.screenPosition, texture.Frame(1, 2, 0, 1), col, oldRot[i], drawOrigin, Projectile.scale, spriteEffects, 0);
                    }
                }
            }
        }
        #region draw trail
        private Color baseColor = Color.LightSeaGreen;
        private Color endColor = Color.LightGreen;

        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 20;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                if (trailCache.Count > 3)
                    ManageTrail();
            }
        }
        public void ManageCache()
        {
            for (int i = trailVector.Length - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = positionVector;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(anchorPoint + trailVector[i] * 2f);
                }
            }
        }
        public void ManageTrail()
        {
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = BaseUtility.MultiLerpColor(factor.X, baseColor, endColor);
                float opacity = BaseUtility.MultiLerp(EaseFunction.EaseCubicInOut.Ease(progress), 0, 1, 0) * Projectile.Opacity;
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), anchorPoint);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/HikariteDaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["minimumDistanceFromCenter"].SetValue(2f);
            effect.Parameters["squishToEdgeFactor"].SetValue(2);
            effect.Parameters["squishPowerInverse"].SetValue(0.75f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(10);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}
