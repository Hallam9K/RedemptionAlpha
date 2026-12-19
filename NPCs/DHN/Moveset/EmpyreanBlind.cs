using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs.Templar;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class EmpyreanBlind_DNM : DynamicNPCMoveset
    {
        public EmpyreanBlind_DNM(DynamicNPCWeapon weapon, int cd = -1, float aimingTime = 60, float postShootTime = 5, bool angledWeapon = true) : base(weapon, cd, aimingTime, postShootTime)
        {
            AimingTime = aimingTime;
            PostShootTime = postShootTime;
            AngledWeapon = angledWeapon;
        }

        public override bool Condition(Entity target) => Collision.CanHitLine(Owner.position, Owner.width, Owner.height, target.position, target.width, target.height);

        readonly float AimingTime;
        readonly float PostShootTime;
        readonly bool AngledWeapon;
        public override void SetDefaults()
        {
            HitCooldown = 10;
        }
        public override void Start(Entity target)
        {
            SoundEngine.PlaySound(SoundID.Item105, Owner.position);
        }

        public override void Update(ref int timer, Entity target)
        {
            if (target == null || !target.active)
            {
                MoveFinish(target);
                return;
            }

            if (timer == AimingTime)
            {
                int numberProjectiles = Main.rand.Next(1, 3);
                for (int i = 0; i < numberProjectiles; i++)
                {
                    Vector2 velocity = RedeHelper.PolarVector(18f, (target.Center - Weapon.Position).ToRotation());
                    velocity *= Main.rand.NextFloat(0.8f, 1.2f);
                    Vector2 perturbedSpeed = velocity.RotatedByRandom(MathHelper.ToRadians(10));
                    int proj = Owner.Shoot(Weapon.Position, ProjectileType<LightOrb_NPCProj>(), Owner.damage / 3, perturbedSpeed, ai2: Owner.whoAmI);
                    if (!Owner.friendly)
                    {
                        Main.projectile[proj].friendly = true;
                        Main.projectile[proj].hostile = true;
                        Main.projectile[proj].Redemption().friendlyHostile = true;
                    }
                }
            }

            Vector2 diff = Owner.Center - target.Center;

            float angle = AngledWeapon ? 0 : -MathHelper.PiOver2 * Owner.spriteDirection;

            DOwner.ArmsRotation[I] = diff.ToRotation() + angle + (Owner.spriteDirection == 1 ? MathHelper.Pi : 0);
            Weapon.Rotation = (MathHelper.Pi - MathHelper.PiOver4) * Owner.spriteDirection;

            if (timer >= AimingTime + PostShootTime)
            {
                Weapon.FrameY = 0;
                MoveFinish(target);
            }
        }
    }
}