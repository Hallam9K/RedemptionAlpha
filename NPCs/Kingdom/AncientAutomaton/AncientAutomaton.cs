using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Tools.PostML;
using Redemption.NPCs.Friendly;
using Redemption.Particles;
using Redemption.Projectiles.Melee;
using Redemption.Textures;
using Redemption.UI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.AncientAutomaton
{
    [AutoloadBossHead]
    public class AncientAutomaton : ModRedeNPC
    {
        public enum ActionState
        {
            Start,
            Idle,
            DrillCharge,
            Erupt,
            Rumble,
            EyeZap,
            Overheat,
            Death
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float TimerRand2 => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 17;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 18),
                PortraitPositionYOverride = 0
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 260000;
            NPC.damage = 170;
            NPC.defense = 120;
            NPC.knockBackResist = 0f;
            NPC.width = 114;
            NPC.height = 70;
            NPC.value = Item.buyPrice(0, 10, 0, 0);
            NPC.SpawnWithHigherTime(30);
            NPC.npcSlots = 10f;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = false;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.behindTiles = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossRK");

            NPC.Redemption().EvEDamageScale = 10;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AncientAutomaton"))
            });
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void OnKill()
        {
            if (Main.rand.NextBool())
            {
                int chance = Main.rand.Next(2, 5);
                for (int i = 0; i < chance; i++)
                {
                    int npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Springlet>());
                    Main.npc[npc].velocity = RedeHelper.SpreadUp(10);
                }
            }

            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), 2f);
            if (!RedeBossDowned.downedAutomaton)
            {
                RedeWorld.Alignment += 0;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.AutomatonDefeat"), 300, 30, 0, Color.DarkGoldenrod);
            }
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedAutomaton, -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<AncientAutomatonRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<ToyCog>(), 4));

            npcLoot.Add(ItemDropRule.Common(ItemType<AncientAutomatonTrophy>(), 10));
            npcLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<AutomatonMask>(), 7));

            npcLoot.Add(ItemDropRule.Common(ItemType<AutomatonDrill>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<AncientAlloy>(), 1, 12, 20));
            
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>()));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0 && AIState is ActionState.Death && AITimer > 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 15; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);
                    Main.dust[dustIndex2].velocity *= 5f;
                }
                for (int i = 0; i < 9; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore" + (i + 1)).Type, 1);
                for (int i = 0; i < 6; i++)
                {
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore6").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore7").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore8").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore9").Type, 1);
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.MartianSaucerSpark);
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(repeat);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            repeat = reader.ReadInt32();
        }

        public override bool SpecialNPCTargets(NPC target)
        {
            return NPC.type == NPCType<BloodSkeleton>() || NPC.type == NPCType<BloodAmalgam>() || NPC.type == NPCType<SpineTentacle_Large>() || NPC.type == NPCType<SpineTentacle_Small>() || NPC.type == NPCType<BloodskullGhost>();
        }

        public Vector2 vector;
        public int aniType;
        public int repeat;
        public int[] cooldowns = new int[5];
        public bool eyeFlare;
        public float eyeFlareTimer;
        private bool faceLeft;
        private float armRotOff;
        public override void AI()
        {
            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            if (NPC.DespawnHandler())
            {
                aniType = 4;
                NPC.noTileCollide = true;
                NPC.noGravity = true;
                return;
            }

            bool flip = false;
            if (NPC.spriteDirection == 1)
            {
                if (faceLeft)
                {
                    if (AIState is ActionState.Overheat)
                        drillArmRot -= MathHelper.Pi;
                    faceLeft = false;
                    flip = true;
                }
            }
            else
            {
                if (!faceLeft)
                {
                    if (AIState is ActionState.Overheat)
                        drillArmRot += MathHelper.Pi;
                    faceLeft = true;
                    flip = true;
                }
            }
            armRotOff = .4f * NPC.spriteDirection;
            if (AIState is not ActionState.Overheat || (TimerRand < 1 && AITimer < 32))
                drillArmRot = NPC.spriteDirection == 1 ? 0f : (float)Math.PI;

            Vector2 BelowPos = new(attacker.Center.X, (410 + SoullessArea.Offset.Y) * 16);
            Vector2 AbovePos = new(Main.rand.Next((1560 + SoullessArea.Offset.X) * 16, (1645 + SoullessArea.Offset.X) * 16), (356 + SoullessArea.Offset.Y) * 16);
            Vector2 AbovePos2 = new((1604 + SoullessArea.Offset.X) * 16, (372 + SoullessArea.Offset.Y) * 16);
            switch (AIState)
            {
                case ActionState.Start:
                    aniType = 1;
                    if (AITimer == 0)
                    {
                        eyeFlare = true;
                        eyeFlareTimer = 0;

                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Automaton.Name", "Mods.Redemption.TitleCard.Automaton.Modifier", 120, false, Color.DarkGoldenrod, Color.DarkGoldenrod, Color.DarkGoldenrod, Color.DarkGoldenrod, "Soul Extraction", "Yuri O");

                        NPC.velocity.Y -= 12;
                        NPC.velocity.X -= 7;
                        AITimer = 1;
                    }
                    else
                    {
                        AITimer++;
                        if (NPC.velocity.Y >= 0)
                        {
                            NPC.noTileCollide = false;
                            NPC.netUpdate = true;
                            if (BaseAI.HitTileOnSide(NPC, 3))
                            {
                                NPC.dontTakeDamage = false;
                                for (int i = 0; i < 40; i++)
                                    Dust.NewDust(NPC.BottomLeft, Main.rand.Next(NPC.width), 1, DustID.Smoke);
                                AIState = ActionState.Idle;
                                AITimer = 0;
                                NPC.netUpdate = true;
                                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                            }
                        }
                    }
                    break;
                case ActionState.Idle:
                    for (int i = 0; i < cooldowns.Length; i++)
                    {
                        if (cooldowns[i] > 0)
                            cooldowns[i]--;
                    }
                    NPC.LookAtEntity(attacker);
                    NPC.noTileCollide = false;
                    NPC.noGravity = false;
                    NPC.dontTakeDamage = false;
                    aniType = 0;
                    NPC.velocity.X = 0;
                    AIState = (ActionState)Main.rand.Next(2, 7);
                    AITimer = 0;
                    TimerRand = 0;
                    repeat = 0;
                    drillArmRot = 0;
                    drillArmShake = 0;
                    drillArmOverheat = 0;
                    NPC.netUpdate = true;
                    break;
                case ActionState.DrillCharge:
                    #region Drill Charge
                    switch (TimerRand)
                    {
                        case 0:
                            if (cooldowns[0] != 0)
                                AIState = (ActionState)Main.rand.Next(2, 7);
                            else
                            {
                                if (NPC.DistanceSQ(attacker.Center) < 400 * 400)
                                    TimerRand = 1; // Drill
                                else
                                {
                                    if (BaseAI.HitTileOnSide(NPC, 3))
                                        TimerRand = 2; // Jump
                                }
                            }
                            break;
                        case 1:
                            if (repeat == 0)
                            {
                                NPC.velocity.X = 0;
                                NPC.LookAtEntity(attacker);
                                if (NPC.Center.X > attacker.Center.X)
                                    repeat = 1; // Right of attacker
                                else
                                    repeat = 2;
                                SoundEngine.PlaySound(SoundID.Item23, NPC.position);
                            }
                            NPC.noGravity = true;
                            AITimer++;
                            if (TimerRand2 == 0)
                            {
                                if (NPC.Center.Y > (385 + SoullessArea.Offset.Y) * 16 && attacker.Center.Y < (385 + SoullessArea.Offset.Y) * 16)
                                    TimerRand2 = 2;
                                else
                                    TimerRand2 = 1;
                            }
                            if (AITimer < 32)
                            {
                                if (TimerRand2 == 2)
                                    NPC.velocity.Y = -2.5f;
                                aniType = 2;
                            }
                            else
                            {
                                if (AITimer >= 40)
                                {
                                    NPC.velocity.Y = -1;
                                    aniType = 3;
                                    TimerRand = 3;
                                    AITimer = 0;
                                    TimerRand2 = 0;
                                }
                            }
                            break;
                        case 2:
                            Jump(attacker);
                            break;
                        case 3:
                            aniType = 3;
                            NPC.noGravity = true;
                            AITimer++;
                            NPC.velocity.X = repeat == 1 ? -28 : 28;
                            if (AITimer < 5)
                                NPC.velocity.Y = 0;
                            if ((BaseAI.HitTileOnSide(NPC, 0) && repeat == 1) || (BaseAI.HitTileOnSide(NPC, 1) && repeat == 2) || AITimer > 120)
                            {
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.EarthBoom, NPC.position);
                                for (int i = 0; i < 40; i++)
                                {
                                    if (repeat == 1)
                                        Dust.NewDust(NPC.TopLeft, Main.rand.Next(NPC.height), 1, DustType<SlateRubbleDust>());
                                    else
                                        Dust.NewDust(NPC.TopRight, Main.rand.Next(NPC.height), 1, DustType<SlateRubbleDust>());
                                }
                                if (repeat == 1)
                                {
                                    for (int i = 0; i < Main.rand.Next(8, 12); i++)
                                    {
                                        int projType = Main.rand.Next(3) switch
                                        {
                                            1 => ProjectileType<RubbleHazard3>(),
                                            2 => ProjectileType<RubbleHazard4>(),
                                            _ => ProjectileType<RubbleHazard2>(),
                                        };
                                        Shoot(new Vector2(NPC.Center.X - 20, NPC.Center.Y), projType, NPC.damage, new Vector2(Main.rand.Next(3, 17), Main.rand.Next(-14, -2)));
                                    }
                                }
                                else
                                {
                                    for (int i = 0; i < Main.rand.Next(8, 12); i++)
                                    {
                                        int projType = Main.rand.Next(3) switch
                                        {
                                            1 => ProjectileType<RubbleHazard3>(),
                                            2 => ProjectileType<RubbleHazard4>(),
                                            _ => ProjectileType<RubbleHazard2>(),
                                        };
                                        Shoot(new Vector2(NPC.Center.X + 20, NPC.Center.Y), projType, NPC.damage, new Vector2(Main.rand.Next(-17, -3), Main.rand.Next(-14, -2)));
                                    }
                                }
                                NPC.velocity.X = -NPC.velocity.X / 20;
                                TimerRand = 4;
                                AITimer = 0;
                            }
                            else if (AITimer > 300)
                            {
                                TimerRand = 0;
                                AIState = ActionState.Idle;
                            }
                            break;
                        case 4:
                            NPC.noGravity = false;
                            aniType = 0;
                            AITimer++;
                            if (AITimer > 20)
                            {
                                cooldowns[0] = 2;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                TimerRand = 0;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.Erupt:
                    #region Erupt
                    switch (TimerRand)
                    {
                        case 0:
                            if (cooldowns[1] != 0)
                                AIState = (ActionState)Main.rand.Next(2, 7);
                            else
                            {
                                NPC.noGravity = true;
                                aniType = 4;
                                AITimer++;
                                NPC.velocity.X = 0;
                                NPC.velocity.Y -= 0.1f;
                                if (AITimer > 40)
                                {
                                    SoundEngine.PlaySound(SoundID.Item23, NPC.position);
                                    repeat = Main.rand.Next(120, 211);
                                    TimerRand = 1;
                                    AITimer = 0;
                                }
                            }
                            break;
                        case 1:
                            NPC.noTileCollide = true;
                            aniType = 5;
                            AITimer++;
                            if (AITimer > 30)
                                NPC.Move(BelowPos, 15, 12);
                            else
                                NPC.velocity.Y = 15;
                            if (AITimer > repeat)
                            {
                                TimerRand = 2;
                                AITimer = 0;
                            }
                            break;
                        case 2:
                            AITimer++;
                            if (AITimer > 5)
                            {
                                NPC.velocity.Y = -30;
                                if (NPC.Center.X > (1585 + SoullessArea.Offset.X) * 16 && NPC.Center.X < (1623 + SoullessArea.Offset.X) * 16)
                                {
                                    if (NPC.Center.Y < (385 + SoullessArea.Offset.Y) * 16)
                                    {
                                        aniType = 4;
                                        NPC.velocity.Y *= 0.6f;
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                        if (!Main.dedServ)
                                            SoundEngine.PlaySound(CustomSounds.EarthBoom, NPC.position);
                                        for (int i = 0; i < Main.rand.Next(10, 17); i++)
                                        {
                                            int projType = Main.rand.Next(3) switch
                                            {
                                                1 => ProjectileType<RubbleHazard3>(),
                                                2 => ProjectileType<RubbleHazard4>(),
                                                _ => ProjectileType<RubbleHazard2>(),
                                            };
                                            Shoot(new Vector2(NPC.Center.X, NPC.Center.Y + 96), projType, NPC.damage, new Vector2(Main.rand.Next(-7, 7), Main.rand.Next(-16, -2)), 1);
                                        }
                                        TimerRand = 3;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                                else
                                {
                                    if (NPC.Center.Y < (379 + SoullessArea.Offset.Y) * 16)
                                    {
                                        aniType = 4;
                                        NPC.velocity.Y *= 0.6f;
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                        if (!Main.dedServ)
                                            SoundEngine.PlaySound(CustomSounds.EarthBoom, NPC.position);
                                        for (int i = 0; i < Main.rand.Next(10, 17); i++)
                                        {
                                            int projType = Main.rand.Next(3) switch
                                            {
                                                1 => ProjectileType<RubbleHazard3>(),
                                                2 => ProjectileType<RubbleHazard4>(),
                                                _ => ProjectileType<RubbleHazard2>(),
                                            };
                                            Shoot(new Vector2(NPC.Center.X, NPC.Center.Y + 96), projType, NPC.damage, new Vector2(Main.rand.Next(-7, 7), Main.rand.Next(-16, -2)), 1);
                                        }
                                        TimerRand = 3;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            else
                                NPC.velocity *= 0f;
                            break;
                        case 3:
                            NPC.noGravity = false;
                            NPC.noTileCollide = false;
                            if (NPC.velocity.Y > 0)
                            {
                                AITimer = 1;
                                aniType = 1;
                            }
                            if (BaseAI.HitTileOnSide(NPC, 3, false) && AITimer == 1)
                            {
                                for (int i = 0; i < 40; i++)
                                    Dust.NewDust(NPC.BottomLeft, Main.rand.Next(NPC.width), 1, DustID.Smoke);
                                cooldowns[1] = 3;
                                aniType = 0;
                                AIState = ActionState.Idle;
                                TimerRand = 0;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.Rumble:
                    #region Rumble
                    switch (TimerRand)
                    {
                        case 0:
                            if (cooldowns[2] != 0)
                                AIState = (ActionState)Main.rand.Next(2, 7);
                            else
                            {
                                NPC.noGravity = true;
                                aniType = 5;
                                AITimer++;
                                NPC.velocity.X = 0;
                                NPC.velocity.Y -= 2f;
                                if (AITimer > 20)
                                {
                                    PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, -1f * RedeConfigClient.Instance.ShakeIntensity), 30f, 6f, 60, 2400f, "AA");
                                    Main.instance.CameraModifiers.Add(camPunch);

                                    NPC.dontTakeDamage = true;
                                    SoundEngine.PlaySound(SoundID.Item23, NPC.position);
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-1f));

                                    repeat = Main.rand.Next(240, 381);
                                    TimerRand = 1;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 1:
                            NPC.noTileCollide = true;
                            aniType = 5;
                            AITimer++;
                            if (AITimer == 30 && !Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Quake.WithPitchOffset(-1f));
                            if (AITimer == 60 && !Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Quake);
                            if (AITimer > 60)
                            {
                                NPC.Move(AbovePos, 15, 12);
                                player.RedemptionScreen().Rumble(2, 3);
                                if (AITimer % 6 == 0)
                                {
                                    for (int i = 0; i < Main.rand.Next(1, 4); i++)
                                    {
                                        int projType = Main.rand.Next(4) switch
                                        {
                                            1 => ProjectileType<RubbleHazard2>(),
                                            2 => ProjectileType<RubbleHazard3>(),
                                            3 => ProjectileType<RubbleHazard4>(),
                                            _ => ProjectileType<RubbleHazard1>(),
                                        };
                                        Shoot(new Vector2(Main.rand.Next((1560 + SoullessArea.Offset.X) * 16, (1646 + SoullessArea.Offset.X) * 16), (358 + SoullessArea.Offset.Y) * 16), projType, NPC.damage, new Vector2(0, Main.rand.NextFloat(5, 7)), 2);
                                    }
                                }
                            }
                            else
                                NPC.velocity.Y = -10;
                            if (AITimer > repeat)
                            {
                                TimerRand = 2;
                                AITimer = 0;
                            }
                            break;
                        case 2:
                            AITimer++;
                            if (NPC.DistanceSQ(AbovePos2) < 40 * 40 || AITimer > 300)
                            {
                                NPC.dontTakeDamage = false;
                                TimerRand = 3;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.Move(AbovePos2, 18, 12);
                            }
                            break;
                        case 3:
                            NPC.noGravity = false;
                            NPC.noTileCollide = false;
                            aniType = 1;
                            if (BaseAI.HitTileOnSide(NPC, 3, false))
                            {
                                for (int i = 0; i < 40; i++)
                                    Dust.NewDust(NPC.BottomLeft, Main.rand.Next(NPC.width), 1, DustID.Smoke);
                                cooldowns[2] = 10;
                                aniType = 0;
                                AIState = ActionState.Idle;
                                TimerRand = 0;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.EyeZap:
                    #region Eye Zap
                    switch (TimerRand)
                    {
                        case 0:
                            AITimer++;
                            NPC.LookAtEntity(attacker);
                            if (AITimer == 5)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.NebSound2 with { Volume = .9f }, NPC.position);
                                repeat = Main.rand.Next(50, 66);
                                eyeGlow = repeat / 60f;
                            }
                            if (Main.getGoodWorld && AITimer == 40 && Main.rand.NextBool(3))
                            {
                                Shoot(new Vector2(NPC.Center.X + (6 * NPC.spriteDirection), NPC.Center.Y - 20), ProjectileType<GoldOrb_Proj>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(6, (attacker.Center - NPC.Center).ToRotation()), CustomSounds.Zap2);
                            }
                            if (AITimer > 40 && AITimer % 4 == 0)
                            {
                                eyeFlare = true;
                                eyeFlareTimer = 0;
                                Shoot(new Vector2(NPC.Center.X + (6 * NPC.spriteDirection), NPC.Center.Y - 20), ProjectileType<GoldZap_Proj>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(16, (attacker.Center - NPC.Center).ToRotation()), CustomSounds.Laser2);
                            }
                            if (repeat != 0 && AITimer > repeat)
                            {
                                AITimer = 0;
                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            repeat = 0;
                            AIState = ActionState.Idle;
                            TimerRand = 0;
                            AITimer = 0;
                            NPC.netUpdate = true;
                            break;
                    }
                    #endregion
                    break;
                case ActionState.Overheat:
                    #region Overheat
                    switch (TimerRand)
                    {
                        case 0:
                            if (cooldowns[3] != 0 || NPC.life > (int)(NPC.lifeMax * .55f))
                                AIState = (ActionState)Main.rand.Next(2, 7);
                            else
                            {
                                if (NPC.DistanceSQ(attacker.Center) < 700 * 700)
                                    TimerRand = 1; // Drill
                                else
                                {
                                    if (BaseAI.HitTileOnSide(NPC, 3))
                                        TimerRand = 2; // Jump
                                }
                            }
                            break;
                        case 1:
                            if (repeat == 0)
                            {
                                NPC.velocity.X = 0;
                                NPC.LookAtEntity(attacker);
                                if (NPC.Center.X > attacker.Center.X)
                                    repeat = 1; // Right of attacker
                                else
                                    repeat = 2;
                                SoundEngine.PlaySound(SoundID.Item23, NPC.position);
                            }
                            AITimer++;
                            if (AITimer < 32)
                                aniType = 2;
                            else
                            {
                                if (AITimer % (30 - (int)(AITimer / 4)) == 0)
                                    SoundEngine.PlaySound(SoundID.Item22 with { Pitch = .4f }, NPC.position);

                                if (AITimer >= 60)
                                {
                                    int d1 = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0, 0);
                                    Main.dust[d1].velocity = (drillArmRot - armRotOff).ToRotationVector2() * 3;
                                    Main.dust[d1].noGravity = true;
                                }

                                NPC.LookAtEntity(attacker);
                                drillArmShake += .05f;
                                drillArmOverheat += .002f;
                                drillArmShake = MathHelper.Min(drillArmShake, 20);
                                drillArmOverheat = MathHelper.Min(drillArmOverheat, 1);
                                drillArmRot.SlowRotation(NPC.DirectionTo(attacker.Center).ToRotation() + armRotOff, flip ? (float)Math.PI : (float)Math.PI / 80f);
                            }
                            if (AITimer == 116)
                            {
                                overheatGlow = 2;
                                SoundEngine.PlaySound(SoundID.Item104 with { Pitch = -.2f }, NPC.position);
                            }
                            if (AITimer >= 180)
                            {
                                TimerRand = 3;
                                AITimer = 0;
                                TimerRand2 = 0;
                            }
                            break;
                        case 2:
                            Jump(attacker);
                            break;
                        case 3:
                            drillArmRot -= 0.02f * NPC.spriteDirection;
                            if (AITimer++ % 8 == 0)
                            {
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
                                SoundEngine.PlaySound(SoundID.DD2_PhantomPhoenixShot, NPC.position);
                                SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode, NPC.position);
                                for (int i = 0; i < 15; i++)
                                {
                                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Wraith, 0, 0, Scale: 3);
                                    Main.dust[d].velocity = (drillArmRot - armRotOff).ToRotationVector2() * 9;
                                    Main.dust[d].noGravity = true;

                                    d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, 0, 0, Scale: 3);
                                    Main.dust[d].velocity = (drillArmRot - armRotOff).ToRotationVector2() * 12;
                                    Main.dust[d].noGravity = true;

                                    RedeParticleManager.CreateEmberBurstParticle(NPC.position + RedeHelper.RandAreaInEntity(NPC), (drillArmRot - armRotOff).ToRotationVector2() * 12, .6f, Main.rand.Next(90, 121));
                                }

                                NPC.velocity.X += -4 * NPC.spriteDirection;
                                int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + RedeHelper.PolarVector(30, drillArmRot - armRotOff), RedeHelper.PolarVector(30, drillArmRot - armRotOff), ProjectileType<Hacksaw_Heat_Proj>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, ai2: NPC.whoAmI);
                                Main.projectile[p].hostile = true;
                                Main.projectile[p].friendly = true;
                                Main.projectile[p].Redemption().friendlyHostile = true;
                                Main.projectile[p].netUpdate = true;
                            }
                            NPC.velocity.X *= .8f;
                            if (AITimer >= 40)
                            {
                                drillArmRot = 0;
                                drillArmShake = 0;
                                drillArmOverheat = 0;
                                aniType = 0;
                                cooldowns[3] = 4;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                TimerRand = 0;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.Death:
                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                    switch (TimerRand)
                    {
                        case 0:
                            Vector2 pos = new((1604 + SoullessArea.Offset.X) * 16, (384 + SoullessArea.Offset.Y) * 16);
                            if (NPC.Sight(player, 1200, false, true, true) || NPC.DistanceSQ(pos) < 40 * 40)
                            {
                                if (NPC.velocity.Y != 0)
                                    aniType = 1;
                                NPC.noGravity = false;
                                NPC.noTileCollide = false;
                                TimerRand = 1;
                                NPC.velocity.Y *= .5f;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                aniType = 5;
                                NPC.noGravity = true;
                                NPC.noTileCollide = true;
                                NPC.Move(pos, 18, 12);
                            }
                            break;
                        case 1:
                            NPC.noGravity = false;
                            NPC.noTileCollide = false;
                            if (BaseAI.HitTileOnSide(NPC, 3, false))
                            {
                                NPC.velocity.X = 0;
                                if (aniType == 1)
                                {
                                    for (int i = 0; i < 40; i++)
                                        Dust.NewDust(NPC.BottomLeft, Main.rand.Next(NPC.width), 1, DustID.Smoke);
                                }
                                aniType = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 1200, 2400, 1200);
                            NPC.LookAtEntity(player);
                            NPC.velocity.X = 0;
                            if (AITimer++ == 120)
                            {
                                eyeFlare = true;
                                eyeFlareTimer = 0;
                                aniType = 2;
                                SoundEngine.PlaySound(SoundID.Item23, NPC.position);
                            }
                            if (AITimer >= 180)
                            {
                                SoundEngine.PlaySound(CustomSounds.MetalExplosion with { Volume = 2f }, NPC.position);
                                RedeDraw.SpawnExplosion(NPC.Center, Color.Orange, shakeAmount: 50);
                                if (Main.netMode != NetmodeID.Server)
                                {
                                    for (int g = 0; g < 40; g++)
                                    {
                                        int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, default, Main.rand.Next(61, 64));
                                        Main.gore[goreIndex].scale = 1.5f;
                                        Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                                    }
                                    for (int g = 0; g < 30; g++)
                                    {
                                        int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, default, Main.rand.Next(61, 64));
                                        Main.gore[goreIndex].scale = 1.5f;
                                        Main.gore[goreIndex].velocity.X *= .1f;
                                        Main.gore[goreIndex].velocity.Y -= 3;
                                        Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                                    }
                                }

                                NPC.dontTakeDamage = false;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    NPC.StrikeInstantKill();
                            }
                            break;
                    }
                    break;
            }
            if (aniType == 5)
            {
                int minTilePosX = (int)(NPC.position.X / 16f) - 1;
                int maxTilePosX = (int)((NPC.position.X + NPC.width) / 16f) + 2;
                int minTilePosY = (int)(NPC.position.Y / 16f) - 1;
                int maxTilePosY = (int)((NPC.position.Y + NPC.height) / 16f) + 2;
                if (minTilePosX < 0)
                    minTilePosX = 0;
                if (maxTilePosX > Main.maxTilesX)
                    maxTilePosX = Main.maxTilesX;
                if (minTilePosY < 0)
                    minTilePosY = 0;
                if (maxTilePosY > Main.maxTilesY)
                    maxTilePosY = Main.maxTilesY;

                for (int i = minTilePosX; i < maxTilePosX; ++i)
                {
                    for (int j = minTilePosY; j < maxTilePosY; ++j)
                    {
                        if (Framing.GetTileSafely(i, j) != null && (Framing.GetTileSafely(i, j).HasUnactuatedTile && (Main.tileSolid[Framing.GetTileSafely(i, j).TileType] || Main.tileSolidTop[Framing.GetTileSafely(i, j).TileType] && Framing.GetTileSafely(i, j).TileFrameY == 0) || Framing.GetTileSafely(i, j).LiquidAmount > 64))
                        {
                            Vector2 vector2;
                            vector2.X = i * 16;
                            vector2.Y = j * 16;
                            if (NPC.position.X + NPC.width > vector2.X && NPC.position.X < vector2.X + 16f && NPC.position.Y + NPC.height > (double)vector2.Y && NPC.position.Y < vector2.Y + 16f)
                            {
                                if (Main.rand.NextBool(50) && Main.tile[i, j].HasUnactuatedTile)
                                    WorldGen.KillTile(i, j, true, true, false);
                            }
                        }
                    }
                }
            }
            eyeGlow -= .03f;
            eyeGlow = MathHelper.Max(eyeGlow, 0);

            overheatGlow -= .03f;
            overheatGlow = MathHelper.Max(overheatGlow, 0);

            if (eyeFlare)
            {
                if (++eyeFlareTimer > 60)
                {
                    eyeFlare = false;
                    eyeFlareTimer = 0;
                }
            }
        }
        public override bool CheckDead()
        {
            if (AIState is ActionState.Death && AITimer > 0)
                return true;
            else
            {
                NPC.dontTakeDamage = true;
                NPC.life = 1;
                AITimer = 0;
                TimerRand = 0;
                TimerRand2 = 0;
                AIState = ActionState.Death;

                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                return false;
            }
        }
        public void Jump(Entity attacker)
        {
            aniType = 1;
            if (repeat == 0)
            {
                NPC.LookAtEntity(attacker);
                if (NPC.Center.X > attacker.Center.X)
                    repeat = 1; // Right of attacker
                else
                    repeat = 2;
                NPC.velocity.Y -= Main.rand.Next(8, 12);
            }
            else if (repeat == 1)
                NPC.velocity.X = -6;
            else
                NPC.velocity.X = 6;
            if (NPC.velocity.Y >= 0)
            {
                NPC.netUpdate = true;
                if (BaseAI.HitTileOnSide(NPC, 3))
                {
                    NPC.velocity.X = 0;
                    for (int i = 0; i < 40; i++)
                        Dust.NewDust(NPC.BottomLeft, Main.rand.Next(NPC.width), 1, DustID.Smoke);
                    repeat = 0;
                    if (NPC.DistanceSQ(attacker.Center) < 400 * 400 || TimerRand2 == 1)
                    {
                        TimerRand = 1;
                        TimerRand2 = 0;
                    }
                    else
                    {
                        TimerRand = 2;
                        TimerRand2 = 1;
                    }
                    AITimer = 0;
                    aniType = 0;
                    NPC.netUpdate = true;
                }
            }
        }
        public override void FindFrame(int frameHeight)
        {
            switch (aniType)
            {
                case 0: // Idle
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 6)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 6 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 1: // Jump
                    NPC.rotation = 0;
                    NPC.frameCounter = 0;
                    NPC.frame.Y = 6 * frameHeight;
                    break;
                case 2: // Prepare Drill
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 7 * frameHeight)
                        NPC.frame.Y = 7 * frameHeight;
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 10 * frameHeight)
                            NPC.frame.Y = 9 * frameHeight;
                    }
                    break;
                case 3: // Drill Charge
                    if (NPC.soundDelay == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item22, NPC.position);
                        NPC.soundDelay = 10;
                    }
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 10 * frameHeight)
                        NPC.frame.Y = 10 * frameHeight;
                    if (++NPC.frameCounter >= 6)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 13 * frameHeight)
                            NPC.frame.Y = 10 * frameHeight;
                    }
                    break;
                case 4: // Prepare Drilling Downwards
                    NPC.rotation = 0;
                    NPC.frameCounter = 0;
                    NPC.frame.Y = 13 * frameHeight;
                    break;
                case 5: // Drilling
                    if (NPC.soundDelay == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item22, NPC.position);
                        NPC.soundDelay = 10;
                    }
                    NPC.rotation = NPC.velocity.ToRotation() - 1.57f;
                    if (NPC.frame.Y < 14 * frameHeight)
                        NPC.frame.Y = 14 * frameHeight;
                    if (++NPC.frameCounter >= 6)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 17 * frameHeight)
                            NPC.frame.Y = 14 * frameHeight;
                    }
                    break;
            }
        }
        private float drillArmRot;
        private float drillArmShake;
        private float drillArmOverheat;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.frame.Y != 9 * 108)
                return true;

            Texture2D drillArm = Request<Texture2D>(Texture + "_DrillArm").Value;
            Texture2D flare = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
            Vector2 origin = new(drillArm.Width / 2 - (36 * NPC.spriteDirection), drillArm.Height / 2 + 10);
            Vector2 origin2 = new(flare.Width / 2, flare.Height / 2);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(drillArm, NPC.Center + new Vector2(2 * NPC.spriteDirection, -15) + RedeHelper.Spread(drillArmShake) - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + drillArmRot + (NPC.spriteDirection == -1 ? (float)Math.PI : 0), origin, NPC.scale, effects, 0);
            spriteBatch.Draw(flare, NPC.Center - new Vector2(0, 12) + RedeHelper.PolarVector(56, drillArmRot - (.4f * NPC.spriteDirection)) - screenPos, null, NPC.GetAlpha(Color.OrangeRed with { A = 0 }) * drillArmOverheat * 10, 0, origin2, NPC.scale * .5f, effects, 0);
            for (int i = 0; i < 10; i++)
                spriteBatch.Draw(drillArm, NPC.Center + new Vector2(2 * NPC.spriteDirection, -15) + RedeHelper.Spread(drillArmShake) - screenPos, null, NPC.ColorTintedAndOpacity(Color.Orange with { A = 0 }) * drillArmOverheat, NPC.rotation + drillArmRot + (NPC.spriteDirection == -1 ? (float)Math.PI : 0), origin, NPC.scale, effects, 0);
            return true;
        }
        private float eyeGlow;
        private float overheatGlow;
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (eyeFlare)
            {
                Vector2 position = NPC.Center - screenPos + new Vector2(NPC.spriteDirection == 1 ? 7 : -7, -16);
                RedeDraw.DrawEyeFlare(spriteBatch, ref eyeFlareTimer, position, Color.Gold, NPC.rotation, tex: Request<Texture2D>("Redemption/Textures/YellowTinyFlare").Value);
            }
            if (eyeGlow > 0)
            {
                Asset<Texture2D> glow = CommonTextures.WhiteGlow;
                Vector2 position = NPC.Center - screenPos + new Vector2(NPC.spriteDirection == 1 ? 7 : -7, -16);
                spriteBatch.Draw(glow.Value, position, null, Color.Gold with { A = 0 } * (1 - eyeGlow), 0, glow.Size() / 2, NPC.scale * eyeGlow, 0, 0);
            }
            if (overheatGlow > 0)
            {
                Vector2 pos = NPC.Center + new Vector2(2 * NPC.spriteDirection, -15) + RedeHelper.PolarVector(56, drillArmRot - (.4f * NPC.spriteDirection));
                Asset<Texture2D> glow = CommonTextures.WhiteGlow;
                spriteBatch.Draw(glow.Value, pos - screenPos, null, Color.OrangeRed.WithAlpha(0) * (2 - overheatGlow) * .5f, 0, glow.Size() / 2, NPC.scale * overheatGlow, 0, 0);
                spriteBatch.Draw(glow.Value, pos - screenPos, null, Color.Orange.WithAlpha(0) * (2 - overheatGlow) * .5f, 0, glow.Size() / 2, NPC.scale * 1.5f * overheatGlow, 0, 0);
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => (AIState > ActionState.Idle && aniType == 3) || (AIState is ActionState.Erupt && TimerRand >= 2);
        public override bool CanHitNPC(NPC target) => target.friendly && ((AIState > ActionState.Idle && aniType == 3) || (AIState is ActionState.Erupt && TimerRand >= 2));
    }
    public class AncientAutomaton_Start : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Kingdom/AncientAutomaton/AncientAutomaton";
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ancient Automaton");
            Main.npcFrameCount[NPC.type] = 17;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 310000;
            NPC.damage = 170;
            NPC.defense = 120;
            NPC.knockBackResist = 0f;
            NPC.width = 114;
            NPC.height = 70;
            NPC.lavaImmune = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.behindTiles = true;
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override bool CheckActive()
        {
            return !Main.LocalPlayer.InModBiome<RuinedKingdomBiome>();
        }
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();
            NPC.LookAtEntity(player);
            if (NPC.DistanceSQ(player.Center) < 250 * 250)
            {
                NPC.Transform(NPCType<AncientAutomaton>());
                NPC.netUpdate = true;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.rotation = 0;
            if (++NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 6 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
}