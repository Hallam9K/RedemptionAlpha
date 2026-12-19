using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Quest;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.HM.Summon;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.Ragnos;
using Redemption.NPCs.Templar;
using Redemption.Textures;
using Redemption.UI;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.HM
{
    public class DemonSpirit : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 5;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 22),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            if (!RedeQuest.DemonSpiritLeftFort)
                NPC.boss = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.width = 78;
            NPC.height = 96;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyInvasion;
            SpawnModBiomes = new int[1] { GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = DEMON;
        }
        public override bool HasTalkButton() => !RedeQuest.DemonSpiritLeftFort;
        public override bool HasCruxButton(Player player) => !player.HasItem(ItemType<CruxCardDemons>()) && !player.HasItem(ItemType<CruxCardBalvath>());
        public override string CruxButtonText(Player player)
        {
            if (RedeQuest.DemonSpiritLeftFort)
                return base.CruxButtonText(player);

            bool offering = player.HasItem(ItemID.SoulofNight);
            return request && offering ? Language.GetTextValue("Mods.Redemption.DialogueBox.DemonSpirit.Offer") : Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override void CruxButton(Player player)
        {
            if (RedeQuest.DemonSpiritLeftFort)
                RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardBalvath>(), "DemonSpirit.NoCruxDialogueB", "DemonSpirit.CruxDialogueB");
            else
                RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardDemons>(), "DemonSpirit.NoCruxDialogue", "DemonSpirit.CruxDialogue", "DemonSpirit.OfferCruxDialogue", ref request, ItemID.SoulofNight, 5);
        }

        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive || (!RedeGlobalButton.talkActive && (player.HasItem(ItemType<DivorceLetter>()) || RedeQuest.SkivixFindProtesters(player)) && !RedeQuest.DemonSpiritLeftFort);

        public override HangingButtonParams LeftHangingButton(Player player)
            => RedeGlobalButton.talkActive ? new(2) : new(1);
        public override HangingButtonParams RightHangingButton(Player player)
            => new(1);

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<CinderGazerStaff>(), ItemType<CinderGazerStaff_DemonSpirit>()]]);

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.DemonSpirit"))
            });
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        private static readonly SoundStyle voice = CustomSounds.DemonVoice;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<DemonSpiritFigurine>()));
        }

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            NPC.LookAtEntity(player);

            NPC.velocity *= 0.94f;
            circleRot += .03f;

            if (AITimer == 0 && !RedeQuest.DemonSpiritLeftFort)
            {
                NPC.velocity.Y -= 12;

                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center, 2, 2, DustID.InfernoFork, 0f, 0f, 100, default, 2);
                    Main.dust[dustIndex].velocity *= 2f;
                    Main.dust[dustIndex].noGravity = true;
                }
                DustHelper.DrawDustImage(NPC.Center, DustID.InfernoFork, 0.5f, "Redemption/Effects/DustImages/DeadRingerDust", 2, true, 0);
            }

            if (RedeQuest.DemonSpiritLeftFort)
            {
                NPC.boss = false;
                NPC.spriteDirection = -1;
            }

            if (RedeQuest.skivixVar is 16)
            {
                NPC.velocity.X += .1f;
                NPC.alpha += 3;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }
            if (RedeQuest.skivixVar is 13)
            {
                if (!RedeHelper.ChatOpen(NPC))
                {
                    NPC.velocity.Y -= .1f;
                    NPC.alpha += 4;
                    if (NPC.alpha >= 255)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeQuest.skivixVar = 14;
                            RedeQuest.SyncData();
                        }
                        NPC.active = false;
                    }
                    return;
                }
            }

            if (NPC.DespawnHandler(1, 20))
                return;

            switch (RedeQuest.demonSpiritVar)
            {
                case 0:
                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                    if (AITimer++ == 5 && !Main.dedServ)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -.4f }, NPC.position);

                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.0");
                        string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.1");
                        string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.2");

                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice with { Pitch = .2f }, .05f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble, endID: 1))
                             .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0.5f, true, bubble: Bubble));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer < 60)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 10);
                    }
                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                    if (AITimer >= 2000)
                    {
                        if (RedeQuest.demonSpiritVar < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeQuest.adviceSeen[(int)RedeQuest.Advice.DemonFort] = true;
                            RedeQuest.demonSpiritVar = 1;
                            RedeQuest.SyncData();
                        }
                        AITimer = 60;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (!Main.dedServ)
                        Music = MusicID.OtherworldlyInvasion;
                    if (AITimer >= 60 && AITimer < 180)
                    {
                        circleScale += .01f;
                        circleScale = MathHelper.Min(circleScale, 1);
                    }
                    if (AITimer++ == 180)
                    {
                        switch (TimerRand)
                        {
                            case 0:
                                for (int i = 0; i < 3; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => NPC.Center + new Vector2(90, 20),
                                        2 => NPC.Center + new Vector2(0, 60),
                                        _ => NPC.Center + new Vector2(-90, 20),
                                    };
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), (int)pos.X, (int)pos.Y, NPCID.Demon);
                                        Main.npc[index].lifeMax *= 2;
                                        Main.npc[index].life *= 2;
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().InfernalSpirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust(pos - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(255, 162, 17) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos, DustID.Torch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                break;
                            case 1:
                                for (int i = 0; i < 3; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => RedeGen.DemonFortPoint + new Point16(14, 19),
                                        2 => RedeGen.DemonFortPoint + new Point16(23, 11),
                                        _ => RedeGen.DemonFortPoint + new Point16(47, 20),
                                    };
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X * 16, pos.Y * 16, Main.rand.Next(277, 281));
                                        Main.npc[index].lifeMax /= 2;
                                        Main.npc[index].life /= 2;
                                        Main.npc[index].damage /= 2;
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().InfernalSpirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust((pos.ToVector2() * 16) - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(255, 162, 17) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2() * 16);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos.ToVector2() * 16, DustID.Torch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                break;
                            case 2:
                                for (int i = 0; i < 4; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => RedeGen.DemonFortPoint + new Point16(14, 19),
                                        2 => RedeGen.DemonFortPoint + new Point16(19, 15),
                                        3 => RedeGen.DemonFortPoint + new Point16(43, 15),
                                        _ => RedeGen.DemonFortPoint + new Point16(47, 20),
                                    };
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, Main.rand.Next(277, 281));
                                        Main.npc[index].lifeMax /= 2;
                                        Main.npc[index].life /= 2;
                                        Main.npc[index].damage /= 2;
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().InfernalSpirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust((pos.ToVector2() * 16) - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(255, 162, 17) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2() * 16);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos.ToVector2() * 16, DustID.Torch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                for (int i = 0; i < 2; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => NPC.Center + new Vector2(240, -60),
                                        _ => NPC.Center + new Vector2(-240, -60),
                                    };
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), (int)pos.X, (int)pos.Y, NPCID.RedDevil);
                                        Main.npc[index].lifeMax /= 2;
                                        Main.npc[index].life /= 2;
                                        Main.npc[index].damage /= 2;
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().InfernalSpirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust(pos - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(255, 162, 17) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos, DustID.Torch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                break;
                        }
                    }
                    bool defeated = false;
                    if (AITimer >= 240 && AITimer % 10 == 0)
                    {
                        for (int n = 0; n < Main.maxNPCs; n++)
                        {
                            if (!Main.npc[n].active)
                                continue;
                            if (Main.npc[n].GetGlobalNPC<SpecialNPC>().InfernalSpirit)
                            {
                                defeated = false;
                                break;
                            }
                            defeated = true;
                        }
                    }
                    if (AITimer >= 240 && defeated)
                    {
                        if (TimerRand >= 2)
                        {
                            AITimer = 10;
                            TimerRand = 0;
                            if (RedeQuest.demonSpiritVar < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.demonSpiritVar = 2;
                                RedeQuest.SyncData();
                            }
                        }
                        else
                        {
                            AITimer = 80;
                            TimerRand++;
                        }
                    }
                    break;
                case 2:
                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                    switch (TimerRand)
                    {
                        case 0:
                            if (AITimer < 180)
                            {
                                circleScale -= .01f;
                                circleScale = MathHelper.Min(circleScale, 1);
                            }
                            if (AITimer++ == 60 && !Main.dedServ)
                            {
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.3");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.4");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.5");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.6");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.7");
                                string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.8");
                                string s7 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.9");
                                if (RedeBossDowned.GoldenGateway)
                                    s7 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.9Alt");
                                string s8 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.10");

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice with { Pitch = .2f }, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.Orange, Color.DarkRed, voice with { Pitch = -.2f }, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.Orange, Color.DarkRed, voice with { Pitch = .1f }, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s7, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s8, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 40)
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                            if (AITimer >= 4000)
                            {
                                player.Redemption().yesChoice = false;
                                player.Redemption().noChoice = false;

                                AITimer = 60;
                                TimerRand++;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                            YesNoUI.DisplayYesNoButtons(player, Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Refuse"), Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Accept"), new Vector2(0, 15), new Vector2(0, 15), .75f, .75f);
                            if (player.Redemption().yesChoice)
                            {
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            else if (player.Redemption().noChoice)
                            {
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                            if (AITimer++ == 90 && !Main.dedServ)
                            {
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.11");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.12");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.13");

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 2000)
                            {
                                Main.BestiaryTracker.Kills.RegisterKill(NPC);
                                NPC.NPCLoot();

                                if (RedeQuest.demonSpiritVar < 3 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.demonSpiritVar = 3;
                                    RedeQuest.SyncData();
                                }
                                AITimer = 60;
                                TimerRand++;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                            if (AITimer++ == 90 && !Main.dedServ)
                            {
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.14");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.15");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.16");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.DemonSpirit.17");

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble));
                                if (!RedeBossDowned.GoldenGateway)
                                    chain.Add(new(NPC, s3, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0, false, bubble: Bubble));
                                chain.Add(new(NPC, s4, Color.Orange, Color.DarkRed, voice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 2000)
                            {
                                Main.BestiaryTracker.Kills.RegisterKill(NPC);
                                NPC.NPCLoot();

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeWorld.Alignment--;
                                    ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.DemonSpiritJoined"), 180, 30, 0, Color.DarkGoldenrod);

                                    if (RedeQuest.demonSpiritVar < 4)
                                    {
                                        RedeQuest.demonSpiritVar = 4;
                                        RedeQuest.SyncData();
                                    }
                                }
                                AITimer = 60;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                default:
                    NPC.boss = false;
                    AITimer++;
                    break;
            }
            NPC.alpha += Main.rand.Next(-10, 11);
            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 4000;
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 15)
            {
                NPC.frameCounter = 0;
                if (RedeQuest.DemonSpiritLeftFort)
                {
                    NPC.frame.Y++;
                    if (NPC.frame.Y >= 5)
                        NPC.frame.Y = 0;
                }
                else
                {
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y >= 5 * frameHeight)
                        NPC.frame.Y = 0;
                }
            }
        }

        public static bool request;
        public static int TalkID;
        public static int CurrentTalk;

        public override bool CanChat()
        {
            if (RedeQuest.DemonSpiritLeftFort && !RedeQuest.demonSpiritQuest)
                return false;
            return RedeQuest.demonSpiritVar >= 3 && RedeQuest.skivixVar != 13;
        }
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (TalkID <= 0)
                CurrentTalk = 0;

            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeQuest.DemonSpiritLeftFort)
            {
                if (RedeQuest.TemplarsLeft)
                {
                    return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.ChatBastion0");
                }

                int priest = NPC.FindFirstNPC(NPCType<TemplarPriest>());
                if (priest >= 0 && NPC.DistanceSQ(Main.npc[priest].Center) <= 1800 * 1800)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.ChatPriest");

                return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.ChatMad0");
            }
            if (Main.LocalPlayer.HasItem(ItemType<DivorceLetter>()) && RedeQuest.skivixVar < 2)
            {
                if (RedeQuest.skivixVar < 1)
                {
                    RedeQuest.skivixVar = 1;
                    RedeQuest.SyncData();
                }
                if (!RedeQuest.TemplarsLeft)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.Chat4");
            }
            if (RedeQuest.skivixVar == 3)
            {
                if (RedeQuest.skivixVar < 4)
                {
                    RedeQuest.skivixVar = 4;
                    RedeQuest.SyncData();
                }
                return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.Chat5");
            }

            if (Main.rand.NextBool(8))
                return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.Chat3");

            if (RedeQuest.demonSpiritVar >= 4)
                return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.Chat2");
            if (RedeWorld.GetAlignment() >= 0)
                return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.Chat0");
            else
                return Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.Chat1");
        }
        private float circleScale;
        private float circleRot;
        Asset<Texture2D> circleTex;
        Asset<Texture2D> sideTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;
            if (NPC.IsABestiaryIconDummy)
            {
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, Color.White with { A = 200 }, 0, NPC.frame.Size() / 2, NPC.scale, 0, 0);
                return false;
            }
            if (circleScale > 0)
            {
                circleTex ??= Request<Texture2D>(Texture + "_Circle");
                Vector2 origin = circleTex.Size() / 2f;
                spriteBatch.Draw(circleTex.Value, pos - screenPos, null, NPC.GetAlpha(Color.White) * .4f, circleRot, origin, circleScale, effects, 0);
                spriteBatch.Draw(circleTex.Value, pos - screenPos, null, NPC.GetAlpha(Color.White) * .2f, -circleRot, origin, circleScale / 2, effects, 0);
            }
            var offset = (NPC.frame.Y / 140) switch
            {
                1 => -2,
                2 => -2,
                3 => 2,
                4 => 2,
                _ => 0,
            };
            Asset<Texture2D> bigFlareAni = CommonTextures.BigFlare;
            Vector2 origin2 = bigFlareAni.Size() / 2f;
            spriteBatch.Draw(bigFlareAni.Value, pos - new Vector2(0, 26 - offset) - screenPos, null, NPC.GetAlpha(Color.Orange) * .9f, 0, origin2, NPC.scale * NPC.Opacity, effects, 0);

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                if (RedeQuest.DemonSpiritLeftFort)
                {
                    sideTex ??= Request<Texture2D>(Texture + "_Side");
                    Rectangle rect = sideTex.Frame(1, 5, 0, NPC.frame.Y);
                    Vector2 origin = rect.Size() / 2;
                    spriteBatch.Draw(sideTex.Value, oldPos + NPC.Size / 2f - screenPos, rect, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }) * .5f, NPC.rotation, origin, NPC.scale, effects, 0);
                }
                else
                {
                    spriteBatch.Draw(texture.Value, oldPos + NPC.Size / 2f - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }) * .5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                }
            }

            return false;
        }

        #region Buttons
        public sealed class Button0_DemonSpirit : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonSpirit>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonSpirit.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                string s = Mod.GetLocalization("Dialogue.DemonSpirit.A" + TalkID).Value;
                if (TalkID == 0)
                {
                    if (RedeQuest.demonSpiritVar < 4)
                        s = Mod.GetLocalization("Dialogue.DemonSpirit.A0").Value;
                    else
                        s = Mod.GetLocalization("Dialogue.DemonSpirit.A0B").Value;
                }
                Main.npcChatText = s;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_DemonSpirit : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonSpirit>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.demonSpiritVar >= 4;
            public override bool DisableText(NPC npc) => CurrentTalk == 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonSpirit.B0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (!RedeBossDowned.GoldenGateway)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.B0").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.B0B").Value;

                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit1);
            }
        }
        public sealed class Button2_DemonSpirit : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonSpirit>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.demonSpiritVar >= 4;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player)
            {
                if (TalkID == 1 && RedeQuest.TemplarsLeft)
                    return Mod.GetLocalization("DialogueBox.DemonSpirit.C3").Value;
                if (RedeQuest.demonSpiritVar == 5 && !RedeQuest.TemplarsLeft && !player.HasItem(ItemType<Godslayer>()))
                    return Mod.GetLocalization("DialogueBox.DemonSpirit.C1").Value;
                return Mod.GetLocalization("DialogueBox.DemonSpirit.C" + TalkID).Value;
            }
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2) ? Color.Gray : (TalkID == 2 ? RedeColor.QuestMarkerColour : null);

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);

                if (RedeQuest.demonSpiritVar == 5 && !player.HasItem(ItemType<Godslayer>()) && !RedeQuest.TemplarsLeft)
                    TalkID = 1;

                int maxLines = 3;
                string s = Mod.GetLocalization("Dialogue.DemonSpirit.C" + TalkID).Value;
                switch (TalkID)
                {
                    case 0:
                        if (RedeQuest.demonSpiritVar < 4)
                            s = Mod.GetLocalization("Dialogue.DemonSpirit.C0").Value;
                        else
                        {
                            if (RedeBossDowned.GoldenGateway)
                            {
                                s = Mod.GetLocalization("Dialogue.DemonSpirit.C0C").Value;
                                if (RedeQuest.demonSpiritVar < 5 && !RedeQuest.TemplarsLeft)
                                    s += Mod.GetLocalization("Dialogue.DemonSpirit.C0CExtra").Value;
                            }
                            else
                            {
                                s = Mod.GetLocalization("Dialogue.DemonSpirit.C0B").Value;
                                if (RedeQuest.demonSpiritVar < 5 && !RedeQuest.TemplarsLeft)
                                    s += Mod.GetLocalization("Dialogue.DemonSpirit.C0BExtra").Value;
                            }
                        }
                        Main.npcChatText = s;
                        SaveLine(npc, Main.npcChatText);
                        if (RedeQuest.demonSpiritVar == 4 || (RedeQuest.TemplarsLeft && !DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2)))
                        {
                            TalkID++;
                        }
                        else
                        {
                            CurrentTalk = 0;
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2);
                        }
                        break;
                    case 1:
                        if (RedeQuest.TemplarsLeft)
                        {
                            if (RedeQuest.demonSpiritVar < 4)
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C3").Value;
                            else
                            {
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C3B").Value;
                                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<GodslayerKey>());
                                if (RedeQuest.demonSpiritVar < 5)
                                {
                                    RedeQuest.demonSpiritVar = 5;
                                    RedeQuest.SyncData();
                                }
                            }
                            SaveLine(npc, Main.npcChatText);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2);
                            CurrentTalk = 0;
                            TalkID = 0;
                            return;
                        }
                        if (NPC.downedPlantBoss && RedeQuest.demonSpiritVar >= 5)
                        {
                            Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C1C").Value;
                            SaveLine(npc, Main.npcChatText);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2);
                            CurrentTalk = 0;
                            TalkID = 0;
                            return;
                        }

                        if (RedeQuest.demonSpiritVar < 5)
                        {
                            if (NPC.downedPlantBoss)
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C1D").Value;
                            else
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C1").Value;
                        }
                        else
                        {
                            if (NPC.downedPlantBoss)
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C1E").Value;
                            else
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C1B").Value;
                            maxLines = 2;
                        }
                        SaveLine(npc, Main.npcChatText);
                        TalkID++;
                        if (TalkID >= maxLines)
                        {
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2);
                            CurrentTalk = 0;
                            TalkID = 0;
                        }
                        break;
                    case 2:
                        if (NPC.downedPlantBoss)
                            Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C2B").Value;
                        else
                            Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.C2").Value;
                        player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<GodslayerKey>());
                        if (RedeQuest.demonSpiritVar < 5)
                        {
                            RedeQuest.demonSpiritVar = 5;
                            RedeQuest.SyncData();
                        }
                        TalkID++;
                        if (TalkID >= maxLines)
                        {
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2);
                            CurrentTalk = 0;
                            TalkID = 0;
                        }
                        break;
                }
            }
        }
        public sealed class PresentButton_DemonSpirit : ChatButton
        {
            public override double Priority => 50.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonSpirit.Present").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonSpirit>() && !RedeGlobalButton.talkActive && !RedeQuest.DemonSpiritLeftFort && !RedeQuest.TemplarsLeft && player.HasItem(ItemType<Godslayer>());

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeBossDowned.GoldenGateway)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.PresentGodslayerB").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.PresentGodslayer").Value;
            }
        }
        public sealed class SkivixButton_DemonSpirit : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player)
            {
                string text = RedeQuest.DemonSpiritLeftFort ? "DialogueBox.DemonSpirit.Skivix" : "DialogueBox.DemonSpirit.WhatIsIt";
                return Mod.GetLocalization(text).Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonSpirit>() && !RedeGlobalButton.talkActive && (RedeQuest.skivixVar == 1 || RedeQuest.DemonSpiritLeftFort);

            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (RedeQuest.skivixVar is 15)
                    return Color.Gray;
                return RedeQuest.skivixVar is 14 ? RedeColor.TextPositive : !RedeQuest.DemonSpiritLeftFort ? RedeColor.QuestMarkerColour : null;
            }

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.DemonSpiritLeftFort)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.Skivix").Value;
                    if (RedeQuest.skivixVar is 14)
                    {
                        RedeWorld.Alignment += 1;
                        ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.DemonSpiritHappy"), 400, 30, 0, Color.DarkGoldenrod);

                        if (RedeQuest.skivixVar < 15)
                        {
                            RedeQuest.skivixVar = 15;
                            RedeQuest.SyncData();
                        }
                    }
                    return;
                }
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonSpirit.WhatIsIt").Value;

                Main.npcChatCornerItem = ItemType<FireBouquet>();
                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<FireBouquet>());

                if (RedeQuest.skivixVar < 2)
                {
                    RedeQuest.skivixVar = 2;
                    RedeQuest.SyncData();
                }
            }
        }
        public class OfferServiceButton_DemonSpirit : ChatButton
        {
            public override double Priority => 110.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.DemonSpirit.OfferService");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonSpirit>() && !RedeGlobalButton.talkActive && RedeQuest.demonSpiritVar < 4 && !RedeQuest.DemonSpiritLeftFort;
            public override Color? OverrideColor(NPC npc, Player player) => RedeWorld.GetAlignment() >= 0 ? Color.Gray : RedeColor.TextNegative;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeWorld.GetAlignment() >= 0)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.NoService");
                else
                {
                    RedeWorld.Alignment--;
                    ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.DemonSpiritJoined"), 180, 30, 0, Color.DarkGoldenrod);

                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit0, true);
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSpirit2, true);
                    if (RedeQuest.demonSpiritVar < 4)
                    {
                        RedeQuest.demonSpiritVar = 4;
                        RedeQuest.SyncData();
                    }

                    if (RedeBossDowned.GoldenGateway)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.YesServiceB");
                    else
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.YesService");
                }
            }
        }
        public class GiveLetterButton_DemonSpirit : ChatButton // Also Skivix Protest button
        {
            public override double Priority => 200.0;
            public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
            {
                DynamicSpriteFont font = FontAssets.MouseText.Value;
                int textLength = (int)font.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;

                position.X = (Main.screenWidth / 2) - 150 - (textLength / 2) + 300;
                position.Y += 56;
            }
            public override string Text(NPC npc, Player player)
            {
                if (RedeQuest.SkivixFindProtesters(player))
                    return Language.GetTextValue("Mods.Redemption.DialogueBox.DemonSpirit.SkivixsProtest");

                return Language.GetTextValue("Mods.Redemption.DialogueBox.Offer", Lang.GetItemNameValue(ItemType<DivorceLetter>()));
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonSpirit>() && !RedeGlobalButton.talkActive && (player.HasItem(ItemType<DivorceLetter>()) || RedeQuest.SkivixFindProtesters(player)) && !RedeQuest.DemonSpiritLeftFort;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                return RedeQuest.SkivixFindProtesters(player) ? null : RedeColor.TextCaution;
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (RedeQuest.SkivixFindProtesters(player))
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    if (RedeQuest.skivixVar is 10 or 11)
                    {
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.SkivixProtestRefuse");
                        if (RedeQuest.skivixVar < 12)
                        {
                            RedeQuest.skivixVar = 12;
                            RedeQuest.SyncData();
                        }
                    }
                    else
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -.2f, Volume = .5f }, npc.position);

                        npc.Redemption().HideAllButtons = true;
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.SkivixProtestAccept");
                        if (RedeQuest.skivixVar < 13)
                        {
                            RedeQuest.skivixVar = 13;
                            RedeQuest.SyncData();
                        }
                    }
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    SoundEngine.PlaySound(SoundID.Grab);
                    SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -.4f }, npc.position);

                    player.ConsumeItem(ItemType<DivorceLetter>());
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.DemonSpirit.DivorceLetter");

                    if (RedeQuest.skivixVar < 10)
                    {
                        RedeQuest.skivixVar = 10;
                        RedeQuest.SyncData();
                    }
                }
            }
        }
        #endregion
    }
}