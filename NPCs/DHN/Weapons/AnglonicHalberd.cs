using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;

namespace Redemption.NPCs.DHN
{
    public class AnglonicHalberd_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/AnglonicHalberd");
        public override void SetDefaults()
        {
            AttackDistance = 88;

            UseSound = CustomSounds.Slice5 with { Pitch = .1f, PitchVariance = .3f, Volume = .5f };
            Flipped = true;

            DefaultHeldRotation = MathHelper.PiOver4;
            DefaultHeldArmRotation = 0;
            DefaultHeldArmFrame = 2;

            Hitbox = new(36, 36);
            HitboxOrigin = new(-26, 26);
            HeldOriginOffset = new(-9, 9);
            Moveset = [new HalberdSwing_DNM(this, -20, null, null, 40, 3), new PolearmThrust_DNM(this, 20, -20, null, 40, 3), new PolearmLunge_DNM(this, -20, null, 120)];
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            Vector2 dir = Position.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Position, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .75f, Color.White, 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, Color.White.WithAlpha(0), 307);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(npc.Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, Color.White.WithAlpha(0));
            }
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            Vector2 dir = Position.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Position, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .75f, Color.White, 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, Color.White.WithAlpha(0), 307);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(npc.Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, Color.White.WithAlpha(0));
            }
        }
    }
}