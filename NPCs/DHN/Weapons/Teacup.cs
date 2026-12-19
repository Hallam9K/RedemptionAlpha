using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class Teacup_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/Teacup");
        public override void SetDefaults()
        {
            AttackDistance = 5;

            UseSound = SoundID.Item1;
            Flipped = true;

            DefaultHeldRotation = MathHelper.PiOver2;
            DefaultHeldArmFrame = 2;

            Hitbox = new(20, 16);
            HeldOriginOffset = new(-5, -1);
        }
    }
}