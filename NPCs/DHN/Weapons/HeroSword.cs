using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class HeroSword_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/HeroSword");
        public override void SetDefaults()
        {
            AttackDistance = 56;

            UseSound = SoundID.Item1;
            Flipped = true;

            DefaultHeldRotation = MathHelper.PiOver4;
            DefaultHeldArmRotation = -MathHelper.ToRadians(61);
            DefaultHeldArmFrame = 2;

            Hitbox = new(44, 44);
            HitboxOrigin = new(-3, -3);
            HeldOriginOffset = new(-17, 17);
            Moveset = [new NormalSwing_DNM(this, null, null, 2), new UpwardSwing_DNM(this, null, null, 2), new DownUpSwing_DNM(this, null, null, 2), new SwordLunge_DNM(this, null, 10)];
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            Vector2 dir = Position.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Position, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .75f, Color.White, 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, new Color(255, 175, 99, 0), 307);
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