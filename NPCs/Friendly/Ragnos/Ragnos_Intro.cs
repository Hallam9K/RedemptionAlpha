using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Friendly.Ragnos
{
    public class Ragnos_Intro : ModRedeNPC
    {
        public override string Texture => "Redemption/NPCs/Friendly/Ragnos/Ragnos";
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Daerel");
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 24;
            NPC.height = 46;
            NPC.damage = 0;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.dontTakeDamage = true;
            NPC.alpha = 255;
        }
        public static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Epidotra.Value : null;
        public static readonly SoundStyle voice = CustomSounds.JoeVoice with { Pitch = 0.4f };
        public override void AI()
        {
            NPC.DiscourageDespawn(60);
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (NPC.alpha > 0 && TimerRand < 3)
                NPC.alpha -= 10;
            switch (TimerRand)
            {
                case 0:
                    if (AITimer++ == 0)
                    {
                        NPC.spriteDirection = 1;
                        NPC.velocity.X = 4;
                        NPC.velocity.Y = -2;
                        for (int i = 0; i < 30; i++)
                        {
                            int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                            Main.dust[dust].noGravity = true;
                            Color dustColor = new(Color.DarkOliveGreen.R, Color.DarkOliveGreen.G, Color.DarkOliveGreen.B) { A = 0 };
                            Main.dust[dust].color = dustColor;
                            Main.dust[dust].velocity *= 3f;
                        }
                    }
                    NPC.velocity.X *= 0.99f;
                    if (BaseAI.HitTileOnSide(NPC, 3))
                    {
                        SoundEngine.PlaySound(SoundID.Dig, NPC.position);
                        player.RedemptionScreen().ScreenShakeIntensity += 3;
                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(NPC.BottomLeft, Main.rand.Next(NPC.width), 1, DustID.Smoke, 0, 0, 0, default, 1);
                        AITimer = 0;
                        TimerRand = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    NPC.velocity.X *= .96f;
                    if (AITimer++ >= 60)
                    {
                        NPC.velocity.X = 0;
                        AITimer = 0;
                        TimerRand = 2;
                    }
                    break;
                case 2:
                    NPC.LookAtEntity(player);
                    if (AITimer++ == 10 && !Main.dedServ)
                    {
                        EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(NPC), 120);

                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Ragnos.1A");
                        if (BasePlayer.HasArmorSet(Mod, player, "Common Guard", true) || BasePlayer.HasArmorSet(Mod, player, "Common Guard", false))
                            s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Ragnos.1B");
                        else if (BasePlayer.HasArmorSet(Mod, player, "Iron Realm", true) || BasePlayer.HasArmorSet(Mod, player, "Iron Realm", false))
                            s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Ragnos.1C");

                        DialogueChain chain = new();
                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Ragnos.0"), Color.White, Color.Gray, voice, .05f, .5f, 2f, false, bubble: Bubble))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Ragnos.1", s1), Color.White, Color.Gray, voice, .05f, .5f, 2f, false, bubble: Bubble))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Ragnos.2"), Color.White, Color.Gray, voice, .05f, .5f, 2f, false, bubble: Bubble))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.Ragnos.3"), Color.White, Color.Gray, voice, .05f, .5f, 2f, true, bubble: Bubble, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 3000)
                    {
                        AITimer = 0;
                        TimerRand = 3;
                    }
                    break;
                case 3:
                    NPC.SetDefaults(NPCType<Ragnos>());
                    NPC.GivenName = Language.GetTextValue("Mods.Redemption.NPCs.Ragnos_Intro.DisplayName");
                    NPC.homeless = true;
                    NPC.netUpdate = true;
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeQuest.ragnosVar = 2;
                        RedeQuest.SyncData();
                    }
                    break;
            }
            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Medium);
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    EmoteBubble.NewBubble(EmoteID.DebuffSilence, new WorldUIAnchor(NPC), 120);
                    break;
                case "b":
                    EmoteBubble.NewBubble(EmoteID.EmotionCry, new WorldUIAnchor(NPC), 120);
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 2999;
        }
        public override void FindFrame(int frameHeight)
        {
            BasicGroundedFrames(frameHeight, 0, 3, 15, 1);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle shieldRect = Ragnos.shieldTexture.Frame(2, Main.npcFrameCount[Type], 1, NPC.frame.Y / 52);
            Vector2 shieldOrigin = shieldRect.Size() / 2;

            spriteBatch.Draw(Ragnos.shieldTexture.Value, NPC.Center - screenPos, shieldRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, shieldOrigin, NPC.scale, effects, 0);
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return true;
        }
    }
}