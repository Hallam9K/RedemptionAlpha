using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;

namespace Redemption.NPCs.DHN
{
    public class PolearmThrust_DNM : DynamicNPCMoveset
    {
        public PolearmThrust_DNM(DynamicNPCWeapon weapon, int recoilRangeOffset = 0, int maxRangeOffset = 0, Color? glowColor = null, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti)
        {
            GlowColor = glowColor ?? Color.White;
            RecoilRangeOffset = recoilRangeOffset;
            MaxRangeOffset = maxRangeOffset;
        }

        Color GlowColor;
        readonly float RecoilRangeOffset;
        readonly float MaxRangeOffset;
        public override void SetDefaults()
        {
            HitCooldown = 10;
        }
        public override void Start(Entity target)
        {
            _oldArmsRotation = DOwner.ArmsRotation;
            _oldRotation = Weapon.Rotation;
            targetVector = Owner.DirectionTo(target.Center);
        }

        Vector2 targetVector;
        public override void Update(ref int timer, Entity target)
        {
            if (timer == attackWindUp)
            {
                DOwner.AfterimageOpacity = .4f;
                _oldDirection = Owner.spriteDirection;

                if (!WithinAttackRange(target))
                    Owner.velocity = targetVector * 8;
                else if (Owner.Hitbox.Intersects(target.Hitbox))
                    Owner.velocity = -targetVector * 4;

                Owner.velocity += new Vector2(2 * Owner.spriteDirection, -1);

                if (!Main.dedServ && Weapon.UseSound != null)
                    SoundEngine.PlaySound(Weapon.UseSound, Weapon.Position);

                RedeParticleManager.CreateSlashParticle(Weapon.Position + (targetVector * 50), targetVector * 50, 1f, GlowColor, 8);
            }
            if (timer < attackWindUp / 2)
            {
                targetVector = Owner.DirectionTo(target.Center);
                _oldDirection = Owner.spriteDirection;
            }
            if (timer < attackWindUp)
            {
                DOwner.ArmsFrame[I] = 2;

                DOwner.ArmsRotation[I] = Utils.AngleLerp(_oldArmsRotation[I], targetVector.ToRotation() - (Owner.spriteDirection == -1 ? MathHelper.Pi : 0) - Owner.rotation, EaseFunction.EaseCircularInOut.Ease((float)timer / attackWindUp));
                Weapon.Rotation = MathHelper.Lerp(_oldRotation, (MathHelper.PiOver2 + MathHelper.PiOver4) * Owner.spriteDirection, EaseFunction.EaseCircularInOut.Ease((float)timer / attackWindUp));

                Weapon.HeldDistanceOffset = MathHelper.Lerp(0, RecoilRangeOffset, EaseFunction.EaseCircularInOut.Ease((float)timer / attackWindUp));
            }
            else if (timer >= attackWindUp && timer < attackWindUp + 20)
            {
                Owner.spriteDirection = _oldDirection;
                DOwner.BodyFrame = 0;
                Weapon.HeldDistanceOffset = MathHelper.Lerp(RecoilRangeOffset, MaxRangeOffset, EaseFunction.EaseCubicOut.Ease((timer - attackWindUp) / 20f));

                DOwner.ContactImmune = true;
                DOwner.ArmsFrame[I] = 0;

                _oldArmsRotation[I] = (targetVector.ToRotation() - MathHelper.PiOver2 - Owner.rotation) * Owner.spriteDirection;
                DOwner.ArmsRotation[I] = _oldArmsRotation[I] * Owner.spriteDirection;

                Weapon.Rotation = (MathHelper.PiOver2 + MathHelper.PiOver4) * Owner.spriteDirection;
                Weapon.HeldDistanceOffset = MathHelper.Lerp(0, MaxRangeOffset, EaseFunction.EaseCircularOut.Ease((timer - attackWindUp) / 20f));

                if (timer < attackWindUp + 10)
                    HitboxActive(Owner.damage, cd: 20);
            }
            else if (timer >= attackWindUp + 20 && timer < attackWindUp + 20 + attackWindDown)
            {
                DOwner.ArmsFrame[I] = 0;
                Owner.spriteDirection = _oldDirection;
                DOwner.ContactImmune = false;
                SwingMotion_End(timer, attackWindUp + 20, attackWindDown, 0, _oldArmsRotation[I], MathHelper.PiOver2 + MathHelper.PiOver4);
                Weapon.HeldDistanceOffset = MathHelper.Lerp(MaxRangeOffset, 0, EaseFunction.EaseCubicOut.Ease((timer - (attackWindUp + 20)) / (float)attackWindDown));
            }

            if (timer >= attackWindUp + 20 + attackWindDown)
                MoveFinish(target);
        }
    }
}