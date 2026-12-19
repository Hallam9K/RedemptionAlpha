using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class PolearmLunge_DNM : DynamicNPCMoveset
    {
        public PolearmLunge_DNM(DynamicNPCWeapon weapon, int maxRangeOffset = 0, Color? speedColor = null, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti)
        {
            MaxRangeOffset = maxRangeOffset;
            SpeedColor = speedColor ?? Color.White;
        }

        readonly float MaxRangeOffset;
        Color SpeedColor;
        public override float AttackDistanceMultiplier => 3;
        public override bool TwoHanded => true;
        public override void SetDefaults()
        {
            HitCooldown = 45;
        }
        public override bool Condition(Entity target) => base.Condition(target) && !MiscHelper.CheckCircularCollision(Owner.Center + (Owner.velocity * 10), (int)(Weapon.AttackDistance * 2), target.Hitbox);
        public override void Start(Entity target)
        {
            _oldArmsRotation = DOwner.ArmsRotation;
            _oldRotation = Weapon.Rotation;
        }

        Vector2 targetVector;
        public override void Update(ref int timer, Entity target)
        {
            BaseAI.WalkupHalfBricks(Owner);

            if (timer == 5 && Owner.velocity.Y == 0)
                Owner.velocity = new Vector2(-3 * Owner.spriteDirection, -2);
            if (timer == 25)
            {
                targetVector = Owner.DirectionTo(target.Center);

                if (!Main.dedServ && Weapon.UseSound != null)
                    SoundEngine.PlaySound(Weapon.UseSound, Weapon.Position);
            }
            if (timer < 25)
            {
                if (WithinAttackRange(target, true))
                {
                    HitCooldown = 0;
                    MoveFinish(target);
                    return;
                }
                SwingMotion_Prep(timer, 0, 25, MathHelper.PiOver2, 0f, 2);
            }
            else if (timer >= 25 && timer < 45)
            {
                DOwner.AfterimageOpacity = 1;
                DOwner.BodyFrame = 0;
                if (Owner.velocity.Length() > 6 && timer % 3 == 0)
                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(Owner.Hitbox), -Owner.velocity, .75f, SpeedColor.WithAlpha(0), .91f, 10);

                if (timer < 35)
                    Owner.velocity = targetVector * 20;

                Owner.LookByVelocity();
                DOwner.ContactImmune = true;

                DOwner.ArmsFrame[I] = 0;

                _oldArmsRotation[I] = (Owner.velocity.ToRotation() - MathHelper.PiOver2 - Owner.rotation) * Owner.spriteDirection;
                DOwner.ArmsRotation[I] = _oldArmsRotation[I] * Owner.spriteDirection;

                Weapon.Rotation = (MathHelper.PiOver2 + MathHelper.PiOver4) * Owner.spriteDirection;
                Weapon.HeldDistanceOffset = MathHelper.Lerp(0, MaxRangeOffset, EaseFunction.EaseCubicOut.Ease((float)timer / 20));

                _oldDirection = Owner.spriteDirection;

                HitboxActive(Owner.damage, 4f + Math.Abs(Owner.velocity.X / 2), 20);
            }
            if (timer >= 45 || (timer >= 30 && !MiscHelper.CheckCircularCollision(Owner.Center, NPCID.Sets.DangerDetectRange[Owner.type], target.Hitbox)))
            {
                if (Owner.velocity.Length() > 10)
                    Owner.velocity *= .5f;
                MoveFinish(target);
            }
        }
    }
}