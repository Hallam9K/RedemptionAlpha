using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Core.Platforms;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bastion.Sewers;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Textures;
using Redemption.Tiles.Ores;
using Redemption.Tiles.Tiles;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration;
using ReLogic.Content;
using SubworldLibrary;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.UI;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Templar
{
    [AutoloadHead]
    public class TemplarPriest : AnglonTemplar_DHN
    {
        public override string Texture => "Redemption/NPCs/Templar/TemplarPriest_DHN";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 17;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.AllowDoorInteraction[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 200;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            TownNPCStayingHomeless = true;
            NPC.friendly = true;
            NPC.width = 32;
            NPC.height = 48;
            NPC.damage = 100;
            NPC.defense = 80;
            NPC.lifeMax = 8000;
            NPC.knockBackResist = 0.3f;
            NPC.npcSlots = 0;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.PlayerKilled with { Pitch = .1f };
            AnimationType = NPCID.Guide;
            NPC.dontTakeDamage = true;
            SpawnModBiomes = new int[1] { GetInstance<TemplarCampBiome>().Type };

            DialogueBoxStyle = EPIDOTRA;

            NPC.Redemption().visionRange = 1400;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Shadow] *= .5f;

            SetFrameCounts(14, 0, 0, 0);
            SetOrigins(new(0, 12), new(0, 0), new(0, 0), new(1, -8));
        }

        public override bool CanChat() => (AIState is ActionState.TownNPC or ActionState.BastionPreRaid) && !inSewers;
        public override bool CheckActive()
        {
            return RedeQuest.TemplarsLeft;
        }
        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Francis" };
        }

        public int followingPlayer = -1;
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(followingPlayer);
            writer.Write(commentRaidGate);
            writer.Write(commentSewers);
            writer.Write(failedPath);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            followingPlayer = reader.ReadInt32();
            commentRaidGate = reader.ReadBoolean();
            commentSewers = reader.ReadBoolean();
            failedPath = reader.ReadBoolean();
        }

        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Epidotra.Value : null;
        private static Texture2D Bubble2 => !Main.dedServ ? CommonTextures.TextBubble_Cave.Value : null;
        private static readonly SoundStyle voice = CustomSounds.JoeVoice.WithPitchOffset(.1f);
        private static readonly SoundStyle spiritVoice = CustomSounds.JoeVoice;
        readonly DialogueChain chain = new();

        bool commentColosseum;
        bool commentBridge;
        bool commentNearBastion;
        bool commentFarAway;
        bool commentRaidGate;
        bool commentSewers;
        int recallTimer;
        bool youCantHurtMeImInABubble;
        bool inSewers;
        bool failedPath;

        private int runCooldown;

        public override bool PreAI()
        {
            if (RedeQuest.TemplarsLeft)
            {
                NPC.townNPC = false;
                TownNPCStayingHomeless = false;
            }

            NPC.LookByVelocity();
            NPC.spriteDirection = NPC.direction;
            youCantHurtMeImInABubble = false;

            if (RedeQuest.eymenVar == 13 && SubworldSystem.IsActive<InnerSewerSubworld>() && Main.LocalPlayer.InModBiome<InnerSewerBiome>())
            {
                inSewers = true;
                InnerSewerAI();
                return false;
            }
            inSewers = false;

            if (RedeQuest.nozaVar == 2 && RedeQuest.templarsDistracted && AIState != ActionState.KnockedDown)
            {
                DefaultHeadFrame = 2;
                youCantHurtMeImInABubble = true;
                NPC.velocity.X = 0;
                FindFrame();
                return false;
            }
            if (RedeQuest.nozaVar == 2 && DefaultHeadFrame == 2)
                DefaultHeadFrame = 0;

            if (followingPlayer >= 0 && !Main.player[followingPlayer].active)
            {
                followingPlayer = -1;
                NPC.netUpdate = true;
            }

            if (followingPlayer >= 0)
            {
                Player followPlayer = Main.player[followingPlayer];
                if (followPlayer.ZoneUnderworldHeight && AIState is ActionState.TownNPC or ActionState.Alert)
                {
                    AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<WormholePotion_DNW>(), new(0, 10));
                    ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.WormholePotion, followPlayer));

                    resting = false;
                    sleeping = false;

                    NPC.aiStyle = -1;
                    AITimer = 0;
                    AIState = ActionState.WormholePotion;
                    NPC.netUpdate = true;
                }
            }
            if ((RedeQuest.eymenVar == 10 || RedeQuest.BastionDefendEvent) && (AIState is ActionState.TownNPC or ActionState.KnockedDown))
            {
                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.BastionPreRaid;
                NPC.netUpdate = true;
            }
            else if ((RedeQuest.eymenVar >= 12 && RedeQuest.eymenVar <= 13 && RedeBossDowned.downedNoza) && (AIState is ActionState.TownNPC or ActionState.KnockedDown or ActionState.BastionRaid))
            {
                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.PriestPreSewers;
                NPC.netUpdate = true;
                return false;
            }
            else if (RedeQuest.AfterSewers && (AIState is ActionState.TownNPC or ActionState.BastionRaid or ActionState.PriestPreSewers) && NPC.type == NPCType<AnglonTemplar_DHN>())
            {
                Vector2 movePos = new(BastionArea.GetBastionCenter(), (RedeGen.BastionPoint.Y + 108) * 16);
                int x = -14 * 16;
                if (RedeGen.bastionLeftSide)
                    x *= -1;

                NPC.position = movePos + new Vector2(Main.rand.Next(-620, 620), 0);

                NPC.homeTileX = (int)NPC.position.X / 16;
                NPC.homeTileY = (int)NPC.position.Y / 16;

                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.Goodbye;
                NPC.netUpdate = true;
            }

            switch (AIState)
            {
                case ActionState.WormholePotion:
                    if (Weapon[1].CurrentMove == null)
                    {
                        NPC.velocity *= 0;

                        RemoveWeaponFromFrontHand();

                        NPC.noGravity = true;
                        NPC.noTileCollide = true;
                        AITimer = 0;
                        AIState = ActionState.PriestQuestFollowing;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.RecallPotion:
                    if (Weapon[1].CurrentMove == null)
                    {
                        DefaultHeadFrame = 0;

                        NPC.position = new Vector2(NPC.homeTileX, NPC.homeTileY - 3) * 16;
                        NPC.velocity *= 0;
                        NPC.aiStyle = NPCAIStyleID.Passive;

                        RemoveWeaponFromFrontHand();

                        NPC.noGravity = false;
                        NPC.noTileCollide = false;

                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.MagicMirror);

                        NPC.dontTakeDamage = false;
                        AITimer = 0;
                        AIState = ActionState.TownNPC;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.PriestQuestFollowing:
                    if (followingPlayer >= 0)
                    {
                        Player followPlayer = Main.player[followingPlayer];
                        if (!followPlayer.ZoneUnderworldHeight)
                            recallTimer++;
                        else
                        {
                            followPlayer.AddBuff(BuffType<HolyPresenceBuff>(), 10);

                            if (recallTimer > 0)
                                recallTimer--;
                        }
                        if ((!followPlayer.ZoneUnderworldHeight && recallTimer >= 120) || followPlayer.dead)
                        {
                            RecallHome();
                            break;
                        }

                        NPC.LookAtEntity(followPlayer);
                        NPC.dontTakeDamage = true;

                        int gatekeeper = NPC.FindFirstNPC(NPCType<ElderBalvath_Gatekeeper>());
                        // TimerRand gets set to 1 in ElderBalvath_Gatekeeper
                        switch (TimerRand)
                        {
                            case 1:
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();

                                EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 60);

                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Gatekeeper0").Value, Color.White, Color.Gray, voice, .03f, 3f, 0, false, bubble: Bubble));
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                TimerRand = 2;
                                NPC.netUpdate = true;
                                return base.PreAI();
                            case 2 or 3:
                                if (gatekeeper >= 0 && Main.npc[gatekeeper].active && Main.npc[gatekeeper].ai[0] == 2 && followPlayer.DistanceSQ(Main.npc[gatekeeper].Center) < 2000 * 2000)
                                {
                                    DefaultHeadFrame = 2;

                                    if (TimerRand == 2)
                                    {
                                        SoundEngine.PlaySound(SoundID.Item29, NPC.position);
                                        DustHelper.DrawCircle(NPC.Center, DustID.GoldFlame, 5, 5, 5, 1, 2, nogravity: true);
                                        TimerRand = 3;
                                    }
                                    youCantHurtMeImInABubble = true;
                                }
                                else
                                {
                                    DefaultHeadFrame = 0;

                                    TimerRand = 0;
                                    NPC.netUpdate = true;
                                }
                                NPC.velocity *= .9f;
                                return base.PreAI();
                        }
                        if (gatekeeper >= 0 && Main.npc[gatekeeper].active && Main.npc[gatekeeper].ai[0] == 2 && followPlayer.DistanceSQ(Main.npc[gatekeeper].Center) < 2000 * 2000)
                        {
                            if (TimerRand < 2)
                            {
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                        }

                        if (!commentColosseum && chain.Dialogue.Count == 0 && NPC.Hitbox.Intersects(BastionArea.GetExtendedColosseumRect()))
                        {
                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Passive0").Value, Color.White, Color.Gray, voice, .03f, 3f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Passive1").Value, Color.White, Color.Gray, voice, .03f, 1f, 2, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);

                            commentColosseum = true;
                        }
                        if (!commentBridge && chain.Dialogue.Count == 0)
                        {
                            int tilesX = Main.maxTilesX / 2 + (RedeGen.bastionLeftSide ? -Main.maxTilesX / 4 : Main.maxTilesX / 4);
                            bool near = NPC.Center.X > tilesX * 16;
                            if (RedeGen.bastionLeftSide)
                                near = NPC.Center.X < tilesX * 16;

                            if (near)
                            {
                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Passive2").Value, Color.White, Color.Gray, voice, .03f, 3f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Passive3").Value, Color.White, Color.Gray, voice, .03f, 1f, 2, true, bubble: Bubble));
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                commentBridge = true;
                            }
                        }
                        if (!commentNearBastion && chain.Dialogue.Count == 0)
                        {
                            Rectangle rect = BastionArea.GetExtendedBastionRect();
                            bool near = NPC.Center.X > rect.X - (50 * 16);
                            if (RedeGen.bastionLeftSide)
                                near = NPC.Center.X < rect.X + rect.Width + (50 * 16);

                            if (near)
                            {
                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Passive4").Value, Color.White, Color.Gray, voice, .03f, 1f, 2, true, bubble: Bubble));
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                commentNearBastion = true;
                            }
                        }
                        if (!commentFarAway && chain.Dialogue.Count == 0)
                        {
                            bool far = NPC.Center.X < (Main.maxTilesX * .35f) * 16;
                            if (RedeGen.bastionLeftSide)
                                far = NPC.Center.X > (Main.maxTilesX * .65f) * 16;

                            if (far)
                            {
                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Passive5").Value, Color.White, Color.Gray, voice, .03f, 1f, 2, true, bubble: Bubble));
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                commentFarAway = true;
                            }
                        }

                        if (RedeGen.RuinedCampPoint.X != 0)
                        {
                            if (followPlayer.Hitbox.Intersects(BastionArea.GetRuinedCampRect()))
                            {
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.PriestQuestCutscene;
                                NPC.netUpdate = true;
                            }
                        }
                        else
                        {
                            int x = (BastionArea.GetBastionCenter() / 16) - (RedeGen.bastionLeftSide ? -300 : 300);
                            int y = RedeGen.BastionPoint.Y + 62;
                            y = BaseWorldGen.GetFirstTileFloor(x, y);
                            RedeGen.RuinedCampPoint = new Point16(x, y - 2);
                        }

                        if (NPC.Hitbox.Intersects(BastionArea.GetExtendedBastionRect()))
                        {
                            if (NPC.Center.X < BastionArea.GetBastionCenter())
                                NPC.velocity.X = -10f;
                            else
                                NPC.velocity.X = 10f;
                        }
                        else
                        {
                            bool inBastion = followPlayer.Hitbox.Intersects(BastionArea.GetExtendedBastionRect());
                            if (NPC.DistanceSQ(followPlayer.Center) >= 100 * 100 && !inBastion)
                            {
                                float speed = MathHelper.Lerp(2, 30, NPC.Distance(followPlayer.Center) / 1800f);
                                speed = MathHelper.Clamp(speed, 2, 30);
                                NPC.Move(followPlayer.Center - new Vector2(50 * NPC.spriteDirection, 50), speed, 10);
                            }
                            else
                            {
                                NPC.velocity *= .96f;
                            }

                            if (Main.myPlayer == followPlayer.whoAmI && !inBastion && followPlayer.ZoneUnderworldHeight && NPC.DistanceSQ(followPlayer.Center) > 2000 * 2000)
                            {
                                NPC.Center = followPlayer.Center;
                                NPC.velocity *= 0.1f;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    else
                    {
                        RecallHome();
                    }
                    break;
                case ActionState.PriestQuestCutscene:
                    if (followingPlayer >= 0)
                    {
                        Player followPlayer = Main.player[followingPlayer];
                        if (!followPlayer.ZoneUnderworldHeight)
                            recallTimer++;
                        else
                        {
                            followPlayer.AddBuff(BuffType<HolyPresenceBuff>(), 10);

                            if (recallTimer > 0)
                                recallTimer--;
                        }
                        if ((!followPlayer.ZoneUnderworldHeight && recallTimer >= 300) || followPlayer.dead)
                        {
                            RecallHome();
                            break;
                        }
                    }
                    else
                    {
                        RecallHome();
                        break;
                    }

                    Vector2 campPoint = RedeGen.RuinedCampPoint.ToWorldCoordinates();

                    switch (TimerRand)
                    {
                        default:
                            if (AITimer++ == 5)
                            {
                                DefaultHeadFrame = 2;
                                EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 180);
                            }

                            if (NPC.DistanceSQ(campPoint) < 560 * 560 && Collision.CanHitLine(NPC.position, NPC.width, NPC.height, campPoint, 8, 8))
                            {
                                NPC.velocity *= .6f;

                                NPC.noGravity = false;
                                NPC.noTileCollide = false;

                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                float speed = MathHelper.Lerp(2, 30, NPC.Distance(campPoint) / 3200f);
                                speed = MathHelper.Clamp(speed, 2, 30);
                                NPC.Move(campPoint, speed, 10);
                            }
                            break;
                        case 1 or 2:
                            RedeSystem.Silence = true;
                            if (AITimer++ == 5)
                            {
                                string s1 = Mod.GetLocalization("Cutscene.TemplarPriest.0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.TemplarPriest.1").Value;
                                string s3 = Mod.GetLocalization("Cutscene.TemplarPriest.2").Value;
                                string s4 = Mod.GetLocalization("Cutscene.TemplarPriest.3").Value;
                                string s5 = Mod.GetLocalization("Cutscene.TemplarPriest.4").Value;
                                string s6 = Mod.GetLocalization("Cutscene.TemplarPriest.5").Value;
                                string s7 = Mod.GetLocalization("Cutscene.TemplarPriest.6").Value;
                                string s8 = Mod.GetLocalization("Cutscene.TemplarPriest.7").Value;
                                string s9 = Mod.GetLocalization("Cutscene.TemplarPriest.8").Value;
                                string s10 = Mod.GetLocalization("Cutscene.TemplarPriest.9").Value;
                                string s11 = Mod.GetLocalization("Cutscene.TemplarPriest.10").Value;
                                string s12 = Mod.GetLocalization("Cutscene.TemplarPriest.11").Value;

                                chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s7, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s8, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s9, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s10, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s11, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, "...", Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s12, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 10000)
                            {
                                DefaultHeadFrame = 0;
                                HeadRotation = 0;

                                TimerRand = 3;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }

                            int spiritWhoAmI = NPC.FindFirstNPC(NPCType<SpiritTemplar>());
                            if (spiritWhoAmI >= 0 && AITimer >= 60)
                            {
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();

                                HeadRotation = 0;
                                DefaultHeadFrame = 2;
                                EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 120);

                                Main.npc[spiritWhoAmI].ai[0] = 3;
                                Main.npc[spiritWhoAmI].netUpdate = true;
                                EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(Main.npc[spiritWhoAmI]), 120);

                                AITimer = 0;
                                TimerRand = 4;
                                NPC.netUpdate = true;
                            }

                            if (NPC.Center.X < campPoint.X)
                            {
                                NPC.spriteDirection = 1;
                                NPC.direction = 1;
                            }
                            else
                            {
                                NPC.spriteDirection = -1;
                                NPC.direction = -1;
                            }

                            Vector2 walkTo = campPoint - new Vector2(RedeGen.bastionLeftSide ? -250 : 250, 0);
                            float speed2 = 3f;
                            if (AITimer > 200)
                            {
                                walkTo = campPoint - new Vector2(RedeGen.bastionLeftSide ? -70 : 70, 0);
                                speed2 = 1.2f;
                            }
                            if (TimerRand == 2)
                            {
                                walkTo = campPoint - new Vector2(RedeGen.bastionLeftSide ? -120 : 120, 0);
                                speed2 = 1f;
                            }
                            if (NPC.DistanceSQ(walkTo) >= 20 * 20)
                            {
                                NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, campPoint.Y);
                                NPCHelper.HorizontallyMove(NPC, walkTo, 0.2f, speed2, 16, 16, NPC.Center.Y > campPoint.Y);
                            }
                            else
                                NPC.velocity.X *= .9f;

                            if (AITimer >= 30 && !RedeHelper.BossActive())
                            {
                                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Low, 800, 1200, 800);
                            }
                            break;
                        case 3:
                            if (chain.Dialogue.Count > 0)
                                break;
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeQuest.eymenVar = 7;
                                RedeQuest.SyncData();
                            }

                            followingPlayer = -1;
                            RecallHome();
                            break;
                        case 4:
                            NPC.velocity.X *= .94f;
                            int spiritWhoAmI2 = NPC.FindFirstNPC(NPCType<SpiritTemplar>());
                            if (spiritWhoAmI2 > -1)
                            {
                                NPC spirit = Main.npc[spiritWhoAmI2];

                                NPC.LookAtEntity(spirit);

                                if (AITimer++ == 5 && chain.Dialogue.Count == 0)
                                {
                                    string s1 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit0").Value;
                                    string s2 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit1").Value;
                                    string s3 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit2S").Value;
                                    string s4 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit3").Value;
                                    string s5 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit4").Value;
                                    string s6 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit5S").Value;
                                    string s7 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit6").Value;
                                    string s8 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit7S").Value;
                                    string s9 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit8").Value;
                                    string s10 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit9").Value;
                                    string s11 = Mod.GetLocalization("Cutscene.TemplarPriest.Spirit10").Value;

                                    chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s2, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(spirit, s3, Color.White, Color.Gray, spiritVoice, .04f, 1f, 0, false, bubble: Bubble2))
                                         .Add(new(NPC, s4, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s5, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(spirit, s6, Color.White, Color.Gray, spiritVoice, .04f, 1f, 0, false, bubble: Bubble2))
                                         .Add(new(NPC, s7, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(spirit, s8, Color.White, Color.Gray, spiritVoice, .04f, 1f, 0, false, bubble: Bubble2))
                                         .Add(new(NPC, s9, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s10, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s11, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (AITimer >= 10000)
                                {
                                    AITimer = 0;
                                    TimerRand = 3;
                                    NPC.netUpdate = true;
                                }
                                if (!RedeHelper.BossActive())
                                {
                                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Low, 800, 1200, 800);
                                }
                            }
                            else
                            {
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();

                                string s1 = Mod.GetLocalization("Cutscene.TemplarPriest.SpiritGone0").Value;
                                string s2 = Mod.GetLocalization("Cutscene.TemplarPriest.SpiritGone1").Value;
                                string s3 = Mod.GetLocalization("Cutscene.TemplarPriest.SpiritGone2").Value;

                                chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.BastionPreRaid:
                    resting = false;
                    sleeping = false;
                    NPC.aiStyle = -1;
                    NPC.dontTakeDamage = true;
                    NPC.life = NPC.lifeMax;
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    switch (TimerRand)
                    {
                        default:
                            NPC.target = -1;

                            AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                            ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                            AITimer = 0;
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            NPC.target = -1;
                            if (Weapon[1].CurrentMove == null)
                            {
                                if (RedeQuest.BastionDefendEvent)
                                {
                                    Point telePos = BastionArea.GetFrontGatePos().ToTileCoordinates();
                                    bool foundPos = false;
                                    while (!foundPos)
                                    {
                                        if (RedeGen.bastionLeftSide)
                                            telePos.X++;
                                        else
                                            telePos.X--;

                                        int groundY2 = BaseWorldGen.GetFirstTileFloor(telePos.X, telePos.Y, true, true);
                                        Tile tile = Framing.GetTileSafely(telePos.X, groundY2);
                                        if (tile.TileType is TileID.Ash or TileID.Hellstone or TileID.AshGrass || tile.TileType == TileType<ShinkiteTile2>() || tile.LiquidAmount >= 200)
                                        {
                                            if (RedeGen.bastionLeftSide)
                                                telePos.X -= 2;
                                            else
                                                telePos.X += 2;

                                            foundPos = true;
                                        }
                                    }

                                    NPC.position = (telePos - new Point(0, 3)).ToWorldCoordinates();
                                }
                                else
                                {
                                    int Xoffset = 16;
                                    if (RedeGen.bastionLeftSide)
                                        Xoffset *= -1;
                                    NPC.position = (RedeGen.BastionWatchtowerPoint + new Point16(51 + Xoffset, 9)).ToWorldCoordinates();
                                }
                                NPC.noGravity = true;
                                NPC.noTileCollide = true;

                                RemoveWeaponFromFrontHand();

                                for (int i = 0; i < 30; i++)
                                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TeleportationPotion);

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            TargetPlayer();
                            Player player = Main.player[NPC.target];

                            NPC.LookAtEntity(player);

                            NPC.velocity *= 0.7f;

                            if (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent)
                            {
                                if (RedeQuest.BastionDefendEvent && NPC.friendly)
                                {
                                    NPC.friendly = false;
                                    NPC.lifeMax *= 10;
                                    NPC.life *= 10;
                                    NPC.damage = (int)(NPC.damage * 1.6f);
                                }
                                if (RedeQuest.BastionDefendEvent)
                                    NPC.dontTakeDamage = false;

                                SoundEngine.PlaySound(SoundID.Item29, NPC.position);
                                DustHelper.DrawCircle(NPC.Center, DustID.GoldFlame, 5, 5, 5, 1, 2, nogravity: true);

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.BastionRaid;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Alert:
                    if (!RedeQuest.BastionDefendEvent)
                    {
                        AIState = ActionState.TownNPC;
                        break;
                    }
                    NPC.dontTakeDamage = false;

                    resting = false;
                    sleeping = false;
                    NPC.aiStyle = -1;
                    Entity attacker = Attacker();

                    SightCheck(10);
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 4, 4000))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        TimerRand = 0;

                        AIState = ActionState.BastionRaid;

                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    AITimer++;
                    if (AITimer >= 120)
                    {
                        moveTo = NPC.Center;

                        AIState = ActionState.PriestLightmass;

                        AITimer = 0;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.DistanceSQ(attacker.Center) < 200 * 200)
                        NPC.Move(attacker.Center + new Vector2(0, 100), 8, 20, false, true);
                    else if (NPC.DistanceSQ(attacker.Center) >= 400 * 400)
                        NPC.Move(attacker.Center - new Vector2(0, 100), 12, 40);
                    else
                        NPC.velocity *= 0.98f;

                    if (RedeQuest.BastionDefendEvent && NPC.Center.Y - 400 < Main.UnderworldLayer * 16)
                        NPC.velocity.Y = 10;

                    break;
                case ActionState.PriestLightmass:
                    attacker = Attacker();

                    SightCheck(10);
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 4, 4000))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        TimerRand = 0;

                        AIState = ActionState.BastionRaid;

                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    AITimer++;
                    if (AITimer < 30)
                    {
                        if (NPC.DistanceSQ(attacker.Center) < 200 * 200)
                            NPC.Move(attacker.Center + new Vector2(0, 100), 8, 20, false, true);
                        else if (NPC.DistanceSQ(attacker.Center) >= 400 * 400)
                            NPC.Move(attacker.Center - new Vector2(0, 100), 12, 40);
                        else
                            NPC.velocity *= 0.98f;
                    }
                    else
                        NPC.velocity *= 0.96f;

                    if (AITimer == 40)
                        HeadFrame = 1;

                    if (Main.netMode != NetmodeID.MultiplayerClient && AITimer >= 50 && AITimer % 10 == 0 && AITimer <= 65)
                    {
                        TeleGlow = true;
                        TeleGlowTimer = 0;
                        for (int i = 0; i < Main.rand.Next(4, 7); i++)
                            Shoot(NPC.Center, ProjectileType<Erhan_Lightmass>(), NPC.damage,
                                new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), SoundID.Item101, 0, 1);
                    }

                    if (AITimer == 70)
                        HeadFrame = 0;

                    if (AITimer >= 100)
                    {
                        AITimer = 0;
                        AIState = ActionState.Alert;
                    }
                    break;
                case ActionState.BastionRaid:
                    NPC.LookByVelocity();

                    if (RedeQuest.BastionDefendEvent)
                    {
                        SightCheck();

                        DefaultHeadFrame = 2;

                        Vector2 moveTo = BastionArea.GetFrontGatePos() - new Vector2(-50 * (RedeGen.bastionLeftSide ? -1 : 1) * 16, 8 * 16);

                        if (NPC.DistanceSQ(moveTo) < 120 * 120)
                        {
                            NPC.velocity *= .9f;
                        }
                        else
                            NPC.Move(moveTo, 5, 10);

                        break;
                    }
                    youCantHurtMeImInABubble = true;

                    int demon = SSBase.GetNearestNPC(NPC, 6);

                    bool badGroundBelow = false;
                    int groundY = BaseWorldGen.GetFirstTileFloor((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16);
                    Tile groundTile = Framing.GetTileSafely((int)NPC.Center.X / 16, groundY);
                    if (groundTile.TileType == TileID.Ash || groundTile.TileType == TileID.Hellstone || groundTile.TileType == TileID.AshGrass || groundTile.TileType == TileType<ShinkiteTile>() || groundTile.TileType == TileType<ShinkiteTile2>() || groundTile.TileType == TileType<ShinkiteTile>() || Framing.GetTileSafely((int)NPC.Center.X / 16, groundY - 1).LiquidAmount > 0)
                        badGroundBelow = true;

                    if (demon >= 0 && !badGroundBelow && NPC.Sight(Main.npc[demon], 800, true, true))
                    {
                        DefaultHeadFrame = 2;
                        NPC.velocity *= .9f;
                    }
                    else
                    {
                        DefaultHeadFrame = 1;

                        if (RedeQuest.eymenVar == 11 && AITimer++ >= 300 && NPC.CountNPCS(NPCType<DemonPortal>()) < 2)
                        {
                            int width = 300;
                            int xOffset = 1800;
                            if (RedeGen.bastionLeftSide)
                                xOffset = -1800 - width;

                            Rectangle spawnRect = new((int)NPC.Center.X + xOffset, (int)NPC.Center.Y, width, 300);
                            Point16 point = RedeHelper.RandomPointInArea(spawnRect).ToTileCoordinates16();

                            int attempts = 0;
                            bool set = false;
                            while (attempts++ < 1000 && !set)
                            {
                                point = RedeHelper.RandomPointInArea(spawnRect).ToTileCoordinates16();
                                if (WorldGen.InWorld(point.X, point.Y) && !Collision.SolidCollision(new Vector2((point.X * 16) - 100, (point.Y * 16) - 100), 200, 200))
                                {
                                    set = true;
                                }
                            }
                            if (set)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalOpen, point.ToWorldCoordinates());
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), point.X * 16, point.Y * 16, NPCType<DemonPortal>(), 0, 1800 - 220, ai3: NPC.whoAmI);
                            }
                            AITimer = 1;
                            NPC.netUpdate = true;
                        }

                        Vector2 moveTo = BastionArea.GetFrontGatePos() - new Vector2(12 * (RedeGen.bastionLeftSide ? -1 : 1) * 16, 8 * 16);

                        //Dust d = Dust.NewDustPerfect(moveTo, DustID.FireworkFountain_Yellow);
                        //d.noGravity = true;

                        if (NPC.DistanceSQ(moveTo) < 60 * 60)
                        {
                            int nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (!commentRaidGate && chain.Dialogue.Count == 0 && nearestPlayer >= 0 && NPC.DistanceSQ(Main.player[nearestPlayer].Center) < 600 * 600)
                            {
                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Raid0").Value, Color.White, Color.Gray, voice, .03f, 10f, 4, true, bubble: Bubble));
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                commentRaidGate = true;
                                NPC.netUpdate = true;
                            }
                            NPC.velocity *= .9f;
                        }
                        else
                            NPC.Move(moveTo, 5, 10);
                    }
                    break;
                case ActionState.PriestPreSewers:
                    resting = false;
                    sleeping = false;
                    NPC.aiStyle = -1;
                    NPC.dontTakeDamage = true;
                    NPC.life = NPC.lifeMax;

                    if (TimerRand > 1 && TimerRand < 5)
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 1200, 2400, 1200);

                    switch (TimerRand)
                    {
                        default:
                            if (RedeQuest.eymenVar == 13)
                            {
                                TimerRand = 5;
                                AITimer = 0;
                                NPC.netUpdate = true;
                                break;
                            }
                            NPC.noGravity = true;
                            NPC.noTileCollide = true;

                            DefaultHeadFrame = 0;
                            Vector2 movePos = new(BastionArea.GetBastionCenter() + (RedeGen.bastionLeftSide ? 30 * 16 : -30 * 16), (RedeGen.BastionPoint.Y + 108) * 16);
                            NPC.MoveToVector2(movePos, NPC.DistanceSQ(movePos) >= 4000 * 4000 ? 500 : 10);

                            if (NPC.DistanceSQ(movePos) < 200 * 200)
                            {
                                TimerRand = 1;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.velocity *= 0.95f;

                            int nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (!commentSewers && chain.Dialogue.Count == 0 && nearestPlayer >= 0 && NPC.Sight(Main.player[nearestPlayer], 600, false, true, true))
                            {
                                int cage = NPC.FindFirstNPC(NPCType<NozasCage>());

                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Raid1").Value, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble));
                                if (cage >= 0)
                                {
                                    chain.Add(new(Main.npc[cage], Mod.GetLocalization("Cutscene.TemplarPriest.RaidN1").Value, Color.IndianRed, Color.DarkRed, Noza.voice, .03f, 2f, 0.5f, true, bubble: Noza.Bubble));
                                }
                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Raid2").Value, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble));
                                if (cage >= 0)
                                {
                                    chain.Add(new(Main.npc[cage], Mod.GetLocalization("Cutscene.TemplarPriest.RaidN2").Value, Color.IndianRed, Color.DarkRed, Noza.voice, .03f, 2f, 0.5f, true, bubble: Noza.Bubble));
                                }
                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Raid3").Value, Color.White, Color.Gray, voice, .04f, 3.5f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Raid4").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                TimerRand = 2;
                                commentSewers = true;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (nearestPlayer >= 0)
                                NPC.LookAtEntity(Main.player[nearestPlayer]);

                            movePos = new(BastionArea.GetBastionCenter() + (RedeGen.bastionLeftSide ? 30 * 16 : -30 * 16), (RedeGen.BastionPoint.Y + 110) * 16);
                            if (NPC.DistanceSQ(movePos) <= 20 * 20)
                                NPC.velocity *= .9f;
                            else
                                NPC.Move(movePos, 3);

                            NPC.velocity *= 0.95f;

                            break;
                        case 3:
                            NPC.noGravity = false;
                            NPC.noTileCollide = false;

                            AITimer++;
                            if (AITimer >= 20)
                            {
                                if (AITimer < 20 + 40)
                                    HeadRotation = MathHelper.Lerp(0f, 0.3f, (AITimer - 20) / 40f) * NPC.spriteDirection;
                                else
                                    HeadRotation = .3f * NPC.spriteDirection;
                            }
                            else
                                HeadRotation = 0;

                            NPC.LookByVelocity();

                            movePos = new(BastionArea.GetBastionCenter() + (RedeGen.bastionLeftSide ? 21 * 16 : -21 * 16), (RedeGen.BastionPoint.Y + 111) * 16);
                            if (NPC.DistanceSQ(movePos) <= 20 * 20)
                                NPC.velocity *= .95f;
                            else
                                NPCHelper.HorizontallyMove(NPC, movePos, .05f, 1f, 6, 6, false);

                            break;
                        case 4:
                            HeadRotation = 0;
                            nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (nearestPlayer >= 0)
                                NPC.LookAtEntity(Main.player[nearestPlayer]);

                            NPC.velocity *= .95f;

                            if (AITimer++ >= 10000)
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.eymenVar = 13;
                                    RedeQuest.SyncData();
                                }

                                AITimer = 0;
                                TimerRand = 5;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 5:
                            NPC.noGravity = false;
                            NPC.noTileCollide = false;

                            nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (nearestPlayer >= 0)
                                NPC.LookAtEntity(Main.player[nearestPlayer]);

                            NPC.velocity.X *= .95f;
                            break;
                    }
                    break;
            }
            if (TeleGlow)
            {
                TeleGlowTimer += 3;
                if (TeleGlowTimer > 60)
                {
                    TeleGlow = false;
                    TeleGlowTimer = 0;
                }
            }
            return base.PreAI();
        }
        protected bool TeleGlow;
        private int TeleGlowTimer;

        private readonly List<Rectangle> sewerRegions = new List<Rectangle>();
        private const int XOFFSET = 100;
        private const int YOFFSET = 80;

        Vector2 camPos = new(0, 0);
        Vector2 oldCamPos = new(0, 0);
        float camTimer;
        float camZoom = 1;
        float oldCamZoom = 1;

        private void InnerSewerAI()
        {
            Lighting.AddLight(NPC.Center, .3f, .3f, .1f);
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldPos[0] = NPC.Center;
            FindFrame();

            NPC.Redemption().BlockFastForwardDialogue = true;

            if (sewerRegions == null || sewerRegions.Count == 0)
            {
                NPC.direction = 1;

                sewerRegions.Add(AddSewerRegion(22, 20, 113, 22));
                sewerRegions.Add(AddSewerRegion(46, 42, 68, 25));
                sewerRegions.Add(AddSewerRegion(67, 67, 72, 15));
                sewerRegions.Add(AddSewerRegion(139, 58, 150, 32));
                sewerRegions.Add(AddSewerRegion(289, 35, 135, 54));
                sewerRegions.Add(AddSewerRegion(305, 89, 47, 64));
                sewerRegions.Add(AddSewerRegion(236, 93, 69, 46));
                sewerRegions.Add(AddSewerRegion(163, 104, 73, 187));
                sewerRegions.Add(AddSewerRegion(187, 219, 453, 36));
            }

            int nearestPlayer = NPC.GetNearestAlivePlayer();
            if (nearestPlayer == -1)
                return;

            Player player = Main.player[nearestPlayer];

            int priestRegion = -1;
            int playerRegion = -1;
            for (int i = 0; i < sewerRegions.Count; i++)
            {
                if (NPC.Hitbox.Intersects(sewerRegions[i]))
                    priestRegion = i;
                if (player.Hitbox.Intersects(sewerRegions[i]))
                    playerRegion = i;
            }

            if (TimerRand < 30)
            {
                Player player2 = Main.LocalPlayer;
                Rectangle activeZone = new((420 + XOFFSET) * 16, (219 + YOFFSET) * 16, 218 * 16, 34 * 16);
                if (player2.active && !player2.dead && player2.Hitbox.Intersects(activeZone))
                {
                    ChatUI.Remove(chain);
                    chain.Dialogue.Clear();

                    NPC.noTileCollide = false;
                    NPC.noGravity = false;

                    NPC.target = player2.whoAmI;
                    FadeEffect.StartFadeOut(.02, true);
                    camPos = NPC.Center;

                    DefaultHeadFrame = 0;
                    AITimer = 0;
                    TimerRand = 30;
                    NPC.netUpdate = true;
                }
            }

            switch (TimerRand)
            {
                default:
                    if (!NPC.noGravity)
                        NPC.velocity.Y *= .9f;
                    NPC.velocity.X *= .9f;

                    if (playerRegion >= 0)
                    {
                        TimerRand = playerRegion;
                        NPC.position = player.position;
                        NPC.netUpdate = true;
                    }
                    break;
                #region 1st Section
                case 0:
                    if (Collision.LavaCollision(NPC.position, NPC.width, NPC.height))
                    {
                        failedPath = true;
                        NPC.netUpdate = true;
                    }

                    Vector2 walkTo = new(119, 29);
                    Vector2 walkTo2 = (walkTo + new Vector2(XOFFSET, YOFFSET)) * 16;
                    Vector2 walkTo3 = (new Vector2(124, 38) + new Vector2(XOFFSET, YOFFSET)) * 16;
                    if (!NearPoint(walkTo) && !NearPoint(new Vector2(124, 38)))
                    {
                        if (failedPath && AITimer > 15)
                        {
                            NPC.noGravity = true;
                            NPC.noTileCollide = true;

                            NPC.Move(walkTo3, 4, 10);
                            break;
                        }
                        if (AITimer < 150)
                        {
                            AITimer++;
                            if (AITimer == 15 && chain.Dialogue.Count == 0)
                            {
                                chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.0").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.1").Value, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.2").Value, Color.White, Color.Gray, voice, .03f, 2f, .5f, true, bubble: Bubble));
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                        }
                        else
                            NPCHelper.HorizontallyMove(NPC, walkTo2, 0.2f, 1.5f, 16, 16, NPC.Center.Y > walkTo2.Y);

                        if (NPC.velocity.Y == 0)
                        {
                            if (NearPoint(new Vector2(58, 31)))
                            {
                                NPC.velocity = new Vector2(2, -7);
                            }
                            if (NearPoint(new Vector2(62, 29)))
                            {
                                if (AITimer++ < 150 + 90)
                                {
                                    NPC.velocity.X = 0;
                                    DefaultHeadFrame = 2;
                                }
                                else
                                {
                                    NPC.velocity = new Vector2(5, -5);
                                }
                                if (AITimer == 150 + 5)
                                    EmoteBubble.NewBubble(EmoteID.EmotionCry, new WorldUIAnchor(NPC), 180);
                            }
                            if (NearPoint(new Vector2(72, 29)) || NearPoint(new Vector2(81, 29)))
                                NPC.velocity = new Vector2(4, -5);

                            if (NearPoint(new Vector2(90, 29)))
                            {
                                DefaultHeadFrame = 0;
                                NPC.velocity = new Vector2(4, -5);
                            }
                        }
                    }
                    else
                    {
                        DefaultHeadFrame = 2;
                        AITimer = 0;
                        TimerRand = 1;

                        if (failedPath)
                        {
                            failedPath = false;
                            AITimer = 35;

                            NPC.noGravity = false;
                            NPC.noTileCollide = false;
                        }

                        NPC.netUpdate = true;
                    }

                    break;
                case 1:
                    NPC.velocity.X *= .98f;

                    if (AITimer++ == 30)
                    {
                        DefaultHeadFrame = 0;
                        NPC.velocity = new Vector2(3, -5);
                    }

                    if (AITimer >= 35 && NPC.velocity.Y == 0)
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity.X = 0;

                        if (AITimer >= 90 && (playerRegion > priestRegion || player.Center.Y >= (40 + YOFFSET) * 16) && chain.Dialogue.Count == 0)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            string s = Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.6").Value;
                            if (player.lavaImmune || player.waterWalk2)
                                s = Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.6B").Value;
                            if (player.Center.Y >= (43 + YOFFSET) * 16)
                                s = Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.6C").Value;

                            chain.Add(new(NPC, s, Color.White, Color.Gray, voice, .03f, 2f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);

                            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (96 + XOFFSET) * 16, (53 + YOFFSET) * 16, NPCType<Bible_Platform>());

                            NPC.velocity.Y -= 15;
                            AITimer = 0;
                            TimerRand = 2;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                #endregion
                #region 2nd Section
                case 2:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (NPC.Center.X > (101 + XOFFSET) * 16)
                    {
                        Vector2 moveTo = new Vector2(101 + XOFFSET, 40 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        if (AITimer++ >= 30)
                        {
                            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (78 + XOFFSET) * 16, (67 + YOFFSET) * 16, NPCType<Bible_Platform>());
                            AITimer = 0;
                            TimerRand = 3;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 3:
                    if (NPC.Center.X > (90 + XOFFSET) * 16)
                    {
                        Vector2 moveTo = new Vector2(90 + XOFFSET, 52 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.velocity *= .96f;

                        if (AITimer++ >= 5)
                        {
                            AITimer = 0;
                            TimerRand = 4;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 4:
                    if (NPC.Center.X > (76 + XOFFSET) * 16)
                    {
                        Vector2 moveTo = new Vector2(76 + XOFFSET, 55 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        if (AITimer++ >= 30 && playerRegion > priestRegion)
                        {
                            ChatUI.Remove(chain);

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.3").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.4").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.5").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);

                            AITimer = 0;
                            TimerRand = 5;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                #endregion
                #region 3rd Section
                case 5:
                    if (NPC.Center.Y < (70 + YOFFSET) * 16)
                    {
                        Vector2 moveTo = new Vector2(76 + XOFFSET, 70 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        AITimer = 0;
                        TimerRand = 6;
                        NPC.netUpdate = true;
                    }
                    break;
                case 6:
                    if (NPC.Center.X < (135 + XOFFSET) * 16)
                    {
                        Vector2 moveTo = new Vector2(135 + XOFFSET, 75 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        AITimer = 0;
                        TimerRand = 7;
                        NPC.netUpdate = true;
                    }
                    break;
                case 7:
                    NPC.noGravity = false;
                    NPC.noTileCollide = false;

                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    NPC.LookAtEntity(player);

                    if (AITimer++ >= 30 && playerRegion > priestRegion)
                    {
                        AITimer = 0;
                        TimerRand = 8;
                        NPC.netUpdate = true;
                    }
                    break;
                #endregion
                #region 4th Section
                case 8:
                    if (Collision.LavaCollision(NPC.position, NPC.width, NPC.height))
                    {
                        failedPath = true;
                        NPC.netUpdate = true;
                    }

                    walkTo = new(208, 76);
                    walkTo2 = (walkTo + new Vector2(XOFFSET, YOFFSET)) * 16;
                    if (!NearPoint(walkTo))
                    {
                        if (failedPath)
                        {
                            DefaultHeadFrame = 0;
                            NPC.noGravity = true;
                            NPC.noTileCollide = true;

                            NPC.Move(walkTo2, 4, 10);
                            break;
                        }

                        NPCHelper.HorizontallyMove(NPC, walkTo2, 0.2f, 1.5f, 16, 16, NPC.Center.Y > walkTo2.Y);
                        if (NPC.velocity.Y == 0)
                        {
                            if (NearPoint(new Vector2(145, 76)))
                            {
                                if (AITimer++ < 45)
                                {
                                    NPC.velocity.X = 0;
                                    DefaultHeadFrame = 2;
                                }
                                else
                                {
                                    NPC.velocity = new Vector2(5, -5);
                                }
                                if (AITimer == 5)
                                    EmoteBubble.NewBubble(EmoteID.EmotionCry, new WorldUIAnchor(NPC), 120);
                            }
                            if (NearPoint(new Vector2(157, 74)))
                                NPC.velocity = new Vector2(2, -10);
                            if (NearPoint(new Vector2(185, 76)))
                                NPC.velocity = new Vector2(2, -10);
                            if (NearPoint(new Vector2(199, 73)))
                            {
                                if (AITimer++ < 70)
                                {
                                    NPC.velocity.X = 0;
                                    DefaultHeadFrame = 2;
                                }
                                else
                                {
                                    NPC.velocity = new Vector2(4, -3);
                                }
                            }
                        }
                    }
                    else
                    {
                        DefaultHeadFrame = 0;

                        AITimer = 0;
                        TimerRand = 9;

                        if (failedPath)
                        {
                            failedPath = false;

                            NPC.noGravity = false;
                            NPC.noTileCollide = false;
                        }

                        NPC.netUpdate = true;
                    }
                    break;
                case 9:
                    NPC.velocity.X = 0;

                    if (AITimer++ >= 120)
                    {
                        for (int x = 0; x < 4; x++)
                        {
                            for (int y = 0; y < 8; y++)
                            {
                                Point tilePoint = new(210 + XOFFSET + x, 70 + YOFFSET + y);
                                Tile tile = Framing.GetTileSafely(tilePoint);
                                if (tile.TileType == TileType<ShinkiteBrickTile>())
                                {
                                    WorldGen.KillTile(tilePoint.X, tilePoint.Y, noItem: true);

                                    Vector2 tileWorld = tilePoint.ToWorldCoordinates();
                                    SoundEngine.PlaySound(CustomSounds.Saint9.WithVolumeScale(.5f), tileWorld);
                                    for (int i = 0; i < 10; i++)
                                    {
                                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                                        {
                                            PositionInWorld = tileWorld,
                                            MovementVector = Vector2.Zero
                                        });
                                    }
                                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                                    {
                                        PositionInWorld = tileWorld,
                                        MovementVector = Vector2.Zero
                                    });
                                }
                            }
                        }

                        AITimer = 0;
                        TimerRand = 10;
                        NPC.netUpdate = true;
                    }
                    break;
                case 10:
                    walkTo = new(295, 76);
                    walkTo2 = (walkTo + new Vector2(XOFFSET, YOFFSET)) * 16;
                    if (!NearPoint(walkTo))
                    {
                        if (AITimer++ == 90)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.8").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.9").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.10").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }

                        NPCHelper.HorizontallyMove(NPC, walkTo2, 0.2f, 1.5f, 16, 16, false);
                        if (NPC.velocity.Y < 0)
                            NPC.velocity.Y = 0;
                    }
                    else
                    {
                        NPC.velocity.X = 0;
                        DefaultHeadFrame = 0;

                        if (playerRegion > 3 && chain.Dialogue.Count == 0)
                        {
                            AITimer = 0;
                            TimerRand = 11;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 11:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (NPC.Center.Y > (43 + YOFFSET) * 16)
                    {
                        if (playerRegion > priestRegion)
                        {
                            AITimer = 0;
                            TimerRand = 14;
                            NPC.netUpdate = true;
                            break;
                        }

                        if (AITimer == 0)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.11").Value, Color.White, Color.Gray, voice, .03f, 2f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);
                            AITimer = 1;
                        }

                        Vector2 moveTo = new Vector2(296 + XOFFSET, 43 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        if (AITimer++ >= 31)
                        {
                            AITimer = 0;
                            TimerRand = 12;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 12:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (!NearPoint(329, 39))
                    {
                        if (playerRegion > priestRegion)
                        {
                            AITimer = 0;
                            TimerRand = 14;
                            NPC.netUpdate = true;
                            break;
                        }

                        Vector2 moveTo = new Vector2(329 + XOFFSET, 39 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .9f;

                        if (AITimer == 0 && NPC.Sight(player, 400, false, true, true))
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.12").Value, Color.White, Color.Gray, voice, .03f, 2f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);
                            AITimer = 1;
                        }

                        Tile leverTile = Framing.GetTileSafely(330 + XOFFSET, 41 + YOFFSET);
                        if (leverTile.frameX >= 90)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.13").Value, Color.White, Color.Gray, voice, .03f, 2f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);

                            AITimer = 0;
                            TimerRand = 13;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 13:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (NPC.Center.X > (300 + XOFFSET) * 16)
                    {
                        if (AITimer++ >= 90)
                        {
                            Vector2 moveTo = new Vector2(300 + XOFFSET, 48 + YOFFSET) * 16;
                            NPC.Move(moveTo, 3, 10);
                        }
                    }
                    else
                    {
                        AITimer = 0;
                        TimerRand = 14;
                        NPC.netUpdate = true;
                    }
                    break;
                case 14:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (NPC.Center.Y < (74 + YOFFSET) * 16)
                    {
                        Vector2 moveTo = new Vector2(295 + XOFFSET, 74 + YOFFSET) * 16;
                        NPC.Move(moveTo, 6, 10);
                    }
                    else
                    {
                        AITimer = 0;
                        TimerRand = 15;
                        NPC.netUpdate = true;
                    }
                    break;
                case 15:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (NPC.Center.X < (344 + XOFFSET) * 16)
                    {
                        Vector2 moveTo = new Vector2(344 + XOFFSET, 74 + YOFFSET) * 16;
                        NPC.Move(moveTo, 8, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        if (AITimer++ >= 30 && playerRegion > priestRegion)
                        {
                            AITimer = 0;
                            TimerRand = 16;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                #endregion
                #region 5th Section
                case 16:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (!NearPoint(341, 96))
                    {
                        Vector2 moveTo = new Vector2(341 + XOFFSET, 96 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        if (AITimer % 30 == 0)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.14").Value, Color.White, Color.Gray, voice, .04f, 3f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.15").Value, Color.White, Color.Gray, voice, .04f, 3f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);

                            AITimer = 0;
                            TimerRand = 17;
                            NPC.netUpdate = true;
                        }
                    }
                    if (AITimer++ % 190 == 0)
                    {
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (344 + XOFFSET) * 16, (98 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (334 + XOFFSET) * 16, (108 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (322 + XOFFSET) * 16, (122 + YOFFSET) * 16, NPCType<Bible_Platform>());
                    }
                    break;
                case 17:
                    if (!NearPoint(320, 104))
                    {
                        Vector2 moveTo = new Vector2(320 + XOFFSET, 104 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .92f;

                        if (AITimer % 30 == 0 && playerRegion > priestRegion)
                        {
                            AITimer = 0;
                            TimerRand = 18;
                            NPC.netUpdate = true;
                        }
                    }
                    if (AITimer++ % 190 == 0)
                    {
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (344 + XOFFSET) * 16, (98 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (334 + XOFFSET) * 16, (108 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (322 + XOFFSET) * 16, (122 + YOFFSET) * 16, NPCType<Bible_Platform>());
                    }
                    break;
                #endregion
                #region 6th Section
                case 18:
                    if (!NearPoint(315, 121))
                    {
                        Vector2 moveTo = new Vector2(315 + XOFFSET, 121 + YOFFSET) * 16;
                        NPC.Move(moveTo, 8, 10);
                    }
                    else
                    {
                        AITimer = 0;
                        TimerRand = 19;
                        NPC.netUpdate = true;
                    }
                    break;
                case 19:
                    NPC.noGravity = false;
                    NPC.noTileCollide = false;

                    walkTo = new(240, 135);
                    walkTo2 = (walkTo + new Vector2(XOFFSET, YOFFSET)) * 16;
                    if (!NearPoint(walkTo))
                    {
                        NPCHelper.HorizontallyMove(NPC, walkTo2, 0.2f, 1.5f, 16, 16, false);
                        if (NPC.velocity.Y < 0)
                            NPC.velocity.Y = 0;
                    }
                    else
                    {
                        if (NPC.AnyNPCs(NPCType<DemonSeal>()))
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.16").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.17").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }

                        NPC.velocity.X = 0;
                        DefaultHeadFrame = 0;

                        AITimer = 0;
                        TimerRand = 20;
                        NPC.netUpdate = true;
                    }
                    break;
                case 20:
                    NPC.velocity.X = 0;

                    if (!NPC.AnyNPCs(NPCType<DemonSeal>()) && AITimer == 0)
                    {
                        if (chain.Dialogue.Count > 0)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();
                        }

                        EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 120);

                        AITimer = 1;
                    }

                    if ((NPC.Sight(player, 400, false, true, true) && !NPC.AnyNPCs(NPCType<DemonSeal>())) || playerRegion > priestRegion)
                    {
                        for (int x = 0; x < 5; x++)
                        {
                            for (int y = 0; y < 9; y++)
                            {
                                Point tilePoint = new(233 + XOFFSET + x, 128 + YOFFSET + y);
                                Tile tile = Framing.GetTileSafely(tilePoint);
                                if (tile.TileType == TileType<ShinkiteBrickTile>())
                                {
                                    WorldGen.KillTile(tilePoint.X, tilePoint.Y, noItem: true);

                                    Vector2 tileWorld = tilePoint.ToWorldCoordinates();
                                    SoundEngine.PlaySound(CustomSounds.Saint9.WithVolumeScale(.5f), tileWorld);
                                    for (int i = 0; i < 10; i++)
                                    {
                                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                                        {
                                            PositionInWorld = tileWorld,
                                            MovementVector = Vector2.Zero
                                        });
                                    }
                                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                                    {
                                        PositionInWorld = tileWorld,
                                        MovementVector = Vector2.Zero
                                    });
                                }
                            }
                        }

                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();

                        chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.18").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                        ChatUI.Display();
                        ChatUI.Add(chain);

                        AITimer = 0;
                        TimerRand = 21;
                        NPC.netUpdate = true;
                    }
                    break;
                #endregion
                #region 7th Section
                case 21:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (!NearPoint(176, 128))
                    {
                        Vector2 moveTo = new Vector2(176 + XOFFSET, 128 + YOFFSET) * 16;
                        NPC.Move(moveTo, 4, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;

                        if (player.Center.Y > (137 + YOFFSET) * 16)
                        {
                            AITimer = 0;
                            TimerRand = 22;
                            NPC.netUpdate = true;
                        }
                    }
                    if (AITimer++ % 190 == 0)
                    {
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (210 + XOFFSET) * 16, (136 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (195 + XOFFSET) * 16, (136 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (178 + XOFFSET) * 16, (139 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (173 + XOFFSET) * 16, (139 + YOFFSET) * 16, NPCType<Bible_Platform>());
                    }
                    break;
                case 22:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (NPC.Center.Y + 100 < player.Center.Y)
                    {
                        NPC.LookAtEntity(player);
                        Vector2 moveTo = new Vector2(169 + XOFFSET, 239 + YOFFSET) * 16;
                        NPC.Move(moveTo, 6, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .96f;
                    }
                    if (player.Center.Y > (230 + YOFFSET) * 16)
                    {
                        AITimer = 0;
                        TimerRand = 23;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (player.Center.Y > (140 + YOFFSET) * 16 && AITimer++ % 90 == 0)
                    {
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)player.Center.X, (int)player.Center.Y + 400, NPCType<Bible_Platform>());
                    }
                    break;
                case 23:
                    NPC.LookAtEntity(player);
                    NPC.velocity *= .96f;

                    if (playerRegion > priestRegion)
                    {
                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();

                        chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.19").Value, Color.White, Color.Gray, voice, .04f, 3f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.20").Value, Color.White, Color.Gray, voice, .04f, 3f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.21").Value, Color.White, Color.Gray, voice, .04f, 3f, 0, false, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Sewer.22").Value, Color.White, Color.Gray, voice, .04f, 3f, .5f, true, bubble: Bubble));
                        ChatUI.Display();
                        ChatUI.Add(chain);

                        AITimer = 0;
                        TimerRand = 24;
                        NPC.netUpdate = true;
                    }

                    if (AITimer++ % 190 == 0)
                    {
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (180 + XOFFSET) * 16, (244 + YOFFSET) * 16, NPCType<Bible_Platform>());
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (171 + XOFFSET) * 16, (244 + YOFFSET) * 16, NPCType<Bible_Platform>());
                    }
                    break;
                #endregion
                #region 8th Section
                case 24:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (NPC.Center.X < (188 + XOFFSET) * 16)
                    {
                        NPC.LookAtEntity(player);
                        Vector2 moveTo = new Vector2(188 + XOFFSET, 238 + YOFFSET) * 16;
                        NPC.Move(moveTo, 6, 10);
                    }
                    else
                    {
                        NPC.LookAtEntity(player);
                        NPC.velocity *= .9f;

                        AITimer = 0;
                        TimerRand = 25;
                        NPC.netUpdate = true;
                    }
                    break;
                case 25:
                    if (NPC.Center.Y > (255 + YOFFSET) * 16)
                    {
                        failedPath = true;
                        NPC.netUpdate = true;
                    }

                    NPC.noGravity = false;
                    NPC.noTileCollide = false;

                    walkTo = new(509, 239);
                    walkTo2 = (walkTo + new Vector2(XOFFSET, YOFFSET)) * 16;
                    if (!NearPoint(walkTo))
                    {
                        if (failedPath)
                        {
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                            {
                                PositionInWorld = NPC.Center,
                                MovementVector = Vector2.Zero
                            });

                            SoundEngine.PlaySound(CustomSounds.Saint1, NPC.position);
                            NPC.position = (new Vector2(304, 239) + new Vector2(XOFFSET, YOFFSET)) * 16;
                            SoundEngine.PlaySound(CustomSounds.Saint1.WithPitchOffset(.1f), NPC.position);

                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                            {
                                PositionInWorld = NPC.Center,
                                MovementVector = Vector2.Zero
                            });

                            failedPath = false;
                            NPC.netUpdate = true;
                        }
                        NPCHelper.HorizontallyMove(NPC, walkTo2, 0.2f, 1.5f, 16, 16, NPC.Center.Y > walkTo2.Y);
                        if (NPC.velocity.Y == 0)
                        {
                            if (NearPoint(new Vector2(291, 240)))
                            {
                                NPC.velocity = new Vector2(7, -4);
                            }
                        }
                    }
                    else
                    {
                        NPC.velocity.X = 0;
                        DefaultHeadFrame = 0;

                        AITimer = 0;
                        TimerRand = 26;
                        NPC.netUpdate = true;
                    }
                    break;
                #endregion
                case 26:
                    NPC.velocity.X = 0;
                    break;
                #region Mural Cutscene
                case 30:
                    NPC.direction = 1;
                    NPC.spriteDirection = 1;
                    if (AITimer++ >= 45)
                    {
                        NPC.velocity.X = .7f;
                        player.velocity.X = .7f;

                        if (AITimer < 130)
                            FadeEffect.StartFadeIn(.01, true);

                        if (AITimer == 125)
                        {
                            NPC.position = new Vector2(480 + XOFFSET, 250 + YOFFSET) * 16;
                            player.position = new Vector2(400 + XOFFSET, 250 + YOFFSET) * 16;
                        }

                        if (AITimer == 175)
                        {
                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.0").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.1").Value, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.2").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }

                        if (AITimer > 125 && camTimer < 100)
                        {
                            camTimer += .08f;
                        }

                        if (AITimer > 125 && camZoom < 2)
                            camZoom += .2f;

                        camPos.Y = NPC.Center.Y - 20;
                        camPos.X = MathHelper.Lerp(NPC.Center.X - 300, NPC.Center.X + 10, EaseFunction.EaseCircularOut.Ease(camTimer / 100f));

                        player.direction = 1;
                        player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                        player.RedemptionScreen().customZoom = MathHelper.Lerp(3f, 2.6f, camTimer / 100f);
                        ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                    }
                    if (NPC.Center.X > (520 + XOFFSET) * 16)
                    {
                        HeadRotation = -.1f * NPC.spriteDirection;

                        oldCamPos = camPos;
                        oldCamZoom = player.RedemptionScreen().customZoom;
                        camTimer = 0;
                        camZoom = 0;

                        ChatUI.Remove(chain);
                        chain.Dialogue.Clear();

                        chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.3").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble))
                             .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.4").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);

                        NPC.velocity.X = 0;

                        AITimer = 0;
                        TimerRand = 31;
                        NPC.netUpdate = true;
                    }
                    break;
                case 31 or 32:
                    NPC.direction = 1;
                    NPC.spriteDirection = 1;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;


                    if (TimerRand == 32)
                    {
                        AITimer++;
                        if (AITimer == 15)
                            NPC.Shoot(NPC.Center + new Vector2(0, -80), ProjectileType<TemplarPriest_Light>(), 0, Vector2.Zero, 0);
                        if (AITimer == 40)
                            NPC.Shoot(NPC.Center + new Vector2(60, -60), ProjectileType<TemplarPriest_Light>(), 0, Vector2.Zero, 1);
                        if (AITimer == 60)
                            NPC.Shoot(NPC.Center + new Vector2(-60, -80), ProjectileType<TemplarPriest_Light>(), 0, Vector2.Zero, 2);
                        if (AITimer == 80)
                            NPC.Shoot(NPC.Center + new Vector2(30, -60), ProjectileType<TemplarPriest_Light>(), 0, Vector2.Zero, 3);

                        if (AITimer == 270)
                        {
                            HeadRotation = 0;
                            DefaultHeadFrame = 0;
                        }
                        if (AITimer >= 350 && AITimer < 1000)
                            player.velocity.X = 2f;
                        else
                            player.velocity.X *= 0.95f;

                        if (AITimer >= 290)
                        {
                            player.GetModPlayer<DemonMuralCutscene_Player>().MusicPlay = true;
                            if (AITimer < 290 + 40)
                                HeadRotation = MathHelper.Lerp(0, -0.2f, (AITimer - 290) / 30f) * NPC.spriteDirection;
                        }
                        if (AITimer == 290 + 40)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.5").Value, Color.White, Color.Gray, voice, .03f, 2f, .5f, true, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.6").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            chain.OnEndTrigger += Chain_OnEndTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);

                            DefaultHeadFrame = 5;
                            NPC.velocity.Y = -0.5f;
                            NPC.velocity.X = -1;
                        }
                        if (AITimer >= 290 + 40)
                        {
                            if (camTimer < 100)
                                camTimer += .08f;
                            if (camZoom < 100)
                                camZoom += .06f;

                            camPos.Y = MathHelper.Lerp(oldCamPos.Y, (236 + YOFFSET) * 16, EaseFunction.EaseCubicInOut.Ease(camTimer / 100f));
                            camPos.X = MathHelper.Lerp(oldCamPos.X, (560 + XOFFSET) * 16, EaseFunction.EaseCubicInOut.Ease(camTimer / 100f));

                            player.RedemptionScreen().customZoom = MathHelper.Lerp(oldCamZoom, 1f, EaseFunction.EaseQuadInOut.Ease(camZoom / 100f));
                        }
                        else
                        {
                            player.RedemptionScreen().customZoom = oldCamZoom;
                        }

                        if (AITimer >= 1950 && AITimer <= 2030)
                        {
                            NPC.velocity.X = 1f;
                        }

                        if (AITimer == 2000)
                        {
                            ChatUI.Remove(chain);
                            chain.Dialogue.Clear();

                            chain.Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.7").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble))
                                 .Add(new(NPC, Mod.GetLocalization("Cutscene.TemplarPriest.Mural.8").Value, Color.White, Color.Gray, voice, .04f, 2f, .5f, true, bubble: Bubble));
                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                            ChatUI.Display();
                            ChatUI.Add(chain);
                        }
                    }
                    else
                    {
                        if (AITimer++ >= 10)
                            player.velocity.X = 0;

                        if (AITimer >= 120 && AITimer < 170)
                            NPC.velocity.X = -.7f;

                        camPos.Y = oldCamPos.Y;
                        camPos.X = oldCamPos.X;

                        player.RedemptionScreen().customZoom = oldCamZoom;
                    }

                    if (DefaultHeadFrame is 5 or 2)
                        shiverMeTimbers = Main.rand.NextFloat(-1, 1);

                    player.direction = 1;
                    player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                    ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                    break;
                case 33:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    AITimer++;

                    NPC.velocity *= 0.97f;

                    if (camTimer <= 100)
                        camTimer += .16f;
                    player.GetModPlayer<DemonMuralCutscene_Player>().MusicPlay = true;

                    camPos.Y = MathHelper.Lerp(oldCamPos.Y, player.Center.Y, EaseFunction.EaseCubicInOut.Ease(camTimer / 100f));
                    camPos.X = MathHelper.Lerp(oldCamPos.X, player.Center.X, EaseFunction.EaseCubicInOut.Ease(camTimer / 100f));

                    player.RedemptionScreen().customZoom = MathHelper.Lerp(oldCamZoom, 1f, EaseFunction.EaseQuadInOut.Ease(camTimer / 100f));

                    player.direction = 1;
                    player.GetModPlayer<DemonMuralCutscene_Player>().Active = true;
                    ScreenPlayer.CutsceneLock(player, camPos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);

                    if (AITimer >= 140)
                    {
                        NPC.Move(new Vector2(179 + XOFFSET, 238 + YOFFSET) * 16, 20, 50);
                    }
                    if (camTimer >= 100 || AITimer >= 1500)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeQuest.eymenVar = 14;
                            RedeQuest.SyncData();
                        }

                        NPC.active = false;
                    }
                    break;
                    #endregion
            }
        }
        private static Rectangle AddSewerRegion(int x, int y, int width, int height)
            => new((x + XOFFSET) * 16, (y + YOFFSET) * 16, width * 16, height * 16);
        private bool NearPoint(int x, int y) => NPC.DistanceSQ(new Vector2(x + XOFFSET, y + YOFFSET) * 16) < 20 * 20;
        private bool NearPoint(Vector2 point) => NPC.DistanceSQ(new Vector2(point.X + XOFFSET, point.Y + YOFFSET) * 16) < 20 * 20;

        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    DefaultHeadFrame = 0;
                    HeadRotation = 0;
                    break;
                case "b":
                    DefaultHeadFrame = 1;
                    HeadRotation = 0.18f * NPC.spriteDirection;
                    break;
                case "c":
                    if (TimerRand < 2)
                        TimerRand = 2;
                    NPC.netUpdate = true;
                    break;
                case "d":
                    if (TimerRand < 4)
                        TimerRand = 4;
                    NPC.netUpdate = true;
                    break;
                case "e":
                    int cage = NPC.FindFirstNPC(NPCType<NozasCage>());

                    if (cage >= 0)
                    {
                        DialogueChain chain = new();
                        chain.Add(new(Main.npc[cage], Mod.GetLocalization("Cutscene.TemplarPriest.RaidN3").Value, Color.IndianRed, Color.DarkRed, Noza.voice, .03f, 1f, 1.5f, true, bubble: Noza.Bubble, modifier: new Vector2(0, 10)));
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }

                    for (int x = -10; x < 10; x++)
                    {
                        for (int y = 0; y < 3; y++)
                        {
                            Point tilePoint = new((BastionArea.GetBastionCenter() / 16) + (RedeGen.bastionLeftSide ? 14 : -14) + x, RedeGen.BastionPoint.Y + 113 + y);
                            Tile tile = Framing.GetTileSafely(tilePoint);
                            if (tile.TileType is TileID.GrateClosed or TileID.Grate)
                            {
                                WorldGen.KillTile(tilePoint.X, tilePoint.Y, noItem: true);

                                Vector2 tileWorld = tilePoint.ToWorldCoordinates();
                                SoundEngine.PlaySound(CustomSounds.Saint9.WithVolumeScale(.5f), tileWorld);
                                for (int i = 0; i < 10; i++)
                                {
                                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings
                                    {
                                        PositionInWorld = tileWorld,
                                        MovementVector = Vector2.Zero
                                    });
                                }
                                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
                                {
                                    PositionInWorld = tileWorld,
                                    MovementVector = Vector2.Zero
                                });

                                WorldGen.PlaceTile(tilePoint.X, tilePoint.Y, TileID.Platforms, true, false, -1, 13);
                            }
                        }
                    }
                    break;
                case "f":
                    if (TimerRand < 3)
                    {
                        AITimer = 0;
                        TimerRand = 3;
                    }
                    NPC.netUpdate = true;
                    break;
                case "m1":
                    DefaultHeadFrame = 4;
                    EmoteBubble.NewBubble(EmoteID.EmotionCry, new WorldUIAnchor(NPC), 240);
                    break;
                case "m2":
                    DefaultHeadFrame = 0;
                    EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(NPC), 120);
                    break;
                case "m3":
                    AITimer = 0;
                    TimerRand = 32;
                    DefaultHeadFrame = 1;
                    HeadRotation = .3f * NPC.spriteDirection;
                    NPC.netUpdate = true;
                    break;
                case "m4":
                    DefaultHeadFrame = 5;
                    EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 120);
                    break;
                case "m5":
                    HeadRotation = .3f * NPC.spriteDirection;
                    DefaultHeadFrame = 2;
                    break;
                case "m6":
                    NPC.velocity.Y -= 3;

                    int nearestPlayer = NPC.GetNearestAlivePlayer();
                    if (nearestPlayer > -1)
                    {
                        Player player = Main.player[nearestPlayer];
                        oldCamZoom = player.RedemptionScreen().customZoom;
                    }
                    else
                        oldCamZoom = 1;

                    oldCamPos = camPos;
                    camTimer = 0;
                    camZoom = 0;

                    HeadRotation = 0;
                    DefaultHeadFrame = 2;
                    AITimer = 0;
                    TimerRand = 33;
                    NPC.netUpdate = true;
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 10000;
        }

        private void RecallHome()
        {
            DefaultHeadFrame = 0;
            HeadRotation = 0;

            AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<RecallPotion_DNW>(), new(0, 10));
            ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

            ChatUI.Remove(chain);
            chain.Dialogue.Clear();
            //UISystem.SetInactive<ChatUI>();

            AITimer = 0;
            TimerRand = 0;
            AIState = ActionState.RecallPotion;
            NPC.netUpdate = true;
        }

        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> teleportGlow = CommonTextures.HolyGlow3;
            Vector2 origin2 = teleportGlow.Size() / 2;
            Vector2 position2 = NPC.Center - screenPos;
            Color colour2 = Color.Lerp(Color.White, Color.White, 1f / TeleGlowTimer * 10f) * (1f / TeleGlowTimer * 10f);
            if (TeleGlow)
            {
                spriteBatch.Draw(teleportGlow.Value, position2, null, colour2.WithAlpha(0), NPC.rotation, origin2, 2f, 0, 0);
                spriteBatch.Draw(teleportGlow.Value, position2, null, colour2.WithAlpha(0) * 0.4f, NPC.rotation, origin2, 2f, 0, 0);
            }
            base.PostDraw(spriteBatch, screenPos, drawColor);
        }

        enum ButtonID
        {
            WhyHere = 1,
            WhyYou,
            Problem,
            Grace,
            Bless
        }
        static readonly int[] ButtonType = new int[2];
        static int TalkID;

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);
            if (TalkID > 0 && !string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (RedeQuest.AfterSewers)
            {
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest2))
                    return Mod.GetLocalization("Dialogue.TemplarPriest.GoodbyeChat5").Value;
                return Mod.GetLocalization("Dialogue.TemplarPriest.GoodbyeChat0").Value;
            }

            if (AIState == ActionState.BastionPreRaid)
                return Mod.GetLocalization("Dialogue.TemplarPriest.Quest3").Value;

            if (RedeWorld.GetAlignment() >= 0)
            {
                if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriestSpoken))
                {
                    ButtonType[0] = (int)ButtonID.WhyHere;
                    ButtonType[1] = (int)ButtonID.Grace;
                    return Mod.GetLocalization("Dialogue.TemplarPriest.Chat0").Value;
                }
            }
            else
            {
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.EymenSpoken))
                    return Mod.GetLocalization("Dialogue.TemplarPriest.Chat0BadB").Value;
                else
                    return Mod.GetLocalization("Dialogue.TemplarPriest.Chat0Bad").Value;
            }

            chat.Add(Mod.GetLocalization("Dialogue.TemplarPriest.Chat1").Value);
            chat.Add(Mod.GetLocalization("Dialogue.TemplarPriest.Chat2").Value);

            if (BasePlayer.HasHelmet(player, ItemType<ErhanHelmet>(), true))
            {
                if (RedeBossDowned.ErhanSlain)
                    chat.Add(Mod.GetLocalization("Dialogue.TemplarPriest.Chat3B").Value);
                else
                    chat.Add(Mod.GetLocalization("Dialogue.TemplarPriest.Chat3").Value);
            }
            return chat;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.TemplarPriest")),
            });
        }
        protected override void SetTiltedBodyOffset()
        {
            _tiltedBodyOffset = 0;
        }

        Asset<Texture2D> shieldTex;
        float shiverMeTimbers;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;
            if (AIState is ActionState.KnockedDown)
            {
                Asset<Texture2D> stars = CommonTextures.StunVisual;
                Rectangle starsRect = stars.Frame(1, 4, 0, starsFrame);
                Vector2 starsOrigin = starsRect.Size() / 2;

                pos = NPC.Center + new Vector2(0, 22) - screenPos;

                spriteBatch.Draw(stars.Value, NPC.Center - new Vector2(-14 * NPC.spriteDirection, 0) - screenPos, starsRect, NPC.GetAlpha(drawColor), 0, starsOrigin, NPC.scale, effects, 0);
            }

            if (NPC.frame.Y == 648 && NPC.aiStyle == NPCAIStyleID.Passive && NPC.velocity.X == 0)
            {
                NPC.SitDown(NPC.Bottom.ToTileCoordinates(), out int _, out Vector2 bottom);
                pos = bottom + new Vector2(0, -NPC.height + 4 + 2) - screenPos;
            }

            Rectangle legsRect = texture.Frame(2, 17, 1, LegsFrame);
            int bobOffset = 0;
            if (NPC.noGravity)
            {
                AfterimageOpacity = .5f;
                _legsOrigin = new(1, -11);
                legsRect = new Rectangle(0, (LegsFrame * 38) + 346, 52, 38);
            }
            else
            {
                AfterimageOpacity = 0;
                _legsOrigin = new(1, -8);
                bobOffset = LegsFrame switch
                {
                    5 or 6 or 7 or 12 or 13 or 14 => -2,
                    _ => 0,
                };
            }
            SetHeadParams(new Vector2(1, -1 + bobOffset), new Rectangle(0, HeadFrame * 30, 52, 30));
            SetLegsParams(legsRect);

            if (AfterimageOpacity > 0)
            {
                int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;
                Color shaderColor = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.Yellow, Color.Goldenrod * 0.7f, Color.Yellow);

                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPCPart(LEGS, texture, spriteBatch, screenPos, NPC.GetAlpha(shaderColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i], 1.1f);
                    DrawDynamicNPCPart(HEAD, texture, spriteBatch, screenPos, NPC.GetAlpha(shaderColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i], 1.1f);
                }

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            DrawDynamicNPCPart(LEGS, texture, spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos + new Vector2(shiverMeTimbers, 0), NPC.rotation, 1);
            DrawDynamicNPCPart(HEAD, texture, spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos + new Vector2(-shiverMeTimbers, 0), NPC.rotation, 1);

            // Hat
            Rectangle frame = new(0, 318, 52, 28);
            Vector2 origin = frame.Size() / 2 + new Vector2(2 * NPC.spriteDirection, 29);
            spriteBatch.Draw(texture.Value, pos + HeadPos + new Vector2(-shiverMeTimbers, 0), frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + HeadRotation, origin, NPC.scale, effects, 0);

            if (Weapon[1] != null && !HideWeapon[1])
            {
                SetHeldOffset();
                SetHeldRotationOffset();
                SetArmsParams(
                    new Vector2(3, -11), new Rectangle(0, 0, 18, 22),
                    new Vector2(-11, -11), new Rectangle(0, 0, 18, 22));

                Weapon[1].DrawWeapon(spriteBatch, pos + ArmsPos[1], screenPos, drawColor, 1);
            }

            if (youCantHurtMeImInABubble)
            {
                shieldTex ??= Request<Texture2D>("Redemption/NPCs/Bosses/Erhan/Erhan_HolyShield");
                for (int i = 0; i < 4; i++)
                    spriteBatch.Draw(shieldTex.Value, pos, null, NPC.ColorTintedAndOpacity(Color.White.WithAlpha(0f)), MathHelper.PiOver2 * i + (Main.GlobalTimeWrappedHourly * 2), shieldTex.Size() / 2 + new Vector2(40, 0), NPC.scale, 0, 0);
                for (int i = 0; i < 4; i++)
                    spriteBatch.Draw(shieldTex.Value, pos, null, NPC.ColorTintedAndOpacity(Color.White.WithAlpha(0f)) * .5f, MathHelper.PiOver2 * i + -Main.GlobalTimeWrappedHourly, shieldTex.Size() / 2 + new Vector2(50, 0), NPC.scale, 0, 0);
            }

            return false;
        }

        #region Buttons
        public sealed class Button0_TemplarPriest : ChatButton
        {
            public override double Priority => 5.0;

            static ButtonID GetButtonType()
            {
                return ButtonType[0] switch
                {
                    1 => ButtonID.WhyHere,
                    2 => ButtonID.WhyYou,
                    3 => ButtonID.Problem,
                    _ => 0,
                };
            }

            public override string Text(NPC npc, Player player)
            {
                return GetButtonType() switch
                {
                    ButtonID.WhyHere => Mod.GetLocalization("DialogueBox.TemplarPriest.WhyHere").Value,
                    ButtonID.WhyYou => Mod.GetLocalization("DialogueBox.TemplarPriest.WhyYou").Value,
                    ButtonID.Problem => Mod.GetLocalization("DialogueBox.TemplarPriest.Problem").Value,
                    _ => "",
                };
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarPriest>() && RedeWorld.GetAlignment() >= 0 && ButtonType[0] > 0 && RedeQuest.eymenVar < 10;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                switch (GetButtonType())
                {
                    case ButtonID.WhyHere:
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriestSpoken);

                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.ChatWhyHere").Value;
                        SaveLine(npc, Main.npcChatText);

                        ButtonType[0] = (int)ButtonID.WhyYou;
                        break;
                    case ButtonID.WhyYou:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.ChatWhyYou").Value;
                        SaveLine(npc, Main.npcChatText);

                        ButtonType[0] = (int)ButtonID.Problem;
                        break;
                    case ButtonID.Problem:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.ChatProblem").Value;
                        SaveLine(npc, Main.npcChatText);

                        ButtonType[0] = 0;
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest0);
                        break;
                }
            }
        }
        public sealed class Button1_TemplarPriest : ChatButton
        {
            public override double Priority => 10.0;

            static ButtonID GetButtonType()
            {
                return ButtonType[1] switch
                {
                    4 => ButtonID.Grace,
                    5 => ButtonID.Bless,
                    _ => 0,
                };
            }

            static bool BlessingButton(Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest1) && RedeWorld.GetAlignment() >= 0;

            public override string Text(NPC npc, Player player)
            {
                if (BlessingButton(player))
                    return Mod.GetLocalization("DialogueBox.TemplarPriest.BlessB").Value;

                return GetButtonType() switch
                {
                    ButtonID.Grace => Mod.GetLocalization("DialogueBox.TemplarPriest.Grace").Value,
                    ButtonID.Bless => Mod.GetLocalization("DialogueBox.TemplarPriest.Bless").Value,
                    _ => "",
                };
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarPriest>() && RedeWorld.GetAlignment() >= 0 && (ButtonType[1] > 0 || BlessingButton(player)) && RedeQuest.eymenVar < 10;
            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                if (BlessingButton(player))
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.ChatBless").Value;

                    for (int i = 0; i < 20; i++)
                    {
                        int dustIndex = Dust.NewDust(new Vector2(Main.LocalPlayer.position.X, Main.LocalPlayer.Bottom.Y - 2), Main.LocalPlayer.width, 2, DustID.Sandnado);
                        Main.dust[dustIndex].velocity.Y = -Main.rand.Next(3, 7);
                        Main.dust[dustIndex].velocity.X = 0;
                        Main.dust[dustIndex].noGravity = true;
                    }
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, npc.position);
                    Main.LocalPlayer.AddBuff(BuffType<GraceBlessingBuff>(), 36000);
                    return;
                }
                switch (GetButtonType())
                {
                    case ButtonID.Grace:
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriestSpoken);

                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.ChatGrace").Value;
                        SaveLine(npc, Main.npcChatText);

                        ButtonType[1] = (int)ButtonID.Bless;
                        break;
                    case ButtonID.Bless:
                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.ChatBless").Value;
                        SaveLine(npc, Main.npcChatText);

                        ButtonType[1] = 0;
                        DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest1);

                        for (int i = 0; i < 20; i++)
                        {
                            int dustIndex = Dust.NewDust(new Vector2(Main.LocalPlayer.position.X, Main.LocalPlayer.Bottom.Y - 2), Main.LocalPlayer.width, 2, DustID.Sandnado);
                            Main.dust[dustIndex].velocity.Y = -Main.rand.Next(3, 7);
                            Main.dust[dustIndex].velocity.X = 0;
                            Main.dust[dustIndex].noGravity = true;
                        }
                        SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, npc.position);
                        Main.LocalPlayer.AddBuff(BuffType<GraceBlessingBuff>(), 36000);
                        break;
                }
            }
        }
        public sealed class QuestButton_TemplarPriest : ChatButton
        {
            public override double Priority => 50.0;

            static bool IsFollowingLocalPlayer(NPC npc) => npc.ModNPC is TemplarPriest priest && priest.followingPlayer >= 0 && priest.followingPlayer == Main.myPlayer;
            public override string Text(NPC npc, Player player)
            {
                if (IsFollowingLocalPlayer(npc))
                {
                    return Mod.GetLocalization("DialogueBox.CancelQuest").Value;
                }
                return Mod.GetLocalization("DialogueBox.TemplarPriest.Quest").Value;
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarPriest>() && RedeQuest.eymenVar == 6;
            public override Color? OverrideColor(NPC npc, Player player)
            {
                return IsFollowingLocalPlayer(npc) ? null : RedeColor.QuestMarkerColour;
            }

            public override void OnClick(NPC npc, Player player)
            {
                if (npc.ModNPC is not TemplarPriest priest)
                    return;
                SoundEngine.PlaySound(SoundID.Chat);

                if (priest.followingPlayer == -1)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.Quest1").Value;
                    priest.followingPlayer = player.whoAmI;
                    npc.netUpdate = true;
                }
                else
                {
                    if (priest.followingPlayer == Main.myPlayer)
                    {
                        priest.followingPlayer = -1;
                        npc.netUpdate = true;
                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.Quest1B").Value;
                    }
                    else
                        Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.Quest1C").Value;
                }
            }
        }
        public sealed class ByeButton_TemplarPriest : ChatButton
        {
            public override double Priority => 5.0;
            public override string Text(NPC npc, Player player)
            {
                if (TalkID == 2)
                    return Mod.GetLocalization("DialogueBox.TemplarPriest.Brave").Value;

                string text = Mod.GetLocalization("DialogueBox.Talk").Value;
                if (TalkID > 0)
                    text += " (" + Mod.GetLocalization("DialogueBox.Continue").Value + ")";
                return text;
            }
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarPriest>() && RedeQuest.AfterSewers && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest2);

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                int maxLines = 3;

                Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.GoodbyeChat" + (TalkID + 1)).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest2);
                    TalkID = 0;
                }
            }
        }
        public sealed class ByeButton2_TemplarPriest : ChatButton
        {
            public override double Priority => 10.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Farewell").Value;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarPriest>() && RedeQuest.AfterSewers && !DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest2) && TalkID == 2;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);

                Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarPriest.GoodbyeChat4").Value;
                SaveLine(npc, Main.npcChatText);

                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarPriest2);
                TalkID = 0;
            }
        }
        #endregion
    }
    public class DemonMuralCutscene_Player : ModPlayer
    {
        public bool Active;
        public bool MusicPlay;
        public override void UpdateEquips()
        {
            if (!Active)
                return;

            Player.wingTimeMax = 0;
            Player.wingTime = 0;
            Player.wings = 0;
            Player.wingsLogic = 0;
            Player.noFallDmg = true;
            Player.noBuilding = true;

            Player.controlJump = false;
            Player.controlDown = false;
            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlUp = false;
            Player.controlUseItem = false;
            Player.controlUseTile = false;
            Player.controlThrow = false;
            Player.controlMount = false;
            Player.controlHook = false;
            Player.RemoveAllGrapplingHooks();
            Player.gravDir = 1f;
            for (int i = 0; i < 4; i++)
                Player.doubleTapCardinalTimer[i] = 0;

            //Player.direction = 1;
            Player.sandStorm = false;
            Player.blockExtraJumps = true;
            if (Player.mount.Active)
                Player.mount.Dismount(Player);

            Active = false;
            MusicPlay = false;
        }
    }
}