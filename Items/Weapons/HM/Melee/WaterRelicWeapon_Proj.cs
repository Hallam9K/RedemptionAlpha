using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles.Minions;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class WaterRelicWeapon_Proj : TrueMeleeProjectile
    {
        private float startRotation;
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float ArmRange => ref Projectile.localAI[1];
        private Player Owner => Main.player[Projectile.owner];
        public float progress;
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Infectious Glaive");
            Main.projFrames[Projectile.type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ElementID.ProjHoly[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.aiStyle = -1;
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = false;
            Projectile.penetrate = 30;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
            Projectile.extraUpdates = 4;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;

            InitializeTrail();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(ArmRange);
            writer.Write(startRotation);
            writer.Write(clashed);
            writer.Write(strike);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            ArmRange = reader.ReadSingle();
            startRotation = reader.ReadSingle();
            clashed = reader.ReadBoolean();
            strike = reader.ReadBoolean();
        }
        bool WaterMode() => Projectile.frame == 1;
        bool clashed;
        const short BACKSWING = -1, FRONTSWING = 1, BONK = 2, SPIN = 0, PARRY = 3;
        public int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                if (Projectile.ai[2] == 0)
                    Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Water] = 1;
            }
            if (Projectile.frame == 0 && SwingType < PARRY && Owner.HasBuff<EuriBuff>())
            {
                Projectile.frame = 1;
            }
            if (Projectile.ai[2] == 1)
                Projectile.frame = 2;

            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.heldProj = Projectile.whoAmI;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            bool parryActive = false;

            switch (SwingType)
            {
                case BACKSWING:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    Projectile.friendly = progress < 0.8f;
                    if (Timer++ == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                        Projectile.netUpdate = true;
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation - MathHelper.Lerp(-2.4f, MathHelper.ToRadians(200), EaseFunction.EaseCubicOut.Ease(progress));

                        if (progress < .5f)
                            ArmRange = MathHelper.Lerp(0, -20, EaseFunction.EaseQuinticOut.Ease(progress));
                        else
                            ArmRange = MathHelper.Lerp(-20, 0, EaseFunction.EaseQuinticIn.Ease(progress) - .5f);
                    }
                    else
                        Projectile.Kill();

                    if (Timer == 30)
                    {
                        if (WaterMode())
                        {
                            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = .3f }, Owner.position);
                            SoundEngine.PlaySound(SoundID.Item21 with { Pitch = -1f }, Owner.position);
                        }

                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -1f }, Owner.position);
                    }
                    break;
                case FRONTSWING:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    Projectile.friendly = progress < 0.8f;
                    if (Timer++ == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                        Projectile.netUpdate = true;
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation - MathHelper.Lerp(MathHelper.ToRadians(200), MathHelper.ToRadians(30), EaseFunction.EaseCubicOut.Ease(progress));

                        if (progress < .5f)
                            ArmRange = MathHelper.Lerp(0, 40, EaseFunction.EaseQuinticOut.Ease(progress));
                        else
                            ArmRange = MathHelper.Lerp(40, 0, EaseFunction.EaseQuinticIn.Ease(progress) - .5f);
                    }
                    else
                        Projectile.Kill();

                    if (Timer == 30)
                    {
                        if (WaterMode())
                        {
                            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = .5f }, Owner.position);
                            SoundEngine.PlaySound(SoundID.Item21 with { Pitch = -1f }, Owner.position);
                        }

                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = -.5f }, Owner.position);
                    }
                    break;
                case BONK:
                    progress = Timer / (maxTime * Projectile.MaxUpdates);
                    Projectile.friendly = progress < 0.8f;
                    if (Timer++ == 0)
                    {
                        startRotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                        Projectile.netUpdate = true;
                    }
                    if (progress < 1f)
                    {
                        Projectile.rotation = startRotation - MathHelper.Lerp(MathHelper.ToRadians(30), MathHelper.ToRadians(90), EaseFunction.EaseQuinticOut.Ease(progress));

                        if (progress < .5f)
                            ArmRange = MathHelper.Lerp(0, -60, EaseFunction.EaseQuinticOut.Ease(progress));
                        else
                            ArmRange = MathHelper.Lerp(-60, 180, EaseFunction.EaseQuinticOut.Ease(progress) - .5f);
                    }
                    else
                        Projectile.Kill();

                    if (Timer == 30)
                    {
                        if (WaterMode())
                            SoundEngine.PlaySound(SoundID.Item21 with { Pitch = -1f }, Owner.position);

                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -.5f }, Owner.position);
                    }
                    if (Timer == 60)
                    {
                        if (WaterMode())
                            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 1f }, Owner.position);

                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = -1f }, Owner.position);
                    }
                    break;
                case SPIN:
                    progress = Timer / (maxTime * 2 * Projectile.MaxUpdates);
                    Projectile.friendly = progress < 0.8f;
                    if (WaterMode())
                        Projectile.localNPCHitCooldown = maxTime / 2;
                    else
                        Projectile.localNPCHitCooldown = maxTime;

                    if (Timer++ == 0)
                    {
                        if (WaterMode())
                            SoundEngine.PlaySound(SoundID.Item66 with { Pitch = 1f }, Owner.position);

                        startRotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                        Projectile.netUpdate = true;
                    }
                    if (progress < 1f)
                    {
                        if (progress < .5f)
                        {
                            if (Timer % 20 == 0)
                            {
                                if (WaterMode())
                                {
                                    SoundEngine.PlaySound(SoundID.Item21 with { Pitch = 1f }, Owner.position);
                                    if (Projectile.OwnedLocally)
                                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<WaterRelicWeapon_Pulse>(), Projectile.damage / 4, Projectile.knockBack, Projectile.owner);
                                }
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = .2f, MaxInstances = 10 }, Owner.position);
                            }
                        }
                        ArmRange = 1;
                        Projectile.rotation = startRotation - MathHelper.Lerp(0, MathHelper.ToRadians(360) * 3, EaseFunction.EaseQuinticOut.Ease(progress));
                    }
                    else
                        Projectile.Kill();
                    break;
                case PARRY:
                    progress = Timer / maxTime;
                    if (Timer++ == 0)
                    {
                        Projectile.timeLeft = 40 * Projectile.MaxUpdates;
                        glowOpacity = 1;
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, Owner.position);
                        startRotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                        Projectile.netUpdate = true;
                    }
                    if (progress < 1f)
                        Projectile.rotation = startRotation - MathHelper.Lerp(0, MathHelper.ToRadians(100) * Owner.direction, EaseFunction.EaseCubicOut.Ease(progress));

                    if (Owner.immune)
                        Timer = 100 * Projectile.MaxUpdates;

                    if (Timer <= Owner.Redemption().parryDuration * Projectile.MaxUpdates)
                    {
                        parryActive = true;
                        ProjHelper.Parry(Projectile, Owner);
                    }
                    else if (glowOpacity > 0)
                        glowOpacity -= 0.3f / Projectile.MaxUpdates;

                    if (Owner.Redemption().parried && Timer < 100 * Projectile.MaxUpdates)
                    {
                        RedeDraw.SpawnExplosion(Projectile.Center, Color.LightGoldenrodYellow, shakeAmount: 0, scale: 1f, noDust: true, rot: Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4), tex: "Redemption/Textures/SwordClash");
                        Owner.AddBuff(BuffType<EuriBuff>(), 600);
                        Owner.channel = false;
                        Owner.immune = true;
                        Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 40);
                        glowOpacity = 1;
                        Projectile.timeLeft = 40 * Projectile.MaxUpdates;
                        SwingType++;
                        Timer = 0;
                        Projectile.netUpdate = true;
                    }
                    break;
                case PARRY + 1:
                    if (Timer++ == 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.SwordClash, Owner.position);
                        Owner.RedemptionScreen().ScreenShakeIntensity = 6;
                        RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                    }
                    if (Timer >= 5 * Projectile.MaxUpdates && Owner.controlUseItem)
                    {
                        Owner.immune = true;
                        Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 80);

                        Projectile.Kill();
                    }
                    break;
            }
            Projectile.Center = armCenter + RedeHelper.OffsetWithRotation(Projectile, 0, -ArmRange) * Projectile.scale;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (armCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);

            int dist = !WaterMode() ? 97 : 150;

            Vector2 tipOffset = RedeHelper.OffsetWithRotation(Projectile, 0, -dist);
            Vector2 tipOffset2 = RedeHelper.OffsetWithRotation(Projectile, 0, dist);

            if (WaterMode() && progress < .6f)
            {
                Vector2 drawPos = Projectile.Center + tipOffset;
                Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.Water_Snow, null, 0, Color.White, 1f);
                dust1.velocity *= 2;
                drawPos = Projectile.Center + tipOffset2;
                dust1 = Dust.NewDustPerfect(drawPos, DustID.Water_Snow, null, 0, Color.White, 1f);
                dust1.velocity *= 2;
            }
            if (Timer % 60 == 0)
            {
                ParticleOrchestrator.RequestParticleSpawn(true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                {
                    PositionInWorld = Projectile.Center + tipOffset,
                    MovementVector = Vector2.Zero
                });
                ParticleOrchestrator.RequestParticleSpawn(true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                {
                    PositionInWorld = Projectile.Center + tipOffset2,
                    MovementVector = Vector2.Zero
                });
            }

            tipOffset = RedeHelper.OffsetWithRotation(Projectile, -12, -(dist - 24) - ArmRange);
            tipOffset2 = RedeHelper.OffsetWithRotation(Projectile, 12, dist - 24 - ArmRange);

            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            for (int k = oldDirVector.Length - 1; k > 0; k--)
            {
                oldDirVector[k] = oldDirVector[k - 1];
                oldDirVector2[k] = oldDirVector2[k - 1];
            }
            oldDirVector[0] = tipOffset;
            oldDirVector2[0] = tipOffset2;

            oldRot[0] = Projectile.rotation;
            oldPos[0] = RedeHelper.OffsetWithRotation(Projectile, 0, -ArmRange);

            opacity = BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), 0, 1, 0);

            if (WaterMode())
            {
                if (!Main.dedServ)
                {
                    if (SwingType != BONK && SwingType != BACKSWING)
                    {
                        TrailHelper.ManageSwordTrailPosition(oldDirVector.Length, armCenter, oldDirVector, ref directionVectorCache, ref positionCache, 1f);
                        ManageTrail();
                    }
                    if (SwingType != BONK && SwingType != FRONTSWING)
                    {
                        TrailHelper.ManageSwordTrailPosition(oldDirVector2.Length, armCenter, oldDirVector2, ref directionVectorCache2, ref positionCache2, 1f);
                        ManageTrail2();
                    }
                }
                if (Projectile.friendly)
                {
                    parryActive = true;
                    ClashHitbox();
                    ProjHelper.SwordClashFriendly(Projectile, Owner, ref clashed);
                }
            }
            Rectangle hitbox = Projectile.Redemption().swordHitbox == default ? Projectile.Hitbox : Projectile.Redemption().swordHitbox;
            Owner.Redemption().CreateParryWindow(hitbox, ref parryActive);
        }
        public void ClashHitbox()
        {
            Vector2 pos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 0, -120 * Projectile.scale);
            int width = (int)(40 * Projectile.scale);
            int height = (int)(40 * Projectile.scale);
            int x = (int)(pos.X - width / 2);
            int y = (int)(pos.Y - height / 2);
            Projectile.Redemption().swordHitbox = new(x, y, width, height);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            int dist = !WaterMode() ? 97 : 150;
            if (Projectile.ai[2] == 1)
                dist = 140;
            int width = !WaterMode() ? 18 : 38;
            Vector2 lineStart = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 0, -dist * Projectile.scale);
            Vector2 lineEnd = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 0, dist * Projectile.scale);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, width * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (SwingType is BONK && progress >= .5f)
                modifiers.Knockback += 2;

            modifiers.HitDirectionOverride = target.RightOfDir(Owner);
        }

        private bool strike;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);

            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
            {
                PositionInWorld = RedeHelper.RandAreaInEntity(target),
                MovementVector = Vector2.Zero
            });

            if (SwingType == 0)
            {
                if (!strike)
                {
                    strike = true;
                    Owner.RedemptionScreen().ScreenShakeIntensity += 1f;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                if (!strike)
                {
                    strike = true;
                    Owner.RedemptionScreen().ScreenShakeIntensity += maxTime / 6;
                    Projectile.netUpdate = true;
                }
            }
            if (WaterMode())
            {
                ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

                SoundEngine.PlaySound(SoundID.Item21, this.Owner.position);
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .1f, Pitch = .2f }, Projectile.position);
                Vector2 directionTo = target.DirectionTo(Owner.Center);
                for (int i = 0; i < 8; i++)
                    Dust.NewDustPerfect(target.Center + directionTo * 5, DustType<DustSpark2>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.5f, 0.5f) + 3.14f) * Main.rand.NextFloat(4f, 5f) + (Owner.velocity / 2), 0, Color.SkyBlue * .8f, 1.6f);

                Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
                Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
                RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 90, 1, Color.SkyBlue, 8);
            }
        }

        Asset<Texture2D> glow;
        float drawTimer;
        float glowOpacity;
        public float[] oldRot = new float[30];
        public Vector2[] oldPos = new Vector2[30];

        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            Rectangle rect = texture.Frame(3, 1, Projectile.frame, 0);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + oldPos[0] * Projectile.scale - Main.screenPosition;

            if (WaterMode())
                DrawTrail();

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos2 = armCenter + oldPos[k] - Main.screenPosition;
                Color color = lightColor * Projectile.Opacity * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos2, new Rectangle?(rect), Projectile.GetAlpha(color) * .1f, oldRot[k], drawOrigin, Projectile.scale, effects, 0);
            }

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, drawPos, new Rectangle?(rect), Color.LightBlue, Projectile.rotation, drawOrigin, Projectile.scale, effects, Projectile.Opacity * glowOpacity);

            Main.EntitySpriteDraw(texture.Value, drawPos, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            if (WaterMode())
            {
                Color color = Color.White * .5f;
                Main.EntitySpriteDraw(glow.Value, drawPos, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }

            return false;
        }
        #region draw trail
        private readonly Vector2[] oldDirVector = new Vector2[60];
        private readonly Vector2[] oldDirVector2 = new Vector2[60];
        private List<Vector2> directionVectorCache = new();
        private List<Vector2> directionVectorCache2 = new();
        private List<Vector2> positionCache = new();
        private List<Vector2> positionCache2 = new();
        private DanTrail trail;
        private DanTrail trail2;
        private Color baseColor = new(95, 220, 214);
        private Color endColor = new(34, 78, 146);
        private readonly float thickness = 24f;
        private float opacity;
        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float delay = 0;
                if (mult < 0.98f)
                    delay = 1;
                return thickness * MathF.Pow(mult, 0.2f) * Projectile.scale * delay;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                float delay = 0;
                if (mult < 0.98f)
                    delay = 1;
                return thickness * MathF.Pow(mult, 0.2f) * Projectile.scale * delay;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * opacity;
            });
        }
        public void ManageTrail()
        {
            trail.SetPositions(positionCache.ToArray(), Projectile.Center);
        }
        public void ManageTrail2()
        {
            trail2.SetPositions(positionCache2.ToArray(), Projectile.Center);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Effect effect = Request<Effect>("Redemption/Effects/GlowTrail").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(texture);
            effect.Parameters["uTime"]?.SetValue(1);
            effect.Parameters["repeats"]?.SetValue(-1);
            effect.Parameters["verticalFlip"]?.SetValue(SwingType == SPIN);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
    public class WaterRelicWeapon_Pulse : ModProjectile
    {
        public override string Texture => "Redemption/Projectiles/Magic/WaterOrb";
        public override void SetStaticDefaults()
        {
            ElementID.ProjWater[Type] = true;
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 40;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;

            InitializeTrail();
        }
        public float progress;
        public float opacity;
        public float distance;
        public override void AI()
        {
            if (Projectile.type == ProjectileType<SeaAngel_Pulse>())
                Projectile.Center = Main.projectile[(int)Projectile.ai[2]].Center;
            else
                Projectile.Center = Main.player[Projectile.owner].Center;

            float range = 100;
            progress = Projectile.ai[1] / 20;
            if (Projectile.type == ProjectileType<SeaAngel_Pulse>())
                distance = (range * progress) + 20;
            else
                distance = (range * progress) + 100;

            float fadeoutProgress = Projectile.ai[1] / 40;
            opacity = MathHelper.Lerp(1, 0, fadeoutProgress) * .3f;
            Projectile.ai[1]++;

            if (!Main.dedServ)
            {
                ManageCaches();
                ManageTrail();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Wet, 300);
        }
        public Color baseColor = new(95, 220, 214);
        public Color endColor = new(34, 78, 146);
        private List<Vector2> cache;
        private DanTrail trail;

        public void ManageCaches()
        {
            if (cache == null)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < 120; i++)
                {
                    cache.Add(Projectile.Center);
                }
            }
            for (int i = 0; i < 120; i++)
            {
                cache.Add(Projectile.Center + RedeHelper.PolarVector(distance, i * MathHelper.TwoPi / 119f));
            }
            while (cache.Count > 120)
            {
                cache.RemoveAt(0);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float mult = factor;
                return 30f * MathF.Pow(mult, 0f) * Projectile.scale;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, 1) * opacity;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_2").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.01f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance + 20), targetHitbox) && !MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance - 20), targetHitbox))
                return true;
            return null;
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance + 20), target.getRect()) && !MiscHelper.CheckCircularCollision(Projectile.Center, (int)(distance - 20), target.getRect()) && target.immune[Projectile.owner] == 0)
                return !target.friendly ? null : false;
            return false;
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 0);
    }
}