using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.HM.Summon;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.PreHM;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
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
    public class SpiritZealot : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 15;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.boss = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.width = 32;
            NPC.height = 56;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.alpha = 255;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyInvasion;
            SpawnModBiomes = new int[1] { GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = CAVERN;
        }
        public override bool HasTalkButton() => true;
        public override bool HasCruxButton(Player player) => !player.HasItem(ItemType<CruxCardUndeadMages>());
        public override string CruxButtonText(Player player)
        {
            bool offering = player.HasItem(ItemID.SoulofNight);
            return request && offering ? Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritZealot.Offer") : Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override void CruxButton(Player player)
        {
            RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardUndeadMages>(), "SpiritZealot.NoCruxDialogue", "SpiritZealot.CruxDialogue", "SpiritZealot.OfferCruxDialogue", ref request, ItemID.SoulofLight, 5);
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<SunshardGreatstaff>(), ItemType<SunshardGreatstaff_Heavy>()], [ItemType<WaterRelicWeapon>(), ItemType<WaterRelicWeapon_Hydrophobic>()]]);

        public override string HasPortrait(Player player) => "Spirit";

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.SpiritZealot"))
            });
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Cave.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<SpiritZealotFigurine>()));
        }

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            NPC.LookAtEntity(player);

            NPC.velocity *= 0.94f;
            circleRot += .03f;

            if (AITimer == 0)
            {
                NPC.velocity.Y -= 4;

                for (int i = 0; i < 50; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center, 2, 2, DustID.DungeonSpirit, 0f, 0f, 100, default, 2);
                    Main.dust[dustIndex].velocity *= 5f;
                    Main.dust[dustIndex].noGravity = true;
                }
            }
            if (NPC.DespawnHandler(1, 20))
                return;

            switch (RedeQuest.spiritZealotVar)
            {
                case 0:
                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                    if (AITimer++ == 5 && !Main.dedServ)
                    {
                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.0");
                        string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.1");
                        string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.2");
                        string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.3");

                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.LightGoldenrodYellow, Color.DarkOrange, voice with { Pitch = .3f }, .02f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s2, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .05f, 2f, 0, false, bubble: Bubble))
                             .Add(new(NPC, s3, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .05f, 2f, 0, false, bubble: Bubble, endID: 1))
                             .Add(new(NPC, s4, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .03f, 2f, 0.5f, true, bubble: Bubble));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                    if (AITimer >= 2000)
                    {
                        if (RedeQuest.spiritZealotVar < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeQuest.spiritZealotVar = 1;
                            RedeQuest.SyncData();
                        }
                        AITimer = 60;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (!Main.dedServ)
                        Music = MusicID.OtherworldlyInvasion;

                    Vector2 hallCenter = (RedeGen.HallOfHeroesPoint.ToVector2() + new Vector2(67, 35)) * 16;
                    int circleRadius = 700;
                    NPCHelper.LockMoveRadius(hallCenter, Main.LocalPlayer, circleRadius, false);
                    for (int k = 0; k < 6; k++)
                    {
                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                        Vector2 vector;
                        vector.X = (float)(Math.Sin(angle) * circleRadius);
                        vector.Y = (float)(Math.Cos(angle) * circleRadius);
                        Dust dust2 = Main.dust[Dust.NewDust(hallCenter + vector, 2, 2, DustID.DungeonSpirit, 0f, 0f, 100, default, 2f)];
                        dust2.noGravity = true;
                        dust2.velocity = -NPC.DirectionTo(dust2.position) * 2f;
                    }

                    if (AITimer == 0)
                        SwapAnimation(PRECAST);
                    if (AITimer >= 60 && AITimer < 180)
                    {
                        circleScale += .01f;
                        circleScale = MathHelper.Min(circleScale, 1);
                    }
                    if (AITimer++ == 180)
                    {
                        SwapAnimation(CAST);
                        switch (TimerRand)
                        {
                            case 0:
                                for (int i = 0; i < 3; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => RedeGen.HallOfHeroesPoint + new Point16(72, 20),
                                        2 => RedeGen.HallOfHeroesPoint + new Point16(76, 20),
                                        _ => RedeGen.HallOfHeroesPoint + new Point16(80, 20),
                                    };
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X * 16, pos.Y * 16, NPCType<SkeletonDuelist>(), 0, 0, 0, 0, 4);
                                        Main.npc[index].lifeMax *= 2;
                                        Main.npc[index].life *= 2;
                                        Main.npc[index].damage *= 2;
                                        (Main.npc[index].ModNPC as SkeletonBase).BaseSpeedMultiplier *= 2;
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().Spirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust((pos.ToVector2() * 16) - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(195, 231, 231) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2() * 16);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos.ToVector2() * 16, DustID.IceTorch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                break;
                            case 1:
                                for (int i = 0; i < 3; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => RedeGen.HallOfHeroesPoint + new Point16(57, 36),
                                        2 => RedeGen.HallOfHeroesPoint + new Point16(56, 20),
                                        _ => RedeGen.HallOfHeroesPoint + new Point16(75, 36),
                                    };
                                    int type = i == 2 ? NPCType<MoonflareSkeleton>() : NPCType<CorpseWalkerPriest>();
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X * 16, pos.Y * 16, type, 0, 0, 0, 0, 1);
                                        Main.npc[index].lifeMax *= 3;
                                        Main.npc[index].life *= 3;
                                        Main.npc[index].damage *= 2;
                                        (Main.npc[index].ModNPC as SkeletonBase).HasEyes = true;
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().Spirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust((pos.ToVector2() * 16) - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(195, 231, 231) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2() * 16);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos.ToVector2() * 16, DustID.IceTorch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                break;
                            case 2:
                                for (int i = 0; i < 4; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => RedeGen.HallOfHeroesPoint + new Point16(93, 46),
                                        2 => RedeGen.HallOfHeroesPoint + new Point16(53, 36),
                                        3 => RedeGen.HallOfHeroesPoint + new Point16(75, 36),
                                        _ => RedeGen.HallOfHeroesPoint + new Point16(39, 46),
                                    };
                                    int type = i switch
                                    {
                                        2 => NPCType<SkeletonNoble>(),
                                        3 => NPCType<SkeletonFlagbearer>(),
                                        _ => NPCType<MoonflareSkeleton>(),
                                    };
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X * 16, pos.Y * 16, type, 0, 0, 0, 0, i < 2 ? 1 : 4);
                                        Main.npc[index].lifeMax *= 3;
                                        Main.npc[index].life *= 3;
                                        Main.npc[index].damage *= 2;
                                        (Main.npc[index].ModNPC as SkeletonBase).HasEyes = true;
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().Spirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust((pos.ToVector2() * 16) - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(195, 231, 231) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2() * 16);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos.ToVector2() * 16, DustID.IceTorch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                break;
                            case 3:
                                for (int i = 0; i < 7; i++)
                                {
                                    var pos = i switch
                                    {
                                        1 => RedeGen.HallOfHeroesPoint + new Point16(66, 47),
                                        2 => RedeGen.HallOfHeroesPoint + new Point16(79, 35),
                                        3 => RedeGen.HallOfHeroesPoint + new Point16(39, 46),
                                        4 => RedeGen.HallOfHeroesPoint + new Point16(94, 46),
                                        5 => RedeGen.HallOfHeroesPoint + new Point16(53, 20),
                                        6 => RedeGen.HallOfHeroesPoint + new Point16(68, 47),
                                        _ => RedeGen.HallOfHeroesPoint + new Point16(79, 20),
                                    };
                                    int type = i switch
                                    {
                                        3 or 4 or 5 => NPCType<CorpseWalkerPriest>(),
                                        6 => NPCType<SkeletonFlagbearer>(),
                                        _ => NPCType<MoonflareSkeleton>(),
                                    };
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int index = NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X * 16, pos.Y * 16, type, 0, 0, 0, 0, i != 6 ? 1 : 4);
                                        if (i == 1)
                                        {
                                            Main.npc[index].lifeMax *= 5;
                                            Main.npc[index].life *= 5;
                                            (Main.npc[index].ModNPC as SkeletonBase).BaseSpeedMultiplier *= 2;
                                        }
                                        else
                                        {
                                            Main.npc[index].lifeMax *= 3;
                                            Main.npc[index].life *= 3;
                                        }
                                        Main.npc[index].damage *= 2;
                                        (Main.npc[index].ModNPC as SkeletonBase).HasEyes = true;
                                        if (Main.npc[index].ModNPC is MoonflareSkeleton moonSkele)
                                        {
                                            moonSkele.HasCrown = true;
                                            moonSkele.HasHood = true;
                                        }
                                        Main.npc[index].GetGlobalNPC<SpecialNPC>().Spirit = true;
                                        Main.npc[index].netUpdate = true;
                                    }
                                    for (int v = 0; v < 20; v++)
                                    {
                                        int dust = Dust.NewDust((pos.ToVector2() * 16) - new Vector2(32, 54), 32, 54, DustType<GlowDust>(), 0, 0, 0, default, 1.5f);
                                        Main.dust[dust].noGravity = true;
                                        Color dustColor = new(195, 231, 231) { A = 0 };
                                        Main.dust[dust].color = dustColor;
                                    }
                                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, pos.ToVector2() * 16);
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                                    DustHelper.DrawDustImage(pos.ToVector2() * 16, DustID.IceTorch, 0.5f, "Redemption/Effects/DustImages/DemonShape", 3, true, 0);
                                }
                                break;
                        }
                    }
                    bool defeated = false;
                    if (AITimer >= 240 && AITimer % 10 == 0)
                    {
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (!npc.GetGlobalNPC<SpecialNPC>().Spirit)
                                continue;

                            npc.target = player.whoAmI;
                            npc.HitEffect(dmg: 1);
                        }
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (npc.GetGlobalNPC<SpecialNPC>().Spirit)
                            {
                                defeated = false;
                                break;
                            }
                            defeated = true;
                        }
                    }
                    if (AITimer >= 240 && defeated)
                    {
                        if (TimerRand >= 3)
                        {
                            AITimer = 10;
                            TimerRand = 0;
                            if (RedeQuest.spiritZealotVar < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.spiritZealotVar = 2;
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
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.4");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.5");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.6");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.7");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.SpiritZealot.8");

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .05f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.LightGoldenrodYellow, Color.DarkOrange, voice, .05f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 40)
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                            if (AITimer >= 4000)
                            {
                                Main.BestiaryTracker.Kills.RegisterKill(NPC);
                                NPC.NPCLoot();

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    if (RedeQuest.spiritZealotVar < 3)
                                    {
                                        RedeQuest.spiritZealotVar = 3;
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
            if (NPC.alpha > 60)
                NPC.alpha -= 10;
            else
            {
                NPC.alpha += Main.rand.Next(-10, 11);
                NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            }
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 4000;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "e1":
                    SwapAnimation(IDLE);
                    break;
                case "e2":
                    SwapAnimation(SURPRISE);
                    break;
                case "e3":
                    SwapAnimation(CROSS);
                    break;
                case "e4":
                    SwapAnimation(BOOK);
                    break;
                case "e5":
                    SwapAnimation(PRECAST);
                    break;
                case "e6":
                    SwapAnimation(CAST);
                    break;
            }
        }

        public int aniType;
        const short IDLE = 0, SURPRISE = 1, CROSS = 2, BOOK = 3, PRECAST = 4, CAST = 5;
        private void SwapAnimation(int type = 0)
        {
            NPC.frameCounter = 0;
            NPC.frame.Y = 0;
            aniType = type;
        }

        public override void FindFrame(int frameHeight)
        {
            if (++legFrameCounter > 10)
            {
                legFrameCounter = 0;
                legFrameY++;
                if (legFrameY >= 4)
                    legFrameY = 0;
            }
            switch (aniType)
            {
                default:
                    NPC.frame.Y = 0;
                    break;
                case SURPRISE:
                    if (NPC.frame.Y < frameHeight)
                        NPC.frame.Y = frameHeight;
                    if (++NPC.frameCounter > 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 4 * frameHeight)
                            NPC.frame.Y = 4 * frameHeight;
                    }
                    break;
                case CROSS:
                    NPC.frame.Y = 5 * frameHeight;
                    break;
                case BOOK:
                    if (NPC.frame.Y < 6 * frameHeight)
                        NPC.frame.Y = 6 * frameHeight;
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 8 * frameHeight)
                            NPC.frame.Y = 8 * frameHeight;
                    }
                    break;
                case PRECAST:
                    if (NPC.frame.Y < 9 * frameHeight)
                        NPC.frame.Y = 9 * frameHeight;
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 12 * frameHeight)
                            NPC.frame.Y = 9 * frameHeight;
                    }
                    break;
                case CAST:
                    if (NPC.frame.Y < 13 * frameHeight)
                        NPC.frame.Y = 13 * frameHeight;
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 14 * frameHeight)
                            NPC.frame.Y = 14 * frameHeight;
                    }
                    break;
            }
        }
        public static bool request;
        public static bool requestTome;
        public static int TalkID;

        public override bool CanChat()
        {
            return RedeQuest.spiritZealotVar >= 3;
        }
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            string s = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritZealot.Chat0");
            if (RedeQuest.spiritZealotVar >= 4)
                s = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritZealot.Chat1");

            if (Main.netMode != NetmodeID.MultiplayerClient && RedeQuest.spiritZealotVar < 4)
            {
                RedeQuest.spiritZealotVar = 4;
                RedeQuest.SyncData();
            }
            return s;
        }
        private float circleScale;
        private float circleRot;

        Asset<Texture2D> legsTex;
        int legFrameY;
        int legFrameCounter;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center + new Vector2(6 * NPC.spriteDirection, -6);
            legsTex ??= Request<Texture2D>(Texture + "_Tail");
            Rectangle legRect = legsTex.Frame(1, 4, 0, legFrameY);
            Vector2 legOrigin = legRect.Size() / 2;

            if (NPC.IsABestiaryIconDummy)
            {
                spriteBatch.Draw(legsTex.Value, pos + new Vector2(-3 * NPC.spriteDirection, 35) - screenPos, legRect, Color.White with { A = 200 }, NPC.rotation, legOrigin, NPC.scale, 0, 0);
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, Color.White with { A = 200 }, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, 0, 0);
                return false;
            }
            if (circleScale > 0)
            {
                Texture2D circleAni = Request<Texture2D>(Texture + "_Circle").Value;
                Vector2 origin = new(circleAni.Width / 2f, circleAni.Height / 2f);
                spriteBatch.Draw(circleAni, NPC.Center - screenPos, null, NPC.GetAlpha(Color.White) * .4f, circleRot, origin, circleScale * .66f, effects, 0);
                spriteBatch.Draw(circleAni, NPC.Center - screenPos, null, NPC.GetAlpha(Color.White) * .2f, -circleRot, origin, circleScale / 3, effects, 0);
            }

            Asset<Texture2D> bigFlareAni = CommonTextures.BigFlare;
            Vector2 origin2 = bigFlareAni.Size() / 2f;
            spriteBatch.Draw(bigFlareAni.Value, NPC.Center - screenPos, null, NPC.GetAlpha(new Color(195, 231, 231)) * .6f, 0, origin2, NPC.scale * NPC.Opacity * .8f, effects, 0);

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i] + new Vector2(6 * NPC.spriteDirection, -6);
                spriteBatch.Draw(legsTex.Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(-3 * NPC.spriteDirection, 35), legRect, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }) * .5f, NPC.rotation, legOrigin, NPC.scale, effects, 0);
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, oldPos + NPC.Size / 2f - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }) * .5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            }
            spriteBatch.Draw(legsTex.Value, pos + new Vector2(-3 * NPC.spriteDirection, 35) - screenPos, legRect, NPC.ColorTintedAndOpacity(Color.White with { A = 200 }), NPC.rotation, legOrigin, NPC.scale, effects, 0);
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 200 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }

        public sealed class Button0_SpiritZealot : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritZealot>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritZealot.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritZealot0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritZealot.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritZealot0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_SpiritZealot : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritZealot>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => TalkID > 0 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritZealot0);

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritZealot.B0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritZealot1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritZealot.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritZealot1);
            }
        }
        public sealed class Button2_SpiritZealot : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritZealot>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritZealot.C0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritZealot2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritZealot.C0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritZealot2);
            }
        }
        public sealed class SpellTomeButton_Buck : ChatButton
        {
            public override double Priority => 20.0;
            public override string Text(NPC npc, Player player)
            {
                bool offering = player.HasItem(ItemID.SpellTome);
                return request && offering ? Language.GetTextValue("Mods.Redemption.DialogueBox.Offer", Lang.GetItemNameValue(ItemID.SpellTome)) : Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritZealot.Blessing");
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SpiritZealot>() && !RedeGlobalButton.talkActive && !player.HasItem(ItemType<RenounceDarkness>());
            public override Color? OverrideColor(NPC npc, Player player) => null;

            public override void OnClick(NPC npc, Player player)
            {
                if (!request || !player.HasItem(ItemID.SpellTome))
                {
                    request = true;
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatCornerItem = ItemID.SpellTome;
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritZealot.Blessing");
                    return;
                }
                SoundEngine.PlaySound(CustomSounds.Saint9.WithVolumeScale(.4f));
                if (player.ConsumeItem(ItemID.SpellTome))
                {
                    Main.npcChatCornerItem = ItemType<RenounceDarkness>();
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritZealot.Blessing2");
                    player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<RenounceDarkness>());
                }
            }
        }
    }
}