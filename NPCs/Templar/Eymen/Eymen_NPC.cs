using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using rail;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Quest;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.NPCs.Bastion.Noza;
using Redemption.Tiles.Furniture.Templar;
using Redemption.UI;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Templar.Eymen
{
    public class Eymen_NPC : ModRedeNPC
    {
        public static Asset<Texture2D> headAni;
        public static Asset<Texture2D> HelmetAni;
        public static Asset<Texture2D> tableAni;
        public static Asset<Texture2D> tableHighlight;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            headAni = Request<Texture2D>(Texture + "_Head");
            HelmetAni = Request<Texture2D>(Texture + "_Helmet");
            tableAni = Request<Texture2D>(Texture + "_Table");
            tableHighlight = Request<Texture2D>(Texture + "_Table_Highlight");
        }
        public override void Unload()
        {
            headAni = null;
            HelmetAni = null;
            tableAni = null;
            tableHighlight = null;
        }

        public enum AniState
        {
            Normal, CrossArms, BackArms, Blah, CrossArmsBlah, BackArmsBlah
        }
        public AniState AnimationState
        {
            get => (AniState)NPC.localAI[0];
            set => NPC.localAI[0] = (int)value;
        }
        public ref float AIState => ref NPC.ai[0];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 7;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.TownNPCBestiaryPriority.Add(Type);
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
            NPC.width = 38;
            NPC.height = 62;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.chaseable = false;
            SpawnModBiomes = new int[1] { GetInstance<TemplarCampBiome>().Type };
            NPC.behindTiles = true;

            if (RedeBossDowned.ErhanSlain)
                HeadFrameY = 5;
            else
                HeadFrameY = 2;
            AnimationState = AniState.BackArms;


            DialogueBoxStyle = EPIDOTRA;
        }

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => Main.LocalPlayer.GetModPlayer<TentPlayer>().inTent && !EymenGone();
        public override bool HasTalkButton()
        {
            return RedeQuest.eymenVar >= 4 && RedeQuest.eymenVar < 11;
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(1);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);
        public override string HasPortrait(Player player) => "Eymen";

        bool EymenGone() => RedeQuest.EymenGone && NPC.type != NPCType<Eymen_NPC_Watchtower>();

        protected int HeadFrameY;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle frame = texture.Frame(1, Main.npcFrameCount[NPC.type], 0, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 position = NPC.Center + new Vector2(0, 9);
            float fade = TentPlayer.fadeAmount;
            if (NPC.type == NPCType<Eymen_NPC_Watchtower>())
                fade = 1;

            var headOffset = NPC.frame.Y switch
            {
                1 or 2 => 2,
                _ => 0,
            };

            if (!RedeQuest.templarsDistracted && !EymenGone())
            {
                spriteBatch.Draw(texture.Value, position - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor) * fade, NPC.rotation, origin, NPC.scale, effects, 0);

                texture = headAni;
                frame = texture.Frame(1, 6, 0, HeadFrameY);
                origin = frame.Size() / 2 + new Vector2(-3 * NPC.spriteDirection, 27);

                spriteBatch.Draw(texture.Value, position + new Vector2(0, headOffset) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor) * fade, NPC.rotation, origin, NPC.scale, effects, 0);
            }

            if (NPC.type == NPCType<Eymen_NPC_Watchtower>())
                return false;

            texture = tableAni;
            origin = texture.Size() / 2;
            spriteBatch.Draw(texture.Value, position + new Vector2(20, -1) - screenPos, null, drawColor * fade, 0, origin, 1, 0, 0);

            if (showHighlight)
            {
                texture = tableHighlight;
                origin = texture.Size() / 2;
                spriteBatch.Draw(texture.Value, position + new Vector2(20, -1) - screenPos, null, RedeColor.QuestMarkerColour * fade, 0, origin, 1, 0, 0);

                showHighlight = false;
            }
            return false;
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

        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            if (RedeQuest.templarsDistracted)
                boundingBox = new Rectangle((int)NPC.position.X + 4, (int)NPC.position.Y + 28, 32, 8);
            else
                boundingBox = NPC.Hitbox;
        }
        bool showHighlight;
        public override bool PreHoverInteract(bool mouseIntersects)
        {
            if (!RedeQuest.templarsDistracted)
                return true;
            if (Main.LocalPlayer.HasItemInAnyInventory(ItemType<TemplarBattlePlans>()))
                return false;

            Player player = Main.LocalPlayer;
            int plansItem = ItemType<TemplarBattlePlans>();
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = plansItem;
            player.cursorItemIconText = "";
            player.noThrow = 2;

            Rectangle interactionRange = new((int)(player.Center.X - Player.tileRangeX * 16), (int)(player.Center.Y - Player.tileRangeY * 16), Player.tileRangeX * 16 * 2, Player.tileRangeY * 16 * 2);
            if (!interactionRange.Intersects(NPC.getRect()))
            {
                return false;
            }

            showHighlight = true;

            if (!player.dead)
            {
                PlayerInput.SetZoom_MouseInWorld();
                if (Main.mouseRight && Main.npcChatRelease)
                {
                    Main.npcChatRelease = false;
                    if (PlayerInput.UsingGamepad)
                    {
                        player.releaseInventory = false;
                    }

                    if (player.talkNPC != NPC.whoAmI && !player.tileInteractionHappened)
                    {
                        player.QuickSpawnItem(NPC.GetSource_Loot(), ItemType<TemplarBattlePlans>());
                    }
                }
            }
            return false;
        }
        public override bool PreAI()
        {
            if (RedeBossDowned.downedEymen)
            {
                NPC.active = false;
                return false;
            }
            if (RedeQuest.templarsDistracted)
            {
                if (!RedeHelper.BossActive() && Main.LocalPlayer.Hitbox.Intersects(new Rectangle((int)(NPC.Center.X + 31), (int)(NPC.Center.Y - 42), 138, 66)))
                {
                    bool smithBlocking = false;
                    foreach (NPC npc in Main.ActiveNPCs)
                    {
                        if (npc.type == NPCType<TemplarSmith_DHN>() && (npc.ai[2] > 0 || !npc.friendly))
                        {
                            smithBlocking = true;
                            break;
                        }
                    }
                    if (!smithBlocking)
                    {
                        NPC.ShowNameOnHover = true;
                        Main.LocalPlayer.GetModPlayer<TentPlayer>().inTent = true;
                    }
                }
                else
                    NPC.ShowNameOnHover = false;
                return false;
            }
            return base.PreAI();
        }
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest(true);

            Player player = Main.player[NPC.target];
            Lighting.AddLight(NPC.Center, 1f * TentPlayer.fadeAmount, .7f * TentPlayer.fadeAmount, .4f * TentPlayer.fadeAmount);
            NPC.spriteDirection = 1;

            if (!RedeHelper.BossActive() && Main.LocalPlayer.Hitbox.Intersects(new Rectangle((int)(NPC.Center.X + 31), (int)(NPC.Center.Y - 42), 138, 66)))
            {
                if (EymenGone())
                    NPC.ShowNameOnHover = false;
                else
                    NPC.ShowNameOnHover = true;
                Main.LocalPlayer.GetModPlayer<TentPlayer>().inTent = true;
            }
            else
                NPC.ShowNameOnHover = false;

            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<CommandTentTile>())
            {
                NPC.active = false;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (Main.LocalPlayer.talkNPC == -1 || Main.npc[Main.LocalPlayer.talkNPC].whoAmI != NPC.whoAmI)
            {
                switch (AnimationState)
                {
                    case AniState.Blah:
                        AnimationState = AniState.Normal;
                        if (!(HeadFrameY % 2 == 0))
                            HeadFrameY--;
                        break;
                    case AniState.CrossArmsBlah:
                        AnimationState = AniState.CrossArms;
                        if (!(HeadFrameY % 2 == 0))
                            HeadFrameY--;
                        break;
                    case AniState.BackArmsBlah:
                        AnimationState = AniState.BackArms;
                        if (!(HeadFrameY % 2 == 0))
                            HeadFrameY--;
                        break;
                }
            }

            int frameCounter = 10;
            if (HeadFrameY == 5)
                frameCounter = int.MaxValue;

            switch (AnimationState)
            {
                default:
                    if (++NPC.frameCounter >= frameCounter)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y >= 4)
                            NPC.frame.Y = 0;

                        if (AnimationState is AniState.Blah)
                        {
                            if (HeadFrameY % 2 == 0)
                                HeadFrameY++;
                            else
                                HeadFrameY--;
                        }
                    }
                    break;
                case AniState.CrossArms or AniState.CrossArmsBlah:
                    if (NPC.frame.Y < 4)
                        NPC.frame.Y = 4;

                    if (++NPC.frameCounter >= frameCounter)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y >= 6)
                            NPC.frame.Y = 4;

                        if (AnimationState is AniState.CrossArmsBlah)
                        {
                            if (HeadFrameY % 2 == 0)
                                HeadFrameY++;
                            else
                                HeadFrameY--;
                        }
                    }
                    break;
                case AniState.BackArms or AniState.BackArmsBlah:
                    NPC.frame.Y = 6;

                    if (++NPC.frameCounter >= frameCounter && AnimationState is AniState.BackArmsBlah)
                    {
                        NPC.frameCounter = 0;
                        if (HeadFrameY % 2 == 0)
                            HeadFrameY++;
                        else
                            HeadFrameY--;
                    }
                    break;
            }
        }

        public static int TalkID;
        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            if (TalkID > 0 && !string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (savedLineTimer <= 0)
                savedLine = string.Empty;

            if (RedeQuest.AfterSewers)
            {
                if (RedeQuest.TemplarsLeft)
                    return Mod.GetLocalization("Dialogue.Eymen.Final10").Value;

                string s = "Dialogue.Eymen.Final0B";
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.EymenPostSewers))
                    s = "Dialogue.Eymen.Final0C";
                return Mod.GetLocalization("Dialogue.Eymen.Final0").Value + Mod.GetLocalization(s).Value;
            }

            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.EymenSpoken);

            if (RedeQuest.nozaVar == 2 && player.HasItemInAnyInventory(ItemType<TemplarBattlePlans>()))
                return Mod.GetLocalization("Dialogue.Eymen.ChatStoleBattlePlans").Value;

            if (RedeQuest.eymenVar >= 5)
            {
                HeadFrameY = 0;
                AnimationState = AniState.Blah;

                chat.Add(Mod.GetLocalization("Dialogue.Eymen.Chat1").Value);
                chat.Add(Mod.GetLocalization("Dialogue.Eymen.Chat2").Value);

                if (BasePlayer.HasArmorSet(Mod, player, "Shinkite", true) || BasePlayer.HasArmorSet(Mod, player, "Shinkite", false))
                {
                    HeadFrameY = 2;
                    chat.Add(Mod.GetLocalization("Dialogue.Eymen.Chat3").Value);
                }
                if (BasePlayer.HasArmorSet(Mod, player, "Hikarite", true) || BasePlayer.HasArmorSet(Mod, player, "Hikarite", false))
                    chat.Add(Mod.GetLocalization("Dialogue.Eymen.Chat4").Value);
                if (BasePlayer.HasHelmet(player, ItemID.DemonHorns, true) || BasePlayer.HasHelmet(player, ItemID.DevilHorns, true))
                {
                    HeadFrameY = 2;
                    AnimationState = AniState.CrossArmsBlah;
                    chat.Add(Mod.GetLocalization("Dialogue.Eymen.Chat5").Value);
                }

                if (BasePlayer.HasHelmet(player, ItemType<ErhanHelmet>(), true))
                {
                    if (RedeBossDowned.ErhanSlain)
                    {
                        HeadFrameY = 5;
                        AnimationState = AniState.BackArms;
                        chat.Add(Mod.GetLocalization("Dialogue.Eymen.Chat6").Value);
                    }
                    else
                        chat.Add(Mod.GetLocalization("Dialogue.Eymen.Chat6B").Value);
                }
                return chat;
            }
            else
            {
                if (!string.IsNullOrEmpty(savedLine))
                    return savedLine;
            }

            if (RedeWorld.GetAlignment() < 0)
            {
                if (RedeBossDowned.ErhanSlain)
                    return Mod.GetLocalization("Dialogue.Eymen.Chat0BadB").Value;

                HeadFrameY = 2;
                AnimationState = AniState.BackArmsBlah;
                return Mod.GetLocalization("Dialogue.Eymen.Chat0Bad").Value;
            }
            else
            {
                if (RedeBossDowned.ErhanSlain)
                    return "...";

                HeadFrameY = 2;
                AnimationState = AniState.BackArmsBlah;
                return Mod.GetLocalization("Dialogue.Eymen.Chat0").Value;
            }
        }
        #region Buttons
        public sealed class Button0_Eymen : ChatButton
        {
            public override double Priority => 5.0;

            enum ButtonType
            {
                Hello = 1,
                IAm,
                ItWas,
                ImSorry
            }
            static ButtonType GetButtonType()
            {
                switch (RedeQuest.eymenVar)
                {
                    case 0:
                        if (RedeQuest.eymenVar == 0 && RedeBossDowned.ErhanSlain)
                            return ButtonType.Hello;
                        else
                            return ButtonType.IAm;
                    case 1:
                        return ButtonType.IAm;
                    case 2:
                        return ButtonType.ItWas;
                    case 3:
                        return ButtonType.ImSorry;
                }
                return 0;
            }

            public override string Text(NPC npc, Player player)
            {
                return GetButtonType() switch
                {
                    ButtonType.IAm => Mod.GetLocalization("DialogueBox.Eymen.IAm").Value,
                    ButtonType.ItWas => Mod.GetLocalization("DialogueBox.Eymen.ItWas").Value,
                    ButtonType.ImSorry => Mod.GetLocalization("DialogueBox.Eymen.Sorry").Value,
                    _ => Mod.GetLocalization("DialogueBox.Eymen.Hello").Value,
                };
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC>() && RedeWorld.GetAlignment() >= 0 && RedeQuest.eymenVar < 4;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                switch (GetButtonType())
                {
                    case ButtonType.Hello:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatHello").Value;
                        SaveLine(npc, Main.npcChatText);

                        if (RedeQuest.eymenVar < 1)
                        {
                            RedeQuest.eymenVar = 1;
                            RedeQuest.SyncData();
                        }
                        break;
                    case ButtonType.IAm:
                        if (RedeBossDowned.ErhanSlain)
                        {
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatIAmD").Value;
                            SaveLine(npc, Main.npcChatText);

                            if (RedeQuest.eymenVar < 2)
                            {
                                RedeQuest.eymenVar = 2;
                                RedeQuest.SyncData();
                            }
                        }
                        else
                        {
                            string chat0 = RedeBossDowned.downedBuck ? Mod.GetLocalization("Dialogue.Eymen.ChatIAmC").Value : Mod.GetLocalization("Dialogue.Eymen.ChatIAmB").Value;
                            chat0 += Mod.GetLocalization("Dialogue.Eymen.ChatIAm").Value;
                            Main.npcChatText = chat0;
                            SaveLine(npc, Main.npcChatText);

                            (npc.ModNPC as Eymen_NPC).HeadFrameY = 0;
                            npc.localAI[0] = 4;

                            if (RedeQuest.eymenVar < 4)
                            {
                                RedeQuest.eymenVar = 4;
                                RedeQuest.SyncData();
                            }
                        }
                        break;
                    case ButtonType.ItWas:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatItWas").Value;
                        SaveLine(npc, Main.npcChatText);

                        if (RedeQuest.eymenVar < 3)
                        {
                            RedeQuest.eymenVar = 3;
                            RedeQuest.SyncData();
                        }
                        break;
                    case ButtonType.ImSorry:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatSorry").Value;
                        SaveLine(npc, Main.npcChatText);

                        if (RedeQuest.eymenVar < 4)
                        {
                            RedeQuest.eymenVar = 4;
                            RedeQuest.SyncData();
                        }
                        break;
                }
            }
        }
        public sealed class Button1_Eymen : ChatButton
        {
            public override double Priority => 10.0;

            enum ButtonType
            {
                IAmNot = 1,
                ItWasNot,
                Silence
            }
            static ButtonType GetButtonType()
            {
                return RedeQuest.eymenVar switch
                {
                    1 => ButtonType.IAmNot,
                    2 => ButtonType.ItWasNot,
                    3 => ButtonType.Silence,
                    _ => 0,
                };
            }

            public override string Text(NPC npc, Player player)
            {
                return GetButtonType() switch
                {
                    ButtonType.ItWasNot => Mod.GetLocalization("DialogueBox.Eymen.ItWasNot").Value,
                    ButtonType.Silence => "...",
                    _ => Mod.GetLocalization("DialogueBox.Eymen.IAmNot").Value,
                };
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC>() && RedeWorld.GetAlignment() >= 0 && RedeQuest.eymenVar >= 1 && RedeQuest.eymenVar < 4;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                switch (GetButtonType())
                {
                    case ButtonType.IAmNot:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatIAmNot").Value;
                        SaveLine(npc, Main.npcChatText);

                        if (RedeQuest.eymenVar < 2)
                        {
                            RedeQuest.eymenVar = 2;
                            RedeQuest.SyncData();
                        }
                        break;
                    case ButtonType.ItWasNot:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatItWasNot").Value;
                        SaveLine(npc, Main.npcChatText);

                        if (RedeQuest.eymenVar < 3)
                        {
                            RedeQuest.eymenVar = 3;
                            RedeQuest.SyncData();
                        }
                        break;
                    case ButtonType.Silence:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatSorry").Value;
                        SaveLine(npc, Main.npcChatText);

                        if (RedeQuest.eymenVar < 4)
                        {
                            RedeQuest.eymenVar = 4;
                            RedeQuest.SyncData();
                        }
                        break;
                }
            }
        }
        public sealed class AcceptButton_Eymen : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Eymen.Accept").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC>() && RedeWorld.GetAlignment() >= 0 && RedeQuest.eymenVar == 4;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextPositive;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatAccept").Value;
                if (RedeQuest.RagnosQuestComplete)
                    Main.npcChatText += Mod.GetLocalization("Dialogue.Eymen.ChatAcceptB").Value;

                npc.localAI[0] = (float)AniState.CrossArmsBlah;
                if (RedeBossDowned.ErhanSlain)
                    (npc.ModNPC as Eymen_NPC).HeadFrameY = 2;
                else
                    (npc.ModNPC as Eymen_NPC).HeadFrameY = 0;

                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<TemplarTabard>());
                RedeWorld.Alignment += 3;

                if (RedeQuest.eymenVar < 5)
                {
                    RedeQuest.eymenVar = 5;
                    RedeQuest.SyncData();
                }
            }
        }
        public sealed class OfferEuriButton_Eymen : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Offer").WithFormatArgs(Lang.GetItemNameValue(ItemType<WaterRelicWeapon>())).Value;
            public override string Description(NPC npc, Player player) => string.Empty;

            static bool HasWaterRelicWeapon(Player player) => player.HasItem(ItemType<WaterRelicWeapon>()) || player.HasItem(ItemType<WaterRelicWeapon_Hydrophobic>());

            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC>() && !RedeGlobalButton.talkActive && RedeQuest.eymenVar >= 5 && RedeQuest.ragnosVar < 10 && HasWaterRelicWeapon(player);

            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextPositive;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                SoundEngine.PlaySound(SoundID.Grab);

                bool hasNormalWeapon = false;
                if (player.HasItem(ItemType<WaterRelicWeapon>()))
                {
                    hasNormalWeapon = true;
                    player.ConsumeItem(ItemType<WaterRelicWeapon>());
                }
                else
                    player.ConsumeItem(ItemType<WaterRelicWeapon_Hydrophobic>());

                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<CreedRing>());

                if (!LostItButton_Eymen.clicked)
                {
                    if (hasNormalWeapon)
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatOfferEuri").Value;
                    else
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatOfferEuriHydrophobic").Value;
                }
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatOfferEuriB").Value;

                RedeWorld.Alignment++;

                if (RedeQuest.ragnosVar < 10)
                {
                    RedeQuest.ragnosVar = 10;
                    RedeQuest.SyncData();
                }
            }
        }
        public sealed class ForgotItButton_Eymen : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Eymen.Forgot").Value;
            public override string Description(NPC npc, Player player) => string.Empty;

            static bool HasWaterRelicWeapon(Player player) => player.HasItem(ItemType<WaterRelicWeapon>()) || player.HasItem(ItemType<WaterRelicWeapon_Hydrophobic>());

            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC>() && !RedeGlobalButton.talkActive && RedeQuest.eymenVar == 5 && RedeQuest.RagnosQuestComplete && RedeQuest.ragnosVar < 10 && !HasWaterRelicWeapon(player) && !LostItButton_Eymen.clicked;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatForgot").Value;
                (npc.ModNPC as Eymen_NPC).HeadFrameY = 2;
                npc.localAI[0] = (float)AniState.CrossArmsBlah;
            }
        }
        public sealed class LostItButton_Eymen : ChatButton
        {
            public override double Priority => 15.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Eymen.Lost").Value;
            public override string Description(NPC npc, Player player) => string.Empty;

            static bool HasWaterRelicWeapon(Player player) => player.HasItem(ItemType<WaterRelicWeapon>()) || player.HasItem(ItemType<WaterRelicWeapon_Hydrophobic>());

            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC>() && !RedeGlobalButton.talkActive && RedeQuest.eymenVar == 5 && RedeQuest.RagnosQuestComplete && RedeQuest.ragnosVar < 10 && !HasWaterRelicWeapon(player);

            public static bool clicked;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.ChatLost").Value;
                (npc.ModNPC as Eymen_NPC).HeadFrameY = 2;
                npc.localAI[0] = (float)AniState.CrossArmsBlah;

                clicked = true;
            }
        }
        public sealed class QuestButton_Eymen : ChatButton
        {
            static bool NotEnoughTemplars => NPC.CountNPCS(NPCType<AnglonTemplar_DHN>()) < 5;

            public override double Priority => 50.0;
            public override string Text(NPC npc, Player player)
            {
                if (RedeQuest.AfterSewers)
                {
                    string text = Mod.GetLocalization("DialogueBox.Talk").Value;
                    if (TalkID > 0)
                        text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                    return text;
                }
                return Mod.GetLocalization("DialogueBox.Quest").Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC>() && !RedeGlobalButton.talkActive && RedeQuest.eymenVar >= 5 && !RedeQuest.TemplarsLeft;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                (npc.ModNPC as Eymen_NPC).HeadFrameY = 0;
                npc.localAI[0] = (float)AniState.Blah;

                if (RedeQuest.AfterSewers)
                {
                    int maxLines = 10;

                    Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Final" + (TalkID + 1)).Value;
                    SaveLine(npc, Main.npcChatText);
                    TalkID++;
                    if (TalkID == 6)
                    {
                        SoundEngine.PlaySound(CustomSounds.DramaticPiano.WithPitchOffset(-0.3f));
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Nebuleus3, true);
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.BorothanKnown);
                    }

                    if (TalkID >= maxLines)
                    {
                        if (RedeQuest.eymenVar < 15)
                        {
                            RedeQuest.eymenVar = 15;
                            RedeQuest.SyncData();
                        }
                        TalkID = 0;
                    }
                    return;
                }

                switch (RedeQuest.eymenVar)
                {
                    case 5 or 6:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Quest1").Value;

                        if (RedeQuest.eymenVar < 6)
                        {
                            SoundEngine.PlaySound(CustomSounds.QuestGiven);
                            RedeQuest.eymenVar = 6;
                            RedeQuest.SyncData();
                        }
                        break;
                    case 7 or 8:
                        if (player.RedemptionQuest().eymenNozaQuestRewardGiven[0])
                        {
                            if (HikariteGem.LandedActive())
                            {
                                if (NotEnoughTemplars)
                                {
                                    Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.NotEnoughTemplars").Value;
                                    return;
                                }

                                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Quest2").Value;

                                if (RedeQuest.eymenVar < 8)
                                {
                                    SoundEngine.PlaySound(CustomSounds.QuestGiven);
                                    RedeQuest.eymenVar = 8;
                                    RedeQuest.SyncData();
                                }
                            }
                            else
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Quest2NotReady").Value;
                        }
                        else
                        {
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Quest1Complete").Value;

                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.GoldCoin, 15);

                            player.RedemptionQuest().eymenNozaQuestRewardGiven[0] = true;
                        }
                        RedeWorld.HikariteSkyActive = true;
                        RedeWorld.SyncData();
                        break;
                    case 9 or 10:
                        if (player.RedemptionQuest().eymenNozaQuestRewardGiven[1])
                        {
                            if (!Main.dayTime)
                            {
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Quest3").Value;

                                if (RedeQuest.eymenVar < 10)
                                {
                                    SoundEngine.PlaySound(CustomSounds.QuestGiven);
                                    RedeQuest.eymenVar = 10;
                                    RedeQuest.SyncData();
                                }
                            }
                            else
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Quest3NotReady").Value;
                        }
                        else
                        {
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.Quest2Complete").Value;

                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.GoldCoin, 15);

                            player.RedemptionQuest().eymenNozaQuestRewardGiven[1] = true;
                        }
                        break;
                }
            }
        }
        public sealed class ButtonTalk0_Eymen : HangingButtonBase
        {
            public override int NPCType => NPCType<Eymen_NPC>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => false;//CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player)
            {
                return Mod.GetLocalization("DialogueBox.Eymen.A0").Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Eymen0) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                //CurrentTalk = 1;
                int maxLines = 1;
                string s = "Dialogue.Eymen.A0";

                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Eymen0);
                    //CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class ButtonTalk1_Eymen : HangingButtonBase
        {
            public override int NPCType => NPCType<Eymen_NPC>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc)
            {
                if (RedeQuest.balvathGatekeeperGaveBook || RedeQuest.demonSwindlerSpoken || RedeQuest.hollowfireSmithVar >= 4)
                    return true;
                return false;
            }
            public override bool DisableText(NPC npc) => false;//CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player)
            {
                return Mod.GetLocalization("DialogueBox.Eymen.B" + TalkID).Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Eymen1) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                //CurrentTalk = 1;
                int maxLines = 2;
                string s = "Dialogue.Eymen.B" + TalkID;

                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Eymen1);
                    //CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        #endregion
    }
    public class Eymen_NPC_Watchtower : Eymen_NPC
    {
        public override string Texture => "Redemption/NPCs/Templar/Eymen/Eymen_NPC";
        public override void Load() { }
        public override void Unload() { }
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 7;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.TownNPCBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.behindTiles = false;
            NPC.ShowNameOnHover = true;

            HeadFrameY = 2;
            AnimationState = AniState.CrossArms;
        }

        public override bool HasTalkButton() => false;
        public override bool HasLeftHangingButton(Player player) => false;
        public override bool HasRightHangingButton(Player player) => false;

        public override bool CanChat() => RedeQuest.eymenVar == 10 || RedeQuest.AfterSewers;

        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox) => boundingBox = NPC.Hitbox;
        public override bool PreHoverInteract(bool mouseIntersects) => true;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest(true);

            Player player = Main.player[NPC.target];
            if (RedeQuest.AfterSewers)
                NPC.spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;
            else
            {
                NPC.spriteDirection = RedeGen.bastionLeftSide ? -1 : 1;

                if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1200 * 1200)
                    Main.LocalPlayer.AddBuff(BuffType<HolyPresenceBuff>(), 10);
            }

            if (NPC.ai[1] == 1 && !RedeHelper.ChatOpen(NPC))
            {
                NPC.ai[1]++;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.NozaDefeat2"), 300, 30, 0, Color.DarkGoldenrod);
            }
            if (NPC.ai[1] > 1)
            {
                NPC.ai[1]++;
                int cageID = NPC.FindFirstNPC(NPCType<NozasCage>());
                if (cageID >= 0)
                {
                    if (NPC.ai[1] == 280 && RedeWorld.alignmentGiven)
                    {
                        string s1 = Mod.GetLocalization("Cutscene.Noza.Defeat5").Value;

                        DialogueChain chain = new();
                        chain.Add(new(Main.npc[cageID], s1, Color.IndianRed, Color.DarkRed, Noza.voice, .03f, 2f, 0.5f, true, bubble: Noza.Bubble));
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (NPC.ai[1] == 520 && NPC.DistanceSQ(Main.LocalPlayer.Center) < 1800 * 1800)
                    {
                        ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.NozaDefeat3"), 180, 30, 0, Color.DarkGoldenrod);
                    }
                }
                if (NPC.ai[1] >= 600)
                {
                    NPC.ai[1] = 0;
                    NPC.netUpdate = true;
                }
            }

            if (RedeQuest.eymenVar >= 12 && !RedeQuest.AfterSewers)
                NPC.active = false;
        }

        static new int TalkID;
        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            if (savedLineTimer <= 0)
                savedLine = string.Empty;

            if ((TalkID > 0 || !RedeQuest.AfterSewers) && !string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeQuest.AfterSewers)
            {
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.EymenPostSewers))
                    return Mod.GetLocalization("Dialogue.Eymen.GoodbyeChat4").Value;
                return Mod.GetLocalization("Dialogue.Eymen.GoodbyeChat0").Value;
            }

            AnimationState = AniState.CrossArmsBlah;
            return Mod.GetLocalization("Dialogue.Eymen.Quest3B").Value;
        }

        #region Buttons
        public sealed class RaidButton_Eymen : ChatButton
        {
            static bool NotEnoughTemplars => NPC.CountNPCS(NPCType<AnglonTemplar_DHN>()) < 5;

            public override double Priority => 50.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Eymen.Raid").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC_Watchtower>() && RedeQuest.eymenVar == 10;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

            public override void OnClick(NPC npc, Player player)
            {
                if (NotEnoughTemplars)
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.NotEnoughTemplars").Value;
                    return;
                }

                SoundEngine.PlaySound(SoundID.MenuTick);
                if (RedeQuest.eymenVar < 11)
                    RedeQuest.eymenVar = 11;
                if (RedeQuest.balvathGatekeeperVar < 10 && RedeQuest.balvathGatekeeperVar != 6)
                    RedeQuest.balvathGatekeeperVar = 10;

                if (RedeQuest.eymenVar < 11 || RedeQuest.balvathGatekeeperVar < 10)
                    RedeQuest.SyncData();

                Main.CloseNPCChatOrSign();
                npc.ai[0] = 1;
                npc.netUpdate = true;
            }
        }
        public sealed class SpareThemButton_Eymen : ChatButton
        {
            public override double Priority => 60.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Eymen.C0").Value;
            public override string Description(NPC npc, Player player) => string.Empty;

            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC_Watchtower>() && RedeQuest.eymenVar == 10 && DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Eymen1) && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Eymen2);
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.C0").Value;
                SaveLine(npc, Main.npcChatText, 180);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Eymen2);
            }
        }
        public sealed class ByeButton_Eymen : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player)
            {
                string text = Mod.GetLocalization("DialogueBox.Talk").Value;
                if (TalkID > 0)
                    text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                return text;
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Eymen_NPC_Watchtower>() && RedeQuest.AfterSewers && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.EymenPostSewers);

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                int maxLines = 4;

                Main.npcChatText = Mod.GetLocalization("Dialogue.Eymen.GoodbyeChat" + (TalkID + 1)).Value;
                SaveLine(npc, Main.npcChatText, int.MaxValue);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    npc.ai[1] = 1;
                    npc.netUpdate = true;
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.EymenPostSewers);
                    TalkID = 0;
                }
            }
        }
        #endregion
    }
    public class TentPlayer : ModPlayer
    {
        public bool inTent;
        public static float fadeAmount;
        public override void PostUpdateMiscEffects()
        {
            if (inTent)
            {
                int eymen = NPC.FindFirstNPC(NPCType<Eymen_NPC>());
                Vector2 center = Player.Center;
                if (eymen >= 0)
                    center = Main.npc[eymen].Center + new Vector2(70, -20);

                if (Main.netMode != NetmodeID.Server)
                {
                    VignettePlayer vignettePlayer = Player.GetModPlayer<VignettePlayer>();
                    vignettePlayer.SetVignette(20f, 120f, .8f, Color.Black, center);
                }

                if (Player.RedemptionSubworld().zoomInterpolation < 1)
                    Player.RedemptionSubworld().zoomInterpolation += .01f;

                fadeAmount += .05f;
            }
            else if (!SubworldSystem.IsActive<SoullessSub>())
            {
                if (Player.RedemptionSubworld().zoomInterpolation > 0)
                    Player.RedemptionSubworld().zoomInterpolation -= .01f;

                fadeAmount -= 0.05f;
            }
            inTent = false;
            fadeAmount = MathHelper.Clamp(fadeAmount, 0, 1);
        }
    }
}