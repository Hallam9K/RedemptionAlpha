using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TemplarSpear_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarSpear");
        public override void SetDefaults()
        {
            AttackDistance = 102;
            ElementalDamage[ElementID.Holy] = true;

            UseSound = SoundID.Item1;
            Flipped = true;

            switch (Main.rand.Next(3))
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

            Hitbox = new(38, 38);
            HitboxOrigin = new(-21, 21);
            HeldOriginOffset = new(-9, 9);

            Color startTrailColor = new(230, 103, 119);
            Color endTrailColor = new(251, 213, 152);
            Moveset =
                [new PolearmSwing_DNM(this, -21, startTrailColor, endTrailColor, 2),
                new PolearmThrust_DNM(this, 21, -21, endTrailColor, 2),
                new PolearmLunge_DNM(this, -21,  endTrailColor, 10)];
        }

        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .4f, Volume = .5f, PitchVariance = .3f }, target.Center);

            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .4f, Volume = .5f, PitchVariance = .3f }, target.Center);

            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
    }
}