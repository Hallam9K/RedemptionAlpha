using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Donator.Lizzy;
using Redemption.Items.Lore;
using Redemption.Items.Materials.HM;
using Redemption.Items.Quest.KingSlayer;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.NPCs.Bosses.KSIII.Friendly;
using Redemption.Tiles.Furniture.SlayerShip;
using Redemption.Tiles.Tiles;
using Redemption.UI.Dialect;
using Redemption.Walls;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Friendly
{
    public class KS3Sitting : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("King Slayer III");
            Main.npcFrameCount[NPC.type] = 7;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);
            BetterDialogue.BetterDialogue.RegisterShoppableNPC(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 56;
            NPC.height = 82;
            NPC.lifeMax = 999;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;

            DialogueBoxStyle = SLAYER;
        }
        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(3);
        public override HangingButtonParams RightHangingButton(Player player) => new(3);
        public override string HasPortrait(Player player) => Redemption.AprilFools ? "Slayer2" : "Slayer";

        public override bool UsesPartyHat() => true;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;
        public override bool CheckActive()
        {
            return false;
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(glow, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (Terraria.GameContent.Events.BirthdayParty.PartyIsUp)
            {
                Asset<Texture2D> hat = Request<Texture2D>("Terraria/Images/Item_" + ItemID.PartyHat);
                var offset = (NPC.frame.Y / 88) switch
                {
                    3 => 2,
                    4 => 2,
                    _ => 0,
                };
                Vector2 origin = new(hat.Value.Width / 2f, hat.Value.Height / 2f);
                spriteBatch.Draw(hat.Value, NPC.Center - new Vector2(1 - offset * NPC.spriteDirection, 48) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            }
        }
        public override void AI()
        {
            if (RedeBossDowned.downedOmega3 || RedeBossDowned.downedNebuleus || RedeBossDowned.GoldenGateway)
                NPC.active = false;

            NPC.direction = 1;
            if (NPC.AnyNPCs(NPCType<KS3>()) || NPC.AnyNPCs(NPCType<KS3_Friendly>()))
            {
                for (int i = 0; i < 15; i++)
                {
                    int dustIndex = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y), NPC.width, NPC.height, DustID.Frost, 0f, 0f, 100, default, 1.5f);
                    Main.dust[dustIndex].velocity *= 3f;
                }
                NPC.active = false;
            }
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile lizzy = Main.projectile[i];
                if (!lizzy.active || lizzy.type != ProjectileType<LizzyPet>())
                    continue;

                if (lizzy.frame != 8)
                    continue;

                if (NPC.localAI[0]++ % 500 == 0)
                    EmoteBubble.NewBubble(1, new WorldUIAnchor(NPC), 120);
            }
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.homeless = false;
                NPC.homeTileX = -1;
                NPC.homeTileY = -1;
                NPC.netUpdate = true;
            }
            AITimer++;
            if (AITimer >= 300 && AITimer <= 370)
            {
                NPC.frameCounter++;
                if (NPC.frameCounter >= 10)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += 88;
                    if (NPC.frame.Y > 6 * 88)
                        NPC.frame.Y = 0;
                }
                if (AITimer >= 370)
                {
                    NPC.frame.Y = 0;
                    AITimer = 0;
                }
                if (AITimer == 330)
                    NPC.Shoot(new Vector2(NPC.Center.X - 80, NPC.Center.Y - 50), ProjectileType<KS3Sitting_Hologram>(), 0, Vector2.Zero, Main.rand.Next(4));
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                AITimer++;
                if (AITimer >= 300 && AITimer <= 370)
                {
                    NPC.frameCounter++;
                    if (NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += 88;
                        if (NPC.frame.Y > 6 * 88)
                            NPC.frame.Y = 0;
                    }
                    if (AITimer >= 370)
                    {
                        NPC.frame.Y = 0;
                        AITimer = 0;
                    }
                    if (AITimer == 330)
                        NPC.Shoot(new Vector2(NPC.Center.X - 80, NPC.Center.Y - 50), ProjectileType<KS3Sitting_Hologram>(), 0, Vector2.Zero, Main.rand.Next(4));
                }
            }
        }
        public override void AddShops()
        {
            var npcShop = new NPCShop(Type)
                .Add<Datalog>()
                .Add<Datalog2>()
                .Add<Datalog3>()
                .Add<Datalog4>()
                .Add<Datalog5>()
                .Add<Datalog6>()
                .Add<Datalog7>()
                .Add<Datalog8>()
                .Add<Datalog9>()
                .Add<Datalog10>()
                .Add<Datalog11>()
                .Add<Datalog12>()
                .Add<Datalog13>()
                .Add<Datalog14>()
                .Add<Datalog15>()
                .Add<Datalog16>()
                .Add<Datalog17>()
                .Add<Datalog18>()
                .Add<Datalog19>()
                .Add<Datalog20>()
                .Add<Datalog21>()
                .Add<Datalog22>()
                .Add<Datalog24>()
                .Add<Datalog25>()
                .Add<Datalog26>()
                .Add<Datalog27>()
                .Add<Datalog28>();

            npcShop.Register();
        }

        public static int TalkID;
        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeBossDowned.downedSlayer && !Main.LocalPlayer.InModBiome<SlayerShipBiome>())
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.NotInShipDialogue"));
            else
            {
                if (RedeQuest.slayerRep >= 2)
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue1"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue2"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue3"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue4"));
                }
                else if (RedeQuest.slayerRep >= 4)
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue5"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue6"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue7"));
                }
                else
                {
                    if (player.IsFullTBot())
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue8TBot"));
                    else
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue8"));

                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue9"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue10"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue11"));
                }
                if (NPC.downedMoonlord)
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue12"), 3);

                if (BasePlayer.HasHelmet(player, ItemType<KingSlayerMask>(), true))
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue13"));
                if (BasePlayer.HasHelmet(player, ItemType<AndroidHead>(), true) || BasePlayer.HasHelmet(player, ItemType<AndroidHead2>(), true) || BasePlayer.HasHelmet(player, ItemType<AndroidHead3>(), true))
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.DialogueAndroidHead"), 2);

                if (player.wellFed && RedeQuest.slayerRep < 2)
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue14"));
                if (player.RedemptionPlayerBuff().ChickenForm)
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Dialogue15"));
            }
            return chat;
        }

        #region Buttions
        public sealed class OfferUraniumButton_KS3 : ChatButton
        {
            public override double Priority => 8.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.KS3.Offer");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<KS3Sitting>() && !RedeGlobalButton.talkActive && RedeQuest.slayerRep == 0;
            public override Color? OverrideColor(NPC npc, Player player) => player.HasItem(ItemType<Uranium>()) ? RedeColor.QuestMarkerColour : Color.Gray;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                if (player.ConsumeItem(ItemType<Uranium>()))
                {
                    WeightedRandom<string> chat = new(Main.rand);
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.UraniumDialogue1"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.UraniumDialogue2"));
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.KS3.UraniumDialogue3"));
                    Main.npcChatText = chat;

                    player.QuickSpawnItem(npc.GetSource_Loot(), ItemID.SilverCoin, 20);

                    RedeQuest.slayerRep++;
                    RedeQuest.SyncData();

                    CombatText.NewText(npc.getRect(), Color.LightCyan, Language.GetTextValue("Mods.Redemption.DialogueBox.New"), true, false);
                    SoundEngine.PlaySound(SoundID.Chat);
                }
                else
                {
                    Main.npcChatCornerItem = ItemType<Uranium>();
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.NoUraniumDialogue3");
                }
            }
        }
        public sealed class Button0_KS3 : HangingButtonBase
        {
            public override int NPCType => NPCType<KS3Sitting>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.KS3.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                if (TalkID == 0)
                {
                    if (RedeQuest.slayerRep >= 1 && RedeQuest.slayerRep < 4)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.A0B");
                    else if (RedeQuest.slayerRep >= 4)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.A0C");
                    else
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.A0");
                }
                else
                {
                    if (RedeQuest.slayerRep == 1)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.A1B");
                    else if (RedeQuest.slayerRep >= 2 && RedeQuest.slayerRep < 4)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.A1C");
                    else if (RedeQuest.slayerRep >= 4)
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.A1D");
                    else
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.A1");
                }
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer0);
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_KS3 : HangingButtonBase
        {
            public override int NPCType => NPCType<KS3Sitting>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.slayerRep > 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.KS3.1").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.slayerRep == 2)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.KS3.1B").Value;
                else if (RedeQuest.slayerRep >= 3)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.KS3.1C").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.KS3.1").Value;

                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer1);
            }
        }
        public sealed class Button2_KS3 : HangingButtonBase
        {
            public override int NPCType => NPCType<KS3Sitting>();
            public override int YOffset => 2;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.slayerRep > 0 && Main.LocalPlayer.Redemption().foundHall;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.KS3.2").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.slayerRep == 2)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.KS3.2B").Value;
                else if (RedeQuest.slayerRep == 3)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.KS3.2C").Value;
                else if (RedeQuest.slayerRep >= 4)
                    Main.npcChatText = Main.rand.NextBool(3) ? Mod.GetLocalization("Dialogue.KS3.2E").Value : Mod.GetLocalization("Dialogue.KS3.2D").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.KS3.2").Value;

                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer2);
            }
        }
        public sealed class Button3_KS3 : HangingButtonBase
        {
            public override int NPCType => NPCType<KS3Sitting>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.slayerRep > 0 && Main.LocalPlayer.Redemption().foundLab;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.KS3.3").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.slayerRep >= 4)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.3B");
                else
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.3");

                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer3);
            }
        }
        public sealed class Button4_KS3 : HangingButtonBase
        {
            public override int NPCType => NPCType<KS3Sitting>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.slayerRep > 0 && Main.LocalPlayer.Redemption().foundLab;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.KS3.4").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer4) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.slayerRep >= 2 && RedeQuest.slayerRep < 4)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.4B");
                else if (RedeQuest.slayerRep >= 4)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.4C");
                else
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.4");

                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer4);
            }
        }
        public sealed class Button5_KS3 : HangingButtonBase
        {
            public override int NPCType => NPCType<KS3Sitting>();
            public override int YOffset => 2;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => RedeQuest.slayerRep > 0 && RedeBossDowned.downedSeed;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.KS3.5").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer5) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.slayerRep >= 2 && RedeQuest.slayerRep < 4)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.5B");
                else if (RedeQuest.slayerRep >= 4)
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.5C");
                else
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.5");

                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer5);
            }
        }
        public sealed class QuestButton_KS3 : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Quest");
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (RedeQuest.slayerRep == 3 && player.HasItem(ItemType<SlayerShipEngine>()))
                    return RedeColor.TextPositive;

                return RedeQuest.slayerRep >= 4 ? null : RedeColor.QuestMarkerColour;
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<KS3Sitting>() && !RedeGlobalButton.talkActive && RedeQuest.slayerRep != 0;
            public override void OnClick(NPC npc, Player player)
            {
                switch (RedeQuest.slayerRep)
                {
                    case 1:
                        SoundEngine.PlaySound(SoundID.MenuTick);
                        if (player.ConsumeItem(ItemType<SlayerWiringKit>()))
                        {
                            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest1CompleteDialogue");

                            player.QuickSpawnItem(npc.GetSource_Loot(), ItemID.GoldCoin, 4);

                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer1, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer2, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer4, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer5, true);
                            CombatText.NewText(npc.getRect(), Color.LightCyan, Language.GetTextValue("Mods.Redemption.DialogueBox.New"), true, false);
                            SoundEngine.PlaySound(SoundID.Chat);

                            Dictionary<Color, int> colorToTile = new()
                            {
                                [new Color(150, 150, 150)] = -2,
                                [Color.Black] = -1
                            };
                            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShipFix1");
                            Point origin = RedeGen.slayerShipPoint.ToPoint();
                            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile);
                            gen.Generate(origin.X, origin.Y, false, true);

                            RedeQuest.slayerRep++;
                            RedeQuest.SyncData();

                            return;
                        }
                        else
                        {
                            Main.npcChatCornerItem = ItemType<SlayerWiringKit>();
                            Main.npcChatText = QuestChat(npc);
                        }
                        break;
                    case 2:
                        SoundEngine.PlaySound(SoundID.MenuTick);
                        if (player.ConsumeItem(ItemType<SlayerHullPlating>()))
                        {
                            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest2CompleteDialogue");

                            player.QuickSpawnItem(npc.GetSource_Loot(), ItemID.GoldCoin, 8);

                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer1, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer2, true);
                            CombatText.NewText(npc.getRect(), Color.LightCyan, Language.GetTextValue("Mods.Redemption.DialogueBox.New"), true, false);
                            SoundEngine.PlaySound(SoundID.Chat);

                            Dictionary<Color, int> colorToTile = new()
                            {
                                [new Color(0, 255, 255)] = TileType<SlayerShipPanelTile>(),
                                [new Color(255, 0, 255)] = TileType<ShipGlassTile>(),
                                [new Color(150, 150, 150)] = -2,
                                [Color.Black] = -1
                            };
                            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShipFix2");
                            Point origin = RedeGen.slayerShipPoint.ToPoint();
                            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile);
                            gen.Generate(origin.X, origin.Y, false, true);

                            RedeQuest.slayerRep++;
                            RedeQuest.SyncData();

                            return;
                        }
                        else
                        {
                            Main.npcChatCornerItem = ItemType<SlayerHullPlating>();
                            Main.npcChatText = QuestChat(npc);
                        }
                        break;
                    case 3:
                        SoundEngine.PlaySound(SoundID.MenuTick);

                        if (player.ConsumeItem(ItemType<SlayerShipEngine>()))
                        {
                            Main.npcChatCornerItem = ItemType<MemoryChip>();
                            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest3CompleteDialogue");

                            player.QuickSpawnItem(npc.GetSource_Loot(), ItemID.GoldCoin, 12);
                            player.QuickSpawnItem(npc.GetSource_Loot(), ItemType<MemoryChip>());

                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer0, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer2, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer3, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer4, true);
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.KingSlayer5, true);
                            CombatText.NewText(npc.getRect(), Color.LightCyan, Language.GetTextValue("Mods.Redemption.DialogueBox.New"), true, false);
                            SoundEngine.PlaySound(SoundID.Chat);

                            Dictionary<Color, int> colorToTile = new()
                            {
                                [new Color(0, 255, 255)] = TileType<SlayerShipPanelTile>(),
                                [new Color(255, 0, 255)] = TileType<ShipGlassTile>(),
                                [new Color(150, 150, 150)] = -2,
                                [Color.Black] = -1
                            };
                            Dictionary<Color, int> colorToWall = new()
                            {
                                [new Color(0, 255, 0)] = WallType<SlayerShipPanelWallTile>(),
                                [Color.Black] = -1
                            };

                            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShipFix2");
                            TexGenData texWalls = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShipWallsFix");
                            Point origin = RedeGen.slayerShipPoint.ToPoint();
                            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWalls, colorToWall);
                            gen.Generate(origin.X, origin.Y, false, true);

                            RedeWorld.Alignment += 2;

                            RedeQuest.slayerRep++;
                            RedeQuest.SyncData();
                        }
                        else
                        {
                            Main.npcChatCornerItem = ItemType<SlayerShipEngine>();
                            Main.npcChatText = QuestChat(npc);
                            SoundEngine.PlaySound(SoundID.MenuTick);
                        }
                        break;
                    default:
                        Main.npcChatText = QuestChat(npc);
                        SoundEngine.PlaySound(SoundID.Chat);
                        break;
                }
            }
            public static string QuestChat(NPC npc)
            {
                bool foundCyberFabricator = false;
                for (int x = -10; x <= 10; x++)
                {
                    for (int y = 0; y <= 40; y++)
                    {
                        Point tileToNPC = npc.Center.ToTileCoordinates();
                        int type = Framing.GetTileSafely(tileToNPC.X + x, tileToNPC.Y + y).TileType;
                        if (type == TileType<SlayerFabricatorTile>())
                        {
                            foundCyberFabricator = true;
                            break;
                        }
                    }
                }

                string line1Ext = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest1DialogueB");
                if (foundCyberFabricator)
                    line1Ext = Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest1DialogueA");

                    return RedeQuest.slayerRep switch
                    {
                        2 => Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest2Dialogue"),
                        3 => Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest3Dialogue"),
                        4 => Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest4Dialogue"),
                        _ => Language.GetTextValue("Mods.Redemption.Dialogue.KS3.Quest1Dialogue", line1Ext),
                    };
            }
        }
        #endregion
    }
}