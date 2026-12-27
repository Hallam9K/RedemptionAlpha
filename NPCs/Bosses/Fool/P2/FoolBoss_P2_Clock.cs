using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_Clock : ModRedeProjectile
    {
        public override string Texture => "Redemption/Projectiles/Minions/ClockworkClock";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 94;
            Projectile.height = 142;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3000;
            Projectile.alpha = 255;
        }
        public override bool? CanDamage() => false;

        private ref float Timer => ref Projectile.localAI[0];
        private ref float AIState => ref Projectile.ai[1];
        private ref float Timer2 => ref Projectile.ai[2];
        private ref float Timer3 => ref Projectile.ai[0];
        float glowOpacity;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            Projectile.velocity *= 0.96f;

            Projectile.rotation = MathHelper.Lerp(0, MathHelper.PiOver2, Timer / 3600);
            if (Timer % 25 == 0 && !Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.ClockTicking, Projectile.position);
            if (Timer % 100 == 0)
            {
                if (Projectile.OwnedLocally)
                {
                    int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 30f, 40f, Projectile.whoAmI);

                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                    succModProj.effectColor = Color.Gold;
                }
                SoundEngine.PlaySound(CustomSounds.ClockRing with { MaxInstances = 4, Volume = .2f, Pitch = -1f }, Projectile.position);
            }

            switch (AIState)
            {
                default:
                    Projectile.alpha -= 5;

                    Timer += 5;
                    if (Timer3++ >= 300)
                    {
                        SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(.2f), Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.ClockRing.WithVolumeScale(2f), Projectile.position);
                        SoundEngine.PlaySound(CustomSounds.SlowMo.WithVolumeScale(2f), Projectile.position);

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 800f);

                            Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = Color.Gold;

                            succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 120f, 1800f);

                            succModProj = (Scream)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = Color.Pink;
                        }

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 40;

                        foreach (Player allPlayer in Main.ActivePlayers)
                        {
                            if (allPlayer.dead)
                                continue;

                            SoundEngine.PlaySound(CustomSounds.TemporalGears, allPlayer.position);
                            allPlayer.AddBuff(BuffType<TimeFrozenDebuff>(), 300);
                        }
                        foreach (NPC allNPCs in Main.ActiveNPCs)
                        {
                            if (!allNPCs.friendly)
                                continue;

                            SoundEngine.PlaySound(CustomSounds.TemporalGears, allNPCs.position);
                            allNPCs.GetGlobalNPC<TimeStopNPC>().ResetRotation();
                            allNPCs.AddBuff(BuffType<TimeFrozenDebuff>(), 120 + 240);
                        }

                        glowOpacity = 1;

                        Timer3 = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustType<TimeDistortionDust>(), Scale: Projectile.scale * 10);
                    d.fadeIn = 10;

                    if (Timer3++ >= 120)
                    {
                        Timer3 = 0;
                        AIState = 2;
                    }
                    break;
                case 2:
                    if (Timer3++ >= 140)
                    {
                        Projectile.alpha += 5;
                        Projectile.velocity.Y -= 0.1f;
                        if (Projectile.alpha >= 255)
                            Projectile.Kill();
                    }
                    else
                    {
                        Timer -= 5;

                        d = Dust.NewDustPerfect(Projectile.Center, DustType<TimeDistortionDust>(), Scale: Projectile.scale * 10);
                        d.fadeIn = 10;
                    }
                    break;
            }

            Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);

            if (glowOpacity > 0)
                glowOpacity -= .01f;
        }

        Asset<Texture2D> handMinute;
        Asset<Texture2D> handHour;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            handMinute ??= Request<Texture2D>(Texture + "_Hand1");
            handHour ??= Request<Texture2D>(Texture + "_Hand2");

            int height = texture.Height() / 3;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width(), height);
            Vector2 origin = new(texture.Width() / 2f, height / 2f);

            Vector2 positionHand = Projectile.Center + new Vector2(0, -20) - Main.screenPosition;
            Vector2 originM = handMinute.Size() / 2;
            Vector2 originH = handHour.Size() / 2;

            Asset<Texture2D> clock = CommonTextures.magic_02;
            Asset<Texture2D> hand1 = CommonTextures.magic_hand1;
            Asset<Texture2D> hand2 = CommonTextures.magic_hand2;
            Vector2 origin2 = clock.Size() / 2;
            Main.EntitySpriteDraw(clock.Value, positionHand, null, Projectile.GetAlpha(new Color(241, 215, 108, 0)), 0, origin2, Projectile.scale * 2, 0, 0);
            origin2 = hand2.Size() / 2;
            Main.EntitySpriteDraw(hand2.Value, positionHand, null, Projectile.GetAlpha(new Color(241, 215, 108, 0)), Projectile.rotation * 12, origin2, Projectile.scale * 2, 0, 0);
            origin2 = hand1.Size() / 2;
            Main.EntitySpriteDraw(hand1.Value, positionHand, null, Projectile.GetAlpha(new Color(241, 215, 108, 0)), Projectile.rotation, origin2, Projectile.scale * 2, 0, 0);

            Main.EntitySpriteDraw(texture.Value, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), 0, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(handMinute.Value, positionHand, null, Projectile.GetAlpha(lightColor), Projectile.rotation * 12, originM, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(handHour.Value, positionHand, null, Projectile.GetAlpha(lightColor), Projectile.rotation, originH, Projectile.scale, 0, 0);
            if (glowOpacity > 0)
                Main.EntitySpriteDraw(texture.Value, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White with { A = 0 }) * glowOpacity, 0, origin, Projectile.scale, 0, 0);
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
        }
    }
}