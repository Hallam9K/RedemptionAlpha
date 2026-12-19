using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class BalvathHammer_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/BalvathHammer");
        public override void SetDefaults()
        {
            AttackDistance = 92;
            ElementalDamage[ElementID.Fire] = true;

            UseSound = SoundID.Item71 with { Pitch = -1f };
            Flipped = true;

            switch (Main.rand.Next(3))
            {
                default:
                    DefaultHeldRotation = MathHelper.PiOver4;
                    DefaultHeldArmRotation = -MathHelper.ToRadians(61);
                    DefaultHeldArmFrame = 2;
                    break;
                case 2:
                    DefaultHeldRotation = MathHelper.PiOver4;
                    DefaultHeldArmRotation = 0;
                    DefaultHeldArmFrame = 2;
                    break;
            }

            Hitbox = new(52, 54);
            HitboxOrigin = new(-28, -29);
            HeldOriginOffset = new(-20, 20);
            Moveset = [new PolearmSwing_DNM(this, -22, new Color(233, 47, 47), new Color(255, 175, 99), -1, 3, 3)];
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