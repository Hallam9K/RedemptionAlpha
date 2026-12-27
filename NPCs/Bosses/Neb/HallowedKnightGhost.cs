using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Neb
{
    public class HallowedKnightGhost : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Hallowed Knight");
            Main.projFrames[Projectile.type] = 7;
        }
        public override void SetDefaults()
        {
            Projectile.width = 68;
            Projectile.height = 80;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.alpha = 40;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Epidotra.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice with { Pitch = -1f };
        private static Texture2D Bubble2 => !Main.dedServ ? CommonTextures.TextBubble_Neb.Value : null;
        private static readonly SoundStyle voice2 = CustomSounds.CuteVoice with { Pitch = -.4f };

        public int faceType;
        readonly DialogueChain chain = new();
        public readonly Vector2 modifier = new(0, -30);
        public override void AI()
        {
            RedeSystem.Silence = true;
            Projectile.timeLeft = 10;
            switch (faceType)
            {
                case 0: // Normal
                    Projectile.frame = 0;
                    break;
                case 1: // Sus
                    Projectile.frame = 1;
                    break;
                case 2: // Confused
                    Projectile.frame = 2;
                    break;
                case 3: // Angry
                    Projectile.frame = 3;
                    break;
                case 4: // Shock and Horror
                    Projectile.frame = 4;
                    break;
                case 5: // Laugh
                    if (Projectile.frame < 5)
                        Projectile.frame = 5;
                    if (++Projectile.frameCounter >= 10)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame > 6)
                            Projectile.frame = 5;
                    }
                    break;
            }
            Projectile.velocity *= 0.94f;
            NPC host = Main.npc[(int)Projectile.ai[0]];
            if (!host.active || host.type != NPCType<NebStanding>())
                Projectile.Kill();
            if (Projectile.localAI[0] == 0)
            {
                if (Projectile.OwnedLocally)
                {
                    host.localAI[2] = 1;
                    host.localAI[1] = 1.6f;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<HallowedKnightGhost_Cam>(), 0, 0, Main.myPlayer, Projectile.whoAmI, host.whoAmI);
                }
                Projectile.velocity.X += 2f;
                if (!Main.dedServ && chain.Dialogue.Count == 0)
                {
                    Color color = new(255, 195, 0);
                    Color color2 = new(114, 63, 0);
                    Color nebColor = new(255, 100, 174);
                    Color nebColor2 = new(4, 0, 108);
                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.0");
                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.1");
                    string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.2");
                    string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.3");
                    string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.4");
                    string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.5");
                    string s7 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.6");
                    string s8 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.7");
                    string s9 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.8");
                    string s10 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.9");
                    string s11 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.10");
                    string s12 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.11");
                    if (RedeBossDowned.keeperSaved)
                        s12 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.11B");
                    string s13 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.12");
                    string s14 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.13");
                    string s15 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.14");
                    string s16 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.15");
                    string s17 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.16");
                    if (RedeBossDowned.erhanDeath >= 3)
                        s17 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.16B");
                    string s18 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.17");
                    string s19 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.18");
                    string s20 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.19");
                    string s21 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.20");
                    string s22 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.21");
                    string s23 = ".[0.5].[0.5].[0.5][@f4]";
                    string s24 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.22");
                    string s25 = Language.GetTextValue("Mods.Redemption.Cutscene.HallowedKnight.23");

                    chain.Add(new(Projectile, s1, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                         .Add(new(host, s2, nebColor, nebColor2, voice2, .04f, 2f, 0, false, bubble: Bubble2, modifier: modifier))
                         .Add(new(Projectile, s3, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                         .Add(new(host, s4, nebColor, nebColor2, voice2, .04f, 2f, 0, false, bubble: Bubble2, modifier: modifier))
                         .Add(new(Projectile, s5, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                         .Add(new(Projectile, s6, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                         .Add(new(host, s7, nebColor, nebColor2, voice2, .04f, 2f, 0, false, bubble: Bubble2, modifier: modifier))
                         .Add(new(Projectile, s8, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                         .Add(new(host, s9, nebColor, nebColor2, voice2, .04f, 2f, 0, false, bubble: Bubble2, modifier: modifier))
                         .Add(new(Projectile, s10, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                         .Add(new(Projectile, s11, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier));
                    if (RedeBossDowned.downedThorn)
                        chain.Add(new(Projectile, s12, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier));
                    if (RedeBossDowned.downedKeeper)
                        chain.Add(new(Projectile, s13, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier));
                    if (RedeBossDowned.downedSlayer)
                        chain.Add(new(Projectile, s14, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier));
                    if (RedeQuest.calaviaVar is 30)
                        chain.Add(new(Projectile, s15, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier));
                    if (RedeQuest.calaviaVar >= 20 && RedeQuest.calaviaVar != 30)
                        chain.Add(new(Projectile, s16, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier));
                    if (RedeBossDowned.downedErhan)
                        chain.Add(new(Projectile, s17, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier));
                    chain.Add(new(host, s18, nebColor, nebColor2, voice2, .04f, 2f, 0, false, bubble: Bubble2, modifier: modifier))
                    .Add(new(Projectile, s19, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                    .Add(new(host, s20, nebColor, nebColor2, voice2, .04f, 2f, 0, false, bubble: Bubble2, modifier: modifier))
                    .Add(new(host, s21, nebColor, nebColor2, voice2, .04f, 2f, 0, false, bubble: Bubble2, modifier: modifier))
                    .Add(new(Projectile, s22, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                    .Add(new(Projectile, s23, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                    .Add(new(Projectile, s24, color, color2, voice, .04f, 2f, 0, false, bubble: Bubble, modifier: modifier))
                    .Add(new(host, s25, nebColor, nebColor2, voice2, .04f, 2f, .5f, true, bubble: Bubble2, modifier: modifier, endID: 1));
                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);

                    Projectile.localAI[0]++;
                }
            }
            if (Projectile.ai[1] > 0)
            {
                Projectile.alpha++;
                if (Projectile.ai[1] >= 2 && Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            else
            {
                Projectile.alpha += Main.rand.Next(-10, 11);
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 40, 60);
            }
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            NPC host = Main.npc[(int)Projectile.ai[0]];
            switch (signature)
            {
                case "f0":
                    faceType = 0;
                    break;
                case "f1":
                    faceType = 1;
                    break;
                case "f2":
                    faceType = 2;
                    break;
                case "f3":
                    faceType = 3;
                    break;
                case "f4":
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.PlateShatter);
                    faceType = 4;
                    break;
                case "f5":
                    faceType = 5;
                    break;
                case "zIn":
                    host.localAI[2] = 0;
                    host.localAI[1] = 1.5f;
                    break;
                case "zIn2":
                    host.localAI[2] = 0;
                    host.localAI[1] = 1.7f;
                    break;
                case "zOut":
                    host.localAI[2] = 1;
                    break;
                case "neb":
                    host.ai[3] = 1;
                    break;
                case "hk":
                    host.ai[3] = 0;
                    break;
                case "g":
                    Projectile.ai[1] = 1;
                    break;
                case "e1":
                    EmoteBubble.NewBubble(1, new WorldUIAnchor(Projectile), 120);
                    break;
                case "e3":
                    EmoteBubble.NewBubble(3, new WorldUIAnchor(Projectile), 120);
                    break;
                case "e10n":
                    EmoteBubble.NewBubble(10, new WorldUIAnchor(host), 60);
                    break;
                case "e1n":
                    EmoteBubble.NewBubble(1, new WorldUIAnchor(host), 120);
                    break;
                case "e10":
                    EmoteBubble.NewBubble(10, new WorldUIAnchor(Projectile), 120);
                    break;
                case "e2n":
                    EmoteBubble.NewBubble(2, new WorldUIAnchor(host), 120);
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            Projectile.ai[1] = 2;
        }
        private Asset<Texture2D> glowMask;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int height = texture.Height() / 7;
            int y = height * Projectile.frame;
            Main.spriteBatch.Draw(texture.Value, Projectile.Center - Main.screenPosition, new Rectangle?(new Rectangle(0, y, texture.Width(), height)), Projectile.GetAlpha(Color.White with { A = 100 }), Projectile.rotation, new Vector2(texture.Width() / 2f, height / 2f), Projectile.scale, effects, 0f); ;
            return false;
        }
    }
    public class HallowedKnightGhost_Cam : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.localAI[0] = 100;
        }
        public override void AI()
        {
            Projectile.timeLeft = 10;
            Projectile knight = Main.projectile[(int)Projectile.ai[0]];
            NPC neb = Main.npc[(int)Projectile.ai[1]];
            if (!knight.active || knight.type != ProjectileType<HallowedKnightGhost>() || !neb.active || neb.type != NPCType<NebStanding>())
                Projectile.Kill();

            ScreenPlayer.CutsceneLock(Main.LocalPlayer, Projectile.Center, ScreenPlayer.CutscenePriority.High, 1200, 0, 0);
            if (neb.ai[3] is 1)
                Projectile.MoveToVector2(neb.Center, 8);
            else
                Projectile.MoveToVector2(knight.Center, 8);

            if (knight.ai[1] > 0)
            {
                if (Projectile.ai[2]++ == 0)
                    Projectile.localAI[0] = 1.4f;
                Projectile.localAI[0] -= .001f;
                Projectile.localAI[0] = MathHelper.Max(1, Projectile.localAI[0]);
                if (Main.LocalPlayer.DistanceSQ(Projectile.Center) <= 1200 * 1200)
                    Main.LocalPlayer.RedemptionScreen().customZoom = Projectile.localAI[0];
                return;
            }
            if (neb.localAI[2] is 0)
            {
                if (Projectile.localAI[0] < 100)
                    Projectile.localAI[0] += 4;

                Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.localAI[0], true);
                if (Main.LocalPlayer.DistanceSQ(Projectile.Center) <= 1200 * 1200)
                    Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1.4f, neb.localAI[1], EaseFunction.EaseCircularOut.Ease(Projectile.localAI[1]));
            }
            else
            {
                if (Projectile.localAI[0] > 0)
                    Projectile.localAI[0] -= 2;

                Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.localAI[0], true);
                if (Main.LocalPlayer.DistanceSQ(Projectile.Center) <= 1200 * 1200)
                    Main.LocalPlayer.RedemptionScreen().customZoom = MathHelper.Lerp(1.4f, neb.localAI[1], EaseFunction.EaseCircularIn.Ease(Projectile.localAI[1]));
            }
        }
    }
}