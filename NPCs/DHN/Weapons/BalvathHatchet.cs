using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class BalvathHatchet_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/BalvathHatchet");
        public override void SetDefaults()
        {
            AttackDistance = 54;
            ElementalDamage[ElementID.Fire] = true;

            UseSound = SoundID.Item1 with { Pitch = -.8f };
            Flipped = true;

            switch (Main.rand.Next(2))
            {
                default:
                    DefaultHeldRotation = MathHelper.PiOver4;
                    DefaultHeldArmRotation = -MathHelper.ToRadians(61);
                    DefaultHeldArmFrame = 2;
                    break;
                case 1:
                    DefaultHeldRotation = MathHelper.ToRadians(64);
                    DefaultHeldArmRotation = 0;
                    DefaultHeldArmFrame = 1;
                    break;
            }

            Hitbox = new(46, 46);
            HitboxOrigin = new(-14, -14);
            HeldOriginOffset = new(-19, 19);
            Moveset = [new NormalSwing_DNM(this, new Color(233, 47, 47), new Color(255, 175, 99), -1, 2, 2)];
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
        }
    }
}