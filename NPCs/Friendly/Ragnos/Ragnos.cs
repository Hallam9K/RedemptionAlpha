using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using NVorbis;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.HM;
using Redemption.Items.Quest;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.PreHM;
using Redemption.Textures;
using Redemption.Textures.Emotes;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
using ReLogic.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace Redemption.NPCs.Friendly.Ragnos
{
    [AutoloadHead]
    public class Ragnos : ModRedeNPC
    {
        public static Asset<Texture2D> shieldTexture;
        public static Asset<Texture2D> unconsciousTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            shieldTexture = Request<Texture2D>("Redemption/NPCs/Friendly/Ragnos/Ragnos_Shield");
            unconsciousTexture = Request<Texture2D>("Redemption/NPCs/Friendly/Ragnos/Ragnos_Defeated");
        }
        public override void Unload()
        {
            shieldTexture = null;
            unconsciousTexture = null;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ExtraFramesCount[Type] = 5;
            NPCID.Sets.AttackFrameCount[Type] = 5;
            NPCID.Sets.DangerDetectRange[Type] = 80;
            NPCID.Sets.AttackType[Type] = 3;
            NPCID.Sets.AttackTime[Type] = 18;
            NPCID.Sets.AttackAverageChance[Type] = 3;
            NPCID.Sets.HatOffsetY[Type] = 4;
            NPCID.Sets.FaceEmote[Type] = EmoteBubbleType<RagnosTownNPCEmote>();
            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.SpawnsWithCustomName[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new()
            {
                Velocity = 1f
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
        }

        static bool Travelling;
        public override void SetDefaults()
        {
            if (RedeQuest.RagnosQuestComplete)
            {
                NPC.defense = 400;
                NPC.lifeMax = 2500;
                NPC.townNPC = false;
                TownNPCStayingHomeless = false;
                Travelling = true;
            }
            else
            {
                NPC.defense = 140;
                NPC.lifeMax = 250;
                NPC.townNPC = true;
                TownNPCStayingHomeless = true;
                Travelling = false;
            }
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 46;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 40;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            if (Unconscious > 0)
                NPC.dontTakeDamage = true;

            DialogueBoxStyle = EPIDOTRA;

            AnimationType = NPCID.Guide;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            bool nearAltar = false;
            for (int x = -60; x <= 60; x++)
            {
                for (int y = -60; y <= 60; y++)
                {
                    Point tileToNPC = NPC.Center.ToTileCoordinates();
                    int type = Framing.GetTileSafely(tileToNPC.X + x, tileToNPC.Y + y).TileType;
                    if (type == TileID.LihzahrdAltar)
                    {
                        nearAltar = true;
                        break;
                    }
                }
            }
            if (nearAltar)
                modifiers.FinalDamage *= .1f;
        }

        public override bool CanChat() => true;
        public override bool NeedSaving() => !RedeQuest.RagnosQuestComplete;

        public override bool HasTalkButton() => (RedeQuest.ragnosVar >= 4 && Unconscious <= 0 && !RedeQuest.RagnosGolemDefeat) || RedeBossDowned.GoldenGateway;
        public override bool HasReviveButton() => Unconscious > 0;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive || (RedeQuest.RagnosQuestComplete && Travelling && Unconscious <= 0);
        public override bool HasRightHangingButton(Player player)
        {
            if (RedeGlobalButton.talkActive)
                return RedeGlobalButton.talkID == 1 && !Travelling;
            return RedeQuest.RagnosQuestComplete && Travelling && Unconscious <= 0;
        }
        public override HangingButtonParams LeftHangingButton(Player player)
        {
            if (!RedeGlobalButton.talkActive && RedeQuest.RagnosQuestComplete && Travelling)
                return new(1);
            return Travelling ? new(RedeBossDowned.GoldenGateway && RedeQuest.RagnosQuestComplete ? 3 : 2) : new(1);
        }
        public override HangingButtonParams RightHangingButton(Player player)
        {
            if (!RedeGlobalButton.talkActive && RedeQuest.RagnosQuestComplete && Travelling)
                return new(1);
            return new(5);
        }

        public override AttuneButtonParams Attunements(Player player) => new(true, [[ItemType<SunshardGreatstaff>(), ItemType<SunshardGreatstaff_Light>()]]);

        public override string HasPortrait(Player player) => "Ragnos";

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Ragnos")),
            });
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (RedeQuest.RagnosQuestComplete && Main.dayTime && !spawnInfo.Water && RedeBossDowned.GoldenGateway && !RedeQuest.TemplarsLeft && !RedeBossDowned.downedNebuleus && spawnInfo.Player.InModBiome<TemplarCampBiome>() && !NPC.AnyNPCs(Type) && !NPC.AnyNPCs(NPCType<Ragnos_DHN>()) && !RedeHelper.BossActive())
                return 100f;
            if (NPC.downedGolemBoss)
                return 0f;
            if (RedeQuest.RagnosQuestComplete && Main.dayTime && !spawnInfo.Water && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.Player.ZoneCorrupt && !spawnInfo.Player.ZoneCrimson && !NPC.AnyNPCs(Type) && !NPC.AnyNPCs(NPCType<Ragnos_DHN>()) && !RedeHelper.BossActive())
                return 0.1f;
            return 0f;
        }
        public override bool CheckActive()
        {
            if (RedeQuest.RagnosQuestComplete || Travelling)
                return true;
            return base.CheckActive();
        }

        public bool BeenFed;
        public bool DefeatedQueenSlime;
        public int Unconscious;
        public static bool OfferFoodAvailable;
        public static bool FarewellClicked;
        public override void LoadData(TagCompound tag)
        {
            BeenFed = tag.GetBool("BeenFed");
            Unconscious = tag.GetInt("Unconscious");
        }
        public override void SaveData(TagCompound tag)
        {
            tag["BeenFed"] = BeenFed;
            tag["Unconscious"] = Unconscious;
        }

        public override bool UsesPartyHat() => Unconscious <= 0;
        public float[] doorVars = new float[3];
        public override bool PreAI()
        {
            if (RedeBossDowned.downedNebuleus)
            {
                NPC.active = false;
                return false;
            }
            if (!Travelling && !RedeQuest.RagnosQuestComplete && NPC.downedGolemBoss)
            {
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.Departed", NPC.FullName);
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));

                NPC.active = false;
                return false;
            }
            if (Travelling && RedeBossDowned.GoldenGateway && RedeQuest.RagnosQuestComplete)
            {
                if (Unconscious > 0)
                {
                    NPC.velocity.X = 0;
                    if (--Unconscious == 1)
                    {
                        Revived();
                        return false;
                    }
                    if (!NPC.dontTakeDamage)
                        NPC.dontTakeDamage = true;
                    return false;
                }
                return true;
            }
            if (!RedeQuest.RagnosGolemDefeat && RedeQuest.RagnosHired && NPC.downedGolemBoss && Main.netMode != NetmodeID.MultiplayerClient)
            {
                RedeQuest.ragnosVar = 9;
                RedeQuest.SyncData();
            }
            bool queenSlime = !NPC.downedQueenSlime && NPC.AnyNPCs(NPCID.QueenSlimeBoss);
            bool golem = !NPC.downedGolemBoss && NPC.AnyNPCs(NPCID.Golem);

            if (Main.LocalPlayer.talkNPC != NPC.whoAmI)
            {
                if (RedeQuest.RagnosHired && queenSlime)
                {
                    NPC.SetDefaults(NPCType<Ragnos_DHN>());
                    NPC.position.X -= 4;
                    NPC.netUpdate = true;
                    return false;
                }
                if (RedeQuest.RagnosQuestComplete && NPC.AnyNPCs(NPCID.Golem))
                {
                    NPC.SetDefaults(NPCType<Ragnos_DHN>());
                    NPC.position.X -= 4;
                    NPC.netUpdate = true;
                    return false;
                }
                bool nearAltar = false;
                for (int x = -60; x <= 60; x++)
                {
                    for (int y = -60; y <= 60; y++)
                    {
                        Point tileToNPC = NPC.Center.ToTileCoordinates();
                        int type = Framing.GetTileSafely(tileToNPC.X + x, tileToNPC.Y + y).TileType;
                        if (type == TileID.LihzahrdAltar)
                        {
                            nearAltar = true;
                            break;
                        }
                    }
                }
                bool leaveCondition = RedeHelper.BossActive() && !queenSlime && !NPC.AnyNPCs(NPCID.Golem);
                if (Travelling && (leaveCondition || FarewellClicked || (nearAltar && !RedeQuest.RagnosHired)))
                {
                    if (!FarewellClicked || (nearAltar && !RedeQuest.RagnosHired))
                        EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 16);
                    NPC.SetDefaults(NPCType<Ragnos_DHN>());
                    NPC.position.X -= 4;
                    (NPC.ModNPC as DynamicNPC).HideWeapon[1] = true;
                    NPC.ai[0] = 10;
                    NPC.netUpdate = true;
                    return false;
                }
            }

            if (Unconscious > 0)
            {
                NPC.velocity.X = 0;
                if (--Unconscious == 1)
                {
                    Revived();
                    return false;
                }
                if (!NPC.dontTakeDamage)
                    NPC.dontTakeDamage = true;
                return false;
            }
            #region Ragnos get milk (new key)
            if (RedeQuest.ragnosNewKey && RedeQuest.ragnosKeyTimer > 0 && Main.LocalPlayer.talkNPC != NPC.whoAmI)
            {
                Vector2 anglonPortalPos = new(((RedeGen.newbCavePoint.X + 35) * 16) - 8, ((RedeGen.newbCavePoint.Y + 6) * 16) - 4);
                switch (NPC.ai[0])
                {
                    default:
                        NPC.LookByVelocity();
                        NPC.dontTakeDamage = true;
                        if (NPC.DistanceSQ(anglonPortalPos) < 200 * 200)
                        {
                            NPC.ai[1] = 0;
                            NPC.ai[2] = 0;
                            NPC.ai[0] = 1;
                            NPC.netUpdate = true;
                        }
                        else
                        {
                            BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);
                            NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 12, anglonPortalPos.Y);
                            NPCHelper.HorizontallyMove(NPC, anglonPortalPos, 0.18f, 3, 18, 18, NPC.Center.Y > anglonPortalPos.Y);
                            if (!Collision.CanHitLine(NPC.position, NPC.width, NPC.height, anglonPortalPos - Vector2.One, 2, 2))
                                NPC.ai[2]++;
                            if (NPC.ai[2] >= 180)
                            {
                                NPC.ai[1] = 0;
                                NPC.ai[2] = 0;
                                NPC.ai[0] = 2;
                            }
                        }
                        break;
                    case 1:
                        NPC.noTileCollide = true;
                        if (NPC.ai[1]++ == 0 && NPC.velocity.Y == 0)
                            NPC.velocity = NPC.GetArcVel(anglonPortalPos, .3f, 80);
                        if (NPC.ai[1] > 10)
                            NPC.Move(anglonPortalPos, 20, 10);
                        NPC.rotation = NPC.velocity.X * 0.05f;
                        if (NPC.velocity.Y != 0)
                            NPC.frame.Y = 52;

                        if (NPC.DistanceSQ(anglonPortalPos) < 40 * 40)
                        {
                            SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, NPC.position);
                            for (int i = 0; i < 30; i++)
                            {
                                int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                                Main.dust[dust].noGravity = true;
                                Color dustColor = new(Color.DarkOliveGreen.R, Color.DarkOliveGreen.G, Color.DarkOliveGreen.B) { A = 0 };
                                Main.dust[dust].color = dustColor;
                                Main.dust[dust].velocity *= 3f;
                            }
                            NPC.active = false;
                        }
                        break;
                    case 2:
                        NPC.velocity.X *= .5f;
                        if (NPC.ai[1]++ == 0)
                            SoundEngine.PlaySound(SoundID.Item3, NPC.position);
                        if (NPC.ai[1] >= 16)
                        {
                            for (int i = 0; i < 30; i++)
                                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.MagicMirror);
                            NPC.active = false;
                        }
                        break;
                }
                return false;
            }
            #endregion
            return true;
        }

        public override bool? CanFallThroughPlatforms() => RedeQuest.ragnosNewKey && RedeQuest.ragnosKeyTimer > 0 ? NPC.Redemption().fallDownPlatform : null;

        public void Revived()
        {
            Unconscious = 0;
            NPC.life = NPC.lifeMax;
            NPC.dontTakeDamage = false;
            NPC.netUpdate = true;
            Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.NPCWokeUp", NPC.FullName), new Color(50, 125, 255));
        }
        public override bool CheckDead()
        {
            if (Unconscious > 0)
            {
                NPC.life = NPC.lifeMax;
                NPC.netUpdate = true;
                return true;
            }
            Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Unconscious", NPC.FullName), Color.Red.R, Color.Red.G, Color.Red.B);
            RedeGlobalButton.talkActive = false;
            NPC.life = NPC.lifeMax;
            NPC.dontTakeDamage = true;
            Unconscious = 43200;
            NPC.netUpdate = true;
            return false;
        }

        int starsFrame;
        int starsCounter;
        public override void FindFrame(int frameHeight)
        {
            if (Unconscious > 0)
            {
                if (NPC.velocity.Y != 0)
                    NPC.frame.Y = 20 * frameHeight;
                if (++starsCounter >= 10)
                {
                    starsCounter = 0;
                    if (++starsFrame > 3)
                    {
                        starsCounter = 0;
                        starsFrame = 0;
                    }
                }
            }
            if (RedeQuest.ragnosNewKey && RedeQuest.ragnosKeyTimer > 0 && NPC.ai[0] == 2)
                NPC.frame.Y = 22 * frameHeight;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (Unconscious > 0)
            {
                Asset<Texture2D> stars = CommonTextures.StunVisual;
                Rectangle starsRect = stars.Frame(1, 4, 0, starsFrame);
                Vector2 starsOrigin = starsRect.Size() / 2;

                int offsetY = NPC.velocity.Y == 0 ? 6 : 0;
                spriteBatch.Draw(stars.Value, NPC.Center - new Vector2(0, 22 + offsetY) - screenPos, starsRect, NPC.GetAlpha(drawColor), NPC.rotation, starsOrigin, NPC.scale, effects, 0);

                if (NPC.velocity.Y == 0)
                {
                    spriteBatch.Draw(unconsciousTexture.Value, NPC.Center + new Vector2(0, 4) - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, unconsciousTexture.Size() / 2, NPC.scale, effects, 0);
                    return false;
                }
            }

            if (NPC.ai[0] == 15)
                return base.PreDraw(spriteBatch, screenPos, drawColor);

            Rectangle shieldRect = shieldTexture.Frame(2, Main.npcFrameCount[Type], 1, NPC.frame.Y / 52);
            Vector2 shieldOrigin = shieldRect.Size() / 2;

            spriteBatch.Draw(shieldTexture.Value, NPC.Center + new Vector2(0, 1) - screenPos, shieldRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, shieldOrigin, NPC.scale, effects, 0);
            return base.PreDraw(spriteBatch, screenPos, drawColor);
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.ai[0] != 15 || (Unconscious > 0 && NPC.velocity.Y == 0))
                return;

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle shieldRect = shieldTexture.Frame(2, Main.npcFrameCount[Type], 0, NPC.frame.Y / 52);
            Vector2 shieldOrigin = shieldRect.Size() / 2;

            spriteBatch.Draw(shieldTexture.Value, NPC.Center + new Vector2(0, 1) - screenPos, shieldRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, shieldOrigin, NPC.scale, effects, 0);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 20; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            for (int i = 0; i < 10; i++)
                Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            return false;
        }
        public override List<string> SetNPCNameList()
        {
            return new List<string> { Language.GetTextValue("Mods.Redemption.NPCs.Ragnos_Intro.DisplayName") };
        }
        public override ITownNPCProfile TownNPCProfile() => new RagnosProfile();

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

            Player player = Main.LocalPlayer;
            if (Unconscious > 0)
            {
                if (Unconscious >= 43200 - 3600)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.General.UnconsciousStatus1", NPC.FullName);
                return Language.GetTextValue("Mods.Redemption.Dialogue.General.UnconsciousStatus2", NPC.FullName, (int)MathHelper.Lerp(43200 / 3600, 0, Unconscious / 43200f));
            }

            // At Templar Camp
            if (Travelling && RedeBossDowned.GoldenGateway && RedeQuest.RagnosQuestComplete)
            {
                if (RedeQuest.TemplarsLeft || RedeQuest.eymenVar == 14)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.CampChat1");
                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Ragnos2))
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.CampChat0");
            }
            //

            if (!RedeBossDowned.GoldenGateway)
            {
                if (NPC.downedGolemBoss && RedeQuest.RagnosGolemDefeat)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.GolemDefeat");
                else
                {
                    if (player.ZoneLihzhardTemple)
                        return Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.GolemPrefight");
                }

                if (DefeatedQueenSlime && NPC.downedQueenSlime)
                {
                    DefeatedQueenSlime = false;
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.QueenSlimeDefeat");
                }
            }

            if (RedeQuest.ragnosVar <= 2)
            {
                if (RedeQuest.ragnosDugFool)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat0B");
                else
                    return Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat0");
            }

            WeightedRandom<string> chat = new(Main.rand);
            if (Travelling)
            {
                if (!BeenFed)
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat4"), .5);
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat7"));
                    OfferFoodAvailable = true;
                }
                else
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat5"));

                    if (!RedeBossDowned.GoldenGateway)
                    {
                        string c = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat6B");
                        if (player.ZoneSnow)
                            c = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat6C");
                        if (player.ZoneDesert)
                            c = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat6D");
                        if (player.ZoneJungle)
                            c = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat6E");
                        chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat6", c));
                    }
                }
            }
            else
            {
                if (!BeenFed)
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat4"));
                    OfferFoodAvailable = true;
                }
                else
                {
                    chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat5"));
                }
            }
            if (BasePlayer.HasArmorSet(player, "Hallowed", true) || BasePlayer.HasArmorSet(player, "Hallowed", false))
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat8"));
            if (BasePlayer.HasArmorSet(player, "Turtle", true) || BasePlayer.HasArmorSet(player, "Turtle", false))
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat9"));
            if (BasePlayer.HasHelmet(player, ItemType<KingSlayerMask>(), true) || BasePlayer.HasArmorSet(Mod, player, "Hardlight", true) || BasePlayer.HasArmorSet(Mod, player, "Hardlight", false))
                chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat10"));
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 40;
            knockback = 6f;
        }
        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 3;
            randExtraCooldown = 3;
        }

        public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight)
        {
            itemWidth = itemHeight = 46;
        }
        public override void DrawTownAttackSwing(ref Texture2D item, ref Rectangle itemFrame, ref int itemSize, ref float scale, ref Vector2 offset)
        {
            Main.GetItemDrawFrame(ItemType<AnglonicLongsword>(), out item, out itemFrame);
            itemSize = 46;
            if (NPC.ai[1] > NPCID.Sets.AttackTime[NPC.type] * 0.66f)
                offset.Y = 12f;
        }

        public sealed class RagnosIntroButton1 : ChatButton
        {
            public override double Priority => 1.0;
            public override string Text(NPC npc, Player player)
            {
                if (RedeQuest.RagnosGolemDefeat)
                    return Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.D");
                return RedeQuest.ragnosVar < 3 ? Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.A") : Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.C");
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Ragnos>() && (RedeQuest.ragnosVar < 4 || (RedeQuest.RagnosGolemDefeat && !FarewellClicked));
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                if (RedeQuest.RagnosGolemDefeat)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Farewell");
                    FarewellClicked = true;
                    return;
                }
                switch (RedeQuest.ragnosVar)
                {
                    default:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat1");
                        RedeQuest.ragnosVar = 3;
                        RedeQuest.SyncData();
                        break;
                    case 3:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat3");
                        RedeQuest.ragnosVar = 4;
                        RedeQuest.SyncData();
                        break;
                }
            }
        }
        public sealed class RagnosIntroButton2 : ChatButton
        {
            public override double Priority => 2.0;

            static string WayfarerName(bool opposite = false)
            {
                if (opposite)
                {
                    if (WorldGen.crimson)
                        return Language.GetTextValue("Mods.Redemption.NPCs.Zephos_Intro.DisplayName");
                    else
                        return Language.GetTextValue("Mods.Redemption.NPCs.Daerel_Intro.DisplayName");
                }
                else
                {
                    if (WorldGen.crimson)
                        return Language.GetTextValue("Mods.Redemption.NPCs.Daerel_Intro.DisplayName");
                    else
                        return Language.GetTextValue("Mods.Redemption.NPCs.Zephos_Intro.DisplayName");
                }
            }
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.B", WayfarerName());
            public override string Description(NPC npc, Player player) => string.Empty;

            static bool clicked;
            public override bool IsActive(NPC npc, Player player) => RedeQuest.ragnosVar < 4 && npc.type == NPCType<Ragnos>() && !clicked && RedeQuest.wayfarerVars[0] > 1;
            public override void OnClick(NPC npc, Player player)
            {
                clicked = true;
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Chat2", WayfarerName(true));
            }
        }
        public sealed class Button0_Ragnos : HangingButtonBase
        {
            public override int NPCType => NPCType<Ragnos>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Ragnos.A" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Ragnos0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 1;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Ragnos.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Ragnos0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_Ragnos : HangingButtonBase
        {
            public override int NPCType => NPCType<Ragnos>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && Travelling;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Ragnos.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Ragnos1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 3;

                if (TalkID == 0)
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.RenardKnown);

                Main.npcChatText = Mod.GetLocalization("Dialogue.Ragnos.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Ragnos1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button2_Ragnos : HangingButtonBase
        {
            public override int NPCType => NPCType<Ragnos>();
            public override int YOffset => 2;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && Travelling && RedeBossDowned.GoldenGateway && RedeQuest.RagnosQuestComplete;
            public override bool DisableText(NPC npc) => CurrentTalk != 0;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Ragnos.C0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.Ragnos2) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Ragnos.C0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Ragnos2);
            }
        }

        public sealed class OfferFoodButton_Ragnos : ChatButton
        {
            public override double Priority => 10.0;

            static Item FoodOffering(Player player)
            {
                foreach (Item item in player.inventory)
                {
                    if (!ItemID.Sets.IsFood[item.type])
                        continue;

                    return item;
                }
                return null;
            }
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Offer", FoodOffering(player).Name);
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => RedeQuest.ragnosVar >= 4 && npc.type == NPCType<Ragnos>() && !RedeGlobalButton.talkActive && !(npc.ModNPC as Ragnos).BeenFed && FoodOffering(player) != null && OfferFoodAvailable && (!RedeQuest.RagnosGolemDefeat || RedeBossDowned.GoldenGateway);
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.ragnosYouAreAHorriblePerson)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.YummersLarva2");
                    return;
                }

                Item food = FoodOffering(player);
                if (food == null)
                    return;
                if (food.type is ItemID.SpicyPepper)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.YummersSpicy");
                    return;
                }

                string s2 = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Yummers0");
                if (food.buffType == BuffID.WellFed2)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Yummers2", s2);
                    Main.npcChatCornerItem = ItemType<RagnosGoodieBag>();
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RagnosGoodieBag>(), 2);
                }
                else if (food.buffType == BuffID.WellFed3 || food.buffType == BuffType<WellFed4>())
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Yummers3", s2);
                    Main.npcChatCornerItem = ItemType<RagnosGoodieBag>();
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RagnosGoodieBag>(), 4);
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Yummers1", s2);
                    Main.npcChatCornerItem = ItemType<RagnosGoodieBag>();
                    player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RagnosGoodieBag>());
                }

                if (food.type == ItemType<RoastLarva>())
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.YummersLarva");
                    RedeQuest.ragnosYouAreAHorriblePerson = true;
                    RedeQuest.SyncData();
                }
                else
                {
                    List<int> drinks = new() { ItemID.GrubSoup, ItemID.BowlofSoup, ItemID.IceCream, ItemID.Pho, ItemID.BananaSplit, ItemID.BunnyStew, ItemID.ChristmasPudding, ItemType<AncientMushroomSoup>(), ItemType<ChickenSoup>(), ItemType<EvergoldSoup>(), ItemType<IceCreamFloat>() };

                    if (food.UseSound == SoundID.Item3 && !drinks.Contains(food.type))
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.YummersDrink", s2);
                }
                if (npc.ModNPC is Ragnos ragnos)
                {
                    ragnos.BeenFed = true;
                    npc.netUpdate = true;
                }
                food.stack--;

                if (food.stack > 0)
                    return;

                food.active = false;
                food.TurnToAir();
            }
        }
        public sealed class HomeButton_Ragnos : ChatButton
        {
            public override double Priority => 1.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.ForestNymph.4");
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player)
                => npc.type == NPCType<Ragnos>() && RedeGlobalButton.talkActive && RedeQuest.ragnosVar >= 4 && !Travelling && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.RagnosOfferedHome);

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Home");
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.RagnosOfferedHome);
            }
        }
        public sealed class GuessButton_Ragnos : ChatButton
        {
            public override double Priority => 2.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.Guess");
            public override string Description(NPC npc, Player player) => string.Empty;

            static bool AnyGuessActive()
            {
                foreach (NPC guessNPC in Main.ActiveNPCs)
                {
                    if (!guessNPC.friendly)
                        continue;
                    if (guessNPC.ModNPC != null && (guessNPC.ModNPC is Zephos or Daerel or Newb or Fallen or TBot or ForestNymph_Friendly))
                        return true;
                }
                return false;
            }

            public override bool IsActive(NPC npc, Player player) => RedeQuest.ragnosVar >= 4 && npc.type == NPCType<Ragnos>() && RedeGlobalButton.talkActive && RedeGlobalButton.talkID == 0 && !Travelling && AnyGuessActive();
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Guess0");
                RedeGlobalButton.talkID = 1;
            }
        }
        public sealed class GuessWayfarerButton_Ragnos : TalkButtonBase
        {
            static string WayfarerName(bool opposite = false)
            {
                if (opposite)
                {
                    if (WorldGen.crimson)
                        return Language.GetTextValue("Mods.Redemption.NPCs.Zephos_Intro.DisplayName");
                    else
                        return Language.GetTextValue("Mods.Redemption.NPCs.Daerel_Intro.DisplayName");
                }
                else
                {
                    if (WorldGen.crimson)
                        return Language.GetTextValue("Mods.Redemption.NPCs.Daerel_Intro.DisplayName");
                    else
                        return Language.GetTextValue("Mods.Redemption.NPCs.Zephos_Intro.DisplayName");
                }
            }

            protected override int YOffset => 0;
            protected override bool LeftSide => false;
            protected override string DialogueType(NPC npc) => "Ragnos.Guess1";
            protected override bool VisibleRequirement(NPC npc) => RedeGlobalButton.talkID == 1 && RedeHelper.WayfarerActive();
            public override bool IsActive(NPC npc, Player player) => !Travelling && RedeGlobalButton.talkID == 1 && base.IsActive(npc, player);
            protected override int NPCType => NPCType<Ragnos>();

            public override string Text(NPC npc, Player player)
            {
                return VisibleRequirement(npc) ? Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.GuessPerson", Lang.GetNPCNameValue(NPCType<Zephos>())) : "???";
            }

            public override void OnClick(NPC npc, Player player)
            {
                if (!VisibleRequirement(npc))
                    return;
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Guess1", WayfarerName());
            }
        }
        public sealed class GuessFoolButton_Ragnos : TalkButtonBase
        {
            protected override int YOffset => 1;
            protected override bool LeftSide => false;
            protected override string DialogueType(NPC npc) => "Ragnos.Guess2";
            protected override bool VisibleRequirement(NPC npc) => RedeGlobalButton.talkID == 1 && NPC.AnyNPCs(NPCType<Newb>());
            public override bool IsActive(NPC npc, Player player) => !Travelling && RedeGlobalButton.talkID == 1 && base.IsActive(npc, player);
            protected override int NPCType => NPCType<Ragnos>();

            public override void OnClick(NPC npc, Player player)
            {
                if (!VisibleRequirement(npc))
                    return;
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeQuest.ragnosDugFool)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Guess2B") + Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Guess2");
                }
                else
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Guess2");
            }

            public override string Text(NPC npc, Player player)
            {
                return VisibleRequirement(npc) ? Lang.GetNPCNameValue(NPCType<Newb>()) : "???";
            }
        }
        public sealed class GuessFallenButton_Ragnos : TalkButtonBase
        {
            protected override int YOffset => 2;
            protected override bool LeftSide => false;
            protected override string DialogueType(NPC npc) => "Ragnos.Guess3";
            protected override bool VisibleRequirement(NPC npc) => RedeGlobalButton.talkID == 1 && NPC.AnyNPCs(NPCType<Fallen>());
            public override bool IsActive(NPC npc, Player player) => !Travelling && RedeGlobalButton.talkID == 1 && base.IsActive(npc, player);
            protected override int NPCType => NPCType<Ragnos>();

            public override string Text(NPC npc, Player player)
            {
                return VisibleRequirement(npc) ? Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.GuessPerson", Lang.GetNPCNameValue(NPCType<Fallen>())) : "???";
            }
        }
        public sealed class GuessTBotButton_Ragnos : TalkButtonBase
        {
            protected override int YOffset => 3;
            protected override bool LeftSide => false;
            protected override string DialogueType(NPC npc) => "Ragnos.Guess4";
            protected override bool VisibleRequirement(NPC npc) => RedeGlobalButton.talkID == 1 && RedeHelper.TBotActive();
            protected override int NPCType => NPCType<Ragnos>();
            public override bool IsActive(NPC npc, Player player) => !Travelling && RedeGlobalButton.talkID == 1 && base.IsActive(npc, player);

            public override string Text(NPC npc, Player player) => VisibleRequirement(npc) ? Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.GuessPerson", Lang.GetNPCNameValue(NPCType<TBot>())) : "???";
        }
        public sealed class GuessForestNymphButton_Ragnos : TalkButtonBase
        {
            protected override int YOffset => 4;
            protected override bool LeftSide => false;
            protected override string DialogueType(NPC npc) => "Ragnos.Guess5";
            protected override bool VisibleRequirement(NPC npc) => RedeGlobalButton.talkID == 1 && NPC.AnyNPCs(NPCType<ForestNymph_Friendly>());
            protected override int NPCType => NPCType<Ragnos>();
            public override bool IsActive(NPC npc, Player player) => !Travelling && RedeGlobalButton.talkID == 1 && base.IsActive(npc, player);

            public override string Text(NPC npc, Player player) => VisibleRequirement(npc) ? Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.GuessPerson", Lang.GetNPCNameValue(NPCType<ForestNymph>())) : "???";
        }
        public sealed class QuestButton_Ragnos : ChatButton
        {
            public override double Priority => 50.0;

            static bool HasWaterRelicWeapon(Player player) => player.HasItem(ItemType<WaterRelicWeapon>()) || player.HasItem(ItemType<WaterRelicWeapon_Hydrophobic>());

            public override string Text(NPC npc, Player player)
            {
                if (HasWaterRelicWeapon(player))
                    return Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.Present");

                return RedeQuest.ragnosNewKey ? Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.GrabKey") : Language.GetTextValue("Mods.Redemption.DialogueBox.Quest");
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if ((RedeQuest.ragnosVar is 5 or 6) && !RedeQuest.ragnosNewKey && HasWaterRelicWeapon(player))
                    return RedeColor.TextPositive;

                return RedeColor.QuestMarkerColour;
            }
            public override bool IsActive(NPC npc, Player player) => RedeQuest.ragnosVar >= 4 && !RedeQuest.RagnosQuestComplete && npc.type == NPCType<Ragnos>() && !RedeGlobalButton.talkActive;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                switch (RedeQuest.ragnosVar)
                {
                    default:
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Quest");
                        Main.npcChatCornerItem = ItemType<ElderKey>();
                        player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<ElderKey>());
                        RedeQuest.ragnosVar = 5;
                        RedeQuest.SyncData();
                        break;
                    case 5 or 6:
                        if (RedeQuest.ragnosNewKey)
                        {
                            if (RedeQuest.ragnosVar == 6)
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.QuestNewKeyUnlockedChest");
                            else
                                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.QuestNewKey");
                            Main.npcChatCornerItem = ItemType<ElderKey>();
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<ElderKey>());
                            RedeQuest.ragnosNewKey = false;
                            RedeQuest.SyncData();
                            break;
                        }
                        if (HasWaterRelicWeapon(player))
                        {
                            Main.npcChatCornerItem = ItemType<RagnosGoodieBag>();
                            player.QuickSpawnItem(npc.GetSource_GiftOrReward(), ItemType<RagnosGoodieBag>(), 5);

                            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.QuestComplete");
                            npc.townNPC = false;
                            npc.netUpdate = true;

                            RedeWorld.Alignment++;

                            RedeQuest.ragnosVar = 8;
                            RedeQuest.SyncData();
                            break;
                        }
                        if (player.HasItem(ItemType<WaterRelicFragment1>()) || player.HasItem(ItemType<WaterRelicFragment2>()))
                            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.QuestFragments");
                        else
                            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.QuestActive");
                        break;
                }
            }
        }
        public sealed class LostKeyButton_Ragnos : ChatButton
        {
            public override double Priority => 51.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.LostKey");
            public override string Description(NPC npc, Player player) => string.Empty;

            static bool HasWaterRelicWeapon(Player player) => player.HasItemInAnyInventory(ItemType<WaterRelicWeapon>()) || player.HasItemInAnyInventory(ItemType<WaterRelicWeapon_Hydrophobic>());

            public override bool IsActive(NPC npc, Player player) => RedeQuest.ragnosVar is 5 && npc.type == NPCType<Ragnos>() && !RedeGlobalButton.talkActive && !RedeQuest.ragnosNewKey && !player.HasItemInAnyInventory(ItemType<ElderKey>()) && !HasWaterRelicWeapon(player);

            public override void OnClick(NPC npc, Player player)
            {
                npc.Redemption().HideAllButtons = true;
                npc.ai[0] = 0;
                npc.ai[1] = 0;
                npc.ai[2] = 0;
                npc.netUpdate = true;

                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.QuestLostKey");
                RedeQuest.ragnosNewKey = true;
                RedeQuest.ragnosKeyTimer = Main.rand.Next(86400, 86400 * 2);
                RedeQuest.SyncData();
            }
        }
        public sealed class ServiceButton_Ragnos : ChatButton
        {
            public override double Priority => 110.0;
            public override string Text(NPC npc, Player player) => RedeQuest.RagnosHired ? Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.RefuseService") : Language.GetTextValue("Mods.Redemption.DialogueBox.Ragnos.Hire");
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Ragnos>() && !RedeGlobalButton.talkActive && RedeQuest.RagnosQuestComplete && (!NPC.downedQueenSlime || player.ZoneLihzhardTemple) && !RedeQuest.RagnosGolemDefeat;

            public override Color? OverrideColor(NPC npc, Player player) => !RedeQuest.RagnosHired ? null : RedeColor.TextCaution;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (!RedeQuest.RagnosHired)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.Hire");
                    RedeQuest.ragnosVar = 8;
                    RedeQuest.SyncData();
                }
                else if (RedeQuest.ragnosVar == 8)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.RefuseService");
                    RedeQuest.ragnosVar = 7;
                    RedeQuest.SyncData();
                }
            }
        }
        public sealed class Sharpen2Button : ChatButton
        {
            public override double Priority => 200.0;
            public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
            {
                DynamicSpriteFont font = FontAssets.MouseText.Value;
                int textLength = (int)font.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;

                position.X = (Main.screenWidth / 2) - 150 - (textLength / 2);
                position.Y += 56;
            }
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Zephos.Sharpen2.Name");
            public override string Description(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Zephos.Sharpen2.Description");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Ragnos>() && !RedeGlobalButton.talkActive && RedeQuest.RagnosQuestComplete && Travelling;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new Color((byte)(181f * mouseTextColorFactor), (byte)(192f * mouseTextColorFactor), (byte)(193f * mouseTextColorFactor), Main.mouseTextColor);
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (Main.LocalPlayer.BuyItem(2500))
                {
                    SoundEngine.PlaySound(SoundID.Item37, npc.position);
                    Main.LocalPlayer.AddBuff(BuffType<Sharpen2Buff>(), 36000);
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.NoMoney");
                    SoundEngine.PlaySound(SoundID.MenuTick);
                }
            }
        }
        public sealed class ShineArmor2Button : ChatButton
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
                if (player.statDefense <= 0 || (player.armor[0] == null && player.armor[1] == null && player.armor[2] == null))
                    return "???";
                return Language.GetTextValue("Mods.Redemption.DialogueBox.Zephos.ShineArmor2.Name");
            }
            public override string Description(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Zephos.ShineArmor2.Description");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Ragnos>() && !RedeGlobalButton.talkActive && RedeQuest.RagnosQuestComplete && Travelling;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                if (player.statDefense <= 0 || (player.armor[0] == null && player.armor[1] == null && player.armor[2] == null))
                    return Color.Gray;

                float mouseTextColorFactor = Main.mouseTextColor / 255f;
                return new Color((byte)(181f * mouseTextColorFactor), (byte)(192f * mouseTextColorFactor), (byte)(193f * mouseTextColorFactor), Main.mouseTextColor);

            }
            public override void OnClick(NPC npc, Player player)
            {
                if (player.statDefense <= 0 || (player.armor[0] == null && player.armor[1] == null && player.armor[2] == null))
                    return;
                if (Main.LocalPlayer.BuyItem(8000))
                {
                    SoundEngine.PlaySound(SoundID.Item37, npc.position);
                    Main.LocalPlayer.AddBuff(BuffType<ShineArmour2Buff>(), 36000);
                }
                else
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.Ragnos.NoMoney");
                    SoundEngine.PlaySound(SoundID.MenuTick);
                }
            }
        }
    }
    public class RagnosProfile : ITownNPCProfile
    {
        public int RollVariation() => 0;
        public string GetNameForVariant(NPC npc) => npc.getNewNPCName();
        public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
        {
            return Request<Texture2D>("Redemption/NPCs/Friendly/Ragnos/Ragnos");
        }
        public int GetHeadTextureIndex(NPC npc)
        {
            return GetModHeadSlot("Redemption/NPCs/Friendly/Ragnos/Ragnos_Head");
        }
    }
}