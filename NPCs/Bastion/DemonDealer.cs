using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Items.Usable;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.UI;
using Redemption.UI.Dialect;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.UI;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion
{
    public class DemonDealer : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = NPC.Hitbox;
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 48;
            NPC.height = 46;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            sittingLDemonType = Main.rand.Next(10);
            sittingRDemonType = Main.rand.Next(10);
            bigDemonType = Main.rand.Next(30);

            DialogueBoxStyle = DEMON;
        }

        public override bool HasRightHangingButton(Player player) => !RedeGlobalButton.talkActive;
        public override HangingButtonParams RightHangingButton(Player player) => new(3);
        public override string HasPortrait(Player player)
        {
            if (NPC.ai[0] == 6)
                return "Swindler";
            return "";
        }

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

        public Point16 Parent
        {
            get => new((int)NPC.ai[1], (int)NPC.ai[2]);
            set
            {
                NPC.ai[1] = value.X;
                NPC.ai[2] = value.Y;
            }
        }
        public override void AI()
        {
            if ((RedeQuest.eymenVar == 13 || RedeQuest.BastionRaidEvent || RedeQuest.BastionDefend) && (sittingLDemonType < 10 || sittingRDemonType < 10))
            {
                if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1200 * 1200)
                    Main.BlackFadeIn = 255;
                sittingLDemonType = 10;
                sittingRDemonType = 10;
            }

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            if (RedeQuest.TemplarsLeft)
            {
                NPC.ai[0] = 6;
                sittingLDemonType = 8;
                sittingRDemonType = 4;
                bigDemonType = 1;
            }

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            if (!Framing.GetTileSafely(Parent).HasTile || (Framing.GetTileSafely(Parent).TileType != TileType<BigCasinoTable1Tile>() && Framing.GetTileSafely(Parent).TileType != TileType<BigCasinoTable2Tile>()))
            {
                NPC.active = false;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frame.X = (int)NPC.ai[0];

            switch ((int)NPC.ai[0])
            {
                default:
                    if (NPC.frame.Y > 0)
                    {
                        if (++NPC.frameCounter >= 5)
                        {
                            NPC.frameCounter = 0;
                            if (++NPC.frame.Y > 7)
                                NPC.frame.Y = 0;
                        }
                    }
                    else
                    {
                        if (++NPC.frameCounter >= 30)
                        {
                            NPC.frameCounter = 0;
                            if (Main.rand.NextBool(6))
                                NPC.frame.Y = 1;
                        }
                    }
                    break;
                case 5:
                    if (NPC.frame.Y > 0)
                    {
                        if (Main.LocalPlayer.talkNPC == NPC.whoAmI)
                        {
                            if (NPC.frame.Y < 6)
                                NPC.frame.Y = 6;

                            if (++NPC.frameCounter >= 10)
                            {
                                NPC.frameCounter = 0;
                                if (++NPC.frame.Y > 7)
                                    NPC.frame.Y = 0;
                            }
                            break;
                        }
                        if (++NPC.frameCounter >= 10)
                        {
                            NPC.frameCounter = 0;
                            if (++NPC.frame.Y > 5)
                                NPC.frame.Y = 3;
                        }
                    }
                    else
                    {
                        if (Main.LocalPlayer.talkNPC == NPC.whoAmI)
                            break;
                        if (++NPC.frameCounter >= 180)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y = 1;
                        }
                    }
                    break;
                case 6:
                    if (++NPC.frameCounter >= 15)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 5)
                            NPC.frame.Y = 0;
                    }
                    break;
            }
            if (sittingLDemonFrame > 0)
            {
                if (++sittingLDemonFrameCounter >= 5)
                {
                    sittingLDemonFrameCounter = 0;
                    if (++sittingLDemonFrame > 5)
                        sittingLDemonFrame = 0;
                }
            }
            else
            {
                if (++sittingLDemonFrameCounter >= 30)
                {
                    sittingLDemonFrameCounter = 0;
                    if (Main.rand.NextBool(6))
                        sittingLDemonFrame = 1;
                }
            }
            if (sittingRDemonFrame > 0)
            {
                if (++sittingRDemonFrameCounter >= 5)
                {
                    sittingRDemonFrameCounter = 0;
                    if (++sittingRDemonFrame > 5)
                        sittingRDemonFrame = 0;
                }
            }
            else
            {
                if (++sittingRDemonFrameCounter >= 30)
                {
                    sittingRDemonFrameCounter = 0;
                    if (Main.rand.NextBool(6))
                        sittingRDemonFrame = 1;
                }
            }

            if (++bigDemonFrameCounter >= 5)
            {
                bigDemonFrameCounter = 0;
                if (++bigDemonFrame >= 5)
                    bigDemonFrame = 0;
            }
        }

        int sittingLDemonType;
        int sittingRDemonType;
        int sittingLDemonFrame;
        int sittingRDemonFrame;
        int sittingLDemonFrameCounter;
        int sittingRDemonFrameCounter;
        int bigDemonType;
        int bigDemonFrame;
        int bigDemonFrameCounter;
        Asset<Texture2D> gamblers;
        Asset<Texture2D> gamblers2;
        Asset<Texture2D> bigDemon;
        Asset<Texture2D> bigDemonGlow;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle frame = texture.Frame(7, 8, NPC.frame.X, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int offset = 0;
            if (NPC.ai[0] == 6)
                offset = 12;

            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(offset, 3) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            gamblers ??= Request<Texture2D>("Redemption/NPCs/Bastion/DemonGambler");
            gamblers2 ??= Request<Texture2D>("Redemption/NPCs/Bastion/DemonGambler2");
            bigDemon ??= Request<Texture2D>("Redemption/NPCs/Bastion/DemonGambler_Big");
            bigDemonGlow ??= Request<Texture2D>("Redemption/NPCs/Bastion/DemonGambler_Big_Glow");

            Asset<Texture2D> gambler = sittingLDemonType < 4 ? gamblers : gamblers2;

            Rectangle demonRect = gambler.Frame(4, 6, sittingLDemonType < 4 ? sittingLDemonType : sittingLDemonType - 4, sittingLDemonFrame);
            Vector2 demonPos;
            Color demonColor;

            if (sittingLDemonType < 8)
            {
                if (bigDemonType == 0)
                {
                    demonRect = bigDemon.Frame(1, 5, 0, bigDemonFrame);
                    demonPos = NPC.Center - new Vector2(82, 75);
                    demonColor = Lighting.GetColor(demonPos.ToTileCoordinates(), Color.White);
                    spriteBatch.Draw(bigDemon.Value, demonPos - Main.screenPosition, demonRect, demonColor, 0, Vector2.Zero, 1f, 0, 1f);
                    spriteBatch.Draw(bigDemonGlow.Value, demonPos - Main.screenPosition, demonRect, Color.White, 0, Vector2.Zero, 1f, 0, 1f);
                }
                else
                {
                    demonPos = NPC.Center - new Vector2(66, 17);
                    demonColor = Lighting.GetColor(demonPos.ToTileCoordinates(), Color.White);
                    spriteBatch.Draw(gambler.Value, demonPos - Main.screenPosition, demonRect, demonColor, 0, Vector2.Zero, 1f, 0, 1f);
                }
            }

            gambler = sittingRDemonType < 4 ? gamblers : gamblers2;
            demonRect = gambler.Frame(4, 6, sittingRDemonType < 4 ? sittingRDemonType : sittingRDemonType - 4, sittingRDemonFrame);

            if (sittingRDemonType < 8)
            {
                if (bigDemonType == 10)
                {
                    demonRect = bigDemon.Frame(1, 5, 0, bigDemonFrame);
                    demonPos = NPC.Center - new Vector2(14, 75);
                    demonColor = Lighting.GetColor(demonPos.ToTileCoordinates(), Color.White);
                    spriteBatch.Draw(bigDemon.Value, demonPos - Main.screenPosition, demonRect, demonColor, 0, Vector2.Zero, 1f, SpriteEffects.FlipHorizontally, 1f);
                    spriteBatch.Draw(bigDemonGlow.Value, demonPos - Main.screenPosition, demonRect, Color.White, 0, Vector2.Zero, 1f, SpriteEffects.FlipHorizontally, 1f);
                }
                else
                {
                    demonPos = NPC.Center - new Vector2(-14, 17);
                    demonColor = Lighting.GetColor(demonPos.ToTileCoordinates(), Color.White);
                    spriteBatch.Draw(gambler.Value, demonPos - Main.screenPosition, demonRect, demonColor, 0, Vector2.Zero, 1f, SpriteEffects.FlipHorizontally, 1f);
                }
            }
        }

        public override string GetChat()
        {
            if (NPC.ai[0] == 6)
            {
                Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<ShadyDemon>()]);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonSwindlerAccept);
            }

            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            switch (NPC.ai[0])
            {
                default:
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.2").Value);
                    if (NPC.ai[0] == 3)
                        chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.Rare").Value, .1f);
                    else
                        chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.Rare2").Value, .1f);
                    break;
                case 2:
                    if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                        return Mod.GetLocalization("Dialogue.DemonDealer.Shy.Raid").Value;

                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Shy.0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Shy.1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Shy.2").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Shy.Rare").Value, .1f);
                    break;
                case 1 or 4:
                    if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                    {
                        if (NPC.ai[0] == 4)
                            return Mod.GetLocalization("Dialogue.DemonDealer.Silly.Raid").Value;
                        return Mod.GetLocalization("Dialogue.DemonDealer.Silly.Raid2").Value;
                    }

                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Silly.0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Silly.1").Value);
                    if (NPC.ai[0] == 4)
                        chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Silly.Rare").Value, .1f);
                    else
                        chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Silly.Rare2").Value, .1f);
                    break;
                case 5:
                    if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                        return Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.Raid").Value;

                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.2").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.Rare").Value, .1f);
                    break;
                case 6:
                    chat.Add(Mod.GetLocalization("Dialogue.ShadyDemon.Chat3").Value);
                    break;
            }
            return chat;
        }
        public sealed class BlackjackButton : ChatButton
        {
            public override double Priority => 5.0;

            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonDealer.Blackjack").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonDealer>() && !RedeGlobalButton.talkActive;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.MenuOpen);
                Main.CloseNPCChatOrSign();
                FadeEffect.StartFadeIn(.098, true);
                if (!Main.dedServ)
                {
                    UISystem.SetInactive<TradeUI>();
                    IngameFancyUI.OpenUIState(RedeSystem.Instance.BlackjackUIElement);
                }
            }
        }
        public sealed class Chips10Button : ChatButton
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
                string price = Mod.GetLocalization("DialogueBox.DemonDealer.ChipsPrice").Value;
                if (RedeWorld.GetAlignment() < 0)
                    price = Mod.GetLocalization("DialogueBox.DemonDealer.ChipsFree").Value;

                if (player.Redemption().runeChipCount > 1000 - 10)
                {
                    int daysRemain = player.Redemption().runeChipCD;
                    return Mod.GetLocalization("DialogueBox.DemonDealer.ChipsCap").WithFormatArgs(daysRemain).Value;
                }

                return Mod.GetLocalization("DialogueBox.DemonDealer.Chips").WithFormatArgs(price).Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonDealer>() && !RedeGlobalButton.talkActive;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (player.Redemption().runeChipCount > 1000 - 10)
                    return Color.Gray;

                if (RedeWorld.GetAlignment() < 0)
                    return null;

                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new Color((byte)(224f * mouseTextColorFactor), (byte)(201f * mouseTextColorFactor), (byte)(92f * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (player.Redemption().runeChipCount > 1000 - 10)
                    return;

                if (RedeWorld.GetAlignment() < 0)
                {
                    Main.npcChatText = npc.ai[0] switch
                    {
                        2 => Mod.GetLocalization("Dialogue.DemonDealer.Shy.ChipsB").Value,
                        1 or 4 => Mod.GetLocalization("Dialogue.DemonDealer.Silly.ChipsB").Value,
                        5 => Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.ChipsB").Value,
                        _ => Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsB").Value,
                    };

                    SoundEngine.PlaySound(SoundID.Grab, npc.position);
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 10);
                    player.Redemption().runeChipCount += 10;
                }
                else
                {
                    if (Main.LocalPlayer.BuyItem(10000))
                    {
                        switch (npc.ai[0])
                        {
                            default:
                                if (npc.ai[0] == 3)
                                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsG").Value;
                                else
                                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsG2").Value;
                                break;
                            case 2:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Shy.ChipsG").Value;
                                break;
                            case 1 or 4:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Silly.ChipsG").Value;
                                break;
                            case 5:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.ChipsG").Value;
                                break;
                        }

                        SoundEngine.PlaySound(SoundID.Grab, npc.position);
                        player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 10);
                        player.Redemption().runeChipCount += 10;
                    }
                }

                if (player.Redemption().runeChipCD <= 0)
                    player.Redemption().runeChipCD = 3;
            }
        }
        public sealed class Chips100Button : ChatButton
        {
            public override double Priority => 200.0;
            public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
            {
                DynamicSpriteFont font = FontAssets.MouseText.Value;
                int textLength = (int)font.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;

                position.X = (Main.screenWidth / 2) - 150 - (textLength / 2) + 300;
                position.Y += 56 + (46 * 1);
            }
            public override string Text(NPC npc, Player player)
            {
                string price = Mod.GetLocalization("DialogueBox.DemonDealer.Chips2Price").Value;
                if (RedeWorld.GetAlignment() < 0)
                    price = Mod.GetLocalization("DialogueBox.DemonDealer.ChipsFree").Value;

                if (player.Redemption().runeChipCount > 1000 - 100)
                {
                    int daysRemain = player.Redemption().runeChipCD;
                    return Mod.GetLocalization("DialogueBox.DemonDealer.ChipsCap").WithFormatArgs(daysRemain).Value;
                }

                return Mod.GetLocalization("DialogueBox.DemonDealer.Chips2").WithFormatArgs(price).Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonDealer>() && !RedeGlobalButton.talkActive;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (player.Redemption().runeChipCount > 1000 - 100)
                    return Color.Gray;

                if (RedeWorld.GetAlignment() < 0)
                    return null;

                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new Color((byte)(224f * mouseTextColorFactor), (byte)(201f * mouseTextColorFactor), (byte)(92f * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (player.Redemption().runeChipCount > 1000 - 100)
                    return;

                if (RedeWorld.GetAlignment() < 0)
                {
                    Main.npcChatText = npc.ai[0] switch
                    {
                        2 => Mod.GetLocalization("Dialogue.DemonDealer.Shy.ChipsB").Value,
                        1 or 4 => Mod.GetLocalization("Dialogue.DemonDealer.Silly.ChipsB").Value,
                        5 => Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.ChipsB").Value,
                        _ => Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsB").Value,
                    };

                    SoundEngine.PlaySound(SoundID.Grab, npc.position);
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 100);
                    player.Redemption().runeChipCount += 100;
                }
                else
                {
                    if (Main.LocalPlayer.BuyItem(100000))
                    {
                        switch (npc.ai[0])
                        {
                            default:
                                if (npc.ai[0] == 3)
                                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsG").Value;
                                else
                                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsG2").Value;
                                break;
                            case 2:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Shy.ChipsG").Value;
                                break;
                            case 1 or 4:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Silly.ChipsG").Value;
                                break;
                            case 5:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.ChipsG").Value;
                                break;
                        }

                        SoundEngine.PlaySound(SoundID.Grab, npc.position);
                        player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 100);
                        player.Redemption().runeChipCount += 100;
                    }
                }

                if (player.Redemption().runeChipCD <= 0)
                    player.Redemption().runeChipCD = 3;
            }
        }
        public sealed class Chips1000Button : ChatButton
        {
            public override double Priority => 200.0;
            public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
            {
                DynamicSpriteFont font = FontAssets.MouseText.Value;
                int textLength = (int)font.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;

                position.X = (Main.screenWidth / 2) - 150 - (textLength / 2) + 300;
                position.Y += 56 + (46 * 2);
            }
            public override string Text(NPC npc, Player player)
            {
                string price = Mod.GetLocalization("DialogueBox.DemonDealer.Chips3Price").Value;
                if (RedeWorld.GetAlignment() < 0)
                    price = Mod.GetLocalization("DialogueBox.DemonDealer.ChipsFree").Value;

                if (player.Redemption().runeChipCount > 0)
                {
                    int daysRemain = player.Redemption().runeChipCD;
                    return Mod.GetLocalization("DialogueBox.DemonDealer.ChipsCap").WithFormatArgs(daysRemain).Value;
                }

                return Mod.GetLocalization("DialogueBox.DemonDealer.Chips3").WithFormatArgs(price).Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonDealer>() && !RedeGlobalButton.talkActive;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (player.Redemption().runeChipCount > 0)
                    return Color.Gray;

                if (RedeWorld.GetAlignment() < 0)
                    return null;

                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new Color((byte)(220f * mouseTextColorFactor), (byte)(220f * mouseTextColorFactor), (byte)(198f * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (player.Redemption().runeChipCount > 0)
                    return;

                if (RedeWorld.GetAlignment() < 0)
                {
                    Main.npcChatText = npc.ai[0] switch
                    {
                        2 => Mod.GetLocalization("Dialogue.DemonDealer.Shy.ChipsB").Value,
                        1 or 4 => Mod.GetLocalization("Dialogue.DemonDealer.Silly.ChipsB").Value,
                        5 => Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.ChipsB").Value,
                        _ => Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsB").Value,
                    };

                    SoundEngine.PlaySound(SoundID.Grab, npc.position);
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 1000);
                    player.Redemption().runeChipCount += 1000;
                }
                else
                {
                    if (Main.LocalPlayer.BuyItem(1000000))
                    {
                        switch (npc.ai[0])
                        {
                            default:
                                if (npc.ai[0] == 3)
                                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsG").Value;
                                else
                                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Enthusiastic.ChipsG2").Value;
                                break;
                            case 2:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Shy.ChipsG").Value;
                                break;
                            case 1 or 4:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Silly.ChipsG").Value;
                                break;
                            case 5:
                                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonDealer.Sleepy.ChipsG").Value;
                                break;
                        }

                        SoundEngine.PlaySound(SoundID.Grab, npc.position);
                        player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 1000);
                        player.Redemption().runeChipCount += 1000;
                    }
                }

                if (player.Redemption().runeChipCD <= 0)
                    player.Redemption().runeChipCD = 3;
            }
        }
    }
}