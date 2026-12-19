using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.UI.Dialect;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    public class AlrokSpirit : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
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
            NPC.noTileCollide = true;
            NPC.width = 26;
            NPC.height = 64;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = KINGDOM;
        }
        public override bool HasTalkButton() => RedeBossDowned.downedAlrok;
        public override bool HasCruxButton(Player player) => RedeBossDowned.downedAlrok && !player.HasItem(ItemType<CruxCardAlrok>());
        public override string CruxButtonText(Player player)
        {
            if (request && !RedeBossDowned.downedAlrokSpirit)
                return Language.GetTextValue("Mods.Redemption.DialogueBox.Alrok.Challenge");
            else
                return Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override void CruxButton(Player player)
        {
            if (RedeWorld.GetAlignment() < 0)
            {
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.OfferCruxDialogueBad");
                return;
            }

            if (request || RedeBossDowned.downedAlrokSpirit)
            {
                if (request && !RedeBossDowned.downedAlrokSpirit)
                {
                    NPC.ai[0] = 1;
                    NPC.netUpdate = true;
                    Main.CloseNPCChatOrSign();
                    return;
                }
                if (RequestCruxButton.CheckForCard(player))
                {
                    player.QuickSpawnItem(NPC.GetSource_Loot(), ItemType<CruxCardAlrok>());
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.CruxDialogue");
                    Main.npcChatCornerItem = ItemType<CruxCardAlrok>();
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.NoCruxDialogue");
                    Main.npcChatCornerItem = ItemType<EmptyCruxCard>();
                }
            }
            else
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.OfferCruxDialogue");
            request = true;
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(2);
        public override HangingButtonParams RightHangingButton(Player player) => new(2);
        public override string HasPortrait(Player player) => "Spirit";

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (NPC.AnyNPCs(NPCType<EmeraldKnight>()))
            {
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }
            if (NPC.ai[0] == 1)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath6, NPC.position);
                for (int i = 0; i < 16; i++)
                {
                    int dust = Dust.NewDust(NPC.Center - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 2);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(188, 244, 227, 0);
                    Main.dust[dust].color = dustColor;
                }
                NPC.Transform(NPCType<EmeraldKnight_Spirit>());
                NPC.netUpdate = true;
                return;
            }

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
        public override bool CanChat() => true;
        private static bool deadRingedBeforeDefeat;
        public static bool request;
        public static int TalkID;
        public static int CurrentTalk;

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

            if (RedeBossDowned.downedAlrok)
            {
                if (Main.LocalPlayer.HasItem(ItemType<BloodBeckoner>()))
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.ChatStaff");
                if (Main.LocalPlayer.HasItem(ItemType<ScarletEye>()))
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.ChatGem");

                if (deadRingedBeforeDefeat)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.Chat1");
                else
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.Chat2");
            }
            else
            {
                deadRingedBeforeDefeat = true;
                return Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.Chat0");
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }

        #region Buttons
        public sealed class Button0_Alrok : HangingButtonBase
        {
            public override int NPCType => NPCType<AlrokSpirit>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Alrok.A0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Alrok0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Alrok.A0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Alrok0);
            }
        }
        public sealed class Button1_Alrok : HangingButtonBase
        {
            public override int NPCType => NPCType<AlrokSpirit>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Alrok.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Alrok1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Alrok.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Alrok1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button2_Alrok : HangingButtonBase
        {
            public override int NPCType => NPCType<AlrokSpirit>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => CurrentTalk == 1 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Alrok1);
            public override bool DisableText(NPC npc) => CurrentTalk == 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Alrok.C0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Alrok2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Alrok.C0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Alrok2);
            }
        }
        public sealed class Button3_Alrok : HangingButtonBase
        {
            public override int NPCType => NPCType<AlrokSpirit>();
            public override int YOffset => 1;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => CurrentTalk == 1 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Alrok1);
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Alrok.D" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Alrok3) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Alrok.D" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Alrok3);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Challenge_Alrok : ChatButton
        {
            public override double Priority => 95.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Alrok.Challenge");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<AlrokSpirit>() && !RedeGlobalButton.talkActive && (RedeBossDowned.downedAlrokSpirit || RedeWorld.GetAlignment() < 0) && Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new((byte)(180 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                npc.ai[0] = 1;
                npc.netUpdate = true;
                Main.CloseNPCChatOrSign();
            }
        }
        #endregion
    }
}