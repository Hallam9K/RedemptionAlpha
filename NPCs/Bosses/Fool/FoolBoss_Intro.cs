using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.CrossMod;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Soulless;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_Intro : ModNPC
    {
        private static Asset<Texture2D> grabAni;
        private static Asset<Texture2D> lungeAni;
        private static Asset<Texture2D> swordAni;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            grabAni = Request<Texture2D>(Texture + "_SwordGrabbed");
            lungeAni = Request<Texture2D>(Texture + "_Suckerpunch");
            swordAni = Request<Texture2D>(Texture + "_SwordInStone");
        }
        public override void Unload()
        {
            grabAni = null;
            lungeAni = null;
            swordAni = null;
        }

        public ref float State => ref NPC.ai[0];
        public ref float AITimer => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 11;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = false;
            NPC.dontTakeDamage = true;
            NPC.width = 34;
            NPC.height = 58;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0;
            NPC.npcSlots = 0;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            NPC.ShowNameOnHover = false;
            NPC.behindTiles = true;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;
        private static readonly SoundStyle voice = CustomSounds.CuteVoice with { Pitch = -0.8f };
        Vector2 camPos = new(200, 0);
        float oldZoom;
        Vector2 swordPos;
        float swordRot;
        public override bool CheckActive() => false;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            Lighting.AddLight(NPC.Center, .5f, .5f, .5f);

            float vignetteRadiusInc = 0;

            switch (State)
            {
                default:
                    Player player2 = Main.LocalPlayer;
                    if ((RedeBossDowned.foolDeath >= 5 && !KingdomArea.foolRematchReady) || KingdomArea.foolP2RematchReady)
                    {
                        Rectangle activeZone2 = new((SoullessArea.Offset.X + 690) * 16, (SoullessArea.Offset.Y + 160) * 16, 90 * 16, 120 * 16);
                        if (player2.active && !player2.dead && player2.Hitbox.Intersects(activeZone2))
                        {
                            NPC.target = player2.whoAmI;
                            State = 6;
                            NPC.netUpdate = true;
                        }
                        break;
                    }
                    Rectangle activeZone = new((SoullessArea.Offset.X + 570) * 16, (SoullessArea.Offset.Y + 195) * 16, 97 * 16, 55 * 16);
                    if (player2.active && !player2.dead && player2.Hitbox.Intersects(activeZone))
                    {
                        if (RedeBossDowned.foolDeath > 0)
                        {
                            NPC.target = player2.whoAmI;
                            AITimer = 60;
                            State = 5;
                            NPC.netUpdate = true;
                            break;
                        }
                        swordPos = NPC.Center + new Vector2(43 + 18, 29);
                        NPC.target = player2.whoAmI;
                        FadeEffect.StartFadeOut(.02, true);
                        camPos = NPC.Center;
                        State = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (aniType < ARMS_LOWER)
                        RedeSystem.Silence = true;
                    if (AITimer++ >= 50)
                    {
                        if (AITimer < 120)
                            FadeEffect.StartFadeIn(.01, true);

                        if (AITimer > 110 && NPC.localAI[0] < 80)
                            NPC.localAI[0] += .1f;
                        NPC.localAI[1] = Utils.GetLerpValue(0f, 100f, NPC.localAI[0], true);

                        camPos.X = MathHelper.Lerp(NPC.Center.X + 20, RedeHelper.CenterPoint(NPC.Center, player.Center).X + 60, EaseFunction.EaseCubicOut.Ease(NPC.localAI[1]));

                        player.GetModPlayer<FoolCutscene_Player>().Active = true;
                        player.GetModPlayer<FoolCutscene_Player>().CutsceneType = 0;
                        player.RedemptionScreen().customZoom = 2f - (EaseFunction.EaseCubicInOut.Ease(NPC.localAI[1]) / 2);
                        ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                    }
                    if (RedeWorld.GetAlignment() >= 0)
                    {
                        if (AITimer == 280)
                            SwapAnimation(LOOK_PLAYER);
                        if (AITimer == 400)
                            SwapAnimation(LOOK_BACK);

                        if (AITimer == 500 && !Main.dedServ)
                        {
                            DialogueChain chain = new();
                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.1"), Color.White, Color.Gray, voice, .05f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.2"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.3"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.4"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.5"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.6"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.7"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.8"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.GoodIntro.9"), Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                    }
                    else
                    {
                        if (AITimer == 440 && !Main.dedServ)
                        {
                            DialogueChain chain = new();
                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.BadIntro.1"), Color.White, Color.Gray, voice, .05f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.BadIntro.2"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.BadIntro.3"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.BadIntro.4"), Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Fool.BadIntro.5"), Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                    }
                    if (AITimer >= 10000)
                    {
                        oldZoom = player.RedemptionScreen().customZoom;
                        SwapAnimation(HAND_RAISED);
                        State = 2;
                        AITimer = 0;
                        NPC.localAI[0] = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (NPC.localAI[0] < 100)
                        NPC.localAI[0] += 1f;
                    NPC.localAI[1] = Utils.GetLerpValue(0f, 100f, NPC.localAI[0], true);

                    camPos.X = MathHelper.Lerp(RedeHelper.CenterPoint(NPC.Center, player.Center).X + 60, NPC.Center.X + 20, EaseFunction.EaseCubicInOut.Ease(NPC.localAI[1]));

                    player.GetModPlayer<FoolCutscene_Player>().Active = true;
                    player.RedemptionScreen().customZoom = oldZoom + (EaseFunction.EaseCubicInOut.Ease(NPC.localAI[1]) / 2);
                    ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);

                    Vector2 handPos = NPC.Center + new Vector2(Main.rand.Next(9, 22), -Main.rand.Next(3, 12));
                    Vector2 swordGroundPos = NPC.Center + new Vector2(43 + Main.rand.Next(-15, 16), 62 - 33);
                    AITimer++;
                    if (AITimer is 35 or 90 or 150)
                    {
                        SoundEngine.PlaySound(SoundID.Item117, NPC.position);
                        for (int i = 0; i < 10; i++)
                        {
                            handPos = NPC.Center + new Vector2(Main.rand.Next(9, 22), -Main.rand.Next(3, 12));
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                            {
                                PositionInWorld = handPos,
                                MovementVector = Vector2.Zero
                            });
                        }
                    }
                    if ((AITimer >= 55 && AITimer < 60) || (AITimer >= 110 && AITimer < 115))
                        swordPos.Y -= 1;
                    if (AITimer is 55 or 110 or 170)
                    {
                        if (RedeBossDowned.foolDeath < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeBossDowned.foolDeath = 1;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        player.RedemptionScreen().ScreenShakeIntensity += 10;
                        SoundEngine.PlaySound(SoundID.Item62, NPC.position);
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
                        for (int i = 0; i < 30; i++)
                        {
                            swordGroundPos = NPC.Center + new Vector2(43 + 18 + Main.rand.Next(-15, 16), 62 - 38);
                            Dust dustIndex = Dust.NewDustPerfect(swordGroundPos, DustType<SlateRubbleDust>(), Scale: 1);
                            dustIndex.velocity.Y -= 2f;
                            dustIndex.noGravity = false;
                        }
                        for (int i = 0; i < 50; i++)
                        {
                            swordGroundPos = NPC.Center + new Vector2(43 + 18 + Main.rand.Next(-15, 16), 62 - 38);
                            Dust d = Dust.NewDustPerfect(swordGroundPos, DustType<SlateRubbleDust>());
                            d.fadeIn = 300;
                            d.velocity.Y -= Main.rand.Next(1, 4);
                        }

                        for (int i = 0; i < 10; i++)
                        {
                            swordGroundPos = NPC.Center + new Vector2(43 + 18 + Main.rand.Next(-15, 16), 62 - 33);
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                            {
                                PositionInWorld = swordGroundPos,
                                MovementVector = Vector2.Zero
                            });
                        }
                    }
                    if (AITimer >= 170)
                    {
                        NPC.localAI[2] = -20;
                        oldZoom = player.RedemptionScreen().customZoom;
                        NPC.localAI[0] = 0;
                        AITimer = 0;
                        State = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    if (NPC.localAI[2] < 0 && NPC.localAI[0] < 100)
                        NPC.localAI[0] += 1.4f;
                    else if (NPC.localAI[2] >= 0)
                        NPC.localAI[0] -= 2.2f;
                    NPC.localAI[1] = Utils.GetLerpValue(0f, 100f, NPC.localAI[0], true);

                    camPos.X = NPC.Center.X + 20 - NPC.localAI[2];
                    camPos.Y = MathHelper.Lerp(NPC.Center.Y, NPC.Center.Y - 360, EaseFunction.EaseCubicOut.Ease(NPC.localAI[1]));

                    vignetteRadiusInc = MathHelper.Lerp(0, 800, EaseFunction.EaseCubicOut.Ease(NPC.localAI[1]));

                    player.GetModPlayer<FoolCutscene_Player>().Active = true;
                    player.RedemptionScreen().customZoom = oldZoom;
                    ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);

                    if (NPC.localAI[2] <= -1)
                        NPC.localAI[2] *= .96f;
                    else
                        NPC.localAI[2] += .3f;
                    swordPos.X -= .1f;
                    swordPos.Y += NPC.localAI[2];
                    swordRot -= .07f;
                    if (AITimer++ % 60 == 0 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -1f }, swordPos);
                    if (AITimer == 35)
                    {
                        if (RedeBossDowned.foolDeath < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeBossDowned.foolDeath = 2;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        RedeDraw.SpawnExplosion(swordPos, Color.LightGreen, rot: MathHelper.PiOver2, scale: 2, noDust: true, tex: "Redemption/Textures/BigFlare");
                        RedeDraw.SpawnExplosion(swordPos, Color.LightGreen, rot: MathHelper.PiOver2, scale: 3, noDust: true, tex: "Redemption/Textures/SwordClash");

                        player.RedemptionScreen().ScreenShakeIntensity += 40;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = -0.7f }, NPC.position);
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);

                        for (int i = 0; i < 20; i++)
                        {
                            swordGroundPos = swordPos + new Vector2(Main.rand.Next(-15, 16), -70 + Main.rand.Next(-31, 75));
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TrueNightsEdge, new ParticleOrchestraSettings
                            {
                                PositionInWorld = swordGroundPos,
                                MovementVector = RedeHelper.Spread(8)
                            });
                        }
                        for (int i = 0; i < 60; i++)
                        {
                            swordGroundPos = swordPos + new Vector2(Main.rand.Next(-15, 16), -70 + Main.rand.Next(-31, 75));
                            Dust d = Dust.NewDustPerfect(swordGroundPos, DustType<SlateRubbleDust>(), Scale: 2);
                            d.fadeIn = 300;
                            d.velocity *= 2;
                        }
                        for (int i = 0; i < 30; i++)
                        {
                            swordGroundPos = swordPos + new Vector2(Main.rand.Next(-15, 16), -70 + Main.rand.Next(-31, 75));
                            Dust d = Dust.NewDustPerfect(swordGroundPos, DustType<SightDust>(), Scale: 2);
                            d.noGravity = true;
                            d.velocity *= 10;
                        }
                        pillarBreak = true;
                    }
                    if (AITimer >= 127)
                    {
                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Fool.Name", "", 120, true, Color.LightGreen, Color.LightGreen, Color.LightGreen, Color.LightGreen, "Forgotten Gold", "musicman");

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slice2 with { Volume = 2 }, NPC.position);

                        NPC.behindTiles = false;
                        NPC.frame.Y = 0;
                        SwapAnimation(SWORD_GRABBED, 1);
                        swordPos = Vector2.Zero;

                        oldZoom = player.RedemptionScreen().customZoom;
                        NPC.localAI[0] = 0;
                        AITimer = 0;
                        State = 4;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    if (NPC.localAI[0] < 100)
                        NPC.localAI[0] += 4f;
                    NPC.localAI[1] = Utils.GetLerpValue(0f, 100f, NPC.localAI[0], true);

                    camPos.X = NPC.Center.X + 20 - NPC.localAI[2];
                    camPos.Y = NPC.Center.Y;

                    player.RedemptionScreen().customZoom = MathHelper.Lerp(oldZoom, 1, EaseFunction.EaseCubicOut.Ease(NPC.localAI[1]));
                    if (AITimer++ >= 60)
                    {
                        if (RedeWorld.GetAlignment() < 0)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(LUNGE, 2);
                        }
                        AITimer = 0;
                        State = 5;
                        NPC.netUpdate = true;
                    }
                    else
                        ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                    break;
                case 5:
                    if (AITimer++ >= 60)
                    {
                        player.immuneTime = 0;
                        NPC.SetDefaults(NPCType<FoolBoss>());
                        NPC.position += new Vector2(-3, 6);
                    }
                    break;
                case 6:
                    NPC.SetDefaults(NPCType<FoolBoss_P2>());
                    NPC.position += new Vector2(-3, 6);
                    return;
            }
            if (State > 0)
            {
                if (RedeConfigClient.Instance.CameraLockDisable)
                    return;
                float zoomAmt = player.RedemptionScreen().customZoom;
                if (zoomAmt is 0 || Main.netMode == NetmodeID.Server)
                    return;
                VignettePlayer vignettePlayer = player.GetModPlayer<VignettePlayer>();
                vignettePlayer.SetVignette(0f, 500 + vignetteRadiusInc, zoomAmt - 1, Color.Black, NPC.Center);
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 9999;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    SwapAnimation(LOOK_PLAYER);
                    break;
                case "b":
                    SwapAnimation(LOOK_BACK);
                    break;
                case "c":
                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool1");

                    NPC.boss = true;

                    SwapAnimation(ARMS_LOWER);
                    break;
                case "d":
                    SwapAnimation(HAND_RAISED);
                    break;
            }
        }
        int aniType;
        int aniType2;
        const short IDLE = 0, LOOK_PLAYER = 1, LOOK_BACK = 2, ARMS_LOWER = 3, HAND_RAISED = 4, SWORD_GRABBED = 5, LUNGE = 6;
        private void SwapAnimation(int type = 0, int spriteType = 0)
        {
            NPC.frameCounter = 0;
            aniType = type;
            aniType2 = spriteType;
        }
        public override void FindFrame(int frameHeight)
        {
            switch (aniType)
            {
                case IDLE:
                    NPC.frameCounter = 0;
                    NPC.frame.Y = 0;
                    break;
                case LOOK_PLAYER:
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 4 * frameHeight)
                            NPC.frame.Y = 3 * frameHeight;
                    }
                    break;
                case LOOK_BACK:
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y -= frameHeight;
                        if (NPC.frame.Y < 0)
                            NPC.frame.Y = 0;
                    }
                    break;
                case ARMS_LOWER:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 8 * frameHeight)
                            NPC.frame.Y = 7 * frameHeight;
                    }
                    break;
                case HAND_RAISED:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 11 * frameHeight)
                            NPC.frame.Y = 10 * frameHeight;
                    }
                    break;
                case SWORD_GRABBED:
                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y >= 6)
                            NPC.frame.Y = 5;
                    }
                    break;
                case LUNGE:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y >= 4)
                            NPC.frame.Y = 3;
                    }
                    break;
            }
        }
        bool pillarBreak;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (RedeBossDowned.foolDeath >= 7)
                drawColor = RedeColor.NebColour.WithAlpha(0f);

            Texture2D texture = TextureAssets.Npc[Type].Value;
            Vector2 drawCenter = NPC.Center + new Vector2(0, 2);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            switch (aniType2)
            {
                default:
                    spriteBatch.Draw(texture, drawCenter - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                    break;
                case 1:
                    Rectangle rect = grabAni.Frame(1, 6, 0, NPC.frame.Y);
                    spriteBatch.Draw(grabAni.Value, drawCenter - new Vector2(0, 23) - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(rect.Width, rect.Height) / 2, NPC.scale, effects, 0f);
                    break;
                case 2:
                    rect = lungeAni.Frame(1, 4, 0, NPC.frame.Y);
                    spriteBatch.Draw(lungeAni.Value, drawCenter + new Vector2(0, 1) - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(rect.Width, rect.Height) / 2, NPC.scale, effects, 0f);
                    break;
            }
            if (RedeBossDowned.foolDeath == 0)
                return false;
            Rectangle swordRect = swordAni.Frame(1, 2, 0, pillarBreak ? 1 : 0);
            Color swordColor = Lighting.GetColor((int)(swordPos.X / 16), (int)((swordPos.Y - 46) / 16));
            spriteBatch.Draw(swordAni.Value, swordPos - screenPos, swordRect, swordColor, swordRot, new Vector2(swordRect.Width / 2, (swordRect.Height / 2) - 33), 1, 0, 0f);
            return false;
        }
    }
    public class FoolCutscene_Player : ModPlayer
    {
        public bool Active;
        public int CutsceneType;
        public override void UpdateEquips()
        {
            if (!Active)
                return;
            Vector2 pos;
            switch (CutsceneType)
            {
                default:
                    pos = new((SoullessArea.Offset.X + 592) * 16, (SoullessArea.Offset.Y + 241) * 16 + 6);
                    Player.direction = 1;
                    break;
                case 1:
                    pos = new((SoullessArea.Offset.X + 718) * 16, (SoullessArea.Offset.Y + 263) * 16 + 6);
                    Player.direction = -1;
                    break;
            }

            Player.wingTimeMax = 0;
            Player.wingTime = 0;
            Player.wings = 0;
            Player.wingsLogic = 0;
            Player.noFallDmg = true;
            Player.noBuilding = true;

            Player.controlJump = false;
            Player.controlDown = false;
            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlUp = false;
            Player.controlUseItem = false;
            Player.controlUseTile = false;
            Player.controlThrow = false;
            Player.controlMount = false;
            Player.controlHook = false;
            Player.RemoveAllGrapplingHooks();
            Player.gravDir = 1f;
            for (int i = 0; i < 4; i++)
                Player.doubleTapCardinalTimer[i] = 0;

            Player.velocity *= 0;
            Player.position = Player.oldPosition;
            Player.sandStorm = false;
            Player.blockExtraJumps = true;
            if (Player.mount.Active)
                Player.mount.Dismount(Player);

            Player.position = pos;
            Active = false;
        }
    }
}