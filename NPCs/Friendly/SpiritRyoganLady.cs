using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Quest;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Textures;
using Redemption.UI.Dialect;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Terraria.Player;

namespace Redemption.NPCs.Friendly
{
    public class SpiritRyoganLady : ModRedeNPC
    {
        public override string Texture => "Redemption/NPCs/Friendly/SpiritNiricLady";
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Old Spirit Lady");
            Main.npcFrameCount[NPC.type] = 4;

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
            NPC.width = 44;
            NPC.height = 48;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = KINGDOM;
        }
        public override bool HasTalkButton() => true;
        public override bool HasCruxButton(Player player) => true;
        public override void CruxButton(Player player)
        {
            Main.npcChatText = RedeQuest.spiritLadyVar >= 8 ? Language.GetTextValue("Mods.Redemption.Dialogue.SpiritRyoganLady.OfferCruxDialogue2") : Language.GetTextValue("Mods.Redemption.Dialogue.SpiritRyoganLady.OfferCruxDialogue");
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive && RedeQuest.spiritLadyVar < 8;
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

            if (RedeQuest.spiritLadyVar != 7)
            {
                NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
                NPC.LookAtEntity(player);
            }
            else
                NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 10;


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
            if (RedeQuest.spiritLadyVar >= 8)
                NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            else
                NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 80, 120);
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

        public override bool CanChat() => RedeQuest.spiritLadyVar != 7;
        public override string GetChat()
        {
            //RedeQuest.spiritLadyVar = 0;
            //DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0, true);
            //DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady1, true);

            int item = ItemType<BlessingOfTheDepths>();
            ItemSpaceStatus status = Main.LocalPlayer.ItemSpace(new Item(item));

            if (RedeQuest.spiritLadyVar >= 8 && !Main.LocalPlayer.Redemption().usedDepthBlessing && !Main.LocalPlayer.HasItemInAnyInventory(ItemType<BlessingOfTheDepths>()) && Main.LocalPlayer.CanPullItem(new Item(item), status))
                Main.LocalPlayer.QuickSpawnItem(NPC.GetSource_GiftOrReward(), ItemType<BlessingOfTheDepths>());

            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (TalkID <= 0)
                CurrentTalk = 0;

            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeQuest.spiritLadyVar >= 8)
                return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritRyoganLady.Chat2");
            if (RedeQuest.spiritLadyVar <= 6 && Main.LocalPlayer.HasItemInAnyInventory(ItemType<LadyAutomatonRemains>()))
                return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritRyoganLady.Chat1");
            if (RedeQuest.spiritLadyVar != 1)
                return "...";
            return Language.GetTextValue("Mods.Redemption.Dialogue.SpiritRyoganLady.Chat0");
        }

        Asset<Texture2D> wholeTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            wholeTex ??= Request<Texture2D>(Texture + "_Whole");

            Asset<Texture2D> tex = TextureAssets.Npc[NPC.type];
            if (RedeQuest.spiritLadyVar >= 8)
                tex = wholeTex;

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (RedeQuest.spiritLadyVar < 8)
            {
                Asset<Texture2D> bigFlareAni = CommonTextures.BigFlare;
                spriteBatch.Draw(bigFlareAni.Value, NPC.Center - screenPos, null, NPC.GetAlpha(new Color(195, 231, 231)) * .6f, 0, bigFlareAni.Size() / 2, NPC.scale * NPC.Opacity * .8f, effects, 0);
            }

            spriteBatch.Draw(tex.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
        public sealed class Button0_SpiritRyoganLady : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritRyoganLady>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk == 2 && TalkID > 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritRyoganLady.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                string s = Mod.GetLocalization("Dialogue.SpiritRyoganLady.A" + TalkID).Value;
                if (TalkID == 0)
                {
                    s = RedeQuest.spiritLadyVar switch
                    {
                        0 => Mod.GetLocalization("Dialogue.SpiritRyoganLady.A0").Value,
                        >= 8 => Mod.GetLocalization("Dialogue.SpiritRyoganLady.A0C").Value,
                        _ => Mod.GetLocalization("Dialogue.SpiritRyoganLady.A0B").Value,
                    };
                }
                Main.npcChatText = s;
                SaveLine(npc, Main.npcChatText);
                if (RedeQuest.spiritLadyVar >= 8)
                {
                    TalkID++;
                    if (TalkID >= maxLines)
                    {
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0);
                        CurrentTalk = 0;
                        TalkID = 0;
                    }
                }
                else
                {
                    CurrentTalk = 0;
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0);
                }
            }
        }
        public sealed class Button1_SpiritRyoganLady : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritRyoganLady>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool RevealRequirements(NPC npc) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0) && RedeQuest.spiritLadyVar != 0;
            public override bool DisableText(NPC npc) => CurrentTalk == 2 && TalkID > 0;

            public override string NewText(NPC npc, Player player)
                => RedeQuest.spiritLadyVar >= 8 ? Mod.GetLocalization("DialogueBox.SpiritRyoganLady.B0B").Value : Mod.GetLocalization("DialogueBox.SpiritRyoganLady.B0").Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.spiritLadyVar >= 8)
                    Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritRyoganLady.B0B").Value;
                else
                    Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritRyoganLady.B0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady1);
            }
        }
        public sealed class Button2_SpiritRyoganLady : HangingButtonBase
        {
            public override int NPCType => NPCType<SpiritRyoganLady>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && RedeQuest.spiritLadyVar < 8;
            public override bool RevealRequirements(NPC npc) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady0) && RedeQuest.spiritLadyVar != 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SpiritRyoganLady.C" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player)
                => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady2) ? Color.Gray : (TalkID > 0 ? RedeColor.QuestMarkerColour : null);

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;
                Main.npcChatText = Mod.GetLocalization("Dialogue.SpiritRyoganLady.C" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                if (RedeQuest.spiritLadyVar < 6)
                {
                    TalkID++;
                    if (TalkID >= maxLines)
                    {
                        if (RedeQuest.spiritLadyVar < 3)
                        {
                            RedeQuest.spiritLadyVar = 3;
                            RedeQuest.SyncData();
                        }

                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SpiritRyoganLady2);
                        CurrentTalk = 0;
                        TalkID = 0;
                    }
                }
                else
                    CurrentTalk = 0;
            }
        }
    }
}