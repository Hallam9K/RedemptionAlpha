using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.CrossMod;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.Bosses.Warden;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Onyxwood;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Soulless.VV
{
    [AutoloadBossHead]
    public class VoidVentriloquist : ModRedeNPC
    {
        private static Asset<Texture2D> mask;
        private static Asset<Texture2D> hideTex;
        private static Asset<Texture2D> hideArmsTex;
        private static Asset<Texture2D> madTex;
        private static Asset<Texture2D> rawrTex;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            mask = Request<Texture2D>("Redemption/NPCs/Soulless/VV/VoidVentriloquist_Mask");
            hideTex = Request<Texture2D>("Redemption/NPCs/Soulless/VV/VoidVentriloquist_Hide");
            hideArmsTex = Request<Texture2D>("Redemption/NPCs/Soulless/VV/VoidVentriloquist_HideArms");
            madTex = Request<Texture2D>("Redemption/NPCs/Soulless/VV/VoidVentriloquist_Mad");
            rawrTex = Request<Texture2D>("Redemption/NPCs/Soulless/VV/VoidVentriloquist_Rawr");
        }
        public override void Unload()
        {
            mask = null;
            hideTex = null;
            hideArmsTex = null;
            madTex = null;
            rawrTex = null;
        }

        public enum ActionState
        {
            Begin,
            Idle,
            Action,
            Phase2,
            PuppetRebel,
            AttackCarousel,
            AttackShadeRain,
            AttackSaveThePrincess,
            AttackSpinnyMasks,
            AttackMarionette,
            MaskBreakHappy = 10,
            MaskBreakSad = 11,
            FinalPhase = 12,
            Death = 13
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float MaskPhase => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 60),
                PortraitPositionYOverride = 42
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
        }

        private static IPhysChain coattailChain;
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 80000;
            NPC.damage = 120;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 72;
            NPC.height = 188;
            NPC.value = Item.buyPrice(0, 4);
            NPC.SpawnWithHigherTime(30);
            NPC.npcSlots = 10f;
            NPC.boss = true;
            NPC.alpha = 255;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.NPCHit49;
            NPC.DeathSound = SoundID.NPCDeath51;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            NPC.BossBar = GetInstance<WardenHealthBar>();
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossVV");

            coattailChain = new VVCoattailPhys();
        }
        public static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Black.Value : null;
        private static readonly SoundStyle voice = SoundID.NPCHit48 with { Volume = 0.5f, Pitch = .2f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public static readonly SoundStyle voice2 = SoundID.NPCHit48 with { Volume = 0.5f, Pitch = .7f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        private static readonly SoundStyle voice3 = SoundID.NPCHit48 with { Volume = 0.5f, Pitch = -.5f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew };
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.55f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 20; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 50; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 2.6f;
                }
            }
        }
        public override void OnKill()
        {
            if (!RedeBossDowned.downedVV)
                RedeWorld.Alignment += 0;

            NPC.SetEventFlagCleared(ref RedeBossDowned.downedVV, -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<VVRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<PuppeteerGlove>()));

            npcLoot.Add(ItemDropRule.Common(ItemType<VentriloquistTrophy>()));
            npcLoot.Add(new DropLocalPerClientAndResetsNPCMoneyTo0(ItemType<DreambinderElixir>(), 1, 1, 1, null));
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(attackPhase);
            writer.Write(attackFail);
            writer.Write(puppetsSaved);
            writer.Write(kingPuppetDefeated);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            attackPhase = reader.ReadInt32();
            attackFail = reader.ReadInt32();
            puppetsSaved = reader.ReadInt32();
            kingPuppetDefeated = reader.ReadBoolean();
        }

        public static readonly Rectangle TheatreZone = new((1496 + SoullessArea.Offset.X) * 16, (1458 + SoullessArea.Offset.Y) * 16, 47 * 16, 28 * 16);
        public readonly Vector2 modifier = new(0, -380);

        private readonly List<int> AttackList = new() { (int)ActionState.AttackShadeRain, (int)ActionState.AttackSpinnyMasks, (int)ActionState.Action, (int)ActionState.AttackMarionette };
        private List<int> CopyList = null;
        private void AttackChoice()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int attempts = 0;
            while (attempts == 0)
            {
                if (CopyList == null || CopyList.Count == 0)
                    CopyList = new List<int>(AttackList);
                AIState = (ActionState)CopyList[Main.rand.Next(0, CopyList.Count)];
                CopyList.Remove((int)AIState);
                NPC.netUpdate = true;

                if (AIState == ActionState.AttackMarionette && MaskPhase <= 1)
                    continue;

                attempts++;
            }
        }

        readonly NPC[] handNPC = new NPC[4];
        float maskSwayTimer;
        float maskMoveTimer;
        public int attackPhase;
        int attackFail;
        public int puppetsSaved;
        public float puppetsDR = 1;
        public bool kingPuppetDefeated;
        bool rebelFirst;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            Lighting.AddLight(NPC.Center, 1f, 1f, 1f);

            if (!customDir)
                NPC.LookAtEntity(player);
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
            if (NPC.DespawnHandler(1, 10))
                return;

            if (AIState != ActionState.FinalPhase)
            {
                foreach (Player player2 in Main.ActivePlayers)
                {
                    if (player2.dead || !player2.Hitbox.Intersects(SoullessArea.theatreRoom))
                        continue;

                    // If player is target ("star") cannot leave theatre stage
                    if (player2.whoAmI == NPC.target)
                    {
                        if (player2.Center.X < TheatreZone.Left)
                        {
                            player2.velocity.X = MathHelper.Max(player2.velocity.X, 0);
                            player2.velocity.X += 1;
                        }
                        else if (player2.Center.X > TheatreZone.Right)
                        {
                            player2.velocity.X = MathHelper.Min(player2.velocity.X, 0);
                            player2.velocity.X -= 1;
                        }
                    }
                    else
                    {
                        // Other players cannot enter theatre stage and have screen locked to theatre stage
                        ScreenPlayer.CutsceneLock(player2, TheatreZone.Center.ToVector2(), ScreenPlayer.CutscenePriority.None, 3000, 6000, 0);
                        if (player2.Center.X > TheatreZone.Left && player2.Center.X < TheatreZone.Right)
                        {
                            if (player2.Center.X < TheatreZone.Center.X)
                            {
                                player2.velocity.X = MathHelper.Min(player2.velocity.X, 0);
                                player2.velocity.X += -1;
                            }
                            else
                            {
                                player2.velocity.X = MathHelper.Max(player2.velocity.X, 0);
                                player2.velocity.X -= 1;
                            }

                        }
                    }
                }
            }

            #region Mask Positions
            Vector2 maskDefaultPos1 = NPC.Center + new Vector2(11 * NPC.spriteDirection, -17);
            Vector2 maskDefaultPos2 = NPC.Center + new Vector2(47, -35);
            Vector2 maskDefaultPos3 = NPC.Center + new Vector2(-47, -35);
            if (MaskPhase is 0)
            {
                if (maskMoveTimer > 0)
                {
                    maskMoveTimer--;
                    float X1 = MathHelper.Lerp(maskDefaultPos1.X, maskDefaultPos3.X, EaseFunction.EaseCircularIn.Ease(maskMoveTimer / 50f));
                    float Y1 = MathHelper.Lerp(maskDefaultPos1.Y, maskDefaultPos3.Y, EaseFunction.EaseCircularIn.Ease(maskMoveTimer / 50f));
                    maskPos[0] = new Vector2(X1, Y1);

                    float X2 = MathHelper.Lerp(maskDefaultPos2.X, maskDefaultPos1.X, EaseFunction.EaseCircularOut.Ease(maskMoveTimer / 50f));
                    float Y2 = MathHelper.Lerp(maskDefaultPos2.Y, maskDefaultPos1.Y, EaseFunction.EaseCircularOut.Ease(maskMoveTimer / 50f));
                    maskPos[1] = new Vector2(X2, Y2);
                }
                else
                {
                    maskPos[0] = maskDefaultPos1;
                    maskPos[1] = maskDefaultPos2;
                }
            }
            else
            {
                if (maskMoveTimer > 0)
                {
                    maskMoveTimer--;
                    float X1 = MathHelper.Lerp(maskDefaultPos1.X, maskDefaultPos2.X, EaseFunction.EaseCircularIn.Ease(maskMoveTimer / 50f));
                    float Y1 = MathHelper.Lerp(maskDefaultPos1.Y, maskDefaultPos2.Y, EaseFunction.EaseCircularIn.Ease(maskMoveTimer / 50f));
                    maskPos[1] = new Vector2(X1, Y1);

                    float X2 = MathHelper.Lerp(maskDefaultPos3.X, maskDefaultPos1.X, EaseFunction.EaseCircularOut.Ease(maskMoveTimer / 50f));
                    float Y2 = MathHelper.Lerp(maskDefaultPos3.Y, maskDefaultPos1.Y, EaseFunction.EaseCircularOut.Ease(maskMoveTimer / 50f));
                    maskPos[0] = new Vector2(X2, Y2);
                }
                else
                {
                    maskPos[1] = maskDefaultPos1;
                    maskPos[0] = maskDefaultPos3;
                }
            }
            maskSwayTimer++;
            #endregion

            switch (AIState)
            {
                case ActionState.Begin:
                    if (RedeBossDowned.VVDeath >= 2)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            for (int i = 0; i < 4; i++)
                            {
                                NPC hand = NPC.NewNPCDirect(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<VoidVentriloquist_Hand>(), 0, 0, 0, i, NPC.whoAmI);
                                handNPC[i] = hand;
                            }
                        }
                        NPC.velocity.Y -= 8;

                        NPC.alpha = 0;

                        NPC.life = NPC.lifeMax / 2;
                        MaskPhase = 3;
                        AIState = ActionState.MaskBreakSad;
                        AITimer = 5000 - 180;
                        TimerRand = 1;

                        // RAAAAAAAAAAAAWR
                        ChangeHandState(1);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = -.5f }, NPC.position);
                        SoundEngine.PlaySound(SoundID.Zombie93 with { Pitch = -1f, Volume = 2f }, NPC.position);
                        SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -1f, Volume = 2f }, NPC.position);

                        if (!Main.dedServ)
                        {
                            for (int i = 0; i < 30; i++)
                            {
                                Gore.NewGore(NPC.GetSource_FromAI(), NPC.Center + new Vector2(-32 + Main.rand.Next(40), -8 + Main.rand.Next(44)), RedeHelper.Spread(10), Find<ModGore>("Redemption/VoidVentriloquistGore1").Type, 1);
                            }
                        }

                        NPC.netUpdate = true;
                        break;
                    }

                    if (!camChange)
                        ScreenPlayer.CutsceneLock(player, NPC.Center, ScreenPlayer.CutscenePriority.None, 4000, 8000, 0);

                    NPC.velocity.Y *= .95f;
                    switch (TimerRand)
                    {
                        default:
                            maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 20) / 6f;
                            maskRot[1] = (float)Math.Sin(maskSwayTimer / 20) / 6f;

                            if (AITimer++ == 0)
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    for (int i = 0; i < 4; i++)
                                    {
                                        NPC hand = NPC.NewNPCDirect(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<VoidVentriloquist_Hand>(), 0, 0, 0, i, NPC.whoAmI);
                                        handNPC[i] = hand;
                                    }
                                }
                                NPC.velocity.Y -= 8;

                                // Repeat fight
                                if (RedeBossDowned.VVDeath > 0)
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Refight1");
                                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Refight2");
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                         .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);

                                    TimerRand = 1;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                                else
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.1");
                                    Dialogue d1 = new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .05f, 2f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1);
                                    d1.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(d1);
                                }
                            }
                            if (maskOpacity[0] < 1)
                                maskOpacity[0] += .005f;
                            if (AITimer >= 600)
                            {
                                maskOpacity[0] = 1;
                                TimerRand = 1;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                            maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                            if (NPC.alpha > 0)
                                NPC.alpha -= 5;
                            if (RedeBossDowned.VVDeath > 0)
                                maskOpacity[0] = NPC.Opacity;
                            maskOpacity[1] = NPC.Opacity;

                            // Repeat fight
                            if (RedeBossDowned.VVDeath > 0)
                            {
                                if (maskOpacity[0] < 1)
                                    maskOpacity[0] += .005f;

                                if (AITimer++ == 5)
                                {
                                    // Checks for Onyxwood Chairs to place puppets in
                                    List<Vector2> takeASeat = new();
                                    for (int i = 0; i < SoullessArea.theatreRoom.Width / 16; i++)
                                    {
                                        for (int j = 0; j < SoullessArea.theatreRoom.Height / 16; j++)
                                        {
                                            Tile chair = Framing.GetTileSafely((SoullessArea.theatreRoom.X / 16) + i, (SoullessArea.theatreRoom.Y / 16) + j);
                                            if (chair.TileType == TileType<OnyxwoodChairTile>() && chair.TileFrameY == 0)
                                                takeASeat.Add(new Vector2((SoullessArea.theatreRoom.X / 16) + i, (SoullessArea.theatreRoom.Y / 16) + j) * 16);
                                        }
                                    }
                                    int takenChairs = takeASeat.Count - CountAudiencePlayers();
                                    for (int i = 0; i < takenChairs; i++)
                                    {
                                        if (!Main.rand.NextBool(3))
                                            Shoot(takeASeat[i] - new Vector2(0, 14), ProjectileType<VV_AudiencePuppet>(), 0, Vector2.Zero);
                                    }
                                }
                                // Spawns random masks in audience
                                if (AITimer is >= 5 and < 20)
                                {
                                    Rectangle maskPos1 = new(SoullessArea.theatreRoom.X + 80, SoullessArea.theatreRoom.Y + 448, 200, SoullessArea.theatreRoom.Height - 540);
                                    Rectangle maskPos2 = new(SoullessArea.theatreRoom.X + SoullessArea.theatreRoom.Width - 80 - 200, SoullessArea.theatreRoom.Y + 448, 200, SoullessArea.theatreRoom.Height - 540);
                                    Shoot(RedeHelper.RandomPointInArea(maskPos1), ProjectileType<VV_AudienceMask>(), 0, Vector2.Zero);
                                    Shoot(RedeHelper.RandomPointInArea(maskPos2), ProjectileType<VV_AudienceMask>(), 0, Vector2.Zero);
                                }

                                if (AITimer >= 600)
                                {
                                    ChangeHandState(0);
                                    maskOpacity[0] = 1;
                                    NPC.alpha = 0;

                                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.VoidVentriloquist.Name", "Mods.Redemption.TitleCard.VoidVentriloquist.Modifier", 90, true, Color.GhostWhite, Color.GhostWhite, Color.Black, Color.Gray, "Strings Attached", "musicman");

                                    attackPhase = 3;
                                    TimerRand = 0;
                                    AITimer = 0;
                                    AIState = ActionState.Idle;
                                    NPC.netUpdate = true;

                                }
                                break;
                            }

                            if (AITimer++ == 5)
                            {
                                ChangeHandState(1);

                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.2");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.3");
                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                // Checks for Onyxwood Chairs to place puppets in
                                List<Vector2> takeASeat = new();
                                for (int i = 0; i < SoullessArea.theatreRoom.Width / 16; i++)
                                {
                                    for (int j = 0; j < SoullessArea.theatreRoom.Height / 16; j++)
                                    {
                                        Tile chair = Framing.GetTileSafely((SoullessArea.theatreRoom.X / 16) + i, (SoullessArea.theatreRoom.Y / 16) + j);
                                        if (chair.TileType == TileType<OnyxwoodChairTile>() && chair.TileFrameY == 0)
                                            takeASeat.Add(new Vector2((SoullessArea.theatreRoom.X / 16) + i, (SoullessArea.theatreRoom.Y / 16) + j) * 16);
                                    }
                                }
                                int takenChairs = takeASeat.Count - CountAudiencePlayers();
                                for (int i = 0; i < takenChairs; i++)
                                {
                                    if (!Main.rand.NextBool(3))
                                        Shoot(takeASeat[i] - new Vector2(0, 14), ProjectileType<VV_AudiencePuppet>(), 0, Vector2.Zero);
                                }
                            }
                            // Spawns random masks in audience
                            if (AITimer is >= 5 and < 20)
                            {
                                Rectangle maskPos1 = new(SoullessArea.theatreRoom.X + 80, SoullessArea.theatreRoom.Y + 448, 200, SoullessArea.theatreRoom.Height - 540);
                                Rectangle maskPos2 = new(SoullessArea.theatreRoom.X + SoullessArea.theatreRoom.Width - 80 - 200, SoullessArea.theatreRoom.Y + 448, 200, SoullessArea.theatreRoom.Height - 540);
                                Shoot(RedeHelper.RandomPointInArea(maskPos1), ProjectileType<VV_AudienceMask>(), 0, Vector2.Zero);
                                Shoot(RedeHelper.RandomPointInArea(maskPos2), ProjectileType<VV_AudienceMask>(), 0, Vector2.Zero);
                            }
                            if (AITimer >= 5000)
                            {
                                NPC.alpha = 0;
                                CueLaughTrack();
                                TimerRand = 2;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                            maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                            if (AITimer++ == 80)
                            {
                                ChangeHandState(0);

                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.M1");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.M2");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.4");
                                bool multiplayer = false;
                                DialogueChain chain = new();
                                foreach (Player player2 in Main.ActivePlayers)
                                {
                                    if (!player2.dead || !player2.Hitbox.Intersects(SoullessArea.theatreRoom))
                                        continue;

                                    if (player2.whoAmI == NPC.target)
                                        continue;

                                    multiplayer = true;
                                    break;
                                }
                                if (multiplayer)
                                {
                                    chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                         .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier));
                                }
                                chain.Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 5000)
                            {
                                FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.VoidVentriloquist.Name", "Mods.Redemption.TitleCard.VoidVentriloquist.Modifier", 90, true, Color.GhostWhite, Color.GhostWhite, Color.Black, Color.Gray, "Strings Attached", "musicman");

                                NPC.dontTakeDamage = false;
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    NPC.velocity *= .96f;

                    if (AITimer++ >= 60 && (NPC.life != NPC.lifeMax || RedeBossDowned.VVDeath > 0))
                    {
                        if (RedeBossDowned.VVDeath < 1 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeBossDowned.VVDeath = 1;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        // Puppets attack VV every 3rd attack if any are saved
                        if (attackPhase >= 4 && attackPhase % 3 == 0 && puppetsSaved > 0)
                        {
                            if (MaskPhase <= 1)
                            {
                                MaskPhase = 1;
                                maskMoveTimer = 50;
                            }

                            puppetsDR = 1;
                            TimerRand = 0;
                            AITimer = 0;
                            AIState = ActionState.PuppetRebel;
                            NPC.netUpdate = true;
                            break;
                        }
                        #region Swap Player
                        if (attackPhase > 0 || attackFail > 0)
                        {
                            List<int> playerChoice = new();
                            int oldTarget = NPC.target;
                            Vector2 newTargetOldPos;
                            foreach (Player player2 in Main.ActivePlayers)
                            {
                                if (!player2.dead || !player2.Hitbox.Intersects(SoullessArea.theatreRoom))
                                    continue;

                                if (player2.whoAmI == NPC.target)
                                    continue;

                                playerChoice.Add(player2.whoAmI);
                            }
                            if (playerChoice.Count != 0 && playerChoice != null)
                            {
                                if (attackPhase < 3)
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.SwapPlayer");
                                    Dialogue d1 = new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier);
                                    ChatUI.Display();
                                    ChatUI.Add(d1);
                                }
                                SoundEngine.PlaySound(SoundID.NPCDeath52, player.position);
                                NPC.target = Utils.Next(Main.rand, playerChoice);
                                newTargetOldPos = Main.player[NPC.target].position;
                                for (int i = 0; i < 20; i++)
                                {
                                    RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(Main.player[NPC.target]), RedeHelper.SpreadUp(8), 1.5f, 0, Layer.BeforeItems);
                                    RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(Main.player[oldTarget]), RedeHelper.SpreadUp(8), 1.5f, 0, Layer.BeforeItems);
                                }
                                Main.player[NPC.target].position = Main.player[oldTarget].position;
                                Main.player[oldTarget].position = newTargetOldPos;
                                SoundEngine.PlaySound(SoundID.NPCDeath52, player.position);
                            }
                        }
                        #endregion

                        // After first few actions
                        if (attackPhase >= 3)
                        {
                            if (attackPhase % 3 == 0)
                                AIState = ActionState.AttackCarousel;
                            if (attackPhase == 8)
                                AIState = ActionState.AttackSaveThePrincess;

                            if (AIState == ActionState.Idle)
                            {
                                AttackChoice();
                            }

                            attackPhase++;
                        }
                        else
                            AIState = ActionState.Action;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.PuppetRebel:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;
                    NPC.velocity *= .9f;
                    switch (TimerRand)
                    {
                        default:
                            if (AITimer++ >= (rebelFirst ? 30 : 90))
                            {
                                if (!rebelFirst)
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Rebel1");
                                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Rebel2");
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .04f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                         .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .04f, 2f, .2f, true, bubble: Bubble, modifier: modifier));
                                    ChatUI.Display();
                                    ChatUI.Add(chain);

                                    rebelFirst = true;
                                }
                                if (puppetsSaved > 0 && AITimer % 5 == 0)
                                {
                                    Shoot(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(700, 901), RedeHelper.RandomRotation()), ProjectileType<VV_AudiencePuppet>(), 0, Vector2.Zero, 0, 4);
                                    puppetsSaved--;
                                }
                                if (puppetsSaved <= 0)
                                {
                                    if (kingPuppetDefeated)
                                    {
                                        Shoot(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(700, 901), RedeHelper.RandomRotation()), ProjectileType<VV_KingPuppet_Angry>(), 0, Vector2.Zero);
                                        kingPuppetDefeated = false;
                                    }
                                    AITimer = 0;
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 1:
                            bool puppetActive = false;
                            foreach (Projectile puppet in Main.ActiveProjectiles)
                            {
                                if (puppet.type != ProjectileType<VV_AudiencePuppet>() || puppet.ai[1] != 4)
                                    continue;
                                puppetActive = true;
                                break;
                            }
                            if (AITimer++ >= 180 && !puppetActive)
                            {
                                TimerRand = 0;
                                AITimer = 0;

                                if (MaskPhase < 2 && NPC.life <= (int)(NPC.lifeMax * .75f) && attackPhase > 8)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.MaskBreak, NPC.position);
                                    if (Main.netMode != NetmodeID.Server)
                                    {
                                        Gore.NewGore(NPC.GetSource_FromAI(), maskPos[0] - new Vector2(11, 90), Vector2.Zero, Find<ModGore>("Redemption/VVMaskGore1").Type, 1);
                                        Gore.NewGore(NPC.GetSource_FromAI(), maskPos[0] - new Vector2(1, 90), Vector2.Zero, Find<ModGore>("Redemption/VVMaskGore2").Type, 1);
                                    }

                                    MaskPhase = 2;
                                    AIState = ActionState.MaskBreakHappy;
                                    NPC.netUpdate = true;
                                    break;
                                }
                                if (MaskPhase < 3 && NPC.life <= NPC.lifeMax / 2 && attackPhase > 8)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.MaskBreak, NPC.position);
                                    if (Main.netMode != NetmodeID.Server)
                                    {
                                        Gore.NewGore(NPC.GetSource_FromAI(), maskPos[1] - new Vector2(11, 90), Vector2.Zero, Find<ModGore>("Redemption/VVMaskGore3").Type, 1);
                                        Gore.NewGore(NPC.GetSource_FromAI(), maskPos[1] - new Vector2(1, 90), Vector2.Zero, Find<ModGore>("Redemption/VVMaskGore4").Type, 1);
                                    }

                                    MaskPhase = 3;
                                    ChangeHandState(11);
                                    AIState = ActionState.MaskBreakSad;
                                    NPC.netUpdate = true;
                                    break;
                                }
                                if (MaskPhase <= 1)
                                {
                                    MaskPhase = 0;
                                    maskMoveTimer = 50;
                                }

                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Action:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    switch (TimerRand)
                    {
                        default:
                            if (attackPhase > 0 || attackFail > 0)
                            {
                                Vector2 pos = TheatreZone.Center.ToVector2() - new Vector2(320, 55);
                                if (NPC.DistanceSQ(pos) > 40 * 40)
                                {
                                    NPC.Move(pos, 5, 10);
                                    break;
                                }
                                ChangeHandState(2, 1);
                                TimerRand = 1;
                                AITimer = 0;
                                break;
                            }
                            // Intro Dialogue
                            if (AITimer++ == 5)
                            {
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Action1");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Action2");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Action3");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Action4");
                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s4, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                NPC.dontTakeDamage = true;
                                NPC.netUpdate = true;
                            }
                            if (AITimer >= 5000)
                            {
                                ChangeHandState(2, 1);
                                TimerRand = 1;
                                AITimer = 0;
                            }
                            break;
                        case 1:
                            NPC.velocity *= .6f;
                            if (handNPC[1].ai[0] == 4)
                            {
                                if (AITimer++ >= 60)
                                {
                                    if (attackPhase < 3)
                                    {
                                        if (attackPhase >= 2 || attackFail >= 2)
                                        {
                                            string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Action4");
                                            Dialogue d1 = new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, true, bubble: Bubble, modifier: modifier);
                                            ChatUI.Display();
                                            ChatUI.Add(d1);
                                        }
                                    }
                                    if (attackPhase < 3)
                                        NPC.velocity.X -= 10;
                                    ChangeHandState(5, 1);
                                    TimerRand = 2;
                                    AITimer = 0;
                                }
                            }
                            break;
                        case 2:
                            if (attackPhase >= 3)
                            {
                                Vector2 pos = new(TheatreZone.Left - 100, TheatreZone.Top + 150);
                                if (NPC.DistanceSQ(pos) > 100 * 100)
                                    NPC.Move(pos, 5, 10);
                            }
                            NPC.velocity.X *= .97f;
                            if (handNPC[1].ai[0] == 7)
                            {
                                NPC.velocity.X += 10;
                                ChangeHandState(1);

                                if (attackFail < 2 && attackPhase < 2)
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionW1");
                                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionW2");
                                    string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionW3");

                                    string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionW4");

                                    string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionW5");

                                    DialogueChain chain = new();
                                    switch (attackPhase)
                                    {
                                        case 0:
                                            chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                                 .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                                 .Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                            break;
                                        default:
                                            chain.Add(new(NPC, s4, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                            break;
                                        case 1:
                                            chain.Add(new(NPC, s5, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                            break;
                                    }
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                else
                                    AITimer = 5000;

                                TimerRand = 3;
                            }
                            else if (handNPC[1].ai[0] == 8)
                            {
                                NPC.velocity.X += 10;
                                ChangeHandState(0);

                                CueLaughTrack();
                                if (attackFail < 2 && attackPhase < 2)
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionL1");
                                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionW3");

                                    string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionL2");

                                    string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.ActionL3");

                                    DialogueChain chain = new();
                                    switch (attackFail)
                                    {
                                        case 0:
                                            chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                                 .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                            break;
                                        default:
                                            chain.Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                            break;
                                        case 2:
                                            chain.Add(new(NPC, s4, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                            break;
                                    }

                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                else
                                    AITimer = 5000;

                                TimerRand = 4;
                            }
                            break;
                        case 3 or 4:
                            NPC.velocity.X *= .97f;
                            if (AITimer++ >= 5000)
                            {
                                ChangeHandState(0);

                                if (attackPhase < 3)
                                {
                                    if (attackFail >= 2 || attackPhase >= 2)
                                    {
                                        if (TimerRand is 4)
                                            attackFail++;
                                        else
                                            attackPhase++;

                                        TimerRand = 0;
                                        AITimer = 0;

                                        AIState = ActionState.Phase2;
                                        NPC.netUpdate = true;
                                        break;
                                    }

                                    if (TimerRand is 4)
                                        attackFail++;
                                    else
                                        attackPhase++;
                                }
                                TimerRand = 0;
                                AITimer = 0;

                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Phase2:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    NPC.velocity.X *= .97f;

                    if (AITimer++ == 5)
                    {
                        puppetsSaved = attackPhase;
                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.PhaseChangeL1");
                        string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.PhaseChangeL2");
                        if (attackPhase >= 3)
                        {
                            s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.PhaseChangeW1");
                            s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.PhaseChangeW2");
                        }
                        string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.PhaseChange3");
                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .2f, true, bubble: Bubble, modifier: modifier, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 5000)
                    {
                        attackPhase = 3;
                        TimerRand = 0;
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    break;

                case ActionState.AttackCarousel:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    switch (TimerRand)
                    {
                        default:
                            Vector2 pos = new(TheatreZone.Left - 250, TheatreZone.Top + 200);
                            NPC.Move(pos, 5, 10);
                            NPC.LookAtEntity(player);
                            if (NPC.DistanceSQ(pos) < 40 * 40)
                            {
                                ChangeHandState(9);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.velocity *= .9f;
                            if (AITimer++ >= 60 && AITimer % 60 == 0 && AITimer < 500)
                            {
                                for (int i = 0; i < 3; i++)
                                {
                                    Vector2 crossPos = new(TheatreZone.Left - 170, TheatreZone.Top - 50 + (i * 200));
                                    if (!Main.rand.NextBool(4))
                                    {
                                        crossPos.Y += 20;
                                        Shoot(crossPos, ProjectileType<VV_AudienceMask>(), NPC.damage, Vector2.Zero, 0, 2);
                                    }
                                    else
                                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)crossPos.X, (int)crossPos.Y, NPCType<VV_PuppetCross>(), ai3: NPC.whoAmI);
                                }
                            }
                            if (AITimer == 500)
                            {
                                ChangeHandState(0);
                            }
                            if (AITimer >= 800)
                            {
                                ChangeHandState(0);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.AttackShadeRain:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    switch (TimerRand)
                    {
                        default:
                            Vector2 pos = new(TheatreZone.Left + 250, TheatreZone.Top + 100);
                            NPC.Move(pos, 5, 10);
                            NPC.LookAtEntity(player);
                            if (NPC.DistanceSQ(pos) < 40 * 40)
                            {
                                ChangeHandState(10);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.velocity *= .9f;

                            if (AITimer == 120 && Main.rand.NextBool(2))
                            {
                                Vector2 crossPos = new(TheatreZone.Left - 170, TheatreZone.Top - 50 + 100);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)crossPos.X, (int)crossPos.Y, NPCType<VV_PuppetCross>(), ai3: NPC.whoAmI);
                            }

                            if (AITimer++ == 400)
                                ChangeHandState(0);
                            if (AITimer >= 500)
                            {
                                ChangeHandState(0);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.AttackSaveThePrincess:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    if (TimerRand < 4 && TimerRand > 0)
                        ScreenPlayer.CutsceneLock(player, TheatreZone.Center.ToVector2(), ScreenPlayer.CutscenePriority.None, 1800, 1800, 0);

                    switch (TimerRand)
                    {
                        default:
                            Vector2 pos = new(TheatreZone.Right + 70, TheatreZone.Top + 150);
                            NPC.Move(pos, 5, 10);
                            NPC.LookAtEntity(player);
                            if (NPC.DistanceSQ(pos) < 40 * 40)
                            {
                                ChangeHandState(1);

                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess1");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess2");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess3");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess4");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess5");
                                string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess6");
                                string s7 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess7");
                                string s8 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess8");
                                string s9 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess9");
                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 3f, .5f, false, bubble: Bubble, modifier: modifier, endID: 1))
                                     .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice2, .02f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s4, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 1f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1))
                                     .Add(new(NPC, s5, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 3f, .5f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s6, Color.GhostWhite, Color.DarkSlateGray, voice3, .02f, 1f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s7, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 1f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s8, Color.GhostWhite, Color.DarkSlateGray, voice3, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s9, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);

                                Point p = TheatreZone.Center + new Point(-80, 350);
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = -.5f }, p.ToVector2());
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), p.X, p.Y, NPCType<VV_Platform>(), ai3: NPC.whoAmI);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.velocity *= .9f;
                            if (AITimer++ >= 600)
                            {
                                Point p = TheatreZone.Center + new Point(260, -236);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), p.X, p.Y, NPCType<VV_PuppetCage>(), ai3: NPC.whoAmI);

                                TimerRand = 2;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.velocity *= .9f;
                            if (AITimer++ >= 600)
                            {
                                Point p = TheatreZone.Center + new Point(60, -300);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), p.X, p.Y, NPCType<VV_KingPuppet>(), ai3: NPC.whoAmI);

                                for (int i = 0; i < 9; i++)
                                {
                                    Shoot(TheatreZone.BottomLeft() + new Vector2(70 + (i * 80), 100), ProjectileType<VV_Buzzsaw>(), 250, Vector2.Zero);
                                }

                                TimerRand = 3;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            NPC.velocity *= .9f;
                            if (AITimer++ >= 3000)
                            {
                                ChangeHandState(0);

                                TimerRand = 4;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 4:
                            NPC.velocity *= .9f;

                            if (AITimer >= 1)
                            {
                                AITimer++;
                                if (AITimer == 60)
                                {
                                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess10");
                                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess11");
                                    DialogueChain chain = new();
                                    chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                                         .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                if (AITimer >= 600)
                                {
                                    ChangeHandState(0);

                                    TimerRand = 5;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            else
                            {
                                if (!NPC.AnyNPCs(NPCType<VV_KingPuppet>()))
                                {
                                    AITimer = 0;
                                    TimerRand = 6;
                                    break;
                                }
                            }
                            break;
                        case 5:
                            NPC.velocity *= .9f;
                            if (AITimer++ >= 5)
                            {
                                ChangeHandState(0);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 6:
                            if (AITimer++ == 5)
                            {
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess13");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess14");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess15");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess16");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess17");
                                string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess18");
                                string s7 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess19");
                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice3, .02f, 1f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice2, .02f, 1f, .5f, false, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s4, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s5, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s6, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                                     .Add(new(NPC, s7, Color.GhostWhite, Color.DarkSlateGray, voice, .02f, 1f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 5000)
                            {
                                kingPuppetDefeated = true;
                                ChangeHandState(0);

                                TimerRand = 5;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.AttackSpinnyMasks:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    switch (TimerRand)
                    {
                        default:
                            Vector2 pos = new(TheatreZone.Left - 50, TheatreZone.Top + 250);
                            NPC.Move(pos, 5, 10);
                            NPC.LookAtEntity(player);
                            if (NPC.DistanceSQ(pos) < 40 * 40)
                            {
                                ChangeHandState(12);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.velocity *= .9f;

                            int interval = MaskPhase >= 2 ? 70 : 90;
                            if (!Main.expertMode)
                                interval += 20;
                            else if (Main.getGoodWorld)
                                interval -= 10;

                            if (AITimer == 120 && Main.rand.NextBool(2))
                            {
                                Vector2 crossPos = new(TheatreZone.Left - 170, TheatreZone.Top - 50 + 100);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)crossPos.X, (int)crossPos.Y, NPCType<VV_PuppetCross>(), ai3: NPC.whoAmI);
                            }

                            if (AITimer++ % interval == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy with { Pitch = .5f }, player.position);
                                int count = Main.rand.Next(2, MaskPhase >= 2 ? 5 : 4);
                                float randRot = RedeHelper.RandomRotation();
                                for (int i = 0; i < count; i++)
                                {
                                    int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ProjectileType<VV_SpinningMask>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, i, ai2: NPC.whoAmI);
                                    Main.projectile[p].localAI[1] = randRot;
                                    (Main.projectile[p].ModProjectile as VV_SpinningMask).maskCount = count;
                                }
                            }

                            if (AITimer >= 400)
                            {
                                ChangeHandState(0);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.AttackMarionette:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    switch (TimerRand)
                    {
                        default:
                            Vector2 pos = new(TheatreZone.Left - 50, TheatreZone.Top + 250);
                            NPC.Move(pos, 5, 10);
                            NPC.LookAtEntity(player);
                            if (NPC.DistanceSQ(pos) < 40 * 40)
                            {
                                ChangeHandState(14, 0);
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.velocity *= .9f;

                            if (AITimer++ >= 740 || handNPC[0].ai[0] == 15)
                            {
                                ChangeHandState(0);

                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;

                case ActionState.MaskBreakHappy:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    NPC.velocity.Y *= .95f;
                    if (AITimer++ == 5)
                    {
                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak1");
                        string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak2");
                        string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak3");
                        string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak4");
                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s4, Color.GhostWhite, Color.DarkSlateGray, voice, .03f, 2f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 5000)
                    {
                        CopyList.Clear();

                        TimerRand = 0;
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.MaskBreakSad:
                    maskRot[0] = (float)Math.Sin((maskSwayTimer + 10) / 60) / 20f;
                    maskRot[1] = (float)Math.Sin(maskSwayTimer / 50) / 20f;

                    NPC.Redemption().BlockFastForwardDialogue = true;

                    RedeSystem.Silence = true;
                    ScreenPlayer.CutsceneLock(player, NPC.Center + new Vector2(5 * NPC.spriteDirection, -58), ScreenPlayer.CutscenePriority.None, 4000, 8000, 0);
                    if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                        Main.LocalPlayer.RedemptionSubworld().visionAmt = 1;

                    NPC.velocity.Y *= .95f;
                    if (AITimer++ == 5)
                    {
                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak5");
                        string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak6");
                        string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak7");
                        string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.MaskBreak8");
                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .06f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice with { Volume = 0.2f, Pitch = -.2f }, .06f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s3, Color.GhostWhite, Color.DarkSlateGray, voice with { Volume = 0.1f, Pitch = -.4f }, .06f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s4, Color.GhostWhite, Color.DarkSlateGray, voice with { Volume = 0 }, .06f, 3f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1));
                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (TimerRand >= 1)
                    {
                        TimerRand += .5f;
                        TimerRand = MathHelper.Min(TimerRand, 2.5f);
                        player.RedemptionScreen().customZoom = TimerRand;
                        player.RedemptionScreen().Rumble(10, 8);
                        if (AITimer % 30 == 0)
                        {
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(5 * NPC.spriteDirection, -58), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 4000f);

                                Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                succModProj.effectColor = Color.GhostWhite;

                                succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(5 * NPC.spriteDirection, -58), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 80f, 4000f);

                                succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                succModProj.effectColor = Color.DarkSlateBlue;
                            }
                        }
                    }
                    if (AITimer >= 5000)
                    {
                        if (RedeBossDowned.VVDeath < 2 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeBossDowned.VVDeath = 2;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        NPC.life = NPC.lifeMax / 2;
                        if (!Main.dedServ)
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Stalker2");

                        ChangeHandState(0);
                        FadeEffect.StartFadeIn(.01, true);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise);
                        NPC.dontTakeDamage = false;
                        TimerRand = 0;
                        AITimer = 0;
                        AIState = ActionState.FinalPhase;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.FinalPhase:
                    if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                        Main.LocalPlayer.RedemptionSubworld().visionAmt = 1;

                    NPC.ShowNameOnHover = false;

                    switch (TimerRand)
                    {
                        case 0:
                            AITimer++;
                            if (AITimer % 60 == 0)
                            {
                                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                moveTo.X = (float)(Math.Sin(angle) * 700);
                                moveTo.Y = (float)(Math.Cos(angle) * 300);
                            }
                            if (AITimer % 60 == 0 && Main.rand.NextBool())
                            {
                                Shoot(player.Center + RedeHelper.PolarVector(Main.rand.Next(300, 451), RedeHelper.RandomRotation()), ProjectileType<VV_ShadowMaw>(), (int)(NPC.damage * 1.1f), Vector2.Zero);
                            }

                            float speed = 14;
                            if (NPC.DistanceSQ(player.Center) < 1000 * 1000)
                                speed = 3;

                            if (!NPC.Sight(player, -1, false, true, true))
                                NPC.Move(player.Center, speed, 40);
                            else
                                NPC.Move(player.Center + moveTo, speed, 40);

                            if (AITimer >= 120)
                            {
                                if (MaskPhase <= 3 && NPC.life <= NPC.lifeMax * .4f)
                                    FlashText(1);
                                else if (MaskPhase == 4 && NPC.life <= NPC.lifeMax * .35f)
                                    FlashText(2);
                                else if (MaskPhase == 5 && NPC.life <= NPC.lifeMax * .3f)
                                    FlashText(3);
                                else if (MaskPhase == 6 && NPC.life <= NPC.lifeMax * .35f)
                                    FlashText(4);
                                else if (MaskPhase == 7 && NPC.life <= NPC.lifeMax * .15f)
                                    FlashText(5);
                                else if (MaskPhase == 8 && NPC.life <= NPC.lifeMax * .1f)
                                    FlashText(6);
                                else if (MaskPhase == 9 && NPC.life <= NPC.lifeMax * .05f)
                                    FlashText(7);
                            }
                            break;
                        default:
                            NPC.velocity *= .8f;
                            FadeEffect.StartFadeInVV(Language.GetTextValue("Mods.Redemption.Cutscene.VV.Flash" + TimerRand), .01, true);
                            Main.ambientVolume = 0;
                            // For some reason this works for muting and not causing track to repeat
                            // If it was 0 then the track would repeat upon volume returning to normal
                            Main.musicVolume = -0.001f;
                            Main.soundVolume = 0;

                            Main.LocalPlayer.RedemptionScreen().cutscene = true;

                            if (AITimer++ >= 120)
                            {
                                FadeEffect.ResetFade();
                                Main.ambientVolume = Redemption.OldAmbientVolume;
                                Main.musicVolume = Redemption.OldMusicVolume;
                                Main.soundVolume = Redemption.OldSoundVolume;

                                MaskPhase++;
                                NPC.dontTakeDamage = false;
                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Death:
                    RedeSystem.Silence = true;
                    ScreenPlayer.CutsceneLock(player, NPC.Center + new Vector2(5 * NPC.spriteDirection, -58), ScreenPlayer.CutscenePriority.None, 4000, 8000, 0);
                    if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                        Main.LocalPlayer.RedemptionSubworld().visionAmt = 1;

                    NPC.MoveToVector2(TheatreZone.Center.ToVector2(), 40);

                    NPC.velocity.Y *= .7f;

                    TimerRand += .2f;
                    TimerRand = MathHelper.Min(TimerRand, 2f);
                    player.RedemptionScreen().customZoom = TimerRand + 1;
                    player.RedemptionScreen().Rumble(10, 8);
                    if (AITimer++ % 30 == 0)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(5 * NPC.spriteDirection, -58), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 4000f);

                            Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = Color.GhostWhite;

                            succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(5 * NPC.spriteDirection, -58), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 80f, 4000f);

                            succModProj = (Scream)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = Color.DarkSlateBlue;
                        }
                    }
                    if (AITimer >= 120)
                        MoonlordDeathDrama.RequestLight(1f, Main.LocalPlayer.Center);

                    if (AITimer >= 180)
                    {
                        NPC.dontTakeDamage = false;
                        NPC.netUpdate = true;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.StrikeInstantKill();
                    }
                    break;
            }

            if (AIState > ActionState.Begin)
            {
                maskOpacity[0] = NPC.Opacity;
                maskOpacity[1] = NPC.Opacity;
            }
        }
        bool camChange;
        bool customDir;
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    camChange = true;
                    NPC.Shoot(Main.player[NPC.target].Center, ProjectileType<VV_Spotlight>(), 0, Vector2.Zero, ai2: NPC.whoAmI);
                    break;
                case "b":
                    ChangeHandState(0);
                    break;
                case "c":
                    ChangeHandState(1);
                    break;
                case "d":
                    CueLaughTrack();
                    MaskPhase = 1;
                    maskMoveTimer = 50;
                    break;
                case "e":
                    MaskPhase = 0;
                    maskMoveTimer = 50;
                    ChangeHandState(0);
                    AITimer = 5000;
                    break;
                case "f":
                    customDir = true;
                    NPC.spriteDirection = -1;
                    break;
                case "g":
                    customDir = false;
                    break;
                case "h":
                    MaskPhase = 1;
                    maskMoveTimer = 50;
                    break;
                case "i":
                    MaskPhase = 0;
                    maskMoveTimer = 50;
                    break;
                case "j":
                    customDir = true;
                    NPC.spriteDirection = 1;
                    ChangeHandState(13, 0);
                    break;
                case "k":
                    // RAAAAAAAAAAAAWR
                    ChangeHandState(1);
                    TimerRand = 1;
                    NPC.netUpdate = true;
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = -.5f }, NPC.position);
                    SoundEngine.PlaySound(SoundID.Zombie93 with { Pitch = -1f, Volume = 2f }, NPC.position);
                    SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -1f, Volume = 2f }, NPC.position);

                    if (!Main.dedServ)
                    {
                        for (int i = 0; i < 30; i++)
                        {
                            Gore.NewGore(NPC.GetSource_FromAI(), NPC.Center + new Vector2(-32 + Main.rand.Next(40), -8 + Main.rand.Next(44)), RedeHelper.Spread(10), Find<ModGore>("Redemption/VoidVentriloquistGore1").Type, 1);
                        }
                    }
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 5000;
        }
        int CountAudiencePlayers()
        {
            int count = 0;
            foreach (Player player in Main.ActivePlayers)
            {
                if (!player.dead || player.whoAmI == NPC.target || !player.Hitbox.Intersects(SoullessArea.theatreRoom))
                    continue;

                count++;
            }
            return count;
        }

        void CueLaughTrack()
        {
            foreach (Projectile proj in Main.ActiveProjectiles)
            {
                if (proj.type != ProjectileType<VV_AudienceMask>())
                    continue;

                if (!Main.rand.NextBool(4))
                {
                    if (attackPhase >= 3)
                    {
                        Shoot(proj.Center, ProjectileType<LaughingMask_Bolt>(), NPC.damage, RedeHelper.PolarVector(15, (Main.player[NPC.target].Center - proj.Center).ToRotation() + Main.rand.NextFloat(-.1f, .1f)));
                    }
                    proj.ai[1] = 1;
                    proj.netUpdate = true;
                }
            }
        }

        void ChangeHandState(int ID, int specificHand = -1)
        {
            if (specificHand >= 0)
            {
                handNPC[specificHand].ai[0] = ID;
                handNPC[specificHand].netUpdate = true;
                return;
            }
            for (int i = 0; i < handNPC.Length; i++)
            {
                handNPC[i].ai[0] = ID;
                handNPC[i].netUpdate = true;
            }
        }

        void FlashText(int timerRand)
        {
            NPC.dontTakeDamage = true;
            Redemption.OldMusicFade = Main.musicFade;
            Redemption.OldAmbientVolume = Main.ambientVolume;
            Redemption.OldMusicVolume = Main.musicVolume;
            Redemption.OldSoundVolume = Main.soundVolume;
            AITimer = 0;
            TimerRand = timerRand;
            NPC.netUpdate = true;
        }

        public override bool CheckDead()
        {
            if (AIState is ActionState.Death)
            {
                if (AITimer >= 120)
                    return true;
                NPC.life = 1;
                return false;
            }
            else
            {
                ChangeHandState(1);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = -.5f }, NPC.position);
                SoundEngine.PlaySound(SoundID.Zombie93 with { Pitch = -1f, Volume = 2f }, NPC.position);
                SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -1f, Volume = 2f }, NPC.position);

                NPC.dontTakeDamage = true;
                NPC.life = 1;
                AITimer = 0;
                TimerRand = 0;
                AIState = ActionState.Death;
                NPC.netUpdate = true;
                return false;
            }
        }

        readonly Vector2[] maskPos = new Vector2[2];
        readonly float[] maskRot = new float[2];
        readonly float[] maskOpacity = new float[2];
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawCenter = NPC.Center - new Vector2(0, 40);
            Color color = NPC.IsABestiaryIconDummy ? NPC.GetBestiaryEntryColor() : NPC.GetAlpha(drawColor);

            // Coattail
            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            for (int i = 0; i < 50; i++)
            {
                UnifiedRandom rand = new UnifiedRandom(428256862 + i);
                float progress = (Main.GlobalTimeWrappedHourly * 0.2f + i * 0.3f + rand.NextFloat()) % 1f;
                float alpha = MathHelper.Lerp(0, 1 - progress, MathHelper.Clamp((1 - progress) * 5, 0, 1)) * 0.75f;
                float scale = rand.NextFloat(0.5f, 1.5f);
                Vector2 position = NPC.Center + new Vector2(0, -20 + 70 * progress / scale).RotatedBy(NPC.rotation + rand.NextFloat(-.6f, .6f));

                spriteBatch.Draw(CommonTextures.WhiteOrb.Value, position - screenPos, null, new Color(24, 28, 38) * NPC.Opacity * alpha, 0, CommonTextures.WhiteOrb.Value.Size() / 2, scale, SpriteEffects.None, 0);
            }

            switch (AIState)
            {
                default:
                    spriteBatch.Draw(texture.Value, drawCenter - screenPos, NPC.frame, color, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                    break;
                case ActionState.MaskBreakSad:
                    if (TimerRand >= 1)
                    {
                        texture = rawrTex;
                        Rectangle rect2 = texture.Frame(1, 4, 0, NPC.frame.Y / NPC.frame.Height);
                        Vector2 origin2 = rect2.Size() / 2;

                        spriteBatch.Draw(texture.Value, drawCenter - screenPos, rect2, color, NPC.rotation, origin2, NPC.scale, effects, 0f);
                        break;
                    }
                    texture = hideTex;
                    spriteBatch.Draw(texture.Value, drawCenter + shake - screenPos, null, color, NPC.rotation, texture.Size() / 2, NPC.scale, effects, 0f);
                    spriteBatch.Draw(hideArmsTex.Value, drawCenter + RedeHelper.Spread(2) - screenPos, null, color, NPC.rotation, hideArmsTex.Size() / 2, NPC.scale, effects, 0f);
                    break;
                case ActionState.FinalPhase:
                    texture = madTex;
                    Rectangle rect = texture.Frame(1, 4, 0, NPC.frame.Y / NPC.frame.Height);
                    Vector2 origin = rect.Size() / 2;

                    spriteBatch.Draw(texture.Value, drawCenter - screenPos, rect, color, NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case ActionState.Death:
                    texture = rawrTex;
                    rect = texture.Frame(1, 4, 0, NPC.frame.Y / NPC.frame.Height);
                    origin = rect.Size() / 2;

                    spriteBatch.Draw(texture.Value, drawCenter - screenPos, rect, color, NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case (ActionState)(-1):
                    texture = hideTex;
                    spriteBatch.Draw(texture.Value, drawCenter - screenPos, null, color, NPC.rotation, texture.Size() / 2, NPC.scale, effects, 0f);
                    spriteBatch.Draw(hideArmsTex.Value, drawCenter + RedeHelper.Spread(1) - screenPos, null, color, NPC.rotation, hideArmsTex.Size() / 2, NPC.scale, effects, 0f);
                    break;
            }

            if (MaskPhase <= 2)
            {
                for (int i = 0; i < 2; i++)
                {
                    if (MaskPhase > 1 && i == 0)
                        continue;
                    Rectangle maskRect = mask.Frame(2, 1, i);
                    Vector2 maskOrigin = new(maskRect.Width / 2 + (1 * NPC.spriteDirection), maskRect.Height / 2 + 15);
                    spriteBatch.Draw(mask.Value, maskPos[i] + new Vector2(0, maskRot[i] * 50) - screenPos, maskRect, drawColor * maskOpacity[i], NPC.rotation + maskRot[i], maskOrigin, NPC.scale, effects, 0f);
                }
            }

            if (AIState != ActionState.FinalPhase)
            {
                Asset<Texture2D> spotlight = TextureAssets.Projectile[ProjectileType<VV_Spotlight>()];
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                Main.EntitySpriteDraw(spotlight.Value, NPC.Center - Main.screenPosition, null, NPC.GetAlpha(Color.White) * 0.25f, 0, spotlight.Size() / 2, NPC.scale * 2, 0, 0);
                Main.EntitySpriteDraw(spotlight.Value, NPC.Center - Main.screenPosition, null, NPC.GetAlpha(Color.White) * 0.2f, 0, spotlight.Size() / 2, NPC.scale * 2.5f, 0, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
        Vector2 shake;
        public override void FindFrame(int frameHeight)
        {
            int maxFrames = 5;
            if (AIState is ActionState.MaskBreakSad or ActionState.FinalPhase or ActionState.Death)
                maxFrames = 3;
            if (++NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > maxFrames * frameHeight)
                    NPC.frame.Y = 0;
            }

            if (AIState is ActionState.MaskBreakSad && TimerRand < 1)
            {
                shake = RedeHelper.Spread(2);
            }
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = coattailChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = new Vector2(0 * NPC.spriteDirection, 10) + shake;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.Idle && attackPhase == 0)
                modifiers.FinalDamage *= .1f;
            if (MaskPhase >= 3)
                modifiers.FinalDamage *= .2f;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.VoidVentriloquist"))
            });
        }
    }
    internal class VVCoattailPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Soulless/VV/VoidVentriloquist_Coattail").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 17;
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

        public Vector2 AnchorOffset => new(-5, 4);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                _ => new Vector2(0, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                _ => 4,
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
                float windPower = 0.2f * dir * -10;

                // Wave in the wind
                force -= npc.velocity / 6;
                force.Y += MathF.Sin(time * 2f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir;
            }
            return force;
        }
    }
}