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
    public class TemplarDagger_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarDagger");
        public override void SetDefaults()
        {
            AttackDistance = 38;
            ElementalDamage[ElementID.Holy] = true;

            UseSound = SoundID.Item1;
            Flipped = true;

            DefaultHeldRotation = .4f;

            Hitbox = new(36, 36);
            HitboxOrigin = Vector2.Zero;
            HeldOriginOffset = new(-9, 9);

            Color startTrailColor = new(230, 103, 119);
            Color endTrailColor = new(251, 213, 152);
            Moveset =
                [new NormalSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new UpwardSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new DownUpSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new UpwardSwingThrust_DNM(this, startTrailColor, endTrailColor, 2)];
        }

        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .5f, Volume = .5f, PitchVariance = .3f }, target.Center);

            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .5f, Volume = .5f, PitchVariance = .3f }, target.Center);

            TemplarSword_DNW.OnHit_Templar(this, npc, target);
        }
    }
}