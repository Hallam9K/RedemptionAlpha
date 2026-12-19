using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Neb;
using Redemption.Particles;
using Redemption.Textures;
using Redemption.UI;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Space
{
    public class KS3_Revival : ModNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 5;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 50;
            NPC.height = 100;
            NPC.damage = 0;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
            NPC.alpha = 255;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Slayer.Value : null;
        private static readonly SoundStyle voice = CustomSounds.RoboVoice2 with { Pitch = 0.1f, Volume = .6f };
        public readonly Vector2 modifier = new(0, 0);

        public override void AI()
        {
            NPC.DiscourageDespawn(60);
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            switch (TimerRand)
            {
                case 0:
                    if (AITimer == 0)
                    {
                        FadeEffect.ResetFade();
                        FadeEffect.StartFadeOut(0.02, selfDraw: true);
                    }
                    else
                    {
                        if (FadeEffect.CurrentFade <= 0.1)
                            FadeEffect.StartFadeIn(0.02, selfDraw: true);
                    }

                    AITimer += .01f;
                    if (AITimer > 1)
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.BallFire, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.ShootChange, NPC.position);
                        }
                        AITimer = 0;
                        TimerRand = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    Main.LocalPlayer.RedemptionScreen().customZoom = 2;
                    FadeEffect.StartFadeIn(0.02, selfDraw: true);
                    if (AITimer++ == 30 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Gas1, NPC.position);
                    if (AITimer == 180)
                        SoundEngine.PlaySound(CustomSounds.MechFootstep, NPC.position);
                    if (AITimer == 200)
                        SoundEngine.PlaySound(CustomSounds.MechFootstep.WithPitchOffset(0.2f), NPC.position);

                    if (AITimer > 240)
                    {
                        if (RedeBossDowned.downedNebuleus && RedeBossDowned.nebDeath < 7)
                            NPC.Shoot(NPC.Center + new Vector2(-800, -300), ProjectileType<Neb_KS3Revival_Cutscene>(), 0, Vector2.Zero);

                        player.Redemption().yesChoice = false;
                        player.Redemption().noChoice = false;

                        RedeQuest.slayerRep = 5;
                        RedeQuest.SyncData();

                        FadeEffect.ResetFade();
                        FadeEffect.StartFadeIn(0.02, selfDraw: true);

                        NPC.position.X += 32;
                        NPC.alpha = 0;
                        AITimer = 0;
                        TimerRand = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    Main.LocalPlayer.RedemptionScreen().customZoom = 2;

                    //RedeSystem.Silence = true;
                    if (AITimer++ == 120)
                    {
                        DialogueChain chain = new();
                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.1"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.2"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.3"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.4"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.5"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.6"), new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.7"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.8"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.9"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.10"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.11"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.12"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.13"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 10000)
                    {
                        YesNoUI.DisplayYesNoButtons(player, Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Yes"), Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.No"), new Vector2(0, 28), new Vector2(0, 28), .6f, .6f);

                        AITimer = 0;
                        TimerRand = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    Main.LocalPlayer.RedemptionScreen().customZoom = 2;
                    //RedeSystem.Silence = true;
                    if (player.Redemption().yesChoice)
                    {
                        yesSelected = true;
                        AITimer = 0;
                        TimerRand = 4;
                        NPC.netUpdate = true;
                    }
                    else if (player.Redemption().noChoice)
                    {
                        AITimer = 0;
                        TimerRand = 4;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    Main.LocalPlayer.RedemptionScreen().customZoom = 2;
                    //RedeSystem.Silence = true;
                    if (AITimer++ == 30)
                    {
                        DialogueChain chain = new();
                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.14"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null));
                        if (yesSelected)
                        {
                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.15Y"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.15Y2"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null));
                        }
                        else
                        {
                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.15N"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null));
                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.15N2"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null));
                        }
                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.16"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.17"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.18"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3.Revival.19"), new Color(170, 255, 255), Color.Black, voice, .05f, 2f, 0, false, null, Bubble, null, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 10000)
                    {
                        player.RedemptionScreen().Rumble(5, 5);
                        SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                        DustHelper.DrawDustImage(NPC.Center, 92, 0.2f, "Redemption/Effects/DustImages/WarpShape", 3, true, 0);
                        RedeDraw.SpawnExplosion(NPC.Center, Color.LightCyan, shakeAmount: 0, scale: 2, noDust: true);
                        for (int i = 0; i < 30; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Frost, 0f, 0f, 100, default, 3f);
                            Main.dust[dustIndex].velocity *= 6f;
                            Main.dust[dustIndex].noGravity = true;
                        }
                        NPC.active = false;
                    }
                    break;
            }
            if (RedeConfigClient.Instance.CameraLockDisable)
                return;
            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
            if (Main.netMode != NetmodeID.Server)
            {
                VignettePlayer vignettePlayer = player.GetModPlayer<VignettePlayer>();
                vignettePlayer.SetVignette(0f, 400, 1, Color.Black, NPC.Center);
            }
        }
        private bool look;
        private bool down;
        private bool yesSelected;
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    look = !look;
                    break;
                case "b":
                    NPC.LookAtEntity(Main.player[NPC.target], true);
                    look = !look;
                    break;
                case "d":
                    down = !down;
                    break;
                case "c":
                    EmoteBubble.NewBubble(EmoteID.EmotionAnger, new WorldUIAnchor(NPC), 200);
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 9999;
        }
        public override void FindFrame(int frameHeight)
        {
            if (down)
            {
                if (NPC.frameCounter++ >= 6)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 4 * frameHeight)
                        NPC.frame.Y = 4 * frameHeight;
                }
                return;
            }
            if (!look)
            {
                if (NPC.frameCounter++ >= 6)
                {
                    NPC.frameCounter = 0;
                    if (NPC.frame.Y < 2 * frameHeight)
                    {
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 2 * frameHeight)
                            NPC.frame.Y = 2 * frameHeight;
                    }
                    else
                    {
                        NPC.frame.Y -= frameHeight;
                        if (NPC.frame.Y < 2 * frameHeight)
                            NPC.frame.Y = 2 * frameHeight;
                    }
                }
                return;
            }
            if (NPC.frameCounter++ >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y -= frameHeight;
                if (NPC.frame.Y < 0)
                    NPC.frame.Y = 0;
            }
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(glow, NPC.Center + new Vector2(0, 2) - screenPos, NPC.frame, NPC.GetAlpha(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
        }
    }
    public class Neb_KS3Revival_Cutscene : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Neb/Nebuleus";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 84;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 100;
        }

        public override void AI()
        {
            Projectile.timeLeft = 120;
            Lighting.AddLight(Projectile.Center, .8f, .6f, 1);
            Projectile.rotation = 0;
            if (Projectile.velocity.X < 0)
                Projectile.spriteDirection = -1;
            else
                Projectile.spriteDirection = 1;

            switch (Projectile.ai[0])
            {
                default:
                    Projectile.position.Y += (float)Math.Sin(Projectile.localAI[0]++ / 70) / 2;
                    Projectile.position.X += (float)Math.Sin(Projectile.localAI[0]++ / 60) / 4;

                    if (++Projectile.frameCounter >= 10)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 3)
                        {
                            Projectile.frameCounter = 0;
                            Projectile.frame = 0;
                        }
                    }

                    if (NPC.AnyNPCs(NPCType<KS3_Revival>()))
                        break;

                    Projectile.ai[1]++;

                    int nearestPlayer = Projectile.GetNearestAlivePlayer();
                    if (Projectile.ai[1] >= 240 || (Projectile.ai[1] >= 60 && nearestPlayer >= 0 && Projectile.DistanceSQ(Main.player[nearestPlayer].Center) < 800 * 800))
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            for (int d = 0; d < 16; d++)
                                RedeParticleManager.CreateRainbowParticle(Projectile.Center, RedeHelper.Spread(6), Main.rand.NextFloat(1f, 1.4f), 1, Main.rand.Next(20, 40));

                            DustHelper.DrawParticleStar(Projectile.Center, Color.IndianRed, 5, 0.75f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                            DustHelper.DrawParticleStar(Projectile.Center, Color.Pink, 5, 1.5f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                            DustHelper.DrawParticleStar(Projectile.Center, Color.Purple, 5, 2.25f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                            DustHelper.DrawParticleStar(Projectile.Center, Color.Blue, 5, 3f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                        }
                        SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport1, Projectile.position);

                        Projectile.velocity = new Vector2(-10, -20) * 2;

                        Projectile.ai[0] = 1;
                        Projectile.ai[1] = 0;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    Projectile.frame = 4;
                    Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;

                    for (int i = 0; i < 2; i++)
                        RedeParticleManager.CreateRainbowParticle(Projectile.Center + Projectile.velocity, RedeHelper.Spread(3), Main.rand.NextFloat(.4f, .8f), 1, Main.rand.Next(20, 40));
                    for (int i = 0; i < 5; i++)
                    {
                        Dust dust = Main.dust[Dust.NewDust(Projectile.Center, 2, 2, DustType<GlowDust>(), Scale: 2)];
                        dust.noGravity = true;
                        dust.noLight = true;
                        Color dustColor = new(Main.DiscoR, Main.DiscoG, Main.DiscoB) { A = 0 };
                        dust.color = dustColor * .5f;
                    }

                    Projectile.alpha += 5;
                    if (Projectile.alpha >= 255)
                        Projectile.active = false;
                    break;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Asset<Texture2D> wings = Request<Texture2D>(Texture + "_Wings");
            Rectangle frame = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 drawOrigin = new(texture.Width() / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.HallowBossDye);
            for (int k = Projectile.oldPos.Length - 1; k >= 0; k -= 1)
            {
                float alpha = 1f - (k + 1) / (float)(Projectile.oldPos.Length + 2);
                Main.EntitySpriteDraw(texture.Value, Projectile.oldPos[k] + drawOrigin - new Vector2(Projectile.width, 0) - Main.screenPosition, frame, Main.DiscoColor * (0.5f * alpha) * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            Main.EntitySpriteDraw(wings.Value, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            int height = Nebuleus.armsAni.Value.Height / 4;
            int y = height * Projectile.frame;
            Main.EntitySpriteDraw(Nebuleus.armsAni.Value, Projectile.Center - Main.screenPosition, new Rectangle?(new Rectangle(0, y, Nebuleus.armsAni.Value.Width, height)), Projectile.GetAlpha(lightColor), Projectile.rotation, new Vector2(Nebuleus.armsAni.Value.Width / 2f, height / 2f), Projectile.scale, effects, 0f);
            return false;
        }
    }
}