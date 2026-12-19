using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Achievements;
using Redemption.Backgrounds.Skies;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Particles;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer.HK
{
    public class OS_HolyKnight : ModRedeNPC
    {
        private static int impactFrameTime;
        private const int impact_frame_length = 35;

        public override void Load()
        {
            base.Load();

            On_Main.DrawInfernoRings += DrawOverlay;
        }

        private static void DrawOverlay(On_Main.orig_DrawInfernoRings orig, Main self)
        {
            orig(self);

            if (!NPC.AnyNPCs(NPCType<OS_HolyKnight>()))
            {
                impactFrameTime = 0;
                return;
            }

            var npcIndex = -1;
            foreach (var n in Main.ActiveNPCs)
                if (n.type == NPCType<OS_HolyKnight>())
                {
                    npcIndex = n.whoAmI;
                    break;
                }

            if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
                return;

            var npc = Main.npc[npcIndex];
            var os = Main.npc[(int)npc.ai[0]];

            /*if (Main.mouseRight)
            {
                impactFrameTime = 0;
                (SkyManager.Instance["MoR:OSSky"] as OSSky).HasSliced = false;
                (SkyManager.Instance["MoR:OSSky"] as OSSky).SliceProgress = 0f;
                (SkyManager.Instance["MoR:OSSky"] as OSSky).SliceTime = 0;
                npc.ai[1] = 0;
                npc.ai[2] = 1;
            }

            if (Main.mouseLeft)
            {
                npc.ai[1] = 0;
                os.ai[2] = 3;
                os.localAI[2] = 0;
                os.localAI[1] = 0;
                os.rotation = 0;
            }*/

            const float flash_time = 35f;
            if (npc.ai[2] is > 1 and < 2.5f && npc.ai[1] < flash_time)
            {
                var flashColor = Color.LightGoldenrodYellow with { A = 0 } * MathF.Pow(1f - npc.ai[1] / flash_time, 3);
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), flashColor);
            }

            DrawFadeOut(npc, os);

            if (impactFrameTime <= 1)
                return;

            DrawImpactFrame();
        }

        private static void DrawImpactFrame()
        {
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black);

            if (impactFrameTime <= 2)
                return;

            var startPosition = new Vector2(-20, Main.screenHeight / 2.4f);
            var endPosition = new Vector2(Main.screenWidth + 20, Main.screenHeight / 2.4f + 58 * 1.8f);
            var rotation = (endPosition - startPosition).ToRotation();

            var vertices = new List<VertexPositionColorTexture>();

            var progress = MathHelper.SmoothStep(0, 1, MathF.Pow(impactFrameTime / (float)impact_frame_length, 3));
            for (var i = 0f; i < 1f; i += 0.025f)
            {
                var position = Vector2.Lerp(startPosition, endPosition, i);
                var offset = 60;
                var texCoord = i - Main.GlobalTimeWrappedHourly * 8f;
                var color = Color.Lerp(Color.PaleGoldenrod, Color.White, MathF.Sin(progress * MathF.PI)) * MathF.Sin(i * MathF.PI);
                if (progress < 0.5f)
                    color *= 1f - i * 2 + progress * 4;
                else
                    color *= MathHelper.SmoothStep(1, i, (progress - 0.5f) * 2) - (progress - 0.5f) * 2;
                vertices.Add(new VertexPositionColorTexture(new Vector3(position + new Vector2(offset, 0).RotatedBy(rotation + MathHelper.PiOver2), 0), color, new Vector2(texCoord, 0)));
                vertices.Add(new VertexPositionColorTexture(new Vector3(position + new Vector2(offset, 0).RotatedBy(rotation - MathHelper.PiOver2), 0), color, new Vector2(texCoord, 1)));
            }

            var state = Main.spriteBatch.SaveState();
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.PointWrap, DepthStencilState.Default, RasterizerState.CullNone, null, state.Matrix);
            if (vertices.Count >= 3)
            {
                var texture = Request<Texture2D>("Redemption/Textures/Trails/Trail_6").Value;
                Main.graphics.GraphicsDevice.Textures[0] = texture;
                Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertices.ToArray(), 0, vertices.Count - 2);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(state);
        }

        private static void DrawFadeOut(NPC npc, NPC os)
        {
            const float fade_out_time = 35f;
            const float fade_out_time2 = 420f;
            const float fade_out_start = 290f;
            const float fade_out_black = 290f + 60 * 2.5f;
            var corePosition = os.Center - Main.screenPosition + new Vector2(0.04f, -0.035f) * MathHelper.Clamp(npc.ai[1], 0, fade_out_black);
            var coreOpacity = os.ai[2] is > 2 and < 3.5f ? 1 : 1f - os.localAI[2];

            bool drawStuff = ((npc.ai[2] is > 1 and < 2.5f) || npc.ai[2] == 3) && npc.ai[1] > fade_out_start;
            if (drawStuff)
            {
                var flashColor = Color.White with { A = 0 };

                if (npc.ai[2] == 3)
                {
                    if (npc.ai[1] > 1800 && npc.ai[1] <= 1800 + fade_out_time2)
                    {
                        flashColor = Color.Lerp(Color.Black, Color.Black * 0f, (npc.ai[1] - 1800) / fade_out_time2);
                        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), flashColor);
                    }
                    else if (npc.ai[1] <= 1800)
                        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.Black);

                    return;
                }

                if (npc.ai[1] > fade_out_black)
                    flashColor = Color.Lerp(Color.White, Color.Black, (npc.ai[1] - fade_out_black) / fade_out_time);

                var opacity = MathHelper.Clamp(MathF.Pow((npc.ai[1] - fade_out_start) / fade_out_time, 2), 0, 1);

                if (os.ai[2] is > 4 and < 5.5f)
                    opacity *= MathHelper.SmoothStep(1f, 0, MathHelper.Clamp(os.localAI[1] / 50f, 0, 1));

                flashColor *= opacity;

                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), flashColor);

                os.ModNPC?.PreDraw(Main.spriteBatch, Main.screenPosition, Color.Lerp(new Color(Lighting.GetSubLight(os.Center)), Color.Black, opacity));

                if (npc.ai[1] > fade_out_black)
                    Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), flashColor * ((npc.ai[1] - fade_out_black) / fade_out_time));
            }

            if (npc.ai[2] is > 1 and < 2.5f && os.ai[2] is > 2 and < 4.5f)
            {
                var core = Request<Texture2D>("Redemption/Gores/Boss/Proto4Gore2").Value;
                Main.spriteBatch.Draw(core, corePosition, null, Color.White * coreOpacity, os.rotation + .3f, core.Size() / 2f, 1, SpriteEffects.None, 0);
            }

            if (drawStuff)
            {
                var opacity = MathHelper.Clamp(MathF.Pow((npc.ai[1] - fade_out_start) / fade_out_time, 2), 0, 1);

                if (os.ai[2] is > 4 and < 5.5f)
                    opacity *= MathHelper.SmoothStep(1f, 0, MathHelper.Clamp(os.localAI[1] / 50f, 0, 1));

                if (os.ai[2] is > 2 and < 4.5f)
                {
                    var flare = Request<Texture2D>("Redemption/Textures/WhiteEyeFlare").Value;
                    Main.spriteBatch.Draw(flare, corePosition, null, Color.Black * 0.9f * opacity, 0, flare.Size() / 2f, .6f * opacity, SpriteEffects.None, 0);
                    var savedState = Main.spriteBatch.SaveState();
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, savedState.DepthStencilState, savedState.RasterizerState, null, savedState.Matrix);
                    Main.spriteBatch.Draw(flare, corePosition, null, new Color(144, 255, 219) * opacity * Main.rand.NextFloat(0.9f, 1.1f) * coreOpacity, 0, flare.Size() / 2f, 0.9f * Main.rand.NextFloat(0.9f, 1.1f) * opacity, SpriteEffects.None, 0);
                    Main.spriteBatch.Draw(flare, corePosition, null, Color.White * 0.5f * opacity * Main.rand.NextFloat(0.9f, 1f) * coreOpacity, 0, flare.Size() / 2f, 0.9f * opacity, SpriteEffects.None, 0);
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(savedState);
                }
            }
        }

        public static int BodyType() => NPCType<OS>();

        public int AITimer
        {
            get => (int)NPC.ai[1];
            set => NPC.ai[1] = value;
        }

        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 2;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 5000000;
            NPC.damage = 0;
            NPC.defense = 2000;
            NPC.knockBackResist = 0f;
            NPC.width = 156;
            NPC.height = 180;
            NPC.value = 0;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
            impactFrameTime = 0;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            robeChain = new HolyKnightLoinclothPhys();

            NPC.Redemption().BlockFastForwardDialogue = true;
        }
        protected static IPhysChain robeChain;
        private static readonly SoundStyle voice = CustomSounds.HKVoice;
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_HK.Value : null;
        public Vector2 modifier = new(0, -80);

        bool headTurn;
        bool armMove;
        bool swordFall;
        int headTurnTimer;

        public override bool CheckActive() => false;
        public override void AI()
        {
            foreach (Projectile star in Main.ActiveProjectiles)
            {
                if (star.type is ProjectileID.FallingStar or ProjectileID.FallingStarSpawner)
                    star.active = false;
            }
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.friendly && !npc.boss && (npc.ModNPC is not OS and not OS_HolyKnight) && npc.CanBeChasedBy())
                    npc.active = false;
            }
            Main.LocalPlayer.RedemptionPlayerBuff().HidePlayerStunVisual = true;
            Main.LocalPlayer.Redemption().noEnemySpawns = true;

            Lighting.AddLight(NPC.Center, 1f, 1f, 1f);

            NPC host = Main.npc[(int)NPC.ai[0]];
            if (!host.active || host.type != BodyType() || host.ai[0] != (int)OS.ActionState.Defeat)
            {
                if (TimerRand < 3)
                {
                    NPC.active = false;
                    return;
                }
            }

            NPC.direction = 1;
            NPC.spriteDirection = NPC.direction;

            Main.thunderDelay = 600;

            switch (TimerRand)
            {
                default:
                    Vector2 startPos = host.Center + RedeHelper.PolarVector(-8000, 0.2f);
                    Vector2 midPos = host.Center + RedeHelper.PolarVector(-600, 0.2f);
                    Vector2 endPos = host.Center + RedeHelper.PolarVector(-200, 0.2f);

                    if (AITimer++ <= 10)
                    {
                        NPC.rotation = NPC.DirectionTo(host.Center).ToRotation();
                        NPC.Center = Vector2.Lerp(startPos, midPos, AITimer / 10f);
                    }
                    else
                    {
                        if (AITimer <= 120)
                        {
                            NPC.Center = Vector2.Lerp(midPos, endPos, EaseFunction.EaseCircularOut.Ease((AITimer - 10) / 120f));
                            NPC.rotation = MathHelper.Lerp(NPC.DirectionTo(host.Center).ToRotation(), 0, EaseFunction.EaseCircularOut.Ease((AITimer - 10) / 120f));
                        }
                    }

                    if (AITimer >= 120)
                    {
                        SoundEngine.PlaySound(CustomSounds.Slice2.WithPitchOffset(-.8f).WithVolumeScale(2f));

                        TimerRand = 1;
                        AITimer = 0;
                        impactFrameTime = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    Main.LocalPlayer.invis = true;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
                    AITimer++;
                    if (impactFrameTime < 2)
                        impactFrameTime = 2;
                    else if (AITimer >= 30 && impactFrameTime < impact_frame_length)
                    {
                        impactFrameTime++;
                    }
                    if (AITimer >= impact_frame_length + 80)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                        (SkyManager.Instance["MoR:OSSky"] as OSSky).HasSliced = true;

                        NPC.Center = host.Center + new Vector2(300, 60);

                        SoundEngine.PlaySound(CustomSounds.HKSlash);
                        impactFrameTime = 0;
                        TimerRand = 2;
                        AITimer = 0;

                        NPC.velocity = new Vector2(300, 60) / 10f;

                        host.ai[2] = 3;
                        host.localAI[1] = 0;
                        host.rotation = 0;
                        host.localAI[2] = 0;
                        host.netUpdate = true;
                    }
                    break;
                case 2:
                    Main.LocalPlayer.invis = true;

                    AITimer++;
                    NPC.velocity *= 0.9f;

                    if (host.ai[2] >= 4 && host.ai[3] >= 10)
                    {
                        TimerRand = 3;
                        AITimer = (int)(290f + 60 * 2.5f);
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    AITimer++;
                    NPC.boss = true;

                    NPC.Center = Main.LocalPlayer.Center + new Vector2(400, -200 + ((float)Math.Sin(NPC.localAI[0]++ / 50) * 2));

                    if (AITimer >= 1800 + 460)
                    {
                        if (!Main.dedServ)
                        {
                            if (RedeWorld.GetAlignment() < 0)
                            {
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/KnightfallBad");
                                Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/KnightfallBad")] = 1f;
                            }
                            else
                            {
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Knightfall");
                                Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Knightfall")] = 1f;
                            }
                            Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence")] = 0f;
                        }


                        string line0 = Mod.GetLocalization("Cutscene.OS.HK.0").Value;
                        string line1 = Mod.GetLocalization("Cutscene.OS.HK.1").Value;
                        string line2 = Mod.GetLocalization("Cutscene.OS.HK.2").Value;
                        string line3 = Mod.GetLocalization("Cutscene.OS.HK.3").Value;
                        string line4 = Mod.GetLocalization("Cutscene.OS.HK.4").Value;
                        string line5 = Mod.GetLocalization("Cutscene.OS.HK.5").Value;
                        string line6 = Mod.GetLocalization("Cutscene.OS.HK.6").Value;
                        string line7 = Mod.GetLocalization("Cutscene.OS.HK.7").Value;
                        string line8 = Mod.GetLocalization("Cutscene.OS.HK.8").Value;
                        string line9 = Mod.GetLocalization("Cutscene.OS.HK.9").Value;
                        string line10 = Mod.GetLocalization("Cutscene.OS.HK.10").Value;
                        string line11 = Mod.GetLocalization("Cutscene.OS.HK.11").Value;
                        string line12A = RedeWorld.GetAlignment() >= 0 ? Mod.GetLocalization("Cutscene.OS.HK.12G").Value : Mod.GetLocalization("Cutscene.OS.HK.12B").Value;
                        string line12 = Mod.GetLocalization("Cutscene.OS.HK.12").WithFormatArgs(line12A).Value;
                        string line13 = Mod.GetLocalization("Cutscene.OS.HK.13").Value;
                        string line14 = Mod.GetLocalization("Cutscene.OS.HK.14").Value;
                        string line15 = Mod.GetLocalization("Cutscene.OS.HK.15").Value;
                        string line16 = Mod.GetLocalization("Cutscene.OS.HK.16").Value;

                        SoundStyle v = voice.WithPitchOffset(-0.1f);
                        if (RedeWorld.GetAlignment() < 0)
                            v = voice.WithPitchOffset(-0.2f);

                        DialogueChain chain = new();
                        chain.Add(new(NPC, line0, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line1, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, true, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line2, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line3, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line4, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line5, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, true, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line6, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line7, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line8, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line9, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line10, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line11, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line12, Color.Gold, Color.DarkRed, v, RedeWorld.GetAlignment() >= 0 ? .04f : .08f, 2f, 1f, true, null, Bubble, modifier: modifier))
                             .Add(new(NPC, line13, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier));
                        if (RedeWorld.GetAlignment() >= 0)
                            chain.Add(new(NPC, line14, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier));
                        else
                        {
                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.OS.HK.14B").Value, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier));
                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.OS.HK.14B2").Value, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier));
                            chain.Add(new(NPC, "...", Color.Gold, Color.DarkRed, v, .04f, 1f, 1f, false, null, Bubble, modifier: modifier));
                        }
                        chain.Add(new(NPC, line15, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, false, null, Bubble, modifier: modifier))
                                 .Add(new(NPC, line16, Color.Gold, Color.DarkRed, v, .04f, 2f, 1f, true, null, Bubble, modifier: modifier, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);


                        TimerRand = 4;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    else
                    {
                        if (AITimer >= 1200 && !Main.dedServ)
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                    }

                    Main.LocalPlayer.RedemptionScreen().customZoom = 1.2f;

                    Main.LocalPlayer.AddBuff(BuffType<StunnedDebuff>(), 300);

                    //CamPos = NPC.Center;
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, Main.LocalPlayer.Center + new Vector2(200, -100), ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                    break;
                case 4:
                    if (Main.IsItRaining && Main.netMode != NetmodeID.MultiplayerClient)
                        Main.StopRain();

                    if (Main.eclipse)
                        Main.eclipse = false;

                    NPC.Center = Main.LocalPlayer.Center + new Vector2(400, -200 + ((float)Math.Sin(NPC.localAI[0]++ / 50) * 2));

                    Main.LocalPlayer.AddBuff(BuffType<StunnedDebuff>(), 10);

                    if (headTurn)
                        headTurnTimer++;
                    else
                        headTurnTimer--;

                    headTurnTimer = (int)MathHelper.Clamp(headTurnTimer, 0, 600);

                    Vector2 CamPos = Main.LocalPlayer.Center + Vector2.Lerp(new Vector2(200, -100), new Vector2(400, -200), EaseFunction.EaseQuadInOut.Ease(headTurnTimer / 600f));
                    float zoom = MathHelper.Lerp(1.2f, 1.8f, EaseFunction.EaseQuadInOut.Ease(headTurnTimer / 600f));

                    Main.LocalPlayer.RedemptionScreen().customZoom = zoom;

                    if (AITimer++ >= 50000)
                    {
                        CamPos = Main.LocalPlayer.Center + Vector2.Lerp(new Vector2(200, -100), new Vector2(200, -600), EaseFunction.EaseQuadIn.Ease((AITimer - 50000) / 400f));

                        if (AITimer >= 50000 + 120)
                        {
                            if (!FadeEffect.IsFading)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeOut(.004, selfDraw: true, false, Color.Black);
                            }
                            else if (AITimer >= 50000 + 120 + 300)
                                FadeEffect.StartFadeIn(.004, selfDraw: true, false, Color.Black);
                        }

                        if (AITimer >= 50000 + 120 + 300 + 120)
                        {
                            Main.LocalPlayer.ClearBuff(BuffType<StunnedDebuff>());
                            NPC.alpha = 255;
                            TimerRand = 5;
                            AITimer = 0;
                        }
                    }

                    if (AITimer < 50000 + 120 + 300)
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, CamPos, ScreenPlayer.CutscenePriority.Max, 8000, 8000, 0);

                    break;
                case 5:
                    NPC.Center = Main.LocalPlayer.Center;
                    if (AITimer++ >= 3600)
                    {
                        if (Main.netMode != NetmodeID.Server)
                            GetInstance<OSKilled>().SlicedMountainCondition.Complete();

                        NPC.boss = false;
                        NPC.active = false;
                    }
                    break;
            }

            if (TimerRand == 0 && AITimer >= 10 && AITimer % 10 != 0)
                return;

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = NPC.Center;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    if (RedeWorld.GetAlignment() < 0)
                        headTurn = !headTurn;
                    break;
                case "b":
                    armMove = !armMove;
                    if (RedeWorld.GetAlignment() < 0 && !Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                    break;
                case "c":
                    if (RedeWorld.GetAlignment() >= 0)
                    {
                        swordFall = !swordFall;

                        Shoot(NPC.Center - new Vector2(90, 54), ProjectileType<OS_HolyKnight_Sword>(), 0, Vector2.Zero);
                    }
                    break;
            }
        }

        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 50000;
        }

        int headCounter;
        int armCounter;
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = robeChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = RedeHelper.OffsetWithRotation(NPC.rotation, -20 * NPC.spriteDirection, 6);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;

            switch (TimerRand)
            {
                default:
                    NPC.frame.Y = 0;
                    break;
                case 1:
                case 2:
                    NPC.frame.Y = frameHeight;
                    break;
                case 3 or 4:
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 5)
                            NPC.frame.Y = 0;

                        if (!armMove && !swordFall)
                        {
                            NPC.frame.X++;
                            if (NPC.frame.X > 5)
                                NPC.frame.X = 0;
                        }
                    }

                    if (++headCounter >= 10)
                    {
                        if (headTurn)
                        {
                            headCounter = 0;
                            HeadFrame++;
                            if (HeadFrame > 3)
                                HeadFrame = 3;
                        }
                        else
                        {
                            headCounter = 0;
                            HeadFrame--;
                            if (HeadFrame < 0)
                                HeadFrame = 0;
                        }
                    }
                    if (swordFall)
                    {
                        if (NPC.frame.X < 14)
                            NPC.frame.X = 14;

                        if (++armCounter >= 8)
                        {
                            armCounter = 0;
                            NPC.frame.X++;
                            if (NPC.frame.X > 19)
                                NPC.frame.X = 19;
                        }
                        return;
                    }
                    if (armMove)
                    {
                        if (NPC.frame.X < 6)
                            NPC.frame.X = 6;

                        if (++armCounter >= 8)
                        {
                            armCounter = 0;
                            NPC.frame.X++;
                            if (NPC.frame.X > 13)
                                NPC.frame.X = 13;
                        }
                    }
                    break;
            }
        }

        public Vector2[] oldPos = new Vector2[8];

        int HeadFrame;

        Asset<Texture2D> standingTex;
        Asset<Texture2D> standingArmTex;
        Asset<Texture2D> standingArm2Tex;
        Asset<Texture2D> standingHeadTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            standingTex ??= Request<Texture2D>(Texture + "_Standing");
            standingArmTex ??= Request<Texture2D>(Texture + "_Standing_Arm");
            standingArm2Tex ??= Request<Texture2D>(Texture + "_Standing_Arm2");
            standingHeadTex ??= Request<Texture2D>(Texture + "_Standing_Head");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 flarePos = NPC.Center - new Vector2(-22 * NPC.spriteDirection, 51);
            Vector2 origin = NPC.frame.Size() / 2 + new Vector2(92 * NPC.spriteDirection, 56);

            if (TimerRand >= 3)
            {
                flarePos = NPC.Center - new Vector2(-4 * NPC.spriteDirection, 98);

                spriteBatch.Draw(CommonTextures.BigFlare.Value, flarePos - screenPos, null, NPC.GetAlpha(Color.LightGoldenrodYellow.WithAlpha(0)) * Main.rand.NextFloat(.95f, 1.05f), 0, CommonTextures.BigFlare.Size() / 2, 1, effects, 0f);
                spriteBatch.Draw(CommonTextures.BigFlare.Value, flarePos - screenPos, null, NPC.GetAlpha(Color.LightGoldenrodYellow.WithAlpha(0)) * Main.rand.NextFloat(.95f, 1.05f), MathHelper.PiOver2, CommonTextures.BigFlare.Size() / 2, 1, effects, 0f);

                Rectangle rect = standingArmTex.Frame(1, 20, 0, NPC.frame.X);
                origin = rect.Size() / 2 + (new Vector2(30 * NPC.spriteDirection, 71) / 2f);

                spriteBatch.Draw(standingArmTex.Value, NPC.Center - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale * 2, effects, 0f);

                NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, Color.White);

                rect = standingHeadTex.Frame(1, 4, 0, HeadFrame);
                origin = rect.Size() / 2 + new Vector2(-4 * NPC.spriteDirection, 108);

                spriteBatch.Draw(standingHeadTex.Value, NPC.Center - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);

                rect = standingTex.Frame(1, 6, 0, NPC.frame.Y);
                origin = rect.Size() / 2;

                spriteBatch.Draw(standingTex.Value, NPC.Center - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);

                return false;
            }

            spriteBatch.Draw(CommonTextures.BigFlare.Value, flarePos - screenPos, null, NPC.GetAlpha(Color.LightGoldenrodYellow.WithAlpha(0)), 0, CommonTextures.BigFlare.Size() / 2, 1, effects, 0f);
            spriteBatch.Draw(CommonTextures.BigFlare.Value, flarePos - screenPos, null, NPC.GetAlpha(Color.LightGoldenrodYellow.WithAlpha(0)), MathHelper.PiOver2, CommonTextures.BigFlare.Size() / 2, 1, effects, 0f);

            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;

            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            for (var i = 0; i < oldPos.Length; i++)
            {
                var color = NPC.GetAlpha(Color.White * ((oldPos.Length - i) / (float)oldPos.Length));
                spriteBatch.Draw(texture.Value, oldPos[i] - screenPos, NPC.frame, color * .5f, NPC.rotation, origin, NPC.scale, effects, 0f);
            }

            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
            return false;
        }
    }
    internal class HolyKnightLoinclothPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Bosses/OmegaSlayer/HK/OS_HolyKnight_Loincloth").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 10;
        public int MaxFrames => 1;
        public int FrameCounterMax => 0;
        public bool Glow => false;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(4, 5);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                _ => new Vector2(-4, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                0 => 8,
                _ => 8,
            };
        }

        public Rectangle GetSourceRect(Texture2D texture, int index)
        {
            return texture.Frame(NumberOfSegments, 1, NumberOfSegments - 1 - index, 0);
        }

        public Vector2 Force(Player player, int index, int dir, float gravDir, float time, NPC npc = null, Projectile proj = null)
        {
            Vector2 force = new(
                -dir * 0.5f,
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index)) // Apply scaling gravity that weakens at the tip of the chain
                );

            if (!Main.gameMenu)
            {
                float windPower = 2f * (Main.WindForVisuals * 2);

                if (npc != null)
                {
                    Vector2 force2 = RedeHelper.OffsetWithRotation(npc.rotation, windPower, MathF.Sin(time * 2f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir);
                    // Wave in the wind
                    force.X = force2.X;
                    force -= npc.velocity / 3;
                    force.Y += force2.Y;
                }
            }
            return force;
        }
    }
}