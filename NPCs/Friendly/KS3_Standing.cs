using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly
{
    public class KS3_Standing : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Space/KS3_Revival";

        public ref float CutsceneState => ref NPC.ai[1];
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
            NPC.width = 30;
            NPC.height = 100;
            NPC.damage = 0;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.dontTakeDamage = true;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Slayer.Value : null;
        private static readonly SoundStyle voice = CustomSounds.RoboVoice2 with { Pitch = 0.1f, Volume = .6f };
        public readonly Vector2 modifier = new(0, 0);
        readonly DialogueChain chain = new();

        public override bool CheckActive() => false;
        public override void AI()
        {
            NPC.direction = 1;
            NPC.spriteDirection = NPC.direction;
            if (RedeBossDowned.slayerDeath > 0 || RedeBossDowned.downedOmega3 || RedeBossDowned.downedNebuleus || RedeBossDowned.GoldenGateway || NPC.AnyNPCs(NPCType<KS3>()))
                NPC.active = false;

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (TimerRand == 0)
            {
                if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1000 * 1000)
                    Main.LocalPlayer.RedemptionScreen().Rumble(5, 5);
                SoundEngine.PlaySound(SoundID.Item74, NPC.position);
                DustHelper.DrawDustImage(NPC.Center, 92, 0.2f, "Redemption/Effects/DustImages/WarpShape", 3, true, 0);
                RedeDraw.SpawnExplosion(NPC.Center, Color.LightCyan, shakeAmount: 0, scale: 2, noDust: true);
                for (int i = 0; i < 30; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Frost, 0f, 0f, 100, default, 3f);
                    Main.dust[dustIndex].velocity *= 6f;
                    Main.dust[dustIndex].noGravity = true;
                }
                TimerRand = 1;
            }

            switch (CutsceneState)
            {
                case 1:
                    string s1 = Mod.GetLocalization("Cutscene.KS3.Standing.0").Value;
                    string s2 = Mod.GetLocalization("Cutscene.KS3.Standing.1").Value;
                    string s3 = Mod.GetLocalization("Cutscene.KS3.Standing.2").Value;
                    string s4 = Mod.GetLocalization("Cutscene.KS3.Standing.3").Value;
                    string s5 = Mod.GetLocalization("Cutscene.KS3.Standing.4").Value;
                    string s6 = Mod.GetLocalization("Cutscene.KS3.Standing.5").Value;
                    string s7 = Mod.GetLocalization("Cutscene.KS3.Standing.6").Value;
                    string s8 = Mod.GetLocalization("Cutscene.KS3.Standing.7").Value;
                    string s9 = Mod.GetLocalization("Cutscene.KS3.Standing.8").Value;
                    string s10 = Mod.GetLocalization("Cutscene.KS3.Standing.9").Value;
                    string s11 = Mod.GetLocalization("Cutscene.KS3.Standing.10").Value;
                    string s12 = Mod.GetLocalization("Cutscene.KS3.Standing.11").Value;

                    chain.Add(new(NPC, s1, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s2, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s3, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s4, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble));
                    if (RedeBossDowned.downedKeeper)
                    {
                        chain.Add(new(NPC, s5, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s6, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble));
                    }
                    chain.Add(new(NPC, s7, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s8, new Color(170, 255, 255), Color.Black, voice, .035f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s9, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s10, new Color(170, 255, 255), Color.Black, voice, .04f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s11, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s12, new Color(170, 255, 255), Color.Black, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);

                    CutsceneState = 2;
                    NPC.netUpdate = true;
                    break;

                case 2:
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Medium);

                    int nearestPlayer = NPC.GetNearestAlivePlayer();
                    if (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000)
                    {
                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();
						//UISystem.SetInactive<ChatUI>();
						AITimer = 0;
                        CutsceneState = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeWorld.slayerFirstSpoken = true;
                        RedeWorld.SyncData();
                    }

                    if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1000 * 1000)
                        Main.LocalPlayer.RedemptionScreen().Rumble(5, 5);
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
                    break;
            }
        }
        private bool look;
        private bool down;
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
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
            CutsceneState = 3;
            NPC.netUpdate = true;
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
        public override bool CanChat() => CutsceneState == 0;
        public override string GetChat()
        {
            if (CutsceneState == 0)
            {
                CutsceneState = 1;
                NPC.netUpdate = true;
                Main.CloseNPCChatOrSign();
            }
            return "";
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(glow, NPC.Center + new Vector2(0, 2) - screenPos, NPC.frame, NPC.GetAlpha(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
        }
    }
}