using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TemplarSword_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/TemplarSword");
        public override void SetDefaults()
        {
            AttackDistance = 56;
            ElementalDamage[ElementID.Holy] = true;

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

            Hitbox = new(44, 44);
            HitboxOrigin = new(-2, -2);
            HeldOriginOffset = new(-17, 17);

            Color startTrailColor = new(230, 103, 119);
            Color endTrailColor = new(251, 213, 152);
            Moveset =
                [new NormalSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new UpwardSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new DownUpSwing_DNM(this, startTrailColor, endTrailColor, 2),
                new SwordLunge_DNM(this, endTrailColor, 10)];
        }

        public static void OnHit_Templar(DynamicNPCWeapon weapon, NPC npc, Entity target)
        {
            Color particleColor = new(251, 213, 152);

            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings);

            Vector2 dir = weapon.Position.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(weapon.Position, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(1f) * 60, .75f, particleColor, 10);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1f, particleColor.WithAlpha(0), 307);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(npc.Center);
                Vector2 position = target.Center - direction * 10;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 12, .8f, particleColor.WithAlpha(0));
            }
        }
        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            OnHit_Templar(this, npc, target);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .3f, Volume = .5f, PitchVariance = .3f }, target.Center);

            OnHit_Templar(this, npc, target);
        }
    }
}