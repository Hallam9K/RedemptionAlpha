using JetBrains.Annotations;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Items.Usable.Summons;
using Redemption.NPCs.Bosses.OmegaSlayer.HK;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.UI;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Start : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Bosses/OmegaSlayer/OS_HoloProjector";
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 44;
            NPC.height = 108;
            NPC.friendly = false;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.lifeMax = 1;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.value = 0f;
            NPC.knockBackResist = 0f;
            NPC.alpha = 255;
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;

            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinalIntro");
        }

        float textOpacity = 0;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest(true);

            Player player = Main.player[NPC.target];

            if (RedeBossDowned.omega4Death >= 4 || !RedeBossDowned.downedFool)
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y++;
                    NPC.frame.X++;
                    if (NPC.frame.Y > 3)
                        NPC.frame.Y = 0;
                    if (NPC.frame.X > 1)
                        NPC.frame.X = 0;
                }

                switch (NPC.ai[0])
                {
                    case -1:
                        RedeSystem.Silence = true;
                        NPC.ai[2]++;
                        if (NPC.ai[2] == 540 - 300)
                        {
                            SoundEngine.PlaySound(CustomSounds.SystemError);
                            Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GirusTransmission"), Colors.RarityRed);
                        }
                        string voiceName = DialoguePlayer.GirusName + ":";

                        if (!Main.dedServ)
                        {
                            if (NPC.ai[2] == 540)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue("...", 180, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                            if (NPC.ai[2] == 720)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.NoFight.0"), 180, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                            if (NPC.ai[2] == 720 + 180)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.NoFight.1"), 240, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                            if (NPC.ai[2] == 720 + 180 + 240)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.NoFight.2"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                            if (NPC.ai[2] == 720 + 180 + 240 + 300)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue("...", 120, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                            if (NPC.ai[2] == 720 + 180 + 240 + 300 + 120)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.NoFight.3"), 300, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                            if (NPC.ai[2] == 720 + 180 + 240 + 300 + 120 + 300)
                                UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.NoFight.4"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                        }

                        if (NPC.ai[2] >= 720 + 180 + 240 + 300 + 120 + 300)
                        {
                            foreach (Item item in Main.LocalPlayer.inventory)
                            {
                                if (item.ModItem != null && item.ModItem is OmegaTransmitter transmitter)
                                {
                                    transmitter.CallCount++;
                                }
                            }

                            NPC.active = false;
                        }
                        break;
                    case 0:
                        if (RedeBossDowned.omega4Death >= 4)
                        {
                            if (RedeBossDowned.omega4Death == 4)
                            {
                                RedeSystem.Silence = true;
                                NPC.ai[2]++;
                                if (NPC.ai[2] == 540 - 300)
                                {
                                    SoundEngine.PlaySound(CustomSounds.SystemError);
                                    Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GirusTransmission"), Colors.RarityRed);
                                }
                                voiceName = DialoguePlayer.GirusName + ":";

                                if (!Main.dedServ)
                                {
                                    if (NPC.ai[2] == 540)
                                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue("...", 180, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                                    if (NPC.ai[2] == 720)
                                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Refight.0"), 240, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);

                                    if (NPC.ai[2] == 720 + 240)
                                        UISystem.GetState<MoRDialogueUI>().DisplayDialogue(Language.GetTextValue("Mods.Redemption.Cutscene.Girus.Encounter6.Refight.1"), 400, 1, 0.6f, voiceName, 1, RedeColor.GirusTier, null, null, null, 0, sound: true);
                                }
                            }

                            if (NPC.ai[2] >= 720 + 240 + 600 || RedeBossDowned.omega4Death >= 5)
                            {
                                if (RedeBossDowned.omega4Death < 5 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.omega4Death = 5;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                NPC.ai[2] = 0;
                                NPC.ai[0] = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        }
                        if (!RedeBossDowned.downedFool)
                        {
                            if (player.HeldItem != null && (player.HeldItem.ModItem as OmegaTransmitter).CallCount == 0)
                            {
                                NPC.ai[0] = -1;
                                NPC.netUpdate = true;
                                break;
                            }

                            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.OmegaCallFail");
                            Main.NewText(Language.GetTextValue(status), Color.IndianRed);

                            NPC.active = false;
                            break;
                        }
                        NPC.ai[2] = 0;
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                        break;
                    case 1:
                        NPC.alpha = 0;
                        NPC.Center = Vector2.Lerp(NPC.Center, player.Center + new Vector2(200, 0), 0.2f);

                        if (NPC.ai[2]++ == 60)
                            SoundEngine.PlaySound(CustomSounds.BallFire, player.Center);

                        if (NPC.ai[2] >= 60)
                        {
                            holoOpacity += 0.05f;
                        }
                        if (NPC.ai[2] >= 90)
                        {
                            NPC.ai[0] = 2;
                            NPC.netUpdate = true;
                        }
                        break;
                    case 2:
                        NPC.position.Y -= 90;
                        NPC.ai[0] = 0;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.ai[3] = 0;

                        NPC.SetDefaults(NPCType<OS>());
                        NPC.netUpdate = true;
                        break;
                }
                if (UISystem.IsActive<MoRDialogueUI>())
                    UISystem.GetState<MoRDialogueUI>().TextColor = RedeColor.GirusTier;
                return;
            }

            Main.LocalPlayer.RedemptionScreen().cutscene = true;

            switch (NPC.ai[0])
            {
                case 0:
                    NPC.ai[2]++;
                    NPC.Center = new Vector2(player.Center.X, player.position.Y - 120f);

                    if (NPC.ai[2] < 800)
                    {
                        if (!FadeEffect.IsFading)
                        {
                            FadeEffect.ResetFade();
                            FadeEffect.StartFadeOutText(Mod.GetLocalization("Cutscene.OS.Intro.0").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);
                        }
                        else if (NPC.ai[2] >= 50)
                            FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Intro.0").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);
                    }

                    if (NPC.ai[2] >= 260 && NPC.ai[2] < 260 + 300)
                        textOpacity += .01f;
                    else
                        textOpacity -= .01f;

                    if (NPC.ai[2] >= 260 + 300 + 120)
                    {
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (!npc.friendly && !npc.boss && (npc.ModNPC is not OS and not OS_Start and not OS_HolyKnight) && npc.CanBeChasedBy())
                                npc.active = false;
                        }

                        NPC.ai[2] = 0;
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    NPC.ai[2]++;
                    NPC.Center = new Vector2(player.Center.X, player.position.Y - 120f);

                    FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Intro.1").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);

                    if (NPC.ai[2] >= 60 && NPC.ai[2] < 360)
                        textOpacity += .01f;
                    else
                        textOpacity -= .01f;

                    if (NPC.ai[2] >= 360 + 100)
                    {
                        NPC.ai[2] = 0;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    NPC.ai[2]++;
                    NPC.Center = new Vector2(player.Center.X, player.position.Y - 120f);

                    FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Intro.2").Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);

                    if (NPC.ai[2] >= 60 && NPC.ai[2] < 360)
                        textOpacity += .01f;
                    else
                        textOpacity -= .01f;

                    if (NPC.ai[2] >= 360 + 120)
                    {
                        NPC.ai[2] = 0;
                        NPC.ai[0] = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    NPC.ai[2]++;
                    NPC.Center = new Vector2(player.Center.X, player.position.Y - 120f);

                    string s = "3C";
                    if (RedeQuest.slayerRep > 0)
                        s = "3B";
                    if (RedeQuest.slayerRep >= 4)
                        s = "3";
                    FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.OS.Intro." + s).Value, Color.Red * textOpacity, 0.02, selfDraw: true, false, Color.Black);

                    if (NPC.ai[2] >= 60 && NPC.ai[2] < 360)
                        textOpacity += .008f;
                    else
                        textOpacity -= .008f;

                    if (NPC.ai[2] == 460 - 130)
                    {
                        SoundEngine.PlaySound(CustomSounds.GigaLaserCharge);
                    }
                    if (NPC.ai[2] == 460 - 20)
                    {
                        NPC.Shoot(NPC.Center, ProjectileType<ShockwaveBoom>(), 0, Vector2.Zero);
                    }
                    if (NPC.ai[2] >= 460)
                    {
                        FadeEffect.ResetFade();
                        NPC.ai[2] = 0;
                        NPC.ai[0] = 4;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    NPC.Center = new Vector2(player.position.X - 200, player.position.Y - 80f);
                    if (NPC.ai[2] % 3 == 0)
                    {
                        int dustIndex2 = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y - 800), NPC.width, NPC.height + 750, DustID.LifeDrain, 0f, 0f, 100, default, 1f);
                        Main.dust[dustIndex2].velocity *= 1f;
                        Main.dust[dustIndex2].noGravity = true;
                    }

                    NPC.ai[0] = 0;
                    NPC.ai[1] = 0;
                    NPC.ai[2] = 0;
                    NPC.ai[3] = 0;

                    NPC.SetDefaults(NPCType<OS>());
                    NPC.netUpdate = true;

                    break;
            }
            textOpacity = MathHelper.Clamp(textOpacity, 0, 1);
        }
        public override bool CheckActive()
        {
            return false;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool CheckDead()
        {
            NPC.life = 1;
            return false;
        }

        float holoOpacity;
        Asset<Texture2D> hologramTex;
        Asset<Texture2D> glowTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (RedeBossDowned.omega4Death < 4)
                return false;

            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            glowTex ??= Request<Texture2D>(Texture + "_Glow");
            hologramTex ??= Request<Texture2D>("Redemption/NPCs/Bosses/OmegaSlayer/OS_Hologram");

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame(1, 4, 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2;

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
            spriteBatch.Draw(glowTex.Value, NPC.Center - screenPos, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);

            rect = hologramTex.Frame(1, 2, 0, NPC.frame.X);
            origin = rect.Size() / 2;

            spriteBatch.Draw(hologramTex.Value, NPC.Center - new Vector2(0, 90) - screenPos, rect, NPC.ColorTintedAndOpacity(Color.White.WithAlpha(0)) * holoOpacity * Main.rand.NextFloat(0.9f, 1.1f), NPC.rotation, origin, NPC.scale, effects, 0f);

            return false;
        }
    }
}