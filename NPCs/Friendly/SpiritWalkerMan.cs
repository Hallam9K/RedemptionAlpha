using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.UI.Dialect;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Friendly
{
    public class SpiritWalkerMan : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Spirit Stranger");
            Main.npcFrameCount[NPC.type] = 4;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.width = 24;
            NPC.height = 44;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = CAVERN;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.SpiritWalkerMan").Value)
            });
        }

        public override bool HasTalkButton() => true;
        public override bool HasCruxButton(Player player) => !player.HasItem(ItemType<CruxCardSkeleton>()) || player.HasItem(ItemType<OldTophat>());
        public override string CruxButtonText(Player player)
        {
            if (player.HasItem(ItemType<OldTophat>()))
                return Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritWalkerMan.Tophat");
            return Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override void CruxButton(Player player)
        {
            if (player.HasItem(ItemType<OldTophat>()))
            {
                if (RequestCruxButton.CheckForCard(player) && player.ConsumeItem(ItemType<OldTophat>()))
                {
                    player.QuickSpawnItem(NPC.GetSource_Loot(), ItemType<CruxCardTied>());
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.CruxAsherDialogue");
                    Main.npcChatCornerItem = ItemType<CruxCardTied>();
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.NoCruxAsherDialogue");
                    Main.npcChatCornerItem = ItemType<EmptyCruxCard>();
                }
                return;
            }
            RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardSkeleton>(), "SpiritWalkerMan.NoCruxDialogue", "SpiritWalkerMan.CruxDialogue");
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<CantripStaff>(), ItemType<CantripStaff_Blank>()]]);

        public override string HasPortrait(Player player) => "Spirit";

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (RedeQuest.calaviaVar != 15)
                NPC.LookAtEntity(player);

            NPC.velocity *= 0.94f;

            if (AITimer++ == 0)
            {
                NPC.velocity.Y -= 4;
                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.Center, 2, 2, DustID.DungeonSpirit, 0f, 0f, 100, default, 2);
                    Main.dust[dustIndex].velocity *= 2f;
                    Main.dust[dustIndex].noGravity = true;
                }
                DustHelper.DrawDustImage(NPC.Center, DustID.DungeonSpirit, 0.5f, "Redemption/Effects/DustImages/DeadRingerDust", 2, true, 0);
            }
            NPC.alpha += Main.rand.Next(-10, 11);
            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 4 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }

        public static int TalkID;
        public override bool CanChat() => RedeQuest.calaviaVar != 15;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeQuest.calaviaVar >= 11 && RedeQuest.calaviaVar != 20 && NPC.AnyNPCs(NPCType<Calavia_NPC>()))
            {
                if (RedeQuest.calaviaVar < 12)
                {
                    RedeQuest.calaviaVar = 12;
                    RedeQuest.SyncData();
                }

                if (!Main.LocalPlayer.HasItem(ItemType<CruxCardCalavia>()))
                {
                    if (RedeQuest.calaviaVar is 16)
                        return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.CalaviaDialogue2");
                    return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.CalaviaDialogue1");
                }
            }
            bool wearingHat = BasePlayer.HasHelmet(Main.LocalPlayer, ItemType<OldTophat>());
            string s = "";
            if (wearingHat)
                s = Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.Chat2Mid");
            if (Main.LocalPlayer.HasItem(ItemType<OldTophat>()) || wearingHat)
                return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.Chat2") + s + Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.Chat2Cont");

            if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerManSpoken))
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerManSpoken);
                return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.Chat0");
            }
            if (Main.rand.NextBool(20))
                return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.Chat3");
            return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritWalkerMan.Chat1");
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
        public sealed class Button0_SpiritWalkerMan : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritWalkerMan>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritWalkerMan.A0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerMan0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritWalkerMan.A0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerMan0);
            }
        }
        public sealed class Button1_SpiritWalkerMan : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritWalkerMan>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritWalkerMan.B0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerMan1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritWalkerMan.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerMan1);
            }
        }
        public sealed class Button2_SpiritWalkerMan : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritWalkerMan>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritWalkerMan.C" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerMan2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritWalkerMan.C" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritWalkerMan2);
                    TalkID = 0;
                }
            }
        }
    }
}