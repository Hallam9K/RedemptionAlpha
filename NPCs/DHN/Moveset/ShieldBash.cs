using Redemption.BaseExtension;
using System;
using Terraria;
using Terraria.Audio;

namespace Redemption.NPCs.DHN
{
    public class ShieldBash_DNM : DynamicNPCMoveset
    {
        public ShieldBash_DNM(DynamicNPCWeapon weapon, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti) { }
        public override void SetDefaults()
        {
            HitCooldown = 60;
        }
        public override bool Condition(Entity target)
        {
            if (Weapon.Top() + (Owner.velocity.Y * 8) > target.Bottom.Y || Weapon.Bottom() + (Owner.velocity.Y * 8) < target.position.Y)
                return false;
            return base.Condition(target);
        }
        public override void Start(Entity target)
        {
            _oldDirection = Owner.spriteDirection;
            DOwner.AddAfterimageOpacity(1f);
            Owner.velocity.Y *= .8f;
            Owner.velocity.Y += Owner.velocity.Y == 0 ? -1 : 0;
            Owner.velocity.X = 15 * Owner.spriteDirection;
            if (!Main.dedServ && Weapon.UseSound != null)
                SoundEngine.PlaySound(Weapon.UseSound, Weapon.Position);
        }
        public override void Update(ref int timer, Entity target)
        {
            int i2 = Weapon.FrontHand ? 0 : 1;

            DOwner.ContactImmune = true;

            if (!DOwner.MovesetActive[i2])
            {
                DOwner.ArmsRotation[i2] = 1f * Owner.spriteDirection;
                DOwner.ArmsFrame[i2] = 0;
            }
            Owner.rotation = 0;
            Owner.spriteDirection = _oldDirection;
            Weapon.FrameX = 0;

            DOwner.ArmsFrame[I] = 0;
            DOwner.BodyFrame = 0;
            DOwner.DrawBackWeaponOrder = DynamicNPC.DRAW_ABOVE;

            if (Owner.velocity.X > 3 || Owner.velocity.X < -3)
            {
                if (Owner.RedemptionHitbox().DamageInHitbox(Owner, 0, WeaponHitbox(), Owner.damage, 4f + Math.Abs(Owner.velocity.X / 2), false, 60))
                {
                    timer += 40;
                    Owner.velocity.X *= -0.3f;
                    Owner.velocity.Y -= 2;
                }
            }
            if (timer >= 80 || (Owner.velocity.X <= 3 && Owner.velocity.X >= -3) || !target.active)
                MoveFinish(target);
        }
    }
}