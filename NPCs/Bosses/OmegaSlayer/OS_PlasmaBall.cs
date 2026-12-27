using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_PlasmaBall : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OmegaPlasmaBall";

        public Vector2[] oldPos = new Vector2[4];
        public float[] oldRot = new float[4];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;

            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;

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
            Projectile.localAI[1] = 180;//Main.rand.Next(180, 240);
        }

        float spinSpeed;
        float distance;
        public float MaxDistance = 60;
        public bool SpinDir = false;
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

            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC is not OS)
            {
                Projectile.Kill();
                return;
            }

            switch (Projectile.localAI[2])
            {
                default:
                    Projectile.ai[1] += SpinDir ? -0.04f : 0.06f;
                    Projectile.ai[1] *= 1.01f;

                    distance += 3;
                    distance = MathHelper.Min(distance, MaxDistance);
                    Projectile.Center = host.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(Projectile.ai[0]) + Projectile.ai[1]) * distance;

                    foreach (Projectile target in Main.ActiveProjectiles)
                    {
                        if (!ProjReflect.HostileReflectCheck(Projectile, target, host, 1000) || ProjReflect.ProjBlockBlacklist(target) || target.damage <= 5 || !Projectile.Hitbox.Intersects(target.Hitbox))
                            continue;

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.BallFire with { Volume = .2f }, Projectile.position);

                        for (int j = 0; j < 2; j++)
                        {
                            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.LifeDrain, 0f, 0f, 100, default, 1f);
                            dust.velocity = -Projectile.DirectionTo(dust.position) * 2f;
                        }
                        RedeDraw.SpawnExplosion(target.Center, Color.IndianRed, shakeAmount: 0, scale: .5f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");

                        target.Kill();
                    }

                    if (Projectile.localAI[1]-- <= 0)
                    {
                        RedeDraw.SpawnExplosion(Projectile.Center, Color.IndianRed, shakeAmount: 0, scale: 1f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/BigFlare");

                        RedeDraw.SpawnRing(Projectile.Center, Color.IndianRed);
                        SoundEngine.PlaySound(CustomSounds.PlasmaShot, Projectile.position);

                        Projectile.alpha = 250;
                        Projectile.velocity = RedeHelper.PolarVector(Projectile.ai[1] * 1.5f, (Projectile.Center - host.Center).ToRotation() + MathHelper.PiOver2);
                        Projectile.localAI[2] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    Projectile.alpha -= 1;
                    Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);
                    Projectile.velocity *= 0.98f;
                    if (Projectile.velocity.Length() < 2)
                    {
                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type == Type || proj.damage < 5 || !ProjReflect.HostileReflectCheck(Projectile, proj, Main.npc[host.whoAmI], 10000) || ProjReflect.ProjBlockBlacklist(proj))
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
                                    Projectile.NewProjectile(host.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<OmegaPlasmaBall_Explosion>(), 0, 0, Main.myPlayer, (Main.player[nearestPlayer].Center - Projectile.Center).ToRotation(), ai2: host.whoAmI);
                                }
                                for (int j = 0; j < 4; j++)
                                    Projectile.NewProjectile(host.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(Main.rand.NextFloat(9, 19), (Main.player[nearestPlayer].Center - Projectile.Center).ToRotation() + Main.rand.NextFloat(-0.06f, 0.06f)), ProjectileType<OmegaBlast>(), (int)(Projectile.damage * 1.077f), 3, Main.myPlayer, ai2: host.whoAmI);
                            }
                            proj.Kill();
                            Projectile.Kill();
                            break;
                        }
                    }
                    break;
            }
            if (Projectile.timeLeft % (Projectile.localAI[2] == 1 ? 5 : 1) == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                    oldRot[k] = oldRot[k - 1];
                }
                oldPos[0] = Projectile.Center;
                oldRot[0] = Projectile.rotation;
            }
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.localAI[2] >= 1 && Projectile.velocity.Length() < 2 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.localAI[2] >= 1 && Projectile.velocity.Length() < 2;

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

                for (int k = 0; k < oldPos.Length; k++)
                {
                    Vector2 drawPos = oldPos[k] - Main.screenPosition;
                    Color color = RedeColor.RedPulse * ((oldPos.Length - k) / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture, drawPos, rect, color.WithAlpha(0) * .7f, oldRot[k], origin, Projectile.scale, 0, 0);
                }

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, position, new Rectangle?(rect), RedeColor.RedPulse * 0.3f, Projectile.rotation, origin, Projectile.scale, 0, Projectile.Opacity);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            return false;
        }
    }
}