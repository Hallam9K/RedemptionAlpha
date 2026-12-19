using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Tools.PreHM;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.UI.Dialect;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly
{
    public class SpiritGathicMan : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Old Spirit Man");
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
            NPC.width = 44;
            NPC.height = 48;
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
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.SpiritGathicMan").Value)
            });
        }

        public override bool HasTalkButton() => true;
        public override bool HasCruxButton(Player player) => !player.HasItem(ItemType<CruxCardGathicSkeletons>());
        public override string CruxButtonText(Player player)
        {
            bool offering = player.HasItem(ItemType<GraveSteelBattleaxe>());
            return request && offering ? Language.GetTextValue("Mods.Redemption.DialogueBox.SpiritGathicMan.Offer") : Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override void CruxButton(Player player)
        {
            RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardGathicSkeletons>(), "SpiritGathicMan.NoCruxDialogue", "SpiritGathicMan.CruxDialogue", "SpiritGathicMan.OfferCruxDialogue", ref request, ItemType<GraveSteelBattleaxe>());
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(1);
        public override string HasPortrait(Player player) => "Spirit";

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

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
        public static bool request;
        public static int TalkID;
        public static int CurrentTalk;

        public override bool CanChat() => true;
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

            if (RedeQuest.shadesoulVar is 7)
                return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritGathicMan.Dialogue2");
            return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritGathicMan.Dialogue");
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
        public sealed class Button0_SpiritGathicMan : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritGathicMan>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritGathicMan.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritGathicMan.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_SpiritGathicMan : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritGathicMan>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritGathicMan.B0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritGathicMan.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan1);
            }
        }
        public sealed class Button2_SpiritGathicMan : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritGathicMan>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => (RedeBossDowned.downedSkullDigger || RedeQuest.shadesoulVar is 6 or 7) && DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan0);
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player)
            {
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan2) && RedeQuest.shadesoulVar is 6 or 7)
                    return Mod.GetLocalization("DialogueBox.SpiritGathicMan.C" + (TalkID + 2)).Value;
                return Mod.GetLocalization("DialogueBox.SpiritGathicMan.C" + TalkID).Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan2) && RedeQuest.shadesoulVar is 6 or 7)
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan2B) ? Color.Gray : null;
                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan2) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan2) && RedeQuest.shadesoulVar is 6 or 7)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritGathicMan.C" + (TalkID + 2)).Value;
                    if (RedeQuest.shadesoulVar is 7)
                    {
                        TalkID++;
                        if (TalkID >= maxLines)
                        {
                            DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan2B);
                            CurrentTalk = 0;
                            TalkID = 0;
                        }
                    }
                    else
                        CurrentTalk = 0;
                }
                else
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritGathicMan.C" + TalkID).Value;
                    TalkID++;
                    if (TalkID >= maxLines)
                    {
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritGathicMan2);
                        CurrentTalk = 0;
                        TalkID = 0;
                    }
                }
                SaveLine(npc, Main.npcChatText);
            }
        }
    }
}