using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_GleamCharge : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteGlow";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.scale = 0.01f;
            Projectile.Redemption().friendlyHostile = true;
        }
        private float oldScale;
        private float oldAttackState;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            switch (Projectile.localAI[0])
            {
                case 0:
                    Vector2 HandPos = host.Center + new Vector2(9 * host.spriteDirection, 7);
                    Projectile.Center = HandPos;

                    Projectile.localAI[1]++;
                    if (Projectile.ai[0]++ == 0)
                        oldAttackState = host.ai[0];

                    Projectile.scale = MathHelper.Lerp(0.01f, 1, EaseFunction.EaseQuadInOut.Ease(Utils.GetLerpValue(0f, 100f, Projectile.ai[0]++, true)));
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 10;

                    if (host.ai[0] != oldAttackState)
                    {
                        oldScale = Projectile.scale;
                        Projectile.ai[0] = 0;
                        Projectile.localAI[0] = 1;
                        Projectile.velocity = Projectile.Center.DirectionTo(HostAttacker().Center).RotatedBy(Projectile.ai[1] * MathF.PI / 3f) * 10;
                        RedeParticleManager.CreatePulseParticle(Projectile.Center, Projectile.velocity * 0.2f, Projectile.velocity.ToRotation(), new Vector2(.5f, 2), Color.LightGreen, 5, 1, 10);
                    }
                    break;
                case 1:
                    Projectile.velocity *= 0.91f;
                    Projectile.hostile = true;
                    Projectile.friendly = true;

                    if (Projectile.ai[0] > 20 && Projectile.ai[0] < 80 && Projectile.ai[0] % 2 == 0)
                    {
                        Vector2 shootDirection = Projectile.velocity.SafeNormalize(default).RotateRandom(MathHelper.ToRadians(150));
                        Vector2 pos = Projectile.Center + shootDirection * 20;
                        Vector2 vel = shootDirection;
                        SoundEngine.PlaySound(CustomSounds.Teleport1 with { Pitch = 0.4f }, Projectile.position);
                        Projectile.NewProjectile(null, pos, vel * 2, ProjectileType<FoolBoss_P2_CrystalShard>(), Projectile.damage, Projectile.knockBack, HostAttacker().whoAmI, ai2: host.whoAmI);
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int proj = Projectile.NewProjectile(null, Projectile.Center, vel, ProjectileType<FoolBoss_P2_LineTelegraph>(), 0, 0, -1, ai2: Host().whoAmI);
                            FoolBoss_P2_LineTelegraph telegraph = (FoolBoss_P2_LineTelegraph)Main.projectile[proj].ModProjectile;
                            telegraph.TeleMaxTime = 30;
                            telegraph.TeleColor = Color.LightGreen;
                            telegraph.TeleLength = 20;
                            telegraph.TeleWidth = 0.2f;
                        }
                        pos += shootDirection * Main.rand.NextFloat(30, 50);
                        vel *= Main.rand.NextFloat(5, 10);
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(2, 1), Color.LightGreen, 24);
                        RedeParticleManager.CreateImpactParticle(pos, vel, .15f, Color.LightGreen, 6);
                    }

                    Projectile.localAI[1]++;
                    Projectile.scale = MathHelper.Lerp(oldScale, 0.01f, EaseFunction.EaseQuadIn.Ease(Utils.GetLerpValue(0f, 100f, Projectile.ai[0], true)));

                    if (Projectile.ai[0]++ >= 100)
                        Projectile.Kill();
                    break;
            }

            Projectile.rotation += 0.01f + (Projectile.localAI[1] / 400f);
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.6f, Projectile.Opacity, Projectile.Opacity * 0.6f);
        }
        Asset<Texture2D> flare;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            flare ??= Request<Texture2D>("Redemption/Textures/BigFlare");

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);


            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, flare.Size() / 2, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), -Projectile.rotation, flare.Size() / 2, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}