using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Quest;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.UI.Dialect;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Kingdom
{
    public class MurotanSpirit : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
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
            NPC.height = 64;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[2] { GetInstance<RuinedKingdomBiome>().Type, GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = KINGDOM;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.MurotanSpirit").Value)
            });
        }
        public override bool HasTalkButton() => true;
        public override bool HasCruxButton(Player player) => !player.HasItem(ItemType<CruxCardPicket>());
        public override string CruxButtonText(Player player)
        {
            return request && KingdomArea.murotanQuest ? Language.GetTextValue("Mods.Redemption.DialogueBox.MurotanSpirit.QuestFinished") : Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override void CruxButton(Player player)
        {
            if (request && KingdomArea.murotanQuest)
            {
                if (RequestCruxButton.CheckForCard(player))
                {
                    player.QuickSpawnItem(NPC.GetSource_Loot(), ItemType<CruxCardPicket>());
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.MurotanSpirit.CruxDialogue");
                    Main.npcChatCornerItem = ItemType<CruxCardPicket>();
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.MurotanSpirit.NoCruxDialogue");
                    Main.npcChatCornerItem = ItemType<EmptyCruxCard>();
                }
            }
            else
            {
                if (!player.HasItemInAnyInventory(ItemType<RubyWaltz>()))
                    player.QuickSpawnItem(NPC.GetSource_Loot(), ItemType<RubyWaltz>());

                Main.npcChatCornerItem = ItemType<RubyWaltz>();
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.MurotanSpirit.OfferCruxDialogue");
            }
            request = true;
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(3);
        public override HangingButtonParams RightHangingButton(Player player) => new(3);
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
                NPC.velocity.Y -= 3;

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

            return Language.GetTextValue("Mods.Redemption.Dialogue.MurotanSpirit.Chat0");
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }

        #region Buttons
        public sealed class Button0_Murotan : HangingButtonBase
        {
            public override int NPCType => NPCType<MurotanSpirit>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.MurotanSpirit.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                string s = Mod.GetLocalization("Dialogue.MurotanSpirit.A" + TalkID).Value;
                if (TalkID == 1)
                {
                    if (RedeWorld.GetAlignment() >= 0)
                        s += Mod.GetLocalization("Dialogue.MurotanSpirit.A1G").Value;
                    else
                        s += Mod.GetLocalization("Dialogue.MurotanSpirit.A1B").Value;
                }

                Main.npcChatText = s;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_Murotan : HangingButtonBase
        {
            public override int NPCType => NPCType<MurotanSpirit>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.MurotanSpirit.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.MurotanSpirit.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button2_Murotan : HangingButtonBase
        {
            public override int NPCType => NPCType<MurotanSpirit>();
            public override int YOffset => 2;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => CurrentTalk == 2 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit1);

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.MurotanSpirit.C0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.MurotanSpirit.C0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit2);
            }
        }
        public sealed class Button3_Murotan : HangingButtonBase
        {
            public override int NPCType => NPCType<MurotanSpirit>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => CurrentTalk == 2 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit1);

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.MurotanSpirit.D0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.MurotanSpirit.D0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit3);
            }
        }
        public sealed class Button4_Murotan : HangingButtonBase
        {
            public override int NPCType => NPCType<MurotanSpirit>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.MurotanSpirit.E0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit4) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.MurotanSpirit.E0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit4);
            }
        }
        public sealed class Button5_Murotan : HangingButtonBase
        {
            public override int NPCType => NPCType<MurotanSpirit>();
            public override int YOffset => 2;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => KingdomArea.murotanQuest;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.MurotanSpirit.F0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit5) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.MurotanSpirit.F0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.MurotanSpirit5);
            }
        }
        #endregion
    }
}