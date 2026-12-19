using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Globals;
using System.Collections.Generic;
using Redemption.Effects.Trails;
using Terraria;
using Terraria.Audio;

namespace Redemption.NPCs.DHN
{
    public class UpwardSwingThrust_DNM : DynamicNPCMoveset
    {
        public UpwardSwingThrust_DNM(DynamicNPCWeapon weapon, Color? baseTrailColor = null, Color? endTrailColor = null, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti)
        {
            BaseTrailColor = baseTrailColor ?? Color.White;
            EndTrailColor = endTrailColor ?? Color.White;
        }

        Color BaseTrailColor;
        Color EndTrailColor;
        public override void SetDefaults()
        {
            HitCooldown = 5;
            trailVector = new Vector2[trailLength];
        }
        public override float AttackDistanceMultiplier => .7f;
        public override void Start(Entity target)
        {
            _oldArmsRotation = DOwner.ArmsRotation;
            _oldRotation = Weapon.Rotation;
        }

        private bool parried;
        public override void Update(ref int timer, Entity target)
        {
            DOwner.ArmsFrame[I] = 0;

            if (timer == 10)
            {
                parried = false;
                _oldDirection = Owner.spriteDirection;

                if (!WithinAttackRange(target))
                    Owner.velocity.X = 8 * Owner.spriteDirection;
                else if (Owner.Hitbox.Intersects(target.Hitbox))
                    Owner.velocity.X = -4 * Owner.spriteDirection;

                Owner.velocity += new Vector2(1 * Owner.spriteDirection, -1);
                if (!Main.dedServ && Weapon.UseSound != null)
                    SoundEngine.PlaySound(Weapon.UseSound, Weapon.Position);
            }
            if (timer < 10)
                SwingMotion_Prep(timer, 0, 10, 1.4f, .5f, 0);
            else if (timer >= 10 && timer < 30)
            {
                DOwner.ContactImmune = true;

                SwingMotion_Attack(timer, 10, 20, MathHelper.ToRadians(-100), MathHelper.ToRadians(90), 0, 1.4f, .5f);
                if (timer >= 13 && timer <= 17)
                {
                    //allow to clash against player even if the target is not player (correct me if i miss something)
                    if (target != null && !Owner.friendly)
                        ProjHelper.SwordClashHostile(WeaponHitbox(), Owner, ref parried);
                    else
                        ProjHelper.SwordClashFriendly(WeaponHitbox(), Owner, ref parried);

                    HitboxActive(Owner.damage, 3f, parried: parried);
                }

                if (timer == 13)
                    Owner.velocity.Y += -2;

            }
            else if (timer >= 30 && timer < 50)
            {
                parried = false;

                DOwner.ContactImmune = false;
                SwingMotion_End(timer, 30, 20, 0, MathHelper.ToRadians(-100), MathHelper.ToRadians(90));
            }
            if (timer >= 50)
                MoveFinish(target);

            if (target != null && target is Player)
                Owner.Redemption().CreateParryWindow(WeaponHitbox(), ref parried);
            else
                Main.LocalPlayer.Redemption().CreateParryWindow(WeaponHitbox(), ref parried);

            if (timer == 10)
            {
                trailVector = new Vector2[trailLength];
            }
            if (timer >= 13)
            {
                progress = (timer - 13) / 10f;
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
            if (timer >= 13 && timer < 30)  // 3 frame after array reset
                DrawSlashTrail(ref trail);
            return true;
        }
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private readonly int trailLength = 10;
        private float progress;

        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            if (target.knockBackResist > 0)
                target.velocity.Y -= 5 * target.knockBackResist;
        }
    }
}