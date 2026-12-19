using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class BalvathSword_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/BalvathSword");
        public override void SetDefaults()
        {
            AttackDistance = 88;
            ElementalDamage[ElementID.Fire] = true;

            UseSound = SoundID.Item71 with { Pitch = -.8f };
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

            Hitbox = new(58, 58);
            HitboxOrigin = new(-10, -10);
            HeldOriginOffset = new(-23, 23);
            Moveset = [new NormalSwing_DNM(this, new Color(233, 47, 47), new Color(255, 175, 99), -1, 2, 2), new UpwardSwing_DNM(this, new Color(233, 47, 47), new Color(255, 175, 99), -1, 2, 2), new DownUpSwing_DNM(this, new Color(233, 47, 47), new Color(255, 175, 99), -1, 2, 2), new SwordLunge_DNM(this, new Color(255, 175, 99), -1, 2, 2)];
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = -0.3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            Vector2 dir = Position.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Position, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .75f, new Color(255, 175, 99), 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, new Color(255, 175, 99, 0), 307);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(npc.Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, new Color(255, 175, 99).WithAlpha(0));
            }
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = -0.3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            Vector2 dir = Position.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Position, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .75f, new Color(255, 175, 99), 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, new Color(255, 175, 99, 0), 307);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(npc.Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, new Color(255, 175, 99).WithAlpha(0));
            }
        }
    }
}