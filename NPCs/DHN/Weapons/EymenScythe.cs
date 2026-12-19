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
    public class EymenScythe_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => Request<Texture2D>("Redemption/NPCs/DHN/Weapons/EymenScythe");
        public override void SetDefaults()
        {
            AttackDistance = 66;
            ElementalDamage[ElementID.Holy] = true;
            ElementalDamage[ElementID.Arcane] = true;

            UseSound = SoundID.Item71;
            Flipped = true;

            DefaultHeldRotation = 0;
            DefaultHeldArmRotation = 0;
            DefaultHeldArmFrame = 1;

            Hitbox = new(70, 70);
            HitboxOrigin = new(-7, -9);
            HeldOriginOffset = new(-20, 21);

            //Color startTrailColor = new(0, 89, 200);
            //Color endTrailColor = new(248, 222, 251);
            Moveset = [];
        }

        public override void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = npc.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 200, 2f, new(120, 150, 250, 255), 12);
        }
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerTownNPCSend, settings);

            float rotation = Main.rand.NextFloat(-3.14f, 3.14f);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 direction = npc.Center.DirectionTo(target.Center);
            Vector2 randVel = direction.RotatedBy(rotation);
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 200, 2f, new(120, 150, 250, 255), 12);
        }
    }
}