using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class BalvathMace_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/BalvathMace");
        public override void SetDefaults()
        {
            AttackDistance = 70;
            ElementalDamage[ElementID.Fire] = true;

            UseSound = SoundID.Item1 with { Pitch = -.8f };
            Flipped = true;

            switch (Main.rand.Next(4))
            {
                default:
                    DefaultHeldRotation = MathHelper.PiOver4;
                    DefaultHeldArmRotation = 0;
                    DefaultHeldArmFrame = 2;
                    break;
                case 1:
                    DefaultHeldRotation = MathHelper.ToRadians(64);
                    DefaultHeldArmRotation = 0;
                    DefaultHeldArmFrame = 1;
                    break;
                case 2:
                    DefaultHeldRotation = MathHelper.PiOver4;
                    DefaultHeldArmRotation = -MathHelper.ToRadians(61);
                    DefaultHeldArmFrame = 2;
                    break;
            }


            Hitbox = new(30, 30);
            HitboxOrigin = new(-20, -20);
            HeldOriginOffset = new(-6, 6);
            Moveset = [new NormalSwing_DNM(this, new Color(233, 47, 47), new Color(255, 175, 99), -1, 2, 2)];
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