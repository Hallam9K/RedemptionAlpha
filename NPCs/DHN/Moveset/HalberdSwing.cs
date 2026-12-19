using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Particles;
using System.Collections.Generic;
using Redemption.Effects.Trails;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class HalberdSwing_DNM : DynamicNPCMoveset
    {
        public HalberdSwing_DNM(DynamicNPCWeapon weapon, int maxRangeOffset = 0, Color? baseTrailColor = null, Color? endTrailColor = null, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti)
        {
            MaxRangeOffset = maxRangeOffset;
            BaseTrailColor = baseTrailColor ?? Color.White;
            EndTrailColor = endTrailColor ?? Color.White;
        }

        readonly float MaxRangeOffset;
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

            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Pitch = (1 - AttackWindUpMultiplier) / 3 }, Owner.position);
        }

        private bool parried;
        private bool impact;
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
            {
                SwingMotion_Prep(timer, 0, attackWindUp, -2.4f, .5f, 2);
                Weapon.HeldDistanceOffset = MathHelper.Lerp(0, MaxRangeOffset, EaseFunction.EaseCubicOut.Ease((float)timer / attackWindUp));
            }
            else if (timer >= attackWindUp && timer < attackWindUp + 20)
            {
                DOwner.ContactImmune = true;
                Weapon.HeldDistanceOffset = MaxRangeOffset;

                _oldArmsRotation[I] = MathHelper.ToRadians(100);
                _oldRotation = MathHelper.ToRadians(120);
                SwingMotion_Attack(timer, attackWindUp, 20, _oldArmsRotation[I], _oldRotation, 0, -2.4f, .5f);
                if (timer >= attackWindUp + 2 && timer <= attackWindUp + 6)
                {
                    //allow to clash against player even if the target is not player (correct me if i miss something)
                    if (target != null && !Owner.friendly)
                        ProjHelper.SwordClashHostile(WeaponHitbox(), Owner, ref parried);
                    else
                        ProjHelper.SwordClashFriendly(WeaponHitbox(), Owner, ref parried);

                    HitboxActive(Owner.damage, parried: parried);

                    impact = false;
                    if (Collision.SolidCollision(Weapon.TopLeft(), Weapon.Width, Weapon.Height))
                    {
                        impact = true;
                        _oldArmsRotation[I] = DOwner.ArmsRotation[I];
                        _oldRotation = Weapon.Rotation;

                        timer = attackWindUp + 20;
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = .5f }, Weapon.Position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Weapon.Position;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;

                        Vector2 velocity = (Weapon.GetRotation() + (MathHelper.PiOver2 * Owner.spriteDirection)).ToRotationVector2() * 10 * Owner.spriteDirection;
                        for (int i = 0; i < 20; i++)
                            Dust.NewDust(Weapon.TopLeft(), Weapon.Width, Weapon.Height, DustID.Iron, -velocity.X * 0.3f, -velocity.Y * 0.3f);
                        for (int i = 0; i < 20; i++)
                            Dust.NewDust(Weapon.TopLeft(), Weapon.Width, Weapon.Height, DustID.Iron);
                        for (int i = 0; i < 10; i++)
                        {
                            float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                            float randomVel = Main.rand.NextFloat(2f, 3f);
                            RedeParticleManager.CreateSpeedParticle(Weapon.Position, -velocity.RotatedBy(randomRotation) * randomVel, 2f, BaseTrailColor.WithAlpha(0));
                        }
                        Collision.HitTiles(Weapon.TopLeft(), -velocity, Weapon.Width, Weapon.Height);
                    }
                }
            }
            if (timer >= attackWindUp + 20 && timer < attackWindUp + 20 + attackWindDown)
            {
                parried = false;

                DOwner.ContactImmune = false;
                if (impact)
                {
                    DOwner.ArmsFrame[I] = 0;

                    DOwner.ArmsRotation[I] = Utils.AngleLerp(_oldArmsRotation[I], Weapon.DefaultHeldArmRotation * Owner.spriteDirection, EaseFunction.EaseCircularOut.Ease((timer - (attackWindUp + 20)) / (float)attackWindDown));
                    Weapon.Rotation = Utils.AngleLerp(_oldRotation, Weapon.DefaultHeldRotation * Owner.spriteDirection, EaseFunction.EaseCircularOut.Ease((timer - (attackWindUp + 20)) / (float)attackWindDown));
                }
                else
                    SwingMotion_End(timer, attackWindUp + 20, attackWindDown, 0, _oldArmsRotation[I], _oldRotation);
                Weapon.HeldDistanceOffset = MathHelper.Lerp(MaxRangeOffset, 0, EaseFunction.EaseCubicOut.Ease((timer - (attackWindUp + 20)) / (float)attackWindDown));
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