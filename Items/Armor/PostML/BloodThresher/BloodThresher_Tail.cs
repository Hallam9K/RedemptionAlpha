using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.BloodThresher
{
    public class BloodThresher_Tail : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().SpiritScaleMult = 0.5f;

            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.noEnchantmentVisuals = true;
        }
        public override bool ShouldUpdatePosition() => false;
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[1];
        private ref float Timer2 => ref Projectile.ai[2];
        private float stabTimer;
        private float retreatTimer;
        private int prevAttempt;
        private Vector2 tipPosition;
        private Vector2 tipVelocity;
        private List<Vector2> segmentVector = new();
        private List<Vector2> segmentVectorOld = new();
        private List<float> segmentRotation = new();
        private bool initialize;
        public override void AI()
        {
            if (!Owner.active || Owner.dead || !Owner.RedemptionRitualist().bloodThresherBonus)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter + Vector2.UnitY * 10);

            float timerMax = 5;
            Timer = MathHelper.Clamp(Timer + Owner.direction, -timerMax, timerMax);
            float rotation = MathHelper.Clamp(Utils.GetLerpValue(-timerMax, timerMax, Timer, true) * -MathF.PI, -MathF.PI, 0);
            float origRot = rotation;

            if (!initialize)
            {
                tipPosition = Projectile.Center;
                initialize = true;
            }

            Projectile.ai[0] = Projectile.localAI[0]-- > 0 ? Projectile.ai[0] : 0;
            float timerMax2 = 22 - Projectile.ai[0] * 3;
            int maxDistance = 300 + (int)(Projectile.ai[0] * 40);
            NPC target = null;
            if (RedeHelper.ClosestNPC(ref target, maxDistance, Projectile.Center, true))
            {
                if (Timer2 == timerMax2)
                {
                    if (segmentVector.Count > 0)
                        tipVelocity = segmentRotation[0].ToRotationVector2() * -16;
                    else
                        tipVelocity = rotation.ToRotationVector2() * 16; 
                }
                else
                    tipVelocity *= 0.94f;
                tipPosition += tipVelocity;

                Timer2 = MathHelper.Clamp(Timer2 - 1, -10, 30);

                //reset segments
                segmentVector.Clear();
                segmentRotation.Clear();

                Vector2 currentPos = Projectile.Center;
                Vector2 anchorPos = Projectile.Center;
                Vector2 vel = rotation.ToRotationVector2() * 4;

                //fill segments
                float adjustment = Utils.GetLerpValue(0, -10, Timer2, true);
                int maxAttempt = 120;
                int attempt = 0;
                while (currentPos.Distance(tipPosition) > MathF.Min(20, Projectile.Center.Distance(currentPos)) && attempt <= maxAttempt)
                {
                    segmentVector.Add(currentPos - anchorPos);
                    vel = MoveVector(currentPos, tipPosition, vel, 4, 8 - adjustment * 4, 1 - adjustment);
                    Vector2 force = tipVelocity * EaseFunction.EaseCubicIn.Ease(1 - attempt / (float)maxAttempt);
                    Vector2 result = vel + force * 0.05f;
                    currentPos += result.SafeNormalize(default) * 8;
                    rotation = result.ToRotation();
                    attempt++;

                    if (attempt >= maxAttempt)
                    {
                        Timer2 = timerMax2;
                        tipPosition = currentPos;
                    }
                }
                segmentVector.Reverse();
                while(segmentVector.Count < maxAttempt)
                {
                    segmentVector.Add(Vector2.Zero);
                }
                for (int i = 0; i < MathF.Min(segmentVector.Count, segmentVectorOld.Count); i++)
                {
                    segmentVector[i] = Vector2.Lerp(segmentVectorOld[i], segmentVector[i], Timer2 <= 0 ? 1 : 0.2f);
                }
                for (int i = 0; i < segmentVector.Count; i++)
                {
                    float rot = i == segmentVector.Count - 1 ? origRot : segmentVector[i].DirectionFrom(segmentVector[i + 1]).ToRotation();
                    segmentRotation.Add(rot);
                }
                //renew old segments
                segmentVectorOld.Clear();
                for (int i = 0; i < segmentVector.Count; i++)
                {
                    segmentVectorOld.Add(segmentVector[i]);
                }

                retreatTimer = 10;
                prevAttempt = attempt;

                if (Timer2 <= 0)
                {
                    Projectile.ResetLocalNPCHitImmunity();
                    tipVelocity = rotation.ToRotationVector2() * 16;

                    if (!initialize)
                        return;

                    stabTimer = MathHelper.Clamp(stabTimer + 1, 0, 4);
                    tipVelocity = (Projectile.Center + segmentVector[0]).DirectionTo(target.Center) * 4 * stabTimer;
                    tipPosition += tipVelocity;
                }
                else
                    stabTimer = MathHelper.Clamp(stabTimer - 1f, 0, 4);
            }
            else
            {
                Vector2 targetPos = Owner.RotatedRelativePoint(Owner.MountedCenter + rotation.ToRotationVector2() * EaseFunction.EaseCubicOut.Ease(MathF.Abs(Timer / timerMax)) * 120);
                tipPosition = Vector2.Lerp(targetPos, tipPosition, retreatTimer / 10f);
                tipVelocity = Owner.velocity.SafeNormalize(default) * 4;

                segmentVector.Clear();
                segmentRotation.Clear();

                Vector2 currentPos = Projectile.Center;
                Vector2 anchorPos = Projectile.Center;
                Vector2 vel = rotation.ToRotationVector2() * 4;

                int maxAttempt = 120;
                int attempt = 0;
                while (currentPos.Distance(tipPosition) > 40 && attempt <= maxAttempt)
                {
                    segmentVector.Add(currentPos - anchorPos);
                    vel = MoveVector(currentPos, tipPosition, vel, 4, 10);
                    Vector2 force = -tipVelocity * EaseFunction.Linear.Ease(attempt / (float)maxAttempt);
                    Vector2 result = vel + force;
                    currentPos += result.SafeNormalize(default) * 8;
                    attempt++;
                }
                segmentVector.Reverse();
                while (segmentVector.Count < maxAttempt)
                {
                    segmentVector.Add(Vector2.Zero);
                }
                //lerp with old segments
                for (int i = 0; i < MathF.Min(segmentVector.Count, segmentVectorOld.Count); i++)
                {
                    segmentVector[i] = Vector2.Lerp(segmentVectorOld[i], segmentVector[i], 0.2f);
                }
                for (int i = 0; i < segmentVector.Count; i++)
                {
                    float rot = i == segmentVector.Count - 1 ? origRot : segmentVector[i].DirectionFrom(segmentVector[i + 1]).ToRotation();
                    segmentRotation.Add(rot);
                }
                //renew old segments
                segmentVectorOld.Clear();
                for (int i = 0; i < segmentVector.Count; i++)
                {
                    segmentVectorOld.Add(segmentVector[i]);
                }
                retreatTimer = MathHelper.Clamp(retreatTimer - 1, 0, 10);
                stabTimer = 0;
                Timer2 = 0;
                Projectile.ResetLocalNPCHitImmunity();
            }
            if (Projectile.localAI[0] > 0 && Main.rand.NextBool(10))
            {
                Vector2 pos = Vector2.Lerp(Owner.BottomLeft, Owner.BottomRight, Main.rand.NextFloat());
                Vector2 vel = Vector2.UnitY * Main.rand.NextFloat(3, 6);
                Vector2 scale = new Vector2(0.4f, 0.01f);
                RedeParticleManager.CreateWhiteGlowParticle(pos, -vel, scale, new Color(90, 10, 10), 30, entity: Owner);
                RedeParticleManager.CreateWhiteGlowParticle(pos, -vel, scale, new Color(90, 10, 10), 30, entity: Owner);
            }
            //RedeParticleManager.CreateAdditiveGlowParticle(tipPosition, Vector2.Zero, Vector2.One * 2, Color.Blue , 1);
        }
        public Vector2 MoveVector(Vector2 currentPos, Vector2 targetPos, Vector2 velocity, float speed, float turnResistance = 10f, float minimumSpeed = 1)
        {
            Vector2 moveTo = targetPos;
            Vector2 move = moveTo - currentPos;
            NPCHelper.AdjustMagnitude(ref move, speed, 1);

            move = (velocity * turnResistance + move) / (turnResistance + 1f);
            NPCHelper.AdjustMagnitude(ref move, speed, 1);

            float origSpeed = move.Length();
            move.Normalize();
            move *= MathHelper.Clamp(origSpeed, minimumSpeed, origSpeed);
            return move;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            float timerMax2 = 22 - Projectile.ai[0] * 3;
            Timer2 = timerMax2;

            Vector2 start = Projectile.Center + segmentVector[0];
            Vector2 end = start + segmentRotation[0].ToRotationVector2() * -60;
            Vector2 dir = start.DirectionTo(end).RotateRandom(0.5f);
            for (int i = 0; i < 8; i++)
            {
                float randomVel = Main.rand.NextFloat(2f, 4f) * 3;
                Vector2 position = target.Center - dir * 6;
                RedeParticleManager.CreateSharpParticle(position, dir.RotateRandom(0.5f) * randomVel, 1, new Color(85, 20, 20), 12, 0.98f, gravity: 0.4f);
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= (1 + 0.1f * Projectile.ai[0]);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!initialize || stabTimer == 0)
                return false;

            Vector2 start = Projectile.Center + segmentVector[0];
            Vector2 end = start + segmentRotation[0].ToRotationVector2() * -60;
            float point = 0;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, start, 30 * Projectile.scale, ref point);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];

            if (!initialize)
                return false;

            if (segmentVector != null)
            {
                for (int i = segmentVector.Count - 1; i >= 0; i--)
                {
                    int frame = 7 - i % 4;
                    if (i <= 3)
                        frame = i;

                    Rectangle rect = new(0, 0, 8, 16);
                    if (frame < 6)
                    {
                        rect.X = 10 * frame;
                        rect.Width = 8;
                    }
                    if (frame == 6)
                    {
                        rect.X = 10 * frame;
                        rect.Width = 8;
                    }
                    if (frame == 7)
                    {
                        rect.X = 2 + 10 * frame;
                        rect.Width = 8;
                    }

                    Vector2 drawOrigin = new(rect.Width / 2, rect.Height / 2);
                    Vector2 pos = Projectile.Center + segmentVector[i];
                    Color chainColor = Lighting.GetColor((int)pos.X / 16, (int)(pos.Y / 16));

                    Main.spriteBatch.End();
                    Main.spriteBatch.BeginDefault(true);
                    GameShaders.Armor.ApplySecondary(Owner.cLegs, Main.LocalPlayer, null);
                    Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(chainColor), segmentRotation[i], drawOrigin, Projectile.scale, 0, 0);
                   
                    Main.spriteBatch.End();
                    Main.spriteBatch.BeginAdditive();
                    DrawExtra(pos, segmentRotation[i], 1 - i / (float)prevAttempt);
                }
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        private void DrawExtra(Vector2 position, float rotation, float opacity)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            float fadeInOut = Utils.GetLerpValue(0, 4, stabTimer);
            Color col = new Color(255, 20, 20) * EaseFunction.EaseCubicIn.Ease(opacity) * fadeInOut;

            for (int j = 0; j < 4; j++)
            {
                for (int i = -1; i < 2; i += 2)
                {
                    Vector2 dir = rotation.ToRotationVector2();
                    Vector2 vel = dir.RotatedBy(i * 3) * 20;
                    Vector2 pos = position + vel + dir * 12 + dir.RotatedBy(1.57f * i) * (6 + j * -1);
                    Vector2 scale = new Vector2(1.6f, 0.2f);
                    Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, col, vel.ToRotation(), origin, scale * 1, 0, 0);
                }
            }
        }
    }
}