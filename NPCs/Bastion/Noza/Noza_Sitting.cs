using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Quest;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.NPCs.Bastion.Skivix;
using Redemption.NPCs.Templar;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion.Noza
{
    public class Noza_Sitting : ModRedeNPC
    {
        public enum AniState
        {
            Sitting, Jumping, Standing, Blah, Hmm, Laugh
        }

        public AniState AnimationState
        {
            get => (AniState)NPC.localAI[0];
            set => NPC.localAI[0] = (int)value;
        }
        public ref float AIState => ref NPC.ai[0];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 16;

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
            NPC.width = 90;
            NPC.height = 82;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            tailChain = new NozaTailPhys();

            DialogueBoxStyle = DEMON;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice.WithPitchOffset(.3f);
        readonly DialogueChain chain = new();

        public override string HasPortrait(Player player) => "Noza";

        public override bool HasRightHangingButton(Player player) => RedeQuest.nozaVar > 2 && !RedeBossDowned.downedEymen && !RedeGlobalButton.talkActive;
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => AIState == 1 || AIState == -10;

        public Point16 Parent
        {
            get => new((int)NPC.ai[1], (int)NPC.ai[2]);
            set
            {
                NPC.ai[1] = value.X;
                NPC.ai[2] = value.Y;
            }
        }
        private static IPhysChain tailChain;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            if (AIState == 0)
            {
                if (!RedeBossDowned.downedEymen)
                {
                    Point position = new(-56 * 16, 59 * 16);
                    if (RedeGen.bastionLeftSide)
                        position.X *= -1;

                    if (!NPC.AnyNPCs(NPCType<BalvathBouncer>()))
                    {
                        int bouncer;
                        if (RedeQuest.balvathBouncerVar < 10)
                        {
                            bouncer = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<BalvathBouncer>(), 0, 0, 0, NPC.whoAmI);
                            Main.npc[bouncer].direction = RedeGen.bastionLeftSide ? 1 : -1;
                            Main.npc[bouncer].spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;
                        }

                        position = new(28 * 16, 43 * 16);
                        if (RedeGen.bastionLeftSide)
                            position.X *= -1;

                        bouncer = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<BalvathBouncer>(), 0, 0, 1, NPC.whoAmI);
                        Main.npc[bouncer].direction = RedeGen.bastionLeftSide ? -1 : 1;
                        Main.npc[bouncer].spriteDirection = RedeGen.bastionLeftSide ? -1 : 1;

                        position = new(-54 * 16, 80 * 16);
                        if (RedeGen.bastionLeftSide)
                            position.X *= -1;

                        bouncer = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<BalvathBouncer>(), 0, 0, 2, NPC.whoAmI);
                        Main.npc[bouncer].direction = RedeGen.bastionLeftSide ? -1 : 1;
                        Main.npc[bouncer].spriteDirection = RedeGen.bastionLeftSide ? -1 : 1;

                        position = new(51 * 16, 59 * 16);
                        if (RedeGen.bastionLeftSide)
                            position.X *= -1;

                        bouncer = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<BalvathBouncer>(), 0, 0, 3, NPC.whoAmI);
                        Main.npc[bouncer].direction = RedeGen.bastionLeftSide ? 1 : -1;
                        Main.npc[bouncer].spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;
                    }
                    if (!NPC.AnyNPCs(NPCType<ShadyDemon>()) && !(RedeQuest.eymenVar == 13 || RedeQuest.BastionRaidEvent || RedeQuest.BastionDefend))
                    {     
                        position = new(62 * 16, 59 * 16);
                        if (RedeGen.bastionLeftSide)
                            position.X *= -1;

                        int demon = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<ShadyDemon>(), 0, 0, 0, NPC.whoAmI);
                        Main.npc[demon].direction = RedeGen.bastionLeftSide ? -1 : 1;
                        Main.npc[demon].spriteDirection = RedeGen.bastionLeftSide ? -1 : 1;
                    }
                    AIState = 1;
                }
                else
                {
                    AnimationState = AniState.Standing;
                    NPC.position.X += RedeGen.bastionLeftSide ? -60 : 60;
                    AIState = -10;
                }
                NPC.netUpdate = true;
            }

            int nearestPlayer = NPC.FindClosestPlayer();
            if (RedeQuest.eymenVar < 12 && RedeQuest.BastionRaidEvent && AIState == 1 && nearestPlayer >= 0 && Main.player[nearestPlayer].active && NPC.Sight(Main.player[nearestPlayer], 400, false, true, true))
            {
                NPC.ai[0] = -1;
                NPC.netUpdate = true;
            }
            if (RedeQuest.BastionDefendEvent)
            {
                if (NPC.localAI[1]++ == 5)
                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y + 100, NPCType<DemonPortal>(), 0, 1500, 0, NPC.whoAmI);

                if (NPC.localAI[1] >= 60)
                    NPC.alpha += 2;

                if (NPC.alpha >= 255)
                    NPC.active = false;
            }

            switch (AIState)
            {
                // Noza Departing
                case -10:
                    if (RedeGen.bastionLeftSide)
                        NPC.spriteDirection = -1;
                    else
                        NPC.spriteDirection = 1;

                    if (!RedeHelper.ChatOpen(NPC))
                        AnimationState = AniState.Standing;
                    break;
                // Noza Raid Confrontation
                case -4:
                    if (NPC.velocity.Y > 1)
                    {
                        NPC.alpha += 2;
                        if (NPC.alpha >= 255)
                            NPC.active = false;
                    }
                    break;
                case -3:
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeQuest.eymenVar = 12;
                        RedeQuest.SyncData();
                    }

                    AnimationState = AniState.Jumping;
                    NPC.velocity = new(RedeGen.bastionLeftSide ? -3 : 3, -6);
                    NPC.noGravity = false;
                    NPC.noTileCollide = true;
                    NPC.direction = RedeGen.bastionLeftSide ? -1 : 1;
                    NPC.spriteDirection = NPC.direction;

                    AIState = -4;
                    NPC.netUpdate = true;
                    break;
                case -2:
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Max, 800, 1200, 800);
                    break;
                case -1:
                    string s1 = Mod.GetLocalization("Cutscene.Noza.PreFight0").Value;
                    string s2 = Mod.GetLocalization("Cutscene.Noza.PreFight1").Value;
                    string s3 = Mod.GetLocalization("Cutscene.Noza.PreFight2").Value;
                    string s4 = Mod.GetLocalization("Cutscene.Noza.PreFight3").Value;

                    int priest = NPC.FindFirstNPC(NPCType<TemplarPriest>());
                    Vector2 priestTargetPos = BastionArea.GetFrontGatePos() - new Vector2(12 * (RedeGen.bastionLeftSide ? -1 : 1) * 16, 8 * 16);
                    if (priest >= 0 && Main.npc[priest].DistanceSQ(priestTargetPos) > 60 * 60)
                        s4 = Mod.GetLocalization("Cutscene.Noza.PreFight3B").Value;

                    string s5 = Mod.GetLocalization("Cutscene.Noza.PreFight4").Value;

                    chain.Add(new(NPC, s1, Color.IndianRed, Color.DarkRed, voice, .03f, 3f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s2, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s3, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s4, Color.IndianRed, Color.DarkRed, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, s5, Color.IndianRed, Color.DarkRed, voice, .02f, 1f, 0.5f, true, bubble: Bubble, endID: 1));
                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);

                    AIState = -2;
                    NPC.netUpdate = true;
                    break;
                // Noza and Bouncer Cutscene
                case 2:
                    AnimationState = AniState.Jumping;
                    NPC.velocity = new(RedeGen.bastionLeftSide ? 4 : -4, -6);
                    NPC.noGravity = false;
                    NPC.noTileCollide = true;
                    AIState = 3;
                    NPC.netUpdate = true;
                    break;
                case 3:
                    if (NPC.Bottom.Y > (RedeGen.BastionPoint.Y + 58) * 16)
                    {
                        SoundEngine.PlaySound(SoundID.Dig.WithVolumeScale(.3f), NPC.position);
                        for (int i = 0; i < 30; i++)
                        {
                            int d = Dust.NewDust(NPC.BottomLeft + new Vector2(15, 0), NPC.width - 30, 1, DustID.Wraith, 0, 0, 0, default, 1);
                            Main.dust[d].velocity.Y -= 2f;
                        }

                        AnimationState = AniState.Standing;
                        NPC.velocity.X *= 0;
                        NPC.noTileCollide = false;
                        AIState = 5;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    AnimationState = AniState.Standing;
                    break;
                case 5:
                    AnimationState = AniState.Blah;
                    break;
                case 6:
                    AnimationState = AniState.Laugh;
                    break;
                case 7:
                    AnimationState = AniState.Hmm;
                    break;
                case 8:
                    AnimationState = AniState.Jumping;
                    NPC.velocity = new(RedeGen.bastionLeftSide ? -4 : 4, -15);
                    NPC.noGravity = false;
                    NPC.noTileCollide = true;
                    AIState = 9;
                    NPC.netUpdate = true;
                    break;
                case 9:
                    NPC.LookByVelocity();
                    if (NPC.Bottom.Y > (RedeGen.BastionPoint.Y + 40) * 16 && NPC.velocity.Y >= 0)
                    {
                        NPC.active = false;
                        if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1200 * 1200)
                            Main.BlackFadeIn = 255;
                    }
                    break;
            }
            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<BlazingThroneTile>() || RedeQuest.TemplarsLeft)
            {
                NPC.active = false;
            }

            if (AnimationState == AniState.Sitting)
            {
                if (Framing.GetTileSafely(Parent).TileFrameX != 0)
                    NPC.spriteDirection = -1;
                else
                    NPC.spriteDirection = 1;
            }
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    if (AIState == -2)
                    {
                        AIState = -3;
                        NPC.netUpdate = true;
                    }
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            if (AIState == -2)
            {
                AIState = -3;
                NPC.netUpdate = true;
            }
        }

        private int EyeFrameY;
        public override void FindFrame(int frameHeight)
        {
            if (AnimationState >= AniState.Jumping)
            {
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = tailChain;
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = new Vector2(4f * NPC.spriteDirection, 2f);
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;
            }
            else
            {
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = null;
            }

            if (NPC.frameCounter++ % 10 == 0)
            {
                if (EyeFrameY >= 2)
                    EyeFrameY = 0;
                if (EyeFrameY == 1)
                    EyeFrameY++;
                if (EyeFrameY == 0 && Main.rand.NextBool(16))
                    EyeFrameY = 1;
            }
            if (AIState >= 9 && AnimationState > AniState.Standing && (Main.LocalPlayer.talkNPC == -1 || Main.npc[Main.LocalPlayer.talkNPC].whoAmI != NPC.whoAmI))
                AnimationState = AniState.Standing;

            switch (AnimationState)
            {
                case AniState.Jumping:
                    if (NPC.velocity.Y > 0)
                        NPC.frame.Y = 1;
                    else
                        NPC.frame.Y = 0;

                    NPC.frameCounter = 0;
                    break;
                case AniState.Standing:
                    if (NPC.frameCounter % 20 == 0)
                    {
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 3)
                            NPC.frame.Y = 0;
                    }
                    break;
                case AniState.Blah:
                    if (NPC.frame.Y < 4)
                        NPC.frame.Y = 4;

                    if (NPC.frameCounter % 10 == 0)
                    {
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 5)
                            NPC.frame.Y = 4;
                    }
                    break;
                case AniState.Hmm:
                    if (NPC.frame.Y < 6)
                        NPC.frame.Y = 6;

                    if (NPC.frameCounter % 20 == 0)
                    {
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 7)
                            NPC.frame.Y = 6;
                    }
                    break;
                case AniState.Laugh:
                    if (NPC.frame.Y < 8)
                        NPC.frame.Y = 8;

                    if (NPC.frameCounter % 10 == 0)
                    {
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 9)
                            NPC.frame.Y = 8;
                    }
                    break;
                default:
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y >= 16)
                            NPC.frame.Y = 0;
                    }
                    break;
            }
        }

        Asset<Texture2D> jumpTex;
        Asset<Texture2D> standingTex;
        Asset<Texture2D> eyesTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            Asset<Texture2D> texture = TextureAssets.Npc[Type];

            Rectangle frame = texture.Frame(1, 16, 0, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            switch (AnimationState)
            {
                case AniState.Sitting:
                    spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(NPC.spriteDirection == -1 ? -16 : 0, -1) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                    return false;
                case AniState.Jumping:
                    jumpTex ??= Request<Texture2D>("Redemption/NPCs/Bastion/Noza/Noza_Jump");
                    texture = jumpTex;

                    frame = texture.Frame(1, 2, 0, NPC.frame.Y);
                    origin = frame.Size() / 2;

                    spriteBatch.Draw(texture.Value, NPC.Center - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                    return false;
                default:
                    eyesTex ??= Request<Texture2D>("Redemption/NPCs/Bastion/Noza/Noza_Blink");
                    standingTex ??= Request<Texture2D>("Redemption/NPCs/Bastion/Noza/Noza");
                    texture = standingTex;

                    frame = texture.Frame(1, 10, 0, NPC.frame.Y);
                    origin = frame.Size() / 2;

                    spriteBatch.Draw(texture.Value, NPC.Center - new Vector2(0, 2) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

                    if (NPC.frame.Y < 6)
                    {
                        frame = eyesTex.Frame(1, 3, 0, EyeFrameY);
                        origin = frame.Size() / 2;
                        spriteBatch.Draw(eyesTex.Value, NPC.Center - screenPos - new Vector2(3 * -NPC.spriteDirection, NPC.frame.Y >= 2 && NPC.frame.Y < 4 ? 17 : 19), frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                    }
                    return false;
            }
        }

        public static int TalkID;
        public override string GetChat()
        {
            if (TalkID > 0 && !string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (savedLineTimer <= 0)
                savedLine = string.Empty;

            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            if (AIState == -10)
            {
                AnimationState = AniState.Laugh;
                if (RedeQuest.nozaVar >= 10)
                    return Mod.GetLocalization("Dialogue.Noza.Final10").Value;

                return Mod.GetLocalization("Dialogue.Noza.Final0").Value;
            }

            if (RedeQuest.nozaVar > 0)
            {
                chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat1").Value);
                chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat2").Value);

                if (BasePlayer.HasArmorSet(Mod, player, "Shinkite", true) || BasePlayer.HasArmorSet(Mod, player, "Shinkite", false))
                    chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat3").Value);
                if (BasePlayer.HasArmorSet(Mod, player, "Hikarite", true) || BasePlayer.HasArmorSet(Mod, player, "Hikarite", false))
                    chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat4").Value);
                if (BasePlayer.HasHelmet(player, ItemID.DemonHorns, true) || BasePlayer.HasHelmet(player, ItemID.DevilHorns, true))
                    chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat5").Value);
                if (BasePlayer.HasChestplate(player, ItemType<TemplarTabard>(), true))
                    chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat8").Value);

                if (BasePlayer.HasHelmet(player, ItemType<ErhanHelmet>(), true))
                {
                    if (RedeBossDowned.ErhanSlain)
                        chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat6").Value);
                    else
                        chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat6B").Value);
                }
                if (player.HeldItem.type == ItemType<BlindJustice>())
                    chat.Add(Mod.GetLocalization("Dialogue.Noza.Chat7").Value);
                return chat;
            }

            if (RedeWorld.GetAlignment() >= 0)
            {
                if (RedeQuest.demonSpiritVar >= 4)
                    return Mod.GetLocalization("Dialogue.Noza.Chat0GoodB").Value;
                return Mod.GetLocalization("Dialogue.Noza.Chat0Good").Value;
            }
            else
            {
                string chat0 = RedeQuest.demonSpiritVar >= 4 ? Mod.GetLocalization("Dialogue.Noza.Chat0A").Value : "";
                string erhanLine = RedeBossDowned.ErhanSlain ? Mod.GetLocalization("Dialogue.Noza.Chat0B").Value : "";
                chat0 += Mod.GetLocalization("Dialogue.Noza.Chat0").WithFormatArgs(erhanLine).Value;
                return chat0;
            }
        }

        #region Buttons
        public sealed class AcceptButton_Noza : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Noza.Accept").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Noza_Sitting>() && RedeWorld.GetAlignment() < 0 && RedeQuest.nozaVar == 0;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextNegative;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.ChatAccept").Value;
                if (RedeQuest.demonSpiritVar >= 5)
                    Main.npcChatText += Mod.GetLocalization("Dialogue.Noza.ChatAcceptB").Value;

                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 200);

                RedeWorld.Alignment -= 3;

                if (RedeQuest.balvathBouncerVar < 2)
                    RedeQuest.balvathBouncerVar = 2;
                if (RedeQuest.nozaVar < 1)
                    RedeQuest.nozaVar = 1;
                RedeQuest.SyncData();
            }
        }
        public sealed class OfferGodslayerButton_Noza : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Offer").WithFormatArgs(Lang.GetItemNameValue(ItemType<Godslayer>())).Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Noza_Sitting>() && RedeQuest.nozaVar >= 1 && RedeQuest.demonSpiritVar < 6 && player.HasItem(ItemType<Godslayer>());
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextNegative;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                SoundEngine.PlaySound(SoundID.Grab);
                player.ConsumeItem(ItemType<Godslayer>());
                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<BurningEyeRing>());

                if (!LostItButton_Noza.clicked)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.ChatOfferGodslayer").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.ChatOfferGodslayerB").Value;

                RedeWorld.Alignment--;

                if (RedeQuest.demonSpiritVar < 6)
                {
                    RedeQuest.demonSpiritVar = 6;
                    RedeQuest.SyncData();
                }
            }
        }
        public sealed class ForgotItButton_Noza : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Noza.Forgot").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Noza_Sitting>() && RedeQuest.nozaVar == 1 && RedeQuest.demonSpiritVar == 5 && !player.HasItem(ItemType<Godslayer>()) && !LostItButton_Noza.clicked;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.ChatForgot").Value;
            }
        }
        public sealed class LostItButton_Noza : ChatButton
        {
            public override double Priority => 15.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Noza.Lost").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Noza_Sitting>() && RedeQuest.nozaVar == 1 && RedeQuest.demonSpiritVar == 5 && !player.HasItem(ItemType<Godslayer>());

            public static bool clicked;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.ChatLost").Value;

                clicked = true;
            }
        }
        public sealed class KilledGatekeeperButton_Noza : ChatButton
        {
            public override double Priority => 20.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Noza.KilledGatekeeper").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Noza_Sitting>() && RedeQuest.balvathGatekeeperVar == 11 && RedeWorld.GetAlignment() >= 0;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.ChatKilledGatekeeper").Value;

                if (RedeQuest.balvathGatekeeperVar < 12)
                {
                    RedeQuest.balvathGatekeeperVar = 12;
                    RedeQuest.SyncData();
                }
            }
        }
        public sealed class QuestButton_Noza : ChatButton
        {
            public override double Priority => 50.0;
            public override string Text(NPC npc, Player player)
            {
                if (npc.ai[0] == -10)
                {
                    string text = Mod.GetLocalization("DialogueBox.Talk").Value;
                    if (TalkID > 0)
                        text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                    return text;
                }

                if (RedeQuest.nozaVar == 2 && player.HasItem(ItemType<TemplarBattlePlans>()))
                    return Mod.GetLocalization("DialogueBox.Offer").WithFormatArgs(Lang.GetItemNameValue(ItemType<TemplarBattlePlans>())).Value;
                return Mod.GetLocalization("DialogueBox.Quest").Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Noza_Sitting>() && RedeQuest.nozaVar >= 1 && RedeQuest.nozaVar < 10;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.QuestMarkerColour;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                if (npc.ai[0] == -10)
                {
                    int maxLines = 10;

                    Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Final" + (TalkID + 1)).Value;
                    SaveLine(npc, Main.npcChatText);
                    TalkID++;
                    npc.localAI[0] = TalkID switch
                    {
                        6 => (float)AniState.Laugh,
                        4 or 9 => (float)AniState.Hmm,
                        _ => (float)AniState.Blah,
                    };
                    if (TalkID >= maxLines)
                    {
                        npc.localAI[0] = (float)AniState.Laugh;
                        if (RedeQuest.nozaVar < 10)
                        {
                            RedeQuest.nozaVar = 10;
                            RedeQuest.SyncData();
                        }
                        TalkID = 0;
                    }
                    return;
                }

                if (RedeQuest.nozaVar == 2 && player.HasItem(ItemType<TemplarBattlePlans>()))
                {
                    SoundEngine.PlaySound(SoundID.Grab);
                    player.ConsumeItem(ItemType<TemplarBattlePlans>());

                    RedeQuest.templarsDistracted = false;
                    if (RedeQuest.nozaVar < 3)
                        RedeQuest.nozaVar = 3;
                    RedeQuest.SyncData();
                }
                switch (RedeQuest.nozaVar)
                {
                    case 1 or 2:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest1").Value;

                        if (RedeQuest.nozaVar < 2)
                        {
                            SoundEngine.PlaySound(CustomSounds.QuestGiven);
                            RedeQuest.nozaVar = 2;
                            RedeQuest.SyncData();
                        }
                        break;
                    case 3 or 4:
                        if (player.RedemptionQuest().eymenNozaQuestRewardGiven[0])
                        {
                            if (HikariteGem.LandedActive())
                            {
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest2").Value;

                                if (RedeQuest.nozaVar < 4)
                                {
                                    SoundEngine.PlaySound(CustomSounds.QuestGiven);
                                    RedeQuest.nozaVar = 4;
                                    RedeQuest.SyncData();
                                }
                            }
                            else
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest2NotReady").Value;
                        }
                        else
                        {
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest1Complete").Value;

                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.GoldCoin, 15);
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 400);

                            player.RedemptionQuest().eymenNozaQuestRewardGiven[0] = true;
                        }
                        RedeWorld.HikariteSkyActive = true;
                        RedeWorld.SyncData();
                        break;
                    case 5 or 6 or 7:
                        if (player.RedemptionQuest().eymenNozaQuestRewardGiven[1])
                        {
                            if (!Main.dayTime)
                            {
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest3").Value;

                                if (RedeQuest.nozaVar < 7)
                                {
                                    SoundEngine.PlaySound(CustomSounds.QuestGiven);
                                    RedeQuest.nozaVar = 7;
                                    RedeQuest.SyncData();
                                }

                                bool demonsReady = false;
                                if (NPC.AnyNPCs(NPCType<DemonPortal>()))
                                    demonsReady = true;
                                else
                                {
                                    foreach (NPC demon in Main.ActiveNPCs)
                                    {
                                        if (demon.ModNPC == null)
                                            continue;

                                        if (demon.ModNPC is Balvath_DHN balvath && balvath.Hired)
                                        {
                                            demonsReady = true;
                                            break;
                                        }

                                        if (demon.ModNPC is ElderBalvath_DHN elderBalvath && elderBalvath.Hired)
                                        {
                                            demonsReady = true;
                                            break;
                                        }

                                        if (demon.ModNPC is HollowfireDemon hollowfire && hollowfire.Hired)
                                        {
                                            demonsReady = true;
                                            break;
                                        }

                                        if (demon.ModNPC is WarImp warImp && warImp.Hired)
                                        {
                                            demonsReady = true;
                                            break;
                                        }

                                        if (demon.ModNPC is CinderWitness cinderWitness && cinderWitness.Hired)
                                        {
                                            demonsReady = true;
                                            break;
                                        }
                                    }
                                }
                                if (!demonsReady)
                                {
                                    Point position = new(-110 * 16, 58 * 16);
                                    if (RedeGen.bastionLeftSide)
                                        position.X *= -1;

                                    RedeHelper.SpawnNPC(npc.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<DemonPortal>(), 0, 1800 - 180, 0, npc.whoAmI);
                                }
                            }
                            else
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest3NotReady").Value;
                        }
                        else
                        {
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest2Complete").Value;
                            if (RedeQuest.nozaVar == 5)
                                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.Quest2CompleteFail").Value;

                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemID.GoldCoin, 15);
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 800);

                            player.RedemptionQuest().eymenNozaQuestRewardGiven[1] = true;
                        }
                        break;
                }
            }
        }
        public sealed class BuyChipsButton : ChatButton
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
                string price = Mod.GetLocalization("DialogueBox.DemonDealer.Chips3Price").Value;
                return Mod.GetLocalization("DialogueBox.DemonDealer.Chips2").WithFormatArgs(price).Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;

            static bool NozaActive(NPC npc) => npc.type == NPCType<Noza_Sitting>() && RedeQuest.nozaVar > 2 && !RedeBossDowned.downedEymen;
            static bool SkivixActive(NPC npc) => npc.type == NPCType<Skivix_Sitting>();
            public override bool IsActive(NPC npc, Player player) => (NozaActive(npc) || SkivixActive(npc)) && !RedeGlobalButton.talkActive;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new Color((byte)(220f * mouseTextColorFactor), (byte)(220f * mouseTextColorFactor), (byte)(198f * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat, npc.position);
                if (Main.LocalPlayer.BuyItem(1000000))
                {
                    if (npc.type == NPCType<Noza_Sitting>())
                    {
                        if (player.Redemption().runeChipCount < 1000)
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.BuyChips2").Value;
                        else
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.BuyChips").Value;
                    }
                    else
                    {
                        if (player.Redemption().runeChipCount < 1000)
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Skivix.Throne.BuyChips2").Value;
                        else
                            Main.npcChatText = Mod.GetLocalization("Dialogue.Skivix.Throne.BuyChips").Value;
                    }

                    SoundEngine.PlaySound(SoundID.Grab, npc.position);
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RuneChip>(), 100);
                }
                else
                {
                    if (npc.type == NPCType<Noza_Sitting>())
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.BuyChipsBroke").Value;
                    else
                        Main.npcChatText = Mod.GetLocalization("Dialogue.Skivix.Throne.BuyChipsBroke").Value;
                }
            }
        }
        #endregion
    }

    internal class NozaTailPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Bastion/Noza/Noza_Tail").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 6;
        public int MaxFrames => 1;
        public int FrameCounterMax => 0;
        public bool Glow => false;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(-10, -12);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                0 => new Vector2(0, 0),
                1 => new Vector2(0, 0),
                2 => new Vector2(-2, 0),
                3 => new Vector2(-4, 0),
                4 => new Vector2(-6, 0),
                _ => new Vector2(-20, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                0 => 20,
                1 => 14,
                2 => 12,
                3 => 12,
                4 => 12,
                _ => 26,
            };
        }

        public Rectangle GetSourceRect(Texture2D texture, int index)
        {
            return texture.Frame(NumberOfSegments, 1, NumberOfSegments - 1 - index, 0);
        }

        public Vector2 Force(Player player, int index, int dir, float gravDir, float time, NPC npc = null, Projectile proj = null)
        {
            Vector2 force = new(
                -dir * 0.5f,
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index)) // Apply scaling gravity that weakens at the tip of the chain
                );

            if (!Main.gameMenu)
            {
                float windPower = .6f * dir * -10;

                // Wave in the wind
                force.X += windPower;
                force.Y += -2;
                if (npc != null)
                    force -= npc.velocity * 2;
                else if (proj != null)
                    force -= proj.velocity * 2;
                force.Y += MathF.Sin(time * .4f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir;
            }
            return force;
        }
    }
}