using BetterDialogue.UI;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Items.Lore;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion
{
    public class DemonYapper : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public ref float AniType => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 11;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 28),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 48;
            NPC.height = 80;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            DialogueBoxStyle = DEMON;
            NPC.Redemption().BlockFastForwardDialogue = true;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Demon.Value : null;
        private static readonly SoundStyle voice = CustomSounds.DemonVoice.WithPitchOffset(2);
        readonly DialogueChain chain = new();

        public override bool HasTalkButton() => true;
        //public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        //public override HangingButtonParams RightHangingButton(Player player) => new(3);

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<CinderGazerStaff>(), ItemType<CinderGazerStaff_Yapper>()]]);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => !ScaredyPants();

        public override bool CheckActive() => RedeQuest.AfterSewers || RedeBossDowned.downedEymen;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (Main.rand.NextBool(500))
            {
                NPC.spriteDirection = -NPC.spriteDirection;
            }

            if (Main.LocalPlayer.talkNPC == NPC.whoAmI)
                NPC.LookAtEntity(Main.LocalPlayer);

            if (AITimer > 0)
                AITimer--;

            if (AniType != 0 && NPC.ai[3]-- <= 0 && !RedeHelper.ChatOpen(NPC))
            {
                AniType = 0;
                NPC.netUpdate = true;
            }

            int nearestPlayer = NPC.GetNearestAlivePlayer();
            if (!ScaredyPants() && AITimer <= 0 && nearestPlayer >= 0 && Main.player[nearestPlayer].active && !RedeHelper.ChatOpen(NPC) && NPC.DistanceSQ(Main.player[nearestPlayer].Center) < 600 * 600)
            {
                AniType = 2;

                if (RedeQuest.nozaVar < 1)
                {
                    string s1 = Mod.GetLocalization("Cutscene.DemonYapper.0").Value;
                    if (NPC.ai[0] != 0)
                        s1 = Mod.GetLocalization("Cutscene.DemonYapper." + Main.rand.Next(3)).Value;

                    chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 1f, 1.5f, true, bubble: Bubble));
                    ChatUI.Display();
                    ChatUI.Add(chain);

                    NPC.ai[0] = 1;
                    NPC.netUpdate = true;
                }
                else
                {
                    string s1 = Mod.GetLocalization("Cutscene.DemonYapper." + (3 + Main.rand.Next(3))).Value;
                    chain.Add(new(NPC, s1, Color.Orange, Color.DarkRed, voice, .03f, 1f, 1.5f, true, bubble: Bubble));
                    ChatUI.Display();
                    ChatUI.Add(chain);
                }
                AITimer = Main.rand.Next(600, 1200);
                NPC.ai[3] = 240;
                NPC.netUpdate = true;
            }

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);
        }

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            AniType = 2;

            if (RedeQuest.nozaVar >= 3)
            {
                AniType = 1;

                player.QuickSpawnItem(NPC.GetSource_GiftOrReward(), ItemType<CinderChurchPamphlet>());
                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.DemonPamphletGiven))
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.DemonPamphletGiven);
                    return Mod.GetLocalization("Dialogue.DemonYapper.Chat1").Value;
                }
                return Mod.GetLocalization("Dialogue.DemonYapper.Chat2").Value;
            }

            if (RedeQuest.nozaVar < 1)
                return Mod.GetLocalization("Dialogue.DemonYapper.Chat0").Value;
            return Mod.GetLocalization("Dialogue.DemonYapper.Chat0B").Value;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.DemonYapper").Value)
            });
        }

        public override void FindFrame(int frameHeight)
        {
            if (ScaredyPants())
            {
                int eymen = NPC.FindFirstNPC(NPCType<Eymen>());
                if (eymen >= 0 && Main.npc[eymen].alpha <= 0)
                {
                    NPC.frame.Y = 1;
                }
                else
                    NPC.frame.Y = 0;
                return;
            }
            switch (AniType)
            {
                default:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 4)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 1:
                    if (NPC.frame.Y < 5)
                        NPC.frame.Y = 5;

                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 6)
                            NPC.frame.Y = 5;
                    }
                    break;
                case 2:
                    if (NPC.frame.Y < 7)
                        NPC.frame.Y = 7;

                    if (++NPC.frameCounter >= 3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 10)
                            NPC.frame.Y = 7;
                    }
                    break;
            }
        }

        private static bool ScaredyPants() => RedeQuest.BastionRaidEvent || RedeQuest.eymenVar == 13 || RedeQuest.BastionDefendEvent;

        Asset<Texture2D> scaredTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];

            Rectangle rect = texture.Frame(1, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2 + new Vector2(-9 * NPC.spriteDirection, 0);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center + new Vector2(0, -2);

            if (!NPC.IsABestiaryIconDummy && ScaredyPants())
            {
                scaredTex ??= Request<Texture2D>(Texture + "_Scared");
                rect = scaredTex.Frame(1, 2, 0, NPC.frame.Y);
                origin = rect.Size() / 2;
                spriteBatch.Draw(scaredTex.Value, pos + new Vector2(0, 22) - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }
            spriteBatch.Draw(texture.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
        public sealed class Button0_DemonYapper : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.BalvathBouncer.C0").Value;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonYapper>() && RedeGlobalButton.talkActive;
            public override void OnClick(NPC npc, Player player)
            {
                npc.ai[2] = 2;
                npc.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonYapper.Soulmate").Value;
            }
        }
        public sealed class SeekRepentanceButton_DemonYapper : ChatButton
        {
            public override double Priority => 25.0;
            public static bool clicked;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.DemonYapper.SeekRepentance").Value;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonYapper>() && RedeWorld.GetAlignment() >= 0 && !RedeGlobalButton.talkActive;
            public override void OnClick(NPC npc, Player player)
            {
                npc.ai[2] = 1;
                npc.netUpdate = true;

                player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<CinderChurchPamphlet>());

                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.DemonYapper.SeekRepentance").Value;
            }
        }
    }
}