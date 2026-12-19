using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Effects;

namespace Redemption.Projectiles.Ritualist
{
    public class Blackhole : TrueMeleeProjectile
    {
        public ref float Timer => ref Projectile.ai[0];
        public ref float Timer2 => ref Projectile.ai[1];
        public Player Owner => Main.player[Projectile.owner];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.scale = 0f;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            Projectile.timeLeft = 2;
            Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter, true);
            Projectile.friendly = Timer >= 20;

            ManageShader();
            EnemyGrab();
            ManageMovement();

            if (Timer <= 30)
                Expand();

            if (Owner.dead || !Owner.active || !Owner.GetModPlayer<RitualistPlayer>().blackholeEffect)
                Shrink();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return Helpers.MiscHelper.CheckCircularCollision(Projectile.Center, (int)(Projectile.scale * 240), targetHitbox);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            target.GetLifeStats(out int statLife, out int statLifeMax);
            if (!target.boss && RitualistPlayer.MortalOrDummyExceptBossActive(target))
                modifiers.FinalDamage *= statLifeMax * 0.2f;
            else
                modifiers.FinalDamage *= 300;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            RitualistPlayer.SpawnRitSpirit(Mod, target, Owner, 2);
        }
        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                if (Filters.Scene["MoR:Blackhole"].IsActive())
                    Filters.Scene.Deactivate("MoR:Blackhole");
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Rectangle rect = new(0, 0, flare.Width, flare.Height);
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;

            float x = Timer / 20f;
            float opacity = 1 - x;
            Color edge = Color.Orange * (4f / (Timer + 1)) * opacity;
            Color core = Color.White * (4f / (Timer + 1)) * opacity;

            float scale = 2;
            for (int i = 0; i < 3; i++)
            {
                Main.spriteBatch.Draw(flare, drawPos, new Rectangle?(rect), edge with { A = 0 }, 0, origin, scale, 0, 0);
                Main.spriteBatch.Draw(flare, drawPos, new Rectangle?(rect), core with { A = 0 }, 0, origin, scale * 0.5f, 0, 0);
            }
            return false;
        }
        public void ManageShader()
        {
            if (!Main.dedServ)
            {
                if (!Filters.Scene["MoR:Blackhole"].IsActive())
                {
                    Filters.Scene.Activate("MoR:Blackhole");
                }
                if (Filters.Scene["MoR:Blackhole"].IsActive())
                {
                    Main.instance.GraphicsDevice.Textures[1] = Request<Texture2D>("Redemption/Textures/Noise/noise").Value;
                    Filters.Scene["MoR:Blackhole"].GetShader().Shader.Parameters["diskSize"]?.SetValue(new Vector3(1.5f, 2f, 1f));
                    Filters.Scene["MoR:Blackhole"].GetShader().Shader.Parameters["diskPower"]?.SetValue(new Vector2(1, 2));
                    Filters.Scene["MoR:Blackhole"].GetShader()
                        .UseTargetPosition(Projectile.Center)
                        .UseColor(Projectile.Opacity, Projectile.scale * 0.009f, 0.5f)
                        .UseSecondaryColor(new Vector3(1f, 0.5f, 0.1f))
                        .UseIntensity(0.001f)
                        .UseOpacity(9);
                }
            }
        }
        public void Expand()
        {
            Projectile.scale = MathHelper.Clamp(-0.5f + EaseFunction.Linear.Ease(Timer / 20f), 0, 1);
            Projectile.Opacity = MathHelper.Clamp(-0.5f + EaseFunction.Linear.Ease(Timer / 20f), 0, 1);
            Timer++;
        }
        public void Shrink()
        {
            Projectile.scale = MathHelper.Clamp(1 - EaseFunction.Linear.Ease(Timer2 / 20f), 0, 1);
            Projectile.Opacity = MathHelper.Clamp(1 - EaseFunction.Linear.Ease(Timer2 / 30f), 0, 1);
            Timer2++;

            if (Timer2 > 40)
            {
                if (!Main.dedServ)
                {
                    if (Filters.Scene["MoR:Blackhole"].IsActive())
                        Filters.Scene.Deactivate("MoR:Blackhole");
                }
            }
            if (!Filters.Scene["MoR:Blackhole"].IsActive())
                Projectile.Kill();
        }
        public void EnemyGrab()
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.dontTakeDamage || !npc.active || npc.friendly || npc.immortal || npc.lifeMax <= 5 || npc.knockBackResist <= 0 || npc.GetGlobalNPC<RedeNPC>().invisible)
                    continue;

                if (Helpers.MiscHelper.CheckCircularCollision(Projectile.Center, (int)(Projectile.scale * 500), npc.getRect()))
                {
                    Vector2 centerToTarget = npc.Center - Projectile.Center;
                    npc.Move(Projectile.Center, npc.knockBackResist * 100 / (1 + 0.01f * centerToTarget.Length()), 2);

                    Vector2 spawnPos = Main.rand.NextVector2FromRectangle(npc.getRect());
                    Color c = new(255, 165, 50, 0);
                    if (Main.rand.NextBool(2))
                        RedeParticleManager.CreateBlackholeParticle(spawnPos, Vector2.Zero, 1, c, Projectile.whoAmI);
                }
            }
        }
        public void ManageMovement()
        {
            Owner.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 10;
            Owner.GetModPlayer<PlatformPlayer>().gravityMultiplier = 0;
            Owner.velocity *= 0.9f;

            if (Owner.controlUp)
                Owner.velocity.Y -= 1f;

            if(Owner.controlDown)
                Owner.velocity.Y += 1f;

            if (Owner.controlLeft)
                Owner.velocity.X -= 1;

            if (Owner.controlRight)
                Owner.velocity.X += 1;
        }
    }
}
