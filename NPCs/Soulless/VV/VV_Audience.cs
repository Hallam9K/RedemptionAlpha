using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_AudienceMask : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Soulless/LaughingMaskSmall";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 26;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.localAI[0] = Main.rand.Next(3);
            Projectile.localAI[1] = Main.rand.Next(360);
        }
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>() || host.ai[0] >= 11)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            Player player = Main.player[host.target];
            if (Projectile.ai[1] < 2)
            {
                Projectile.LookAtEntity(player);
                Projectile.rotation = (player.Center - Projectile.Center).ToRotation() + (Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi);

                Projectile.position.Y += (float)Math.Sin(Projectile.localAI[1]++ / 70) / 2;
                Projectile.position.X += (float)Math.Sin(Projectile.localAI[1]++ / 60) / 4;
                if (Projectile.alpha > 0)
                    Projectile.alpha -= 5;

            }
            Projectile.timeLeft = 600;

            switch (Projectile.ai[1])
            {
                default:
                    Projectile.frame = 0;
                    break;
                case 1:
                    if (Projectile.ai[0]++ == 0 && !Main.dedServ)
                    {
                        SoundStyle sound;
                        sound = Projectile.localAI[0] switch
                        {
                            1 => CustomSounds.MaskLaugh2,
                            2 => CustomSounds.MaskLaugh3,
                            _ => CustomSounds.MaskLaugh1,
                        };
                        SoundEngine.PlaySound(sound with { MaxInstances = 10 }, Projectile.position);
                    }
                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        Projectile.frame++;
                        if (Projectile.frame > 2)
                            Projectile.frame = 1;
                    }
                    if (Projectile.ai[0] >= (Projectile.localAI[0] != 2 ? 60 : 90))
                    {
                        Projectile.ai[0] = 0;
                        Projectile.ai[1] = 0;
                        Projectile.netUpdate = true;
                    }
                    break;
                // Carousel
                case 2:
                    Projectile.position.Y += (float)Math.Sin(Projectile.localAI[2]++ / 60);

                    Projectile.alpha -= 5;
                    Projectile.velocity.X = 2;
                    if (Projectile.alpha <= 0)
                    {
                        Projectile.alpha = 0;
                        Projectile.ai[1] = 3;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 3:
                    Projectile.position.Y += (float)Math.Sin(Projectile.localAI[2]++ / 60);

                    if (Projectile.localAI[1] < 0)
                    {
                        if (Projectile.localAI[1]-- < -66)
                        {
                            if (++Projectile.frameCounter >= 5)
                            {
                                Projectile.frameCounter = 0;
                                Projectile.frame++;
                                if (Projectile.frame > 2)
                                    Projectile.frame = 1;
                            }
                        }
                        if (Projectile.localAI[1] == -66)
                        {
                            SoundStyle sound;
                            sound = Projectile.localAI[0] switch
                            {
                                1 => CustomSounds.MaskLaugh2,
                                2 => CustomSounds.MaskLaugh3,
                                _ => CustomSounds.MaskLaugh1,
                            };
                            SoundEngine.PlaySound(sound with { MaxInstances = 10 }, Projectile.position);
                            if (Projectile.OwnedLocally)
                            {
                                Projectile.NewProjectile(Terraria.Entity.InheritSource(host), Projectile.Center, RedeHelper.PolarVector(10, (Main.player[host.target].Center - Projectile.Center).ToRotation()), ProjectileType<LaughingMask_Bolt>(), Projectile.damage, 4, Main.myPlayer);
                            }
                        }
                        if (Projectile.localAI[1] < -66 - (Projectile.localAI[0] != 2 ? 60 : 90))
                        {
                            Projectile.localAI[1] = 0;
                        }
                    }
                    else
                    {
                        if (Projectile.ai[0] < 400 && Projectile.ai[0] % 120 == 0 && Main.rand.NextBool(8))
                        {
                            teleGlow = 2;
                            SoundEngine.PlaySound(SoundID.Item104 with { Pitch = -.1f }, Projectile.position);
                            Projectile.localAI[1] = -1;
                        }
                    }

                    if (Projectile.ai[0]++ >= 500)
                    {
                        Projectile.ai[1] = 4;
                        Projectile.ai[0] = 0;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 4:
                    Projectile.position.Y += (float)Math.Sin(Projectile.localAI[2]++ / 60);

                    Projectile.alpha += 5;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
                    //
            }
            teleGlow -= .03f;
            teleGlow = MathHelper.Max(teleGlow, 0);
        }
        private float teleGlow;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture;
            texture = Projectile.localAI[0] switch
            {
                1 => TextureAssets.Npc[NPCType<LaughingMaskMedium>()],
                2 => TextureAssets.Npc[NPCType<LaughingMaskBig>()],
                _ => TextureAssets.Projectile[Type],
            };
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle rect = texture.Frame(1, 3, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            if (teleGlow > 0)
            {
                Asset<Texture2D> glow = CommonTextures.WhiteGlow;
                Main.EntitySpriteDraw(glow.Value, Projectile.Center - Main.screenPosition, null, Color.GhostWhite with { A = 0 } * (2 - teleGlow), 0, glow.Size() / 2, Projectile.scale * teleGlow * .8f, 0, 0);
            }
            return false;
        }
    }
    public class VV_AudiencePuppet : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Soulless/SoullessMarionette_Doll";
        public Vector2[] oldPos = new Vector2[5];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 92;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.localAI[1] = Main.rand.Next(360);
        }

        public NPC hand;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || (host.type != NPCType<VoidVentriloquist>() && host.type != NPCType<VoidVentriloquist_Hand>()) || host.ai[0] >= 11)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            bool isStrung = hand != null && hand.active && hand.type == NPCType<VoidVentriloquist_Hand>();

            Projectile.LookAtEntity(Main.player[host.target]);
            if (!isStrung)
                Projectile.position.Y += (float)Math.Sin(Projectile.localAI[1]++ / 20) / 20;
            Projectile.timeLeft = 600;

            if (Projectile.alpha > 0)
                Projectile.alpha -= 5;

            switch (Projectile.ai[1])
            {
                default:
                    if (++Projectile.frameCounter >= 7)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 3)
                            Projectile.frame = 0;
                    }

                    if (isStrung)
                    {
                        if (hand.frame.X < 2)
                        {
                            if (host.ai[2] is 3)
                            {
                                EmoteBubble.NewBubble(EmoteID.EmoteHappiness, new WorldUIAnchor(Projectile), 120);
                                Projectile.ai[1] = 1;
                            }
                            else if (host.ai[2] is 4)
                            {
                                Projectile.velocity.Y -= 4f;
                                Projectile.velocity.X -= 2f;
                                Projectile.ai[1] = 2;
                            }

                            Projectile.netUpdate = true;
                            return;
                        }
                        Projectile.spriteDirection = hand.spriteDirection;
                        Projectile.Center = hand.Center + new Vector2(14 * hand.spriteDirection, 90);
                    }
                    break;
                // Freed
                case 1:
                    if (++Projectile.frameCounter >= 7)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 3)
                            Projectile.frame = 0;
                    }

                    Projectile.hostile = false;

                    Projectile.LookAtEntity(host, true);
                    Projectile.Move(host.Center, 20, 60, false, true);
                    if (Projectile.DistanceSQ(host.Center) > 2000 * 2000)
                    {
                        (host.ModNPC as VoidVentriloquist).puppetsSaved++;
                        host.netUpdate = true;
                        Projectile.Kill();
                    }
                    break;
                // Flinged
                case 2:
                    Projectile.velocity.Y += .3f;
                    Projectile.rotation += Projectile.velocity.X / 60;
                    if (Projectile.alpha++ >= 255)
                        Projectile.Kill();
                    break;
                // Carousel
                case 3:
                    if (++Projectile.frameCounter >= 7)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 3)
                            Projectile.frame = 0;
                    }
                    Projectile.spriteDirection = 1;
                    NPC cross = Main.npc[(int)Projectile.ai[0]];
                    if (!cross.active || (cross.type != NPCType<VV_PuppetCross>()))
                    {
                        if (!Main.player[cross.target].active || Main.player[cross.target].dead || cross.ai[0] > 1)
                        {
                            Projectile.alpha += 10;
                            if (Projectile.alpha >= 255)
                                Projectile.Kill();
                            break;
                        }
                        EmoteBubble.NewBubble(EmoteID.EmoteHappiness, new WorldUIAnchor(Projectile), 120);
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    else
                        Projectile.alpha = cross.alpha;

                    Projectile.hostile = false;
                    Projectile.Center = cross.Center + new Vector2(0, 20);
                    break;
                // ATTACK!!!!
                case 4:
                    if (++Projectile.frameCounter >= 7)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 3)
                            Projectile.frame = 0;
                    }

                    Projectile.LookAtEntity(host);
                    if (Projectile.ai[0] > 0)
                        Projectile.ai[0]++;

                    if (Projectile.localAI[0] == 0)
                    {
                        Projectile.localAI[0] = Main.rand.Next(250, 350);
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.DistanceSQ(host.Center) > Projectile.localAI[0] * Projectile.localAI[0])
                        Projectile.Move(host.Center, 20, 60);
                    else
                    {
                        Projectile.velocity *= .8f;
                        if (Projectile.ai[0] == 0)
                        {
                            EmoteBubble.NewBubble(EmoteID.EmotionAnger, new WorldUIAnchor(Projectile), 120);
                            Projectile.ai[0] = 1;
                        }
                    }

                    if (Projectile.ai[0] >= 120)
                    {
                        Projectile.Move(host.Center, 80, 10);
                        if (Projectile.Hitbox.Intersects(host.Hitbox))
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.position);
                            SoundEngine.PlaySound(SoundID.NPCHit48, Projectile.position);
                            RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(Projectile.Center, host.Center), Color.White, shakeAmount: 0, scale: .8f, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                            DustHelper.DrawCircle(RedeHelper.CenterPoint(Projectile.Center, host.Center), DustID.AncientLight, 20, 1, 1, 1, .8f, nogravity: true);
                            Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Projectile.Center;
                            Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity++;

                            int damage = (int)(4000 * (host.ModNPC as VoidVentriloquist).puppetsDR);
                            if ((host.ModNPC as VoidVentriloquist).attackPhase <= 8 && host.life <= (int)(host.lifeMax * .75f))
                                damage /= 100;

                            Main.LocalPlayer.ApplyDamageToNPC(host, damage, 0, 1, damageVariation: true);
                            (host.ModNPC as VoidVentriloquist).puppetsDR *= .8f;
                            Projectile.active = false;
                        }
                    }
                    break;
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        Asset<Texture2D> freePuppet;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            freePuppet ??= Request<Texture2D>("Redemption/NPCs/Soulless/SoullessMarionette_Free");
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            Vector2 pos = Projectile.Center;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (Projectile.ai[1] is 1 or 4)
            {
                texture = freePuppet;
                rect = freePuppet.Frame(1, 4, 0, Projectile.frame);
                origin = rect.Size() / 2;
                pos = Projectile.Center + new Vector2(-2 * Projectile.spriteDirection, 18);

                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = oldPos[k] + new Vector2(-2 * Projectile.spriteDirection, 18) - Main.screenPosition;
                    float oldScale = (Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length;
                    Color color = Projectile.GetAlpha(Color.White with { A = 0 }) * oldScale;
                    Main.EntitySpriteDraw(texture.Value, drawPos, rect, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
                }
            }

            Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
    public class VV_KingPuppet_Angry : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Soulless/VV/VV_KingPuppet";
        public Vector2[] oldPos = new Vector2[5];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 10;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 92;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>() || host.ai[0] >= 11)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 600;

            if (Projectile.alpha > 0)
                Projectile.alpha -= 5;

            Projectile.LookAtEntity(host);
            if (Projectile.ai[0] > 0)
                Projectile.ai[0]++;

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = Main.rand.Next(150, 250);
                Projectile.netUpdate = true;
            }
            if (Projectile.DistanceSQ(host.Center) > Projectile.localAI[0] * Projectile.localAI[0])
                Projectile.Move(host.Center, 20, 60);
            else
            {
                Projectile.velocity *= .8f;
                if (Projectile.ai[0] == 0)
                {
                    EmoteBubble.NewBubble(EmoteID.EmotionAnger, new WorldUIAnchor(Projectile), 120);
                    Projectile.ai[0] = 1;
                }
            }

            if (Projectile.ai[0] >= 120)
            {
                if (Projectile.frame < 4)
                    Projectile.frame = 4;

                if (++Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame > 9)
                        Projectile.frame = 0;
                }

                Projectile.Move(host.Center, 80, 10);
                if (Projectile.Hitbox.Intersects(host.Hitbox))
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = -1 }, Projectile.position);
                    SoundEngine.PlaySound(SoundID.NPCHit48 with { Pitch = -1 }, Projectile.position);
                    RedeDraw.SpawnExplosion(RedeHelper.CenterPoint(Projectile.Center, host.Center), Color.Yellow, shakeAmount: 0, scale: 1.4f, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                    DustHelper.DrawCircle(RedeHelper.CenterPoint(Projectile.Center, host.Center), DustID.Sandnado, 20, 1, 1, 1, 1.4f, nogravity: true);
                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = Projectile.Center;
                    Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 2;

                    Main.LocalPlayer.ApplyDamageToNPC(host, 8000, 0, 1, damageVariation: true);
                    Projectile.active = false;
                }
            }
            else
            {
                if (++Projectile.frameCounter >= 7)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame > 3)
                        Projectile.frame = 0;
                }
            }

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 10, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;
            Vector2 pos = Projectile.Center;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                float oldScale = (Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length;
                Color color = Projectile.GetAlpha(Color.White with { A = 0 }) * oldScale;
                Main.EntitySpriteDraw(texture.Value, drawPos, rect, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }
            Main.EntitySpriteDraw(texture.Value, pos - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}