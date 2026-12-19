using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class KingsOakStaff_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/Items/Weapons/PreHM/Summon/KingsOakStaff");
        public override void SetDefaults()
        {
            AttackDistance = 50;

            UseSound = SoundID.DD2_MonkStaffSwing;
            Flipped = true;

            DefaultHeldRotation = MathHelper.PiOver4 + .1f;
            DefaultHeldArmRotation = 0;
            DefaultHeldArmFrame = 2;

            Hitbox = new(40, 40);
            HitboxOrigin = new(-3, 9);
            HeldOriginOffset = new(-11, 17);
            Moveset = [new NormalSwing_DNM(this, new Color(62, 50, 45), new Color(115, 95, 86), 2)];
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
        }
    }
}