using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TemplarSmith_Hammer_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarSmith_Hammer");
        public override void SetDefaults()
        {
            AttackDistance = 24;
            ElementalDamage[ElementID.Holy] = true;

            UseSound = SoundID.DD2_MonkStaffSwing;
            Flipped = true;

            DefaultHeldRotation = MathHelper.ToRadians(64);
            DefaultHeldArmRotation = 0;
            DefaultHeldArmFrame = 1;

            Hitbox = new(32, 32);
            HitboxOrigin = Vector2.Zero;
            HeldOriginOffset = new(-8, 7);

            Color startTrailColor = new(246, 163, 239);
            Color endTrailColor = Color.White;
            Moveset =
                [new NormalSwing_DNM(this, startTrailColor, endTrailColor, 2)];
        }

        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
        }
    }
}