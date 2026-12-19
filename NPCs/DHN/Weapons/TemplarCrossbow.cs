using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.NPCs.Templar;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TemplarCrossbow_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarCrossbow");
        public override void SetDefaults()
        {
            Ranged = true;
            AttackDistance = 80;
            ElementalDamage[ElementID.Holy] = true;

            UseSound = SoundID.Item89;
            Flipped = true;

            DefaultHeldRotation = MathHelper.ToRadians(0);

            Hitbox = new(42, 16);
            HitboxOrigin = new(-2, -1);
            if (!Main.dedServ)
                Frame = Texture.Frame(1, 2, FrameX, FrameY);
            HeldOriginOffset = new(-4, 0);

            Moveset = [new AimShoot_DNM(this, ProjectileType<TemplarBolt_Proj>(), 20, 60, 30, 5, true), new AimShoot_DNM(this, ProjectileType<TemplarBolt_Proj>(), 16, 30, 30, 5, true)];
        }
        public override void Update()
        {
            if (!Main.dedServ)
                Frame = Texture.Frame(1, 2, FrameX, FrameY);
        }
    }
}