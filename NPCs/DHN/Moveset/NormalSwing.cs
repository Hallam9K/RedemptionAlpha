using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Globals;
using System.Collections.Generic;
using System.Threading;
using Redemption.Effects.Trails;
using Terraria;
using Terraria.Audio;

namespace Redemption.NPCs.DHN
{
    public class NormalSwing_DNM : DynamicNPCMoveset
    {
        public NormalSwing_DNM(DynamicNPCWeapon weapon, Color? baseTrailColor = null, Color? endTrailColor = null, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti)
        {
            BaseTrailColor = baseTrailColor ?? Color.White;
            EndTrailColor = endTrailColor ?? Color.White;
        }

        Color BaseTrailColor;
        Color EndTrailColor;
        public override void SetDefaults()
        {
            HitCooldown = 10;
            trailVector = new Vector2[trailLength];
        }
        public override void Start(Entity target)
        {
            _oldArmsRotation = DOwner.ArmsRotation;
            _oldRotation = Weapon.Rotation;
        }

        private bool parried;
        public override void Update(ref int timer, Entity target)
        {
            if (timer == attackWindUp)
            {
                parried = false;
                _oldDirection = Owner.spriteDirection;

                if (!WithinAttackRange(target))
                    Owner.velocity.X = 8 * Owner.spriteDirection;
                else if (Owner.Hitbox.Intersects(target.Hitbox))
                    Owner.velocity.X = -4 * Owner.spriteDirection;

                Owner.velocity += new Vector2(2 * Owner.spriteDirection, -1);
                if (!Main.dedServ && Weapon.UseSound != null)
                    SoundEngine.PlaySound(Weapon.UseSound, Weapon.Position);
            }
            if (timer < attackWindUp)
                SwingMotion_Prep(timer, 0, attackWindUp, -2.4f, .5f, 2);
            else if (timer >= attackWindUp && timer < attackWindUp + 20)
            {
                DOwner.ContactImmune = true;

                SwingMotion_Attack(timer, attackWindUp, 20, MathHelper.ToRadians(100), MathHelper.ToRadians(120), 0, -2.4f, .5f);
                if (timer >= attackWindUp + 2 && timer <= attackWindUp + 6)
                {
                    //allow to clash against player even if the target is not player (correct me if i miss something)
                    if (target != null && !Owner.friendly)
                        ProjHelper.SwordClashHostile(WeaponHitbox(), Owner, ref parried);
                    else
                        ProjHelper.SwordClashFriendly(WeaponHitbox(), Owner, ref parried);

                    HitboxActive(Owner.damage, parried: parried);
                }
            }
            else if (timer >= attackWindUp + 20 && timer < attackWindUp + 20 + attackWindDown)
            {
                parried = false;
                DOwner.ContactImmune = false;
                SwingMotion_End(timer, attackWindUp + 20, attackWindDown, 0, MathHelper.ToRadians(100), MathHelper.ToRadians(120));
            }

            if (timer >= attackWindUp + 20 + attackWindDown)
                MoveFinish(target);

            if (target != null && target is Player)
                Owner.Redemption().CreateParryWindow(WeaponHitbox(), ref parried);
            else
                Main.LocalPlayer.Redemption().CreateParryWindow(WeaponHitbox(), ref parried);

            if (timer == attackWindUp)
            {
                trailVector = new Vector2[trailLength];
            }
            if (timer >= attackWindUp + 3)
            {
                progress = (timer - attackWindUp + 3) / 10f;
            }
            if (!Main.dedServ)
            {
                ManageSlashTrailCache(ref trailCache, ref trailVector, trailLength);
                if (trailCache.Count > 3)
                    ManageSlashTrail(ref trail, trailCache, progress, BaseTrailColor, EndTrailColor);
            }
        }
        public override bool PreDrawWeapon(SpriteBatch spriteBatch, int timer, Vector2 position, float rotation, Vector2 screenPos, Color drawColor)
        {
            if (timer >= attackWindUp + 3 && timer < attackWindUp + 20)  // 3 frame after array reset
                DrawSlashTrail(ref trail);
            return true;
        }
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 10;
        private float progress;
    }
}