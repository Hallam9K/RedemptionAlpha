using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.NPCs.Bosses.Thorn;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Obliterator
{
    public class OmegaPlasmaBall : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Omega Plasma Orb");
            Main.projFrames[Projectile.type] = 4;
            ElementID.ProjThunder[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 1600;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1 * Projectile.Opacity, 0.3f * Projectile.Opacity, 0.3f * Projectile.Opacity);
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            if (Projectile.localAI[0] == 0)
            {
                RedeDraw.SpawnRing(Projectile.Center, Color.IndianRed);
                Projectile.localAI[0] = 1;
                Projectile.scale = 0.1f;
            }
            Projectile.scale += 0.02f;
            Projectile.scale = MathHelper.Clamp(Projectile.scale, 0.1f, 1);
            Projectile.velocity *= 0.98f;
            if (Projectile.scale >= 1)
            {
                int host = NPC.FindFirstNPC(NPCType<OO>());
                if (host == -1)
                    return;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type == Type || proj.damage < 5 || !ProjReflect.HostileReflectCheck(Projectile, proj, Main.npc[host], 10000) || ProjReflect.ProjBlockBlacklist(proj))
                        continue;

                    if (!Projectile.Hitbox.Intersects(proj.Hitbox))
                        continue;

                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.BallFire, Projectile.position);
                    RedeDraw.SpawnExplosion(proj.Center, Color.IndianRed, shakeAmount: 0, scale: .5f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");
                    int nearestPlayer = RedeHelper.GetNearestAlivePlayer(Projectile);
                    if (nearestPlayer >= 0 && Projectile.OwnedLocally)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            Projectile.NewProjectile(Projectile.InheritSource(Main.npc[host]), Projectile.Center, Vector2.Zero, ProjectileType<OmegaPlasmaBall_Explosion>(), 0, 0, Main.myPlayer, (Main.player[nearestPlayer].Center - Projectile.Center).ToRotation(), ai2: host);
                        }
                        for (int j = 0; j < 4; j++)
                            Projectile.NewProjectile(Projectile.InheritSource(Main.npc[host]), Projectile.Center, RedeHelper.PolarVector(Main.rand.NextFloat(9, 19), (Main.player[nearestPlayer].Center - Projectile.Center).ToRotation() + Main.rand.NextFloat(-0.06f, 0.06f)), ProjectileType<OmegaBlast>(), (int)(Projectile.damage * 1.077f), 3, Main.myPlayer, ai2: host);
                    }
                    proj.Kill();
                    Projectile.Kill();
                    break;
                }
            }
            Vector2 move = Vector2.Zero;
            float distance = 50f;
            bool target = false;
            for (int k = 0; k < 200; k++)
            {
                if (Main.player[k].active && !Main.player[k].dead)
                {
                    Vector2 newMove = Main.player[k].Center - Projectile.Center;
                    float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                    if (distanceTo < distance)
                    {
                        move = newMove;
                        distance = distanceTo;
                        target = true;
                    }
                }
            }
            if (target)
            {
                AdjustMagnitude(ref move);
                Projectile.velocity = (10 * Projectile.velocity + move) / 11f;
                AdjustMagnitude(ref Projectile.velocity);
            }
        }
        public override void OnKill(int timeLeft)
        {
            Dust dust2 = Dust.NewDustPerfect(Projectile.Center + new Vector2(4, 4), DustType<GlowDust>(), Vector2.Zero, Scale: 3);
            dust2.noGravity = true;
            Color dustColor = new(Color.IndianRed.R, Color.IndianRed.G, Color.IndianRed.B) { A = 0 };
            dust2.color = dustColor;

            for (int i = 0; i < 8; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.LifeDrain);
                dust.velocity = -Projectile.DirectionTo(dust.position) * 2f;
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(1f, 1f, 1f, 0f) * Projectile.Opacity;
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 origin = new(texture.Width / 2f, height / 2f);

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, position, new Rectangle?(rect), RedeColor.RedPulse * 0.3f, Projectile.rotation, origin, Projectile.scale);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            return false;
        }
        private static void AdjustMagnitude(ref Vector2 vector)
        {
            float magnitude = (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y);
            if (magnitude > 6f)
                vector *= 8f / magnitude;
        }
    }
    public class OmegaPlasmaBall_Explosion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 120;
            Projectile.height = 100;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(1f, 1f, 1f, 0f) * Projectile.Opacity;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.ai[0];
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.Kill();
            }
        }
    }
}
