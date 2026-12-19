using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TemplarWand_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarWand");
        public override void SetDefaults()
        {
            Ranged = true;
            AttackDistance = 34;
            ElementalDamage[ElementID.Holy] = true;

            UseSound = SoundID.DD2_MonkStaffSwing;
            Flipped = true;

            DefaultHeldRotation = MathHelper.PiOver4;
            DefaultHeldArmRotation = 0;
            DefaultHeldArmFrame = 2;

            Hitbox = new(38, 38);
            HitboxOrigin = Vector2.Zero;
            HeldOriginOffset = new(-5, 5);

            Color startTrailColor = new(230, 103, 119);
            Color endTrailColor = new(251, 213, 152);
            Moveset = [
                new NormalSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new EmpyreanBlind_DNM(this, 60, 36)];
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);
            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
    }
}