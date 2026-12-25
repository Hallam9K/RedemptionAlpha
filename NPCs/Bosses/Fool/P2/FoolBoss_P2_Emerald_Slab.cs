using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using static Terraria.NPC.NPCNameFakeLanguageCategoryPassthrough;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_Emerald_Slab : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[8];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;

            ElementID.ProjEarth[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.alpha = 255;
            Projectile.hide = true;

            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.Redemption().friendlyHostile = false;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            noiseOffset = Main.rand.NextFloat(0.25f, 0.75f);
            shaderTimer = 190;
            collideCount = 4;
            Projectile.frame = Main.rand.Next(3);

            for (int i = 0; i < 6; i++)
                randomDir[i] = Main.rand.NextFloat(100, 140);
        }
        public float[] randomDir = new float[6];

        protected float shaderTimer;
        protected float shaderProgress;
        protected float noiseOffset;
        public void FadeInOut(bool fadeIn, float maxTime = 60)
        {
            shaderProgress = EaseFunction.Linear.Ease(shaderTimer / maxTime);
            if (fadeIn)
                shaderTimer++;
            else
                shaderTimer--;
        }
        protected ref float AttackState => ref Projectile.localAI[0];
        protected ref float KickedCount => ref Projectile.ai[0];
        protected ref float OverlapTimer => ref Projectile.ai[1];
        protected Vector2 drawOffset;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2)
            {
                Projectile.Kill();
                return;
            }
            if (AttackState == 0)
            {
                if (Projectile.alpha > 0)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * Main.rand.NextFloat(.5f, 1f), Scale: Main.rand.NextFloat(2f, 3f));
                        Main.dust[dustIndex].noGravity = false;
                        dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * Main.rand.NextFloat(.5f, 1f), Scale: Main.rand.NextFloat(2f, 3f));
                        Main.dust[dustIndex].noGravity = false;

                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * Main.rand.NextFloat(.5f, 1f), Scale: Main.rand.NextFloat(2f, 3f));
                        Main.dust[d].fadeIn = 300;
                    }
                }

                if (Projectile.alpha > 0)
                    Projectile.alpha -= 15;

                FadeInOut(false, 190);

                drawOffset = Vector2.Zero;
                if (shaderTimer > 80 && shaderTimer <= 170)
                {
                    clockOpacity *= 0.94f;
                    if (shaderTimer == 170)
                    {
                        SoundEngine.PlaySound(CustomSounds.CrystalLancet, Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.ClockRing, Projectile.position);
                        clockOpacity = 2;
                    }
                    drawOffset = RedeHelper.Spread(1);
                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 pos = Projectile.Center + RedeHelper.Spread(80);
                        Dust d = Dust.NewDustPerfect(pos, DustID.Dirt);
                        d.velocity = Vector2.UnitY * 2;
                    }
                }
                if (OverlapTimer == 0)
                {
                    Projectile.hostile = false;
                    Projectile.timeLeft = 300;
                    Projectile.velocity *= 0.94f;
                }
                if (OverlapTimer >= 30)
                {
                    AttackState = 1;
                    collideCount = 4;
                    KickedCount++;
                    SoundEngine.PlaySound(CustomSounds.Slam2, Projectile.Center);
                    for (int i = 0; i < 8; i++)
                    {
                        Vector2 pos = host.Center;
                        Vector2 vel = host.velocity.SafeNormalize(default).RotatedBy(1.57f).RotateRandom(.35f) * Main.rand.NextFloat(20, 40) * (i < 4 ? 1 : -1);
                        RedeParticleManager.CreateImpactParticle(pos + vel, vel, .5f, Color.White, 8, -0.5f, 5, 2f);
                    }
                }
            }
            if (AttackState == 1)
            {
                if (!Projectile.reflected)
                {
                    Projectile.hostile = true;
                    Projectile.Redemption().friendlyHostile = true;
                }
                Projectile.tileCollide = true;
                if (collideCount <= 1)
                {
                    if (KickedCount <= 2)
                    {
                        Projectile.timeLeft = 300;
                        OverlapTimer = 0;
                        AttackState = 0;
                    }
                    else
                    {
                        Projectile.velocity *= 0.95f;
                        Projectile.position += RedeHelper.Spread(6 - Projectile.timeLeft / 10f);
                        if (Projectile.timeLeft == 50)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<FoolBoss_P2_EmeraldShock>(), Projectile.damage, Projectile.knockBack, -1, 3.5f, Projectile.whoAmI, host.whoAmI);
                    }
                }
            }
            if (Projectile.reflected)
            {
                Projectile.velocity *= 0.95f;
                Projectile.position += RedeHelper.Spread(6 - Projectile.timeLeft / 10f);
                if (Projectile.timeLeft > 50)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<FoolBoss_P2_EmeraldShock>(), Projectile.damage, Projectile.knockBack, -1, 3.5f, Projectile.whoAmI, host.whoAmI);
                    Projectile.timeLeft = 50;
                }

            }
            handRotation = MathHelper.Lerp(0, MathHelper.PiOver2, Projectile.timeLeft / 1800f);

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override bool ShouldUpdatePosition() => OverlapTimer == 0 || AttackState == 1;
        public int collideCount;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            collideCount--;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;

            if (collideCount >= 1)
            {
                Projectile.timeLeft = 60;
                Projectile.velocity *= 0.9f;

                SoundEngine.PlaySound(CustomSounds.GuardBreak.WithPitchOffset(.51f), Projectile.position);
                SoundEngine.PlaySound(CustomSounds.CrystalSmash, Projectile.position);
                for (int i = 0; i < 12; i++)
                    RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.LightGreen);

                NPC host = Main.npc[(int)Projectile.ai[2]];
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<FoolBoss_P2_EmeraldShock>(), Projectile.damage, Projectile.knockBack, -1, 0, 0, host.whoAmI);
                if (collideCount > 1)
                {
                    Projectile.timeLeft = 120;
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int tele = Projectile.NewProjectile(null, Projectile.Center, Projectile.velocity, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, HostAttacker().whoAmI, ai2: host.whoAmI);
                        FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[tele].ModProjectile;
                        telegraph.TeleMaxTime = 30;
                        telegraph.TeleColor = Color.LightGreen;
                        telegraph.TeleLength = 60;
                        telegraph.TeleWidth = 2f;
                        telegraph.LengthLimit = true;
                    }
                }
            }
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 150;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(CustomSounds.GuardBreak with { Volume = 2f, Pitch = .51f }, Projectile.position);
            for (int i = 0; i < 16; i++)
                RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(25, 25), 2, Color.LightGreen);

            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (host.ModNPC is FoolBoss_P2 fool && fool.phase != 0)
            {
                float max = 16;
                for (int i = 0; i < max; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.One.RotatedBy(i / max * MathF.Tau) * 2, ProjectileType<FoolBoss_P2_CrystalShard>(), Projectile.damage, Projectile.knockBack, -1, 0, 0, host.whoAmI);
                    if (Main.netMode != NetmodeID.MultiplayerClient && HostAttacker() != null)
                    {
                        int proj = Projectile.NewProjectile(null, Projectile.Center, Vector2.One.RotatedBy(i / max * MathF.Tau), ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, HostAttacker().whoAmI, ai2: host.whoAmI);
                        FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                        telegraph.TeleMaxTime = 30;
                        telegraph.TeleColor = Color.LightGreen;
                        telegraph.TeleLength = 40;
                        telegraph.TeleWidth = 0.2f;
                    }
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawClock();

            Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/swirlnoise").Value;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(3, 2);
            Vector2 drawOrigin = rect.Size() / 2;
            Vector2 pos = Projectile.Center + drawOffset;
            Vector2 shake = Main.rand.NextVector2Unit() * KickedCount * 2;

            if (AttackState != 0)
            {
                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = oldPos[k] - Main.screenPosition;
                    Color color = Projectile.GetAlpha(Color.LightGreen) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(texture.Value, drawPos + shake, texture.Frame(3, 2, Projectile.frame, 1), color.WithAlpha(0) * .7f, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
                }
            }

            for (int i = 0; i < KickedCount * 2; i++)
            {
                DrawLight(pos + shake, i);
            }

            Main.EntitySpriteDraw(texture.Value, pos + shake - Main.screenPosition, texture.Frame(3, 2, Projectile.frame, 1), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);

            if (KickedCount > 0)
            {
                Asset<Texture2D> crack = CommonTextures.GlassCrack;
                Main.EntitySpriteDraw(crack.Value, pos + shake - Main.screenPosition, null, Projectile.GetAlpha(Color.LightSeaGreen) * (KickedCount / 3f), Projectile.rotation, crack.Size() / 2, Projectile.scale * 0.3f, 0, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Effect effect = Request<Effect>("Redemption/Effects/NoisyFade").Value;

            Color outline = Color.LightSeaGreen;
            effect.Parameters["outlineColor"]?.SetValue(outline.ToVector4());
            effect.Parameters["uImageSize0"]?.SetValue(rect.Size());
            effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
            effect.Parameters["uImageSize1"]?.SetValue(new Vector2(1, 1));
            effect.Parameters["progress"]?.SetValue(shaderProgress);
            effect.Parameters["noiseOffset"]?.SetValue(Vector2.One * noiseOffset);
            effect.Parameters["outlineWidth"]?.SetValue(0.01f);
            effect.Parameters["colorBorder"]?.SetValue(0.5f);

            Main.graphics.GraphicsDevice.Textures[1] = noise;
            effect.CurrentTechnique.Passes[0].Apply();
            Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, texture.Frame(3, 2, Projectile.frame, 0), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale + 0.2f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            DrawClock();

            return false;
        }
        public void DrawLight(Vector2 pos, int flag)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D ray = Request<Texture2D>("Redemption/Textures/Ray2").Value;
            Rectangle rect = ray.Frame();
            Vector2 origin = new(rect.Size().X / 2, rect.Size().Y);
            Main.EntitySpriteDraw(ray, pos - Main.screenPosition, rect, Projectile.GetAlpha(Color.LightSeaGreen), MathHelper.ToRadians(flag * randomDir[flag] + Main.GlobalTimeWrappedHourly * 16f), origin, Projectile.scale * 2, SpriteEffects.FlipVertically, 0);

            Texture2D beam = Request<Texture2D>("Redemption/Textures/WhiteLightBeam").Value;
            Rectangle rect2 = beam.Frame();
            Vector2 origin2 = new(rect2.Size().X / 2, rect2.Size().Y);
            Vector2 size = new Vector2(.25f, .75f) * Projectile.scale;
            Main.EntitySpriteDraw(beam, pos - Main.screenPosition, rect2, Projectile.GetAlpha(Color.LightSeaGreen), MathHelper.ToRadians(flag * randomDir[flag] + Main.GlobalTimeWrappedHourly * 16f), origin2, size, SpriteEffects.FlipVertically, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public float clockOpacity;
        public float handRotation;
        public Asset<Texture2D> handMinute;
        public Asset<Texture2D> handHour;
        public void DrawClock()
        {
            handMinute ??= Request<Texture2D>("Redemption/Textures/magic_hand2");
            handHour ??= Request<Texture2D>("Redemption/Textures/magic_hand1");
            Main.spriteBatch.Draw(handMinute.Value, Projectile.Center - Main.screenPosition, null, new Color(241, 215, 108, 0) * clockOpacity, handRotation * 12, handMinute.Size() / 2, Projectile.scale + .2f, 0, 0);
            Main.spriteBatch.Draw(handHour.Value, Projectile.Center - Main.screenPosition, null, new Color(241, 215, 108, 0) * clockOpacity, handRotation, handHour.Size() / 2, Projectile.scale + .2f, 0, 0);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
    }
    public class FoolBoss_P2_EmeraldShock : ModRedeProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.scale = 0.5f;
            Projectile.hide = true;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.timeLeft = 17;
            maxTime = Projectile.timeLeft;
            flareTime = 16;
        }
        public override bool ShouldUpdatePosition() => false;
        public float indicatorOpacity;
        public float shockwaveOpacity;
        public int flareTime;
        public int maxTime;
        public int hostType;
        public override void AI()
        {
            Projectile host = Main.projectile[(int)Projectile.ai[1]];

            if (Projectile.timeLeft == maxTime)
            {
                Projectile.scale *= 1 + Projectile.ai[0];
                if (Projectile.ai[0] != 0)
                {
                    Projectile.timeLeft = 66;
                    maxTime = Projectile.timeLeft;
                    flareTime = 16;
                    hostType = host.type;
                }
            }
            if (Projectile.ai[0] != 0)
            {
                if (host.active && host.type == hostType)
                    Projectile.Center = host.Center;
            }
            Projectile.hostile = Projectile.timeLeft == flareTime;
            if (Projectile.timeLeft > flareTime)
            {
                indicatorOpacity = Utils.GetLerpValue(maxTime, flareTime, Projectile.timeLeft, true);
                shockwaveOpacity = 0;
                glowScale = 1;

                if (Projectile.timeLeft % 10 == 0)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        Vector2 vel = RedeHelper.PolarVector(20, -Main.rand.NextFloat(3.14f));
                        Vector2 scale = new(2 * Projectile.scale * Main.rand.NextFloat(0.75f, 1.25f), 0.25f);
                        RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + vel * 6 * Projectile.scale, vel, scale, new Color(150, 255, 215) * EaseFunction.EaseQuadIn.Ease(indicatorOpacity), 12);
                    }
                }
            }
            else
            {
                indicatorOpacity = 0;
                shockwaveOpacity = Utils.GetLerpValue(0, flareTime, Projectile.timeLeft, true);
                glowScale = 0 + 1 * EaseFunction.EaseQuadIn.Ease(shockwaveOpacity);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return MiscHelper.CheckCircularCollision(Projectile.Center, (int)(230 * Projectile.scale), targetHitbox);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public float glowScale = 1f;
        public override bool PreDraw(ref Color lightColor)
        {
            //GetInstance<GroundShockRenderer>().QueueDrawAction(DrawShockwave);
            DrawShockwave();
            return false;
        }
        public void DrawIndicator()
        {
            //RadialTelegraph3 Shockwave
            Texture2D tele = Request<Texture2D>("Redemption/Textures/RadialTelegraph3").Value;
            Rectangle rect = tele.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Vector2 position = Projectile.Center - Main.screenPosition;
            Color col = new Color(50, 255, 215);
            Main.spriteBatch.Draw(tele, position, rect, col * EaseFunction.EaseQuadOut.Ease(indicatorOpacity), 0, origin, 2.5f * Projectile.scale * 0.5f, 0, 0);

            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect2 = shockwave.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float ShockwaveScale(float x)
            {
                return EaseFunction.Linear.Ease(x - MathF.Floor(x)) * 1.05f * Projectile.scale;
            }
            Color ShockwaveColor(float x)
            {
                return new Color(50, 255, 215) * BaseUtility.MultiLerp(EaseFunction.EaseQuadIn.Ease(x - MathF.Floor(x)), 0, 1, 0);
            }
            for (int i = 0; i < 3; i++)
            {
                float opacity = EaseFunction.EaseQuadIn.Ease(indicatorOpacity);
                Main.spriteBatch.Draw(shockwave, position, rect2, ShockwaveColor(indicatorOpacity * 2 + i * 0.3f) * opacity, 0, origin2, ShockwaveScale(indicatorOpacity * 2 + i * 0.3f), 0, 0);
            }
            Texture2D glow = Request<Texture2D>("Redemption/Textures/TransitionTex").Value;
            Rectangle rect3 = glow.Frame();
            Vector2 origin3 = rect3.Size() * 0.5f;
            Main.spriteBatch.Draw(glow, position, rect3, col * EaseFunction.EaseCubicIn.Ease(indicatorOpacity), 0, origin3, 2.7f * Projectile.scale, 0, 0);
        }
        public void DrawShockwave()
        {
            Texture2D shockwave = Request<Texture2D>("Redemption/Textures/Shockwave2").Value;
            Rectangle rect = shockwave.Frame();
            Vector2 origin = rect.Size() * 0.5f;

            Texture2D glow = Request<Texture2D>("Redemption/Textures/TransitionTex").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            Color col = new Color(50, 255, 215);
            Color col2 = new Color(200, 255, 215);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            DrawIndicator();
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(glow, position, rect2, col2 * shockwaveOpacity, 0, origin2, 2 * glowScale * Projectile.scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, rect2, col * 0.35f * shockwaveOpacity, 0, origin2, 3 * glowScale * Projectile.scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, rect2, col * 0.35f * shockwaveOpacity, 0, origin2, 6 * glowScale * Projectile.scale, 0, 0);
            }
            float shockwaveScale = 1.2f * glowScale * Projectile.scale;
            for (int i = 0; i < 1; i++)
            {
                Main.spriteBatch.Draw(shockwave, position, rect, col * shockwaveOpacity, 0, origin, shockwaveScale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (npc.ai[0] >= (float)FoolBoss_P2.ActionState.Desperation_EmeraldGreatblade && npc.ai[0] <= (float)FoolBoss_P2.ActionState.Desperation_TimeBubble)
                modifiers.FinalDamage *= FoolBoss_P2.DesperationDamageReduction(target);
        }
    }
    public class FoolBoss_P2_Emerald_SlabF : FoolBoss_P2_Emerald_Slab
    {
        public override string Texture => "Redemption/NPCs/Bosses/Fool/P2/FoolBoss_P2_Emerald_Slab";
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2)
            {
                Projectile.Kill();
                return;
            }
            if (AttackState == 0)
            {
                if (Projectile.alpha > 0)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * Main.rand.NextFloat(.5f, 1f), Scale: Main.rand.NextFloat(2f, 3f));
                        Main.dust[dustIndex].noGravity = false;
                        dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * Main.rand.NextFloat(.5f, 1f), Scale: Main.rand.NextFloat(2f, 3f));
                        Main.dust[dustIndex].noGravity = false;

                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), Main.rand.NextFloat(-5, 5), Projectile.velocity.Y * Main.rand.NextFloat(.5f, 1f), Scale: Main.rand.NextFloat(2f, 3f));
                        Main.dust[d].fadeIn = 300;
                    }
                }

                if (Projectile.alpha > 0)
                    Projectile.alpha -= 15;

                FadeInOut(false, 190);

                drawOffset = Vector2.Zero;
                if (shaderTimer > 80 && shaderTimer <= 170)
                {
                    clockOpacity *= 0.94f;
                    if (shaderTimer == 170)
                    {
                        SoundEngine.PlaySound(CustomSounds.CrystalLancet, Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.ClockRing, Projectile.position);
                        clockOpacity = 2;
                    }
                    drawOffset = RedeHelper.Spread(1);
                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 pos = Projectile.Center + RedeHelper.Spread(80);
                        Dust d = Dust.NewDustPerfect(pos, DustID.Dirt);
                        d.velocity = Vector2.UnitY * 2;
                    }
                }
                if (OverlapTimer == 0)
                {
                    Projectile.hostile = false;
                    Projectile.timeLeft = 300;
                    Projectile.velocity *= 0.94f;
                }
                if (OverlapTimer >= 20)
                {
                    AttackState = 1;
                    collideCount = 4;
                    SoundEngine.PlaySound(CustomSounds.Slam2, Projectile.Center);
                    for (int i = 0; i < 8; i++)
                    {
                        Vector2 pos = host.Center;
                        Vector2 vel = host.velocity.SafeNormalize(default).RotatedBy(1.57f).RotateRandom(.35f) * Main.rand.NextFloat(20, 40) * (i < 4 ? 1 : -1);
                        RedeParticleManager.CreateImpactParticle(pos + vel, vel, .5f, Color.White, 8, -0.5f, 5, 2f);
                    }
                }
            }
            if (AttackState == 1)
            {
                Projectile.hostile = true;
                Projectile.Redemption().friendlyHostile = true;
                Projectile.tileCollide = true;

                if (collideCount <= 1)
                {
                    Projectile.velocity *= 0.95f;
                    Projectile.position += RedeHelper.Spread(6 - Projectile.timeLeft / 10f);
                    if (Projectile.timeLeft == 50)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<FoolBoss_P2_EmeraldShock>(), Projectile.damage, Projectile.knockBack, -1, 3.5f, Projectile.whoAmI, host.whoAmI);
                }
            }
            handRotation = MathHelper.Lerp(0, MathHelper.PiOver2, Projectile.timeLeft / 1800f);

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
    }
}