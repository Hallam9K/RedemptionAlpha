using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class WardenBall : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ball");
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 26;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || (host.type != NPCType<Warden>() && host.type != NPCType<Warden_Echo>()))
                Projectile.Kill();
            if (host.alpha >= 255)
                Projectile.Center = new Vector2(host.Center.X + (host.spriteDirection == 1 ? 9 : -9), host.Center.Y + 150);

            Projectile.timeLeft = 10;
            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = host.Center;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) + 1.57f;
            Projectile.alpha = host.alpha;
            if (host.ai[0] is 2)
            {
                switch (host.localAI[1])
                {
                    default:
                        DefaultState(host);
                        break;
                    case 0: // Chain Ball Spin
                        if (ballFlare2 < 1)
                            ballFlare2 += .01f;
                        ballFlare += Main.rand.NextFloat(-.1f, .1f);
                        ballFlare = MathHelper.Clamp(ballFlare, .5f, .7f);

                        if (Projectile.localAI[1] > 10)
                            Lighting.AddLight(Projectile.Center, 1, 1, 1);
                        switch (host.ai[2])
                        {
                            default:
                                Projectile.hostile = true;
                                Projectile.friendly = true;
                                Projectile.ai[1]++;
                                int interval = (int)(30 / ((host.ai[3] / 5) + 1));
                                if ((host.ModNPC is Warden warden && warden.finalPhase) || (host.ModNPC is Warden_Echo wardenEcho && wardenEcho.finalPhase))
                                {
                                    interval = 10;
                                    Projectile.localAI[0] += 5.2f;
                                    if (Projectile.ai[1] % 69 == 0)
                                        SoundEngine.PlaySound(CustomSounds.ChainSwing, Projectile.position);
                                }
                                else
                                {
                                    Projectile.localAI[0] += 3 * (((host.ai[3] + 1) / 8) + 1);
                                    var soundTimer = host.ai[3] switch
                                    {
                                        1 => 96,
                                        2 => 87,
                                        3 => 80,
                                        4 => 73,
                                        _ => 106,
                                    };
                                    if (Projectile.ai[1] % soundTimer == 0)
                                        SoundEngine.PlaySound(CustomSounds.ChainSwing, Projectile.position);
                                }
                                if (host.ai[2] != 5 || Projectile.localAI[1] < 180)
                                    Projectile.localAI[1]++;
                                if (host.ai[2] > 1 && Projectile.ai[1] % interval == 0 && Projectile.OwnedLocally)
                                {
                                    int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(host), Projectile.Center, Vector2.Zero, ProjectileType<Shadeburst1_Proj>(), NPCHelper.HostileProjDamage(160), 1, Main.myPlayer, host.ai[2] is 5 or 6 ? 7 : 1, Projectile.localAI[1], host.whoAmI);
                                    Main.projectile[p].localAI[0] = 3 * (((host.ai[3] + 1) / 8) + 1);
                                    //Main.projectile[p].localAI[1] = Projectile.localAI[0];
                                    Main.projectile[p].netUpdate = true;
                                }
                                Projectile.Center = host.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(Projectile.localAI[0])) * Projectile.localAI[1];
                                break;
                            case 3 or 4:
                                Projectile.hostile = false;
                                Projectile.friendly = false;
                                if (Projectile.localAI[1] > 40)
                                {
                                    Projectile.localAI[1] -= 6;
                                    Projectile.localAI[0] += 2000 / Projectile.localAI[1];
                                    if (Projectile.ai[1]++ % 40 == 0)
                                        SoundEngine.PlaySound(CustomSounds.ChainSwing, Projectile.position);
                                    Projectile.Center = host.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(Projectile.localAI[0])) * Projectile.localAI[1];
                                }
                                else
                                {
                                    Projectile.hostile = true;
                                    Projectile.friendly = true;
                                    if (Projectile.localAI[1] >= 40)
                                    {
                                        if (!Main.dedServ)
                                        {
                                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.2f }, Projectile.position);
                                            SoundEngine.PlaySound(CustomSounds.ChainSwing with { Pitch = -.2f, PitchVariance = .1f }, Projectile.position);
                                        }

                                        Player player = Main.player[host.target];
                                        Projectile.velocity = RedeHelper.PolarVector(40, (player.Center - Projectile.Center).ToRotation());
                                        host.velocity = RedeHelper.PolarVector(6, (player.Center - host.Center).ToRotation());
                                        Projectile.localAI[0] = 0;
                                        Projectile.localAI[1] = 0;
                                        Projectile.netUpdate = true;
                                    }
                                    else
                                    {
                                        if (Projectile.velocity.Length() > 1f)
                                            RedeParticleManager.CreateImpactParticle(Projectile.Center, Projectile.velocity * 0.5f, 0.3f, Color.White * 0.5f);
                                        
                                        Projectile.tileCollide = true;
                                    }
                                }
                                break;
                        }
                        break;
                }
            }
            else
            {
                DefaultState(host);
            }
        }
        private void DefaultState(NPC host)
        {
            if (ballFlare2 > 0)
                ballFlare2 -= .01f;

            Projectile.tileCollide = false;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ai[1] = 0;
            Projectile.localAI[0] = 0;
            Projectile.localAI[1] = 0;
            Projectile.Move(host.Center + new Vector2(9 * host.spriteDirection, 150), 9, 20);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity *= 0;
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.EarthBoom, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.ChainHit, Projectile.position);
            }
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

            for (int i = 0; i < 14; i++)
            {
                if (i % 2 == 0)
                    RedeParticleManager.CreateImpactParticle(Projectile.Center, Main.rand.NextVector2Circular(25, 25), 1f, Color.White * 0.25f);

                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), Color.White, 60);
            }
            
            for (int i = 0; i < 30; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Wraith, -Projectile.velocity.X * 0.4f, -Projectile.velocity.Y * 0.4f, Scale: 2);
            for (int i = 0; i < 20; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<ShadestoneDust>(), -Projectile.velocity.X * 0.4f, -Projectile.velocity.Y * 0.4f, Scale: 2);
            NPC host = Main.npc[(int)Projectile.ai[2]];
            host.ai[2] = 4;
            host.netUpdate = true;
            return false;
        }
        private float ballFlare;
        private float ballFlare2;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[2] is -1)
                return false;

            if (ballFlare2 > 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                Texture2D bigFlareAni = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
                Vector2 flareOrigin = new(bigFlareAni.Width / 2f, bigFlareAni.Height / 2f);
                Main.EntitySpriteDraw(bigFlareAni, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.GhostWhite) * ballFlare, 0, flareOrigin, Projectile.scale * ballFlare * ballFlare2, 0, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }

            NPC host = Main.npc[(int)Projectile.ai[2]];
            Texture2D ballTexture = TextureAssets.Projectile[Type].Value;
            Vector2 anchorPos = Projectile.Center;
            Texture2D chainTexture = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/WardenBall_Chain").Value;
            Vector2 headPos = host.Center + new Vector2(host.spriteDirection == 1 ? 9 : -9, 29);
            Vector2 origin = new(chainTexture.Width * 0.5f, chainTexture.Height * 0.5f);
            Vector2 direction = anchorPos - headPos;
            float rotation = (float)Math.Atan2(direction.Y, direction.X) - 1.57f;
            bool looping = !(float.IsNaN(direction.X) || float.IsNaN(direction.Y) || float.IsNaN(headPos.X) || float.IsNaN(headPos.Y));

            while (looping)
            {
                if (direction.Length() < chainTexture.Height + 1.0)
                    looping = false;
                else
                {
                    Vector2 innerDirection = direction;
                    innerDirection.Normalize();
                    headPos += innerDirection * chainTexture.Height;
                    direction = anchorPos - headPos;
                    
                    Color drawColor = Lighting.GetColor((int)headPos.X / 16, (int)(headPos.Y / 16));
                    Main.EntitySpriteDraw(chainTexture, headPos - Main.screenPosition, null, Projectile.GetAlpha(drawColor), rotation, origin, 1, 0, 0);
                }
            }
            
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, 0, ballTexture.Width, ballTexture.Height);
            Vector2 origin2 = new(ballTexture.Width / 2, ballTexture.Height / 2);
            Main.EntitySpriteDraw(ballTexture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class WardenBall_Fake : WardenBall
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/WardenBall";
        public override bool PreAI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || (host.type != NPCType<Warden_Fake>() && host.type != NPCType<Warden_Echo_Fake>()))
                Projectile.Kill();
            if (host.ai[1] == 1)
            {
                Projectile.Center = host.Center + new Vector2(9 * host.spriteDirection, 150);
                host.ai[1] = 0;
            }
            Projectile.timeLeft = 10;
            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = host.Center;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) + 1.57f;
            Projectile.alpha = host.alpha;

            Projectile.Move(host.Center + new Vector2(9 * host.spriteDirection, 150), 9, 20);
            return false;
        }
    }
}