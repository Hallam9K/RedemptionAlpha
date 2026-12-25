using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.NPCs.Friendly.SpiritSummons;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Redemption.Effects.Trails;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public abstract class DynamicNPCMoveset
    {
        public DynamicNPCMoveset(DynamicNPCWeapon weapon, int cd = -1, float windUpMulti = 1, float windDownMulti = 1)
        {
            Weapon = weapon;
            AttackWindUpMultiplier = windUpMulti;
            AttackWindDownMultiplier = windDownMulti;
            SetDefaults();
            attackWindUp = (int)(attackWindUp * AttackWindUpMultiplier);
            attackWindDown = (int)(attackWindDown * AttackWindDownMultiplier);

            if (cd >= 0)
                HitCooldown = cd;
        }
        public DynamicNPCWeapon Weapon;

        public NPC Owner => Weapon.Owner;
        public DynamicNPC DOwner => Weapon.DOwner;
        public int I => Weapon.FrontHand ? 1 : 0;

        public bool WithinAttackRange(Entity target, bool ignoreMultiplier = false) => Weapon.AttackDistance == 0 || MiscHelper.CheckCircularCollision(Owner.Center + (Owner.velocity * 10), (int)(Weapon.AttackDistance * (ignoreMultiplier ? 1 : AttackDistanceMultiplier)), target.Hitbox);
        public Rectangle WeaponHitbox() => Weapon.WeaponHitbox();

        public virtual float AttackDistanceMultiplier => 1;
        public virtual bool TwoHanded => false;

        public int attackWindDown = 20;
        public int attackWindUp = 10;
        protected float AttackWindDownMultiplier = 1;
        protected float AttackWindUpMultiplier = 1;
        protected int HitCooldown;

        public int State;

        public virtual void SetDefaults() { }
        public virtual void Update(ref int timer, Entity target) { }
        public virtual void Start(Entity target) { }
        public virtual void End(Entity target) { }
        public virtual bool Condition(Entity target) => WithinAttackRange(target);

        public virtual void ModifyHitNPC(NPC npc, NPC target, ref NPC.HitModifiers stats) { }
        public virtual void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit) { }
        public virtual void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) { }
        public virtual void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) { }

        public virtual bool PreDrawWeapon(SpriteBatch spriteBatch, int timer, Vector2 position, float rotation, Vector2 screenPos, Color drawColor) => true;
        public virtual void PostDrawWeapon(SpriteBatch spriteBatch, int timer, Vector2 position, float rotation, Vector2 screenPos, Color drawColor) { }

        protected void MoveFinish(Entity target)
        {
            End(target);
            Weapon.HeldDistanceOffset = 0;
            DOwner.ContactImmune = false;
            Weapon.CurrentMove = null;
            DOwner.MovesetTimer[I] = 0;
            DOwner.MovesetActive[I] = false;
            DOwner.MovesetCooldown[I] = HitCooldown;
        }

        protected void SwingMotion_Prep(int timer, int start, float duration, float targetArmRot, float targetWeaponRot, sbyte armsFrame)
        {
            DOwner.ArmsFrame[I] = armsFrame;

            DOwner.ArmsRotation[I] = Utils.AngleLerp(_oldArmsRotation[I], targetArmRot * Owner.spriteDirection, (timer - start) / duration);
            Weapon.Rotation = MathHelper.Lerp(_oldRotation, targetWeaponRot * Owner.spriteDirection, (timer - start) / duration);
        }
        protected void SwingMotion_Attack(int timer, int start, float duration, float targetArmRot, float targetWeaponRot, sbyte armsFrame, float oldArmRot, float oldWeaponRot)
        {
            Owner.spriteDirection = _oldDirection;
            DOwner.ArmsFrame[I] = armsFrame;

            DOwner.ArmsRotation[I] = MathHelper.Lerp(oldArmRot * Owner.spriteDirection, targetArmRot * Owner.spriteDirection, EaseFunction.EaseQuinticOut.Ease((timer - start) / duration));

            Weapon.Rotation = MathHelper.Lerp(oldWeaponRot * Owner.spriteDirection, targetWeaponRot * Owner.spriteDirection, EaseFunction.EaseQuinticOut.Ease((timer - start) / duration));
        }
        protected void SwingMotion_End(int timer, int start, float duration, float targetArmRot, float oldArmRot, float oldWeaponRot)
        {
            DOwner.ArmsFrame[I] = Weapon.DefaultHeldArmFrame;

            DOwner.ArmsRotation[I] = MathHelper.Lerp(oldArmRot * Owner.spriteDirection, Weapon.DefaultHeldArmRotation * Owner.spriteDirection, EaseFunction.EaseCircularInOut.Ease((timer - start) / duration));
            Weapon.Rotation = MathHelper.Lerp(oldWeaponRot * Owner.spriteDirection, Weapon.DefaultHeldRotation * Owner.spriteDirection, EaseFunction.EaseCircularInOut.Ease((timer - start) / duration));
        }
        protected bool HitboxActive(int damage, float knockback = 4.5f, int cd = 5, bool parried = false, params int[] elements)
        {
            bool hitAnyPlayer = true;
            if (Owner.friendly)
                hitAnyPlayer = false;
            if (Owner.RedemptionHitbox().DamageInHitbox(Owner, Weapon, WeaponHitbox(), damage, knockback, parried, cd, !hitAnyPlayer, hitAnyPlayer, elements: elements))
                return true;
            return false;
        }

        public void ManageSlashTrailCache(ref List<Vector2> trailCache, ref Vector2[] trailVector, int trailLength)
        {
            float dir = Owner.spriteDirection is 1 ? 0 : 3.14f;
            Vector2 direction = (DOwner.ArmsRotation[I] + Owner.rotation + Weapon.Rotation + -0.78f * Owner.spriteDirection + dir).ToRotationVector2();
            Vector2 anchorPoint = Owner.Center + DOwner.ArmsOrigin[I];

            for (int i = trailLength - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = direction * (Weapon.Width - Weapon.HeldDistanceOffset) * 1.5f;

            trailCache = new();
            float interpolantMax = 8;
            for (int i = 0; i < trailLength; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    if (i >= 1)
                    {
                        for (int j = 1; j < interpolantMax; j++)
                        {
                            float length = (Weapon.Width - Weapon.HeldDistanceOffset) * 1.5f;
                            Vector2 interpolant = Vector2.Lerp(trailVector[i - 1], trailVector[i], j / interpolantMax).SafeNormalize(Vector2.Zero) * length;
                            trailCache.Add(anchorPoint + interpolant);
                        }
                        interpolantMax = interpolantMax >= 2 ? interpolantMax - 1 : 1;
                    }
                    trailCache.Add(anchorPoint + trailVector[i]);
                }
            }
        }
        public void ManageSlashTrail(ref Ellipse trail, List<Vector2> trailCache, float progress, Color baseColor, Color endColor)
        {
            Vector2 anchorPoint = Owner.Center + DOwner.ArmsOrigin[I];
            trail = new Ellipse(RedeGraphics.Instance.Primitives, factor => 1,
            factor =>
            {
                float lp = factor.X;
                float opacity = (lp >= 0.98f ? 0 : 1) * MathHelper.Clamp(1 - 1f * progress, 0, 1);
                Color lerpColor = BaseUtility.MultiLerpColor(lp, baseColor, endColor);
                Color resultColor = lerpColor;

                return resultColor * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), anchorPoint);
        }
        public void DrawSlashTrail(ref Ellipse trail)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/GrimKrisSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);

            Texture2D slashTex = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(slashTex);
            effect.Parameters["xRepeats"]?.SetValue(1);
            effect.Parameters["edgeBorder"]?.SetValue(2);
            effect.Parameters["distMIn"]?.SetValue(1);
            effect.Parameters["index"]?.SetValue(0.5f);

            trail?.Render(effect);
            trail?.Render(effect);

            if (Owner.Redemption().spiritSummon && !SSBase.NoSpiritEffect(Owner))
            {
                int shader;
                if (Owner.Redemption().infernalSpiritSummon)
                    shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.InfernalWispDye);
                else
                    shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            else
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
        }

        protected float[] _oldArmsRotation = new float[2];
        protected float _oldRotation;
        protected int _oldDirection;
        protected Vector2 _oldHeldOriginOffset;
    }
}
