using Microsoft.Xna.Framework.Graphics;
using Redemption.DamageClasses;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TemplarPickaxe_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarPickaxe");
        public override void SetDefaults()
        {
            AttackDistance = 0;
            ElementalDamage[ElementID.Holy] = true;
            DamageType = GetInstance<HikaritePickaxeClass>();

            UseSound = SoundID.Item1;
            Flipped = true;

            int chance = Main.rand.Next(2);
            if (FrontHand)
                chance = 1;
            switch (chance)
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

            Hitbox = new(40, 40);
            HitboxOrigin = new(-7, -7);
            HeldOriginOffset = new(-13, 13);

            Color startTrailColor = new(230, 103, 119);
            Color endTrailColor = new(251, 213, 152);
            Moveset = [new NormalSwing_DNM(this, startTrailColor, endTrailColor, 2, 1, .5f)];
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
    }
}