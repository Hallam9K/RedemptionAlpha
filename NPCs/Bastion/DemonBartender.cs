using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Usable.Potions;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.UI.Dialect;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion
{
    public class DemonBartender : ModRedeNPC
    {
        public enum Bartender
        {
            Whiskey,
            Viv
        }
        public Bartender BartenderType
        {
            get => (Bartender)NPC.ai[3];
            set => NPC.ai[3] = (int)value;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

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
            NPC.width = 66;
            NPC.height = 50;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.behindTiles = true;

            DialogueBoxStyle = DEMON;
        }

        public override bool HasTalkButton()
        {
            if (RedeQuest.TemplarsLeft && BartenderType == Bartender.Viv)
                return false;
            return true;
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive && (BartenderType == Bartender.Whiskey || !RedeQuest.TemplarsLeft);
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive && !RedeQuest.TemplarsLeft;
        public override HangingButtonParams LeftHangingButton(Player player) => new(1);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

        public string setName;
        public override void ModifyTypeName(ref string typeName)
        {
            setName = Language.GetTextValue("Mods.Redemption.NPCs.DemonBartender.Name1");
            if (BartenderType == Bartender.Viv)
                setName = Language.GetTextValue("Mods.Redemption.NPCs.DemonBartender.Name2");

            typeName = setName + Language.GetTextValue("Mods.Redemption.NPCs.DemonBartender.Title");
        }
        public Point16 Parent
        {
            get => new((int)NPC.ai[1], (int)NPC.ai[2]);
            set
            {
                NPC.ai[1] = value.X;
                NPC.ai[2] = value.Y;
            }
        }

        private readonly int[] seatsX = [-112, -76, -40, 38, 74, 112];

        public override void AI()
        {
            if (BartenderType == Bartender.Whiskey)
                Lighting.AddLight(NPC.Center, .9f, .7f, 1);
            else
                Lighting.AddLight(NPC.Center, .9f, .5f, .5f);

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            // Shake animation duration
            if (NPC.localAI[0] >= 1)
            {
                if (++NPC.localAI[0] >= 120)
                    NPC.localAI[0] = 0;
            }
            //

            if (NPC.ai[0] == 0)
            {
                for (int i = 0; i < seatsX.Length; i++)
                {
                    if (Main.rand.NextBool(3))
                        continue;
                    int demonType = Main.rand.Next(6);
                    if (i == 0)
                        demonType = 6;
                    if (i == seatsX.Length - 1 && Main.rand.NextBool(50))
                        demonType = 7;
                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + seatsX[i] + 1, (int)NPC.Center.Y + 65, NPCType<DemonBarGoer>(), demonType, 0, 0, NPC.whoAmI);
                }

                NPC.ai[0] = 1;

                bool spokenToWhiskey = false;
                foreach (Player player2 in Main.ActivePlayers)
                {
                    if (player2.RedemptionDialogue().GetTalkState(DialoguePlayer.TalkType.WhiskeySpoken))
                    {
                        spokenToWhiskey = true;
                        break;
                    }
                }
                if (Main.moonPhase % 2 == 0 || !spokenToWhiskey || RedeQuest.BastionRaidEvent)
                    BartenderType = Bartender.Whiskey;
                else
                {
                    BartenderType = Bartender.Viv;
                    NPC.position.Y += 6;
                }
                NPC.netUpdate = true;
            }

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<CasinoBarTile>())
            {
                NPC.active = false;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (BartenderType == Bartender.Whiskey)
            {
                if (NPC.localAI[0] >= 1)
                {
                    if (NPC.frame.Y < 6)
                        NPC.frame.Y = 6;

                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 6 + 5)
                            NPC.frame.Y = 6;
                    }
                    return;
                }
                if (NPC.frame.Y > 0)
                {
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 5)
                            NPC.frame.Y = 0;
                    }
                }
                else
                {
                    if (++NPC.frameCounter >= 30)
                    {
                        NPC.frameCounter = 0;
                        if (Main.rand.NextBool(4))
                            NPC.frame.Y = 1;
                    }
                }
            }
            else
            {
                if (Main.LocalPlayer.talkNPC == NPC.whoAmI)
                {
                    if (NPC.frame.Y < 9)
                        NPC.frame.Y = 9;

                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 12)
                            NPC.frame.Y = 12;
                    }
                    return;
                }
                if (++NPC.frameCounter >= 8)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y++;
                    if (NPC.frame.Y > 8 && NPC.frame.Y != 12)
                        NPC.frame.Y = 0;
                }
            }
        }
        Asset<Texture2D> vivTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (BartenderType == 0)
            {
                Asset<Texture2D> texture = TextureAssets.Npc[Type];

                if (NPC.frame.Y >= 6)
                {
                    Rectangle rect = new(44, (NPC.frame.Y - 6) * 52, 44, 52);
                    Vector2 origin = rect.Size() / 2;

                    spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(0, 5) - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                }
                else
                {
                    Rectangle rect = texture.Frame(2, 6, 0, NPC.frame.Y);
                    Vector2 origin = rect.Size() / 2;

                    spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(0, 4) - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                }
                return false;
            }

            vivTex ??= Request<Texture2D>(Texture + "_Viv");

            Rectangle rect2 = vivTex.Frame(1, 14, 0, NPC.frame.Y);
            Vector2 origin2 = rect2.Size() / 2;

            spriteBatch.Draw(vivTex.Value, NPC.Center + new Vector2(8, 2) - screenPos, rect2, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin2, NPC.scale, effects, 0);
            return false;
        }

        public static int TalkID;
        public override string GetChat()
        {
            if (BartenderType == Bartender.Whiskey)
                Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<Whiskey>()]);
            else
                Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<Viv>()]);

            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            if (BartenderType == Bartender.Whiskey)
            {
                if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                    return Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.Raid").Value;

                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.WhiskeySpoken))
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.WhiskeySpoken);
                    return Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.Chat0").WithFormatArgs(player.Male ? Mod.GetLocalization("Dialogue.General.Mister").Value : Mod.GetLocalization("Dialogue.General.Missy").Value).Value;
                }
                if (!RedeQuest.TemplarsLeft)
                {
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.Chat1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.Chat2").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.Chat3").Value);
                }
                else
                {
                    if (RedeBossDowned.downedNoza)
                        return Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.PostChat0G").Value;
                    else
                        return Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.PostChat0B").Value;
                }
            }
            else
            {
                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.VivSpoken))
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.VivSpoken);
                    return Mod.GetLocalization("Dialogue.DemonBartender.Viv.Chat0").Value;
                }
                if (!RedeQuest.TemplarsLeft)
                {
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBartender.Viv.Chat1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBartender.Viv.Chat2").Value);
                }
                chat.Add(Mod.GetLocalization("Dialogue.DemonBartender.Viv.Chat3").Value);
            }
            return chat;
        }

        #region Buttons
        public sealed class BuyDrinkButton : ChatButton
        {
            public override double Priority => 10.0;

            static int DrinkPrice(NPC npc) => npc.ai[3] == (int)Bartender.Viv ? 100 : 200;

            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.DemonBartender.BuyDrink", DrinkPrice(npc));
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonBartender>() && !RedeGlobalButton.talkActive;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                float mouseTextColorFactor = (float)(int)Main.mouseTextColor / 255f;
                return new Color((byte)(221f * mouseTextColorFactor), (byte)(57f * mouseTextColorFactor), (byte)(65f * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (player.BuyItem(DrinkPrice(npc), RedeCurrency.RuneChipCurrency))
                {
                    SoundEngine.PlaySound(SoundID.Grab, npc.position);
                    switch (Main.rand.Next(9))
                    {
                        default:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.Lemonade);
                            break;
                        case 1:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.PeachSangria);
                            break;
                        case 2:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.BananaDaiquiri);
                            break;
                        case 3:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.BloodyMoscato);
                            break;
                        case 4:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.PinaColada);
                            break;
                        case 5:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.SmoothieofDarkness);
                            break;
                        case 6:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.TropicalSmoothie);
                            break;
                        case 7:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.PrismaticPunch);
                            break;
                        case 8:
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.Ale);
                            break;
                    }
                    if (npc.ai[3] == (int)Bartender.Whiskey)
                    {
                        // Shake animation
                        npc.localAI[0] = 1;

                        SoundEngine.PlaySound(SoundID.Chat);
                        Main.npcChatText = Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.Paid").Value;
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.PaidWhiskey);
                    }
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    if (npc.ai[3] == (int)Bartender.Whiskey)
                        Main.npcChatText = Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.ChatBuyFail").Value;
                    else
                        Main.npcChatText = Mod.GetLocalization("Dialogue.DemonBartender.Viv.ChatBuyFail").Value;
                }
            }
        }
        public sealed class Button0_DemonBartender : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonBartender>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && (npc.type == NPCType<Whiskey>() || npc.ai[3] == (int)Bartender.Whiskey || !RedeQuest.TemplarsLeft);
            public override bool IsActive(NPC npc, Player player)
            {
                return (npc.type == NPCType || npc.type == NPCType<Whiskey>()) && ActiveRequirements(npc);
            }

            static bool WhiskeyInSkivixBastion(NPC npc) => RedeQuest.TemplarsLeft || npc.type == NPCType<Whiskey>();
            static string BartenderType(NPC npc) => npc.ai[3] == (int)Bartender.Viv ? "Viv" : "Whiskey";

            public override string NewText(NPC npc, Player player)
            {
                if (WhiskeyInSkivixBastion(npc))
                    return Mod.GetLocalization("DialogueBox.DemonBartender." + BartenderType(npc) + ".C0").Value;

                return Mod.GetLocalization("DialogueBox.DemonBartender." + BartenderType(npc) + ".A" + TalkID).Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                if (npc.ai[3] == (int)Bartender.Viv)
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Viv0) ? Color.Gray : null;

                if (WhiskeyInSkivixBastion(npc))
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Whiskey2) ? Color.Gray : null;

                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Whiskey0) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = WhiskeyInSkivixBastion(npc) ? 1 : 4;

                if (WhiskeyInSkivixBastion(npc))
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonBartender." + BartenderType(npc) + ".C0").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonBartender." + BartenderType(npc) + ".A" + TalkID).Value;

                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    if (npc.ai[3] == (int)Bartender.Viv)
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Viv0);
                    else
                    {
                        if (WhiskeyInSkivixBastion(npc))
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Whiskey2);

                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Whiskey0);
                    }
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_DemonBartender : HangingButtonBase
        {
            public override int NPCType => NPCType<DemonBartender>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && !RedeQuest.TemplarsLeft;

            static string BartenderType(NPC npc) => npc.ai[3] == (int)Bartender.Viv ? "Viv" : "Whiskey";

            public override string NewText(NPC npc, Player player)
                => Mod.GetLocalization("DialogueBox.DemonBartender." + BartenderType(npc) + ".B0").Value;
            public override Color? NewColor(NPC npc, Player player)
            {
                if (npc.ai[3] == (int)Bartender.Viv)
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Viv1) ? Color.Gray : null;

                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Whiskey1) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonBartender." + BartenderType(npc) + ".B0").Value;
                SaveLine(npc, Main.npcChatText);
                if (npc.ai[3] == (int)Bartender.Viv)
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Viv1);
                else
                {
                    if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Whiskey1))
                    {
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Rhulek2, true);
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Whiskey1);
                    }
                }
            }
        }
        #endregion
    }
}