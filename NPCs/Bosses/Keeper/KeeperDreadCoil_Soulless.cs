using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Keeper
{
    public class KeeperDreadCoil_Soulless : ModRedeProjectile, ITrailProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Dread Coil");
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjArcane[Type] = true;

            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 200;
            Projectile.Redemption().friendlyHostile = true;
        }

        public void DoTrailCreation(TrailManager tManager)
        {
            tManager.CreateTrail(Projectile, new GradientTrail(new Color(210, 200, 191), new Color(111, 115, 124)), new NoCap(), new DefaultTrailPosition(), 200f, 250f, new ImageShader(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value, 0.01f, 1f, 1f));
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            if (Math.Abs(Projectile.velocity.X) > 0.2)
                Projectile.spriteDirection = -Projectile.direction;

            if (Projectile.localAI[0] == 0f)
            {
                for (int m = 0; m < 8; m++)
                {
                    int dustID = Dust.NewDust(new Vector2(Projectile.Center.X - 1, Projectile.Center.Y - 1), 2, 2, DustID.AncientLight, 0f, 0f, 100, Color.White, 2f);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(6f, 0f), m / (float)8 * 6.28f);
                    Main.dust[dustID].noGravity = true;
                }
                AdjustMagnitude(ref Projectile.velocity);
                Projectile.localAI[0] = 1f;
            }
            if (Main.rand.NextBool(6))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                Main.dust[dust].noGravity = true;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            if (++Projectile.localAI[1] < 30)
            {
                Vector2 move = Vector2.Zero;
                float distance = 400f;
                bool targetted = false;
                NPC host = Main.npc[(int)Projectile.ai[2]];
                if (host.HasNPCTarget)
                {
                    NPC npc = Main.npc[host.TranslatedTargetIndex];
                    if (npc.active && npc.whoAmI != Projectile.ai[2] && !npc.Redemption().invisible && npc.chaseable && Collision.CanHit(Projectile.Center, 0, 0, npc.Center, 0, 0))
                    {
                        Vector2 newMove = npc.Center - Projectile.Center;
                        float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                        if (distanceTo < distance)
                        {
                            move = newMove;
                            targetted = true;
                        }
                    }
                }
                else if (!Projectile.reflected)
                {
                    foreach (Player target in Main.ActivePlayers)
                    {
                        if (target.dead || target.invis || !Collision.CanHit(Projectile.Center, 0, 0, target.Center, 0, 0))
                            continue;

                        Vector2 newMove = target.Center - Projectile.Center;
                        float distanceTo = (float)Math.Sqrt(newMove.X * newMove.X + newMove.Y * newMove.Y);
                        if (distanceTo < distance)
                        {
                            move = newMove;
                            distance = distanceTo;
                            targetted = true;
                        }
                    }
                }
                if (targetted)
                {
                    AdjustMagnitude(ref move);
                    Projectile.velocity = (10 * Projectile.velocity + move) / 11f;
                    AdjustMagnitude(ref Projectile.velocity);
                }
            }
        }
        private static void AdjustMagnitude(ref Vector2 vector)
        {
            float magnitude = (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y);
            if (magnitude > 5f)
            {
                vector *= 10f / magnitude;
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
    }
}