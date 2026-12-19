using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Summons;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using ReLogic.Content;
using ReLogic.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Terraria.UI;

namespace Redemption.NPCs.Friendly
{
    public class SkullDiggerFriendly : ModRedeNPC
    {
        public override string Texture => "Redemption/NPCs/Minibosses/SkullDigger/SkullDigger";

        private static Asset<Texture2D> HeadIcon;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            HeadIcon = Request<Texture2D>(Texture + "_Head_Boss");
        }
        public override void Unload()
        {
            HeadIcon = null;
        }

        public enum ActionState
        {
            Idle,
            Saved,
            Fading
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public float[] oldrot = new float[5];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Skull Digger");
            Main.npcFrameCount[NPC.type] = 4;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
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
            NPC.width = 60;
            NPC.height = 92;
            NPC.friendly = true;
            NPC.lifeMax = 2400;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath51;
            NPC.knockBackResist = 0f;
            NPC.rarity = 1;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;

            DialogueBoxStyle = CAVERN;
        }

        public override bool HasTalkButton() => true;

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<SoulScepter>(), ItemType<SoulScepter_Mournful>()]]);

        public override string HasPortrait(Player player) => "SkullDigger";

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
        public override bool CheckActive() => !spoken;
        private bool spoken;
        public override void AI()
        {
            if (spoken)
                NPC.DiscourageDespawn(60);
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            if (!RedeHelper.AnyProjectiles(ProjectileType<SkullDiggerFriendly_FlailBlade>()))
                NPC.Shoot(NPC.Center, ProjectileType<SkullDiggerFriendly_FlailBlade>(), NPC.damage, Vector2.Zero, NPC.whoAmI);

            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;

            switch (AIState)
            {
                case ActionState.Saved:
                    if (Main.LocalPlayer.talkNPC == -1 && AITimer == 0)
                        AITimer = 1;

                    if (AITimer > 0)
                    {
                        AITimer++;
                        NPC.alpha++;
                        if (Main.rand.NextBool(5))
                            Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y), NPC.width, NPC.height, DustID.PurificationPowder);

                        if (AITimer == 60)
                            CombatText.NewText(NPC.getRect(), Color.GhostWhite, Language.GetTextValue("Mods.Redemption.Cutscene.SkullDigger.1"), true, false);
                        if (AITimer == 120)
                            CombatText.NewText(NPC.getRect(), Color.GhostWhite, Language.GetTextValue("Mods.Redemption.Cutscene.SkullDigger.2"), true, false);
                        if (NPC.alpha >= 255)
                        {
                            Item.NewItem(NPC.GetSource_Loot(), (int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height, ItemType<SkullDiggerTrophy>());

                            for (int i = 0; i < 50; i++)
                            {
                                int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.PurificationPowder, 0f, 0f, 100, default, 2.5f);
                                Main.dust[dustIndex].velocity *= 2.6f;
                            }
                            Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.SkullDigger"), Colors.RarityPurple.R, Colors.RarityPurple.G, Colors.RarityPurple.B);

                            if (!RedeBossDowned.skullDiggerSaved)
                                RedeWorld.Alignment++;

                            NPC.netUpdate = true;
                            NPC.SetEventFlagCleared(ref RedeBossDowned.skullDiggerSaved, -1);

                            NPC.active = false;
                        }
                    }
                    break;
            }
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
                oldrot[k] = oldrot[k - 1];
            oldrot[0] = NPC.rotation;
        }

        public override bool CanChat() => AIState is not ActionState.Fading;
        public override string GetChat()
        {
            spoken = true;
            return Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.Dialogue");
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 3 * frameHeight)
                    NPC.frame.Y = 0 * frameHeight;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D HandsTex = Request<Texture2D>("Redemption/NPCs/Minibosses/SkullDigger/SkullDigger_Hands").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;

            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(Color.LightCyan) * 0.3f, oldrot[i], NPC.frame.Size() / 2, NPC.scale + 0.1f, effects, 0);
            }

            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            Rectangle rect = new(0, 0, HandsTex.Width, HandsTex.Height);
            spriteBatch.Draw(HandsTex, NPC.Center - screenPos - new Vector2(14, -32), new Rectangle?(rect), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (RedeBossDowned.skullDiggerSaved || !RedeBossDowned.keeperSaved || NPC.AnyNPCs(NPC.type))
                return 0;
            bool sorrow = spawnInfo.Player.HasItem(ItemType<SorrowfulEssence>());
            return SpawnCondition.Cavern.Chance * (sorrow ? 0.08f : 0.03f);
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }

        public sealed class SkullDiggerMapIconLayer : ModMapLayer
        {
            public override void Draw(ref MapOverlayDrawContext context, ref string text)
            {
                const float scale = 1f;

                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.ModNPC is not SkullDiggerFriendly)
                        continue;

                    Vector2 position = npc.Center.ToTileCoordinates().ToVector2();
                    if (context.Draw(HeadIcon.Value, position, Color.White, new SpriteFrame(1, 1, 0, 0), scale, scale, Alignment.Center).IsMouseOver)
                        text = npc.TypeName;
                }
            }
        }
    }
    public class GiveWeddingRingButton : ChatButton
    {
        public override double Priority => 4.0;
        public override string Text(NPC npc, Player player) => !Main.LocalPlayer.HasItem(ItemType<WeddingRing>()) ? "???" : Language.GetTextValue("Mods.Redemption.DialogueBox.SkullDigger.Give");
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SkullDiggerFriendly>() && npc.ai[0] != 1;
        public override Color? OverrideColor(NPC npc, Player player)
        {
            if (!Main.LocalPlayer.HasItem(ItemType<WeddingRing>()))
                return Color.Gray;
            return RedeColor.TextPositive;
        }

        public override void OnClick(NPC npc, Player player)
        {
            if (!Main.LocalPlayer.HasItem(ItemType<WeddingRing>()))
                return;
            SoundEngine.PlaySound(SoundID.Chat);
            int ring = Main.LocalPlayer.FindItem(ItemType<WeddingRing>());
            if (ring >= 0)
            {
                Main.LocalPlayer.inventory[ring].stack--;
                if (Main.LocalPlayer.inventory[ring].stack <= 0)
                    Main.LocalPlayer.inventory[ring] = new Item();
            }

            if ((BasePlayer.HasHelmet(Main.LocalPlayer, ItemID.TheBrideHat) && BasePlayer.HasChestplate(Main.LocalPlayer, ItemID.TheBrideDress)) || (BasePlayer.HasHelmet(Main.LocalPlayer, ItemID.TopHat) && BasePlayer.HasChestplate(Main.LocalPlayer, ItemID.TuxedoShirt) && BasePlayer.HasLeggings(Main.LocalPlayer, ItemID.TuxedoPants)))
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.WeddingRingDialogue2");
            else
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.WeddingRingDialogue1");
            npc.ai[0] = 1;
            NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
        }
    }
    public class SkullDiggerFriendly_Spirit : SkullDiggerFriendly
    {
        public override bool HasTalkButton() => (RedeQuest.shadesoulVar < 5 || RedeBossDowned.wardenSaved) && RedeQuest.shadesoulVar != 10;
        public override bool HasCruxButton(Player player) => !player.HasItem(ItemType<CruxCardSkullDigger>());
        public override void CruxButton(Player player)
        {
            RequestCruxButton.RequestCrux(NPC, player, ItemType<CruxCardSkullDigger>(), "SkullDigger.NoCruxSpiritDialogue", "SkullDigger.CruxSpiritDialogue");
        }
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive && (RedeBossDowned.wardenSaved || RedeQuest.shadesoulVar < 5);
        public override bool HasRightHangingButton(Player player) => RedeGlobalButton.talkActive && !RedeBossDowned.wardenSaved && RedeQuest.shadesoulVar is 4;
        public override string HasPortrait(Player player) => "SkullDiggerSpirit";

        public override string Texture => "Redemption/NPCs/Minibosses/SkullDigger/SkullDigger";
        private static Texture2D Bubble => !Main.dedServ ? Request<Texture2D>(Redemption.EMPTY_TEXTURE).Value : null;
        private static readonly SoundStyle voice = CustomSounds.CreepySpiritVoice with { Volume = .2f, Pitch = -1f };
        public override bool CheckActive() => false;
        public override bool PreAI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (AIState != ActionState.Fading && !Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
            {
                NPC.alpha += 10;
                if (NPC.alpha >= 255)
                {
                    bool oneActive = false;
                    for (int i = 0; i < Main.maxPlayers; i++)
                    {
                        Player player2 = Main.player[i];
                        if (!player2.active || player2.dead || !player2.RedemptionAbility().SpiritwalkerActive)
                            continue;

                        oneActive = true;
                    }
                    if (!oneActive)
                        NPC.active = false;
                }
                return false;
            }
            else
            {
                if (NPC.alpha > 30 && AIState != ActionState.Fading)
                    NPC.alpha -= 10;
            }

            if (!RedeHelper.AnyProjectiles(ProjectileType<SkullDiggerFriendly_FlailBlade>()))
                NPC.Shoot(NPC.Center, ProjectileType<SkullDiggerFriendly_FlailBlade>(), NPC.damage, Vector2.Zero, NPC.whoAmI, 1);

            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
            if (AIState is ActionState.Fading)
            {
                NPC.spriteDirection = 1;
                switch (NPC.ai[2])
                {
                    default:
                        if (NPC.DistanceSQ(Main.LocalPlayer.Center) < 300 * 300)
                        {
                            NPC.ai[2] = 1;
                            NPC.netUpdate = true;
                        }
                        break;
                    case 1:
                        NPC.Redemption().BlockFastForwardDialogue = true;
                        if (NPC.DistanceSQ(Main.LocalPlayer.Center) < 300 * 300)
                            RedeSystem.Silence = true;
                        if (AITimer++ == 40 && !Main.dedServ)
                        {
                            DialogueChain chain = new();
                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.SkullDigger.Fading1"), Color.LightCyan, Color.Gray, voice with { Volume = 0.01f }, .08f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.SkullDigger.Fading2"), Color.LightCyan, Color.Gray, voice with { Volume = 0.01f }, .08f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.SkullDigger.Fading3"), Color.LightCyan, Color.Gray, voice with { Volume = 0.01f }, .12f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.SkullDigger.Fading4"), Color.LightCyan, Color.Gray, voice with { Volume = 0.01f }, .14f, .1f, 1f, true, bubble: Bubble, endID: 1));
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                        if (AITimer >= 2000)
                        {
                            NPC.alpha++;
                            if (NPC.alpha >= 500)
                            {
                                if (RedeQuest.shadesoulVar < 7 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.shadesoulVar = 7;
                                    RedeQuest.SyncData();
                                }
                                NPC.active = false;
                            }
                        }
                        break;
                }

                if (NPC.alpha <= 230)
                {
                    NPC.alpha += Main.rand.Next(-10, 11);
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 200, 230);
                }
            }
            else
            {
                if (NPC.alpha <= 30)
                {
                    NPC.alpha += Main.rand.Next(-10, 11);
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 0, 30);
                }
            }
            return false;
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 2000;
        }

        public static int TalkID;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeBossDowned.wardenSaved && RedeQuest.shadesoulVar is 10)
                return Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.SpiritDialogue3");
            if (RedeQuest.shadesoulVar is 3 or 4 or 5 || DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SkullDigger0))
                return Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.SpiritDialogue2");
            return Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.SpiritDialogue");
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D HandsTex = Request<Texture2D>("Redemption/NPCs/Minibosses/SkullDigger/SkullDigger_Hands").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                Main.spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(Color.LightCyan) * 0.3f, oldrot[i], NPC.frame.Size() / 2, NPC.scale + 0.1f, effects, 0);
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            Rectangle rect = new(0, 0, HandsTex.Width, HandsTex.Height);
            spriteBatch.Draw(HandsTex, NPC.Center - screenPos - new Vector2(14, -32), new Rectangle?(rect), NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!RedeBossDowned.skullDiggerSaved || RedeQuest.shadesoulVar >= 6 || NPC.AnyNPCs(NPC.type))
                return 0;

            if (spawnInfo.Player.RedemptionAbility().SpiritwalkerActive && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
            {
                bool sorrow = spawnInfo.Player.HasItem(ItemType<SorrowfulEssence>());
                return sorrow ? 0.8f : 0.4f;
            }
            return 0;
        }
        public sealed class Button0_SkullDigger : HangingButtonBase
        {
            public override int NPCType => NPCType<SkullDiggerFriendly_Spirit>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && (RedeBossDowned.wardenSaved || RedeQuest.shadesoulVar < 5);

            public override string NewText(NPC npc, Player player)
            {
                if (RedeBossDowned.wardenSaved)
                    return Mod.GetLocalization("DialogueBox.SkullDigger.A0C").Value;
                if (RedeQuest.shadesoulVar is 4)
                    return Mod.GetLocalization("DialogueBox.SkullDigger.A1").Value;
                if (RedeQuest.shadesoulVar is 3)
                    return Mod.GetLocalization("DialogueBox.SkullDigger.A0B").Value;

                return Mod.GetLocalization("DialogueBox.SkullDigger.A0").Value;
            }
            public override Color? NewColor(NPC npc, Player player) => !RedeBossDowned.wardenSaved && RedeQuest.shadesoulVar < 3 && DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.SkullDigger0) ? Color.Gray : (!RedeBossDowned.wardenSaved && RedeQuest.shadesoulVar is 4 ? RedeColor.TextCaution : null);

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeBossDowned.wardenSaved)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.SkullDigger.A0C").Value;
                    SaveLine(npc, Main.npcChatText);
                    if (RedeQuest.shadesoulVar < 10)
                    {
                        RedeQuest.shadesoulVar = 10;
                        RedeQuest.SyncData();
                    }
                    return;
                }
                if (RedeQuest.shadesoulVar is 4)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.A1");
                    SaveLine(npc, Main.npcChatText);
                    if (RedeQuest.shadesoulVar < 6)
                    {
                        RedeQuest.shadesoulVar = 6;
                        RedeQuest.SyncData();
                    }
                    return;
                }
                else if (RedeQuest.shadesoulVar is 3)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.SkullDigger.A0B");
                    SaveLine(npc, Main.npcChatText);
                    if (RedeQuest.shadesoulVar < 4)
                    {
                        RedeQuest.shadesoulVar = 4;
                        RedeQuest.SyncData();
                    }
                    return;
                }
                Main.npcChatText = Mod.GetLocalization("Dialogue.SkullDigger.A0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.SkullDigger0);
            }
        }
        public sealed class Button1_SkullDigger : HangingButtonBase
        {
            public override int NPCType => NPCType<SkullDiggerFriendly_Spirit>();
            public override int YOffset => 0;
            public override bool RightSide => true;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && !RedeBossDowned.wardenSaved && RedeQuest.shadesoulVar == 4;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.SkullDigger.B0").Value;
            public override Color? NewColor(NPC npc, Player player) => RedeColor.TextCaution;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.SkullDigger.B0").Value;
                SaveLine(npc, Main.npcChatText);
                if (RedeQuest.shadesoulVar < 5)
                {
                    RedeQuest.shadesoulVar = 5;
                    RedeQuest.SyncData();
                }
            }
        }
    }
}