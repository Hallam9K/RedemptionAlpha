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
    public class TemplarHammer_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarHammer");
        public override void SetDefaults()
        {
            AttackDistance = 46;
            ElementalDamage[ElementID.Holy] = true;

            UseSound = SoundID.DD2_MonkStaffSwing;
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

            Hitbox = new(42, 42);
            HitboxOrigin = new(-8, -8);
            HeldOriginOffset = new(-13, 13);

            Color startTrailColor = new(230, 103, 119);
            Color endTrailColor = new(251, 213, 152);
            Moveset =
                [new NormalSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new UpwardSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new DownUpSwing_DNM(this, startTrailColor, endTrailColor, 2)];
        }

        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
    }
}