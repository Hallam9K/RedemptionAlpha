using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;

namespace Redemption.NPCs.DHN
{
    public class AimShoot_DNM : DynamicNPCMoveset
    {
        public AimShoot_DNM(DynamicNPCWeapon weapon, int projType, int projVel, int cd = -1, float aimingTime = 60, float postShootTime = 5, bool angledWeapon = false) : base(weapon, cd, aimingTime, postShootTime)
        {
            AimingTime = aimingTime;
            PostShootTime = postShootTime;
            ProjType = projType;
            ProjVel = projVel;
            AngledWeapon = angledWeapon;
        }

        public override bool Condition(Entity target) => Collision.CanHitLine(Owner.position, Owner.width, Owner.height, target.position, target.width, target.height);

        readonly float AimingTime;
        readonly float PostShootTime;
        readonly int ProjType;
        readonly int ProjVel;
        readonly bool AngledWeapon;
        public override void SetDefaults()
        {
            HitCooldown = 5;
        }

        public override void Update(ref int timer, Entity target)
        {
            if (target == null || !target.active)
            {
                Weapon.FrameY = 0;
                MoveFinish(target);
                return;
            }
            if (timer < AimingTime && Weapon.Type == NPCWeaponManager.WeaponType<TemplarCrossbow_DNW>())
                Weapon.FrameY = 1;

            if (timer == AimingTime)
            {
                Weapon.FrameY = 0;
                if (!Main.dedServ && Weapon.UseSound != null)
                    SoundEngine.PlaySound(Weapon.UseSound, Weapon.Position);

                int proj = Owner.Shoot(Weapon.Position, ProjType, Owner.damage, RedeHelper.PolarVector(ProjVel, (target.Center - Weapon.Position).ToRotation()), ai2: Owner.whoAmI);
                if (!Owner.friendly)
                {
                    Main.projectile[proj].friendly = true;
                    Main.projectile[proj].hostile = true;
                    Main.projectile[proj].Redemption().friendlyHostile = true;
                }
            }

            Vector2 diff = Owner.Center - target.Center;

            float angle = AngledWeapon ? 0 : -MathHelper.PiOver2 * Owner.spriteDirection;

            DOwner.ArmsRotation[I] = diff.ToRotation() + angle + (Owner.spriteDirection == 1 ? MathHelper.Pi : 0);

            if (timer >= AimingTime + PostShootTime)
            {
                Weapon.FrameY = 0;
                MoveFinish(target);
            }
        }
    }
}