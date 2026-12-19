using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.NPCs.Templar;
using ReLogic.Content;
using System;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TemplarBow_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarBow");
        public override void SetDefaults()
        {
            Ranged = true;
            AttackDistance = 80;
            ElementalDamage[ElementID.Holy] = true;

            UseSound = SoundID.Item5;
            Flipped = true;

            DefaultHeldRotation = MathHelper.PiOver2;

            Hitbox = new(18, 32);
            HitboxOrigin = Vector2.Zero;
            HeldOriginOffset = new(2, 0);

            Moveset = [new AimShoot_DNM(this, ProjectileType<TemplarArrow_Proj>(), 20, 0, 30), new AimShoot_DNM(this, ProjectileType<TemplarArrow_Proj>(), 20, 0, 10)];
        }
    }
}