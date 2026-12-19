using Microsoft.Xna.Framework.Graphics;
using Redemption.Effects;
using System.Collections.Generic;
using Redemption.Effects.Trails;
using Terraria;

namespace Redemption.NPCs.DHN
{
    public class DownUpSwing_DNM : DynamicNPCMoveset
    {
        public DownUpSwing_DNM(DynamicNPCWeapon weapon, Color? baseTrailColor = null, Color? endTrailColor = null, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti)
        {
            BaseTrailColor = baseTrailColor ?? Color.White;
            EndTrailColor = endTrailColor ?? Color.White;
        }

        Color BaseTrailColor;
        Color EndTrailColor;
        NormalSwing_DNM first;
        UpwardSwing_DNM second;
        public override void SetDefaults()
        {
            HitCooldown = 10;
            trailVector = new Vector2[trailLength];
        }
        public override void Start(Entity target)
        {
            State = 0;
            first = new NormalSwing_DNM(Weapon, null, null, HitCooldown, AttackWindUpMultiplier, AttackWindDownMultiplier);
            second = new UpwardSwing_DNM(Weapon, null, null, HitCooldown, AttackWindUpMultiplier, AttackWindDownMultiplier);

            _oldArmsRotation = DOwner.ArmsRotation;
            _oldRotation = Weapon.Rotation;
        }

        public override void Update(ref int timer, Entity target)
        {
            switch (State)
            {
                default:
                    if (timer < attackWindUp + 26)
                        first.Update(ref timer, target);
                    else
                    {
                        State++;
                        timer = 9;
                    }
                    break;
                case 1:
                    second.Update(ref timer, target);
                    break;
            }
            if (timer >= attackWindUp + 20 + attackWindDown)
                MoveFinish(target);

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