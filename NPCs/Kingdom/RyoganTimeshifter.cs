using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.Particles;
using Redemption.Projectiles.Hostile;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class RyoganTimeshifter : ModRedeNPC
    {
        private static Asset<Texture2D> armsAni;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            armsAni = Request<Texture2D>(Texture + "_Arms");
        }
        public override void Unload()
        {
            armsAni = null;
        }

        public enum ActionState
        {
            Event = -1,
            Idle,
            Wander,
            Alert,
            Shoot,
            Reverse,
            Defeat,
            Following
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
            Main.npcFrameCount[NPC.type] = 5;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 10),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 84;
            NPC.height = 60;
            NPC.damage = 70;
            NPC.friendly = false;
            NPC.defense = 50;
            NPC.lifeMax = 52000;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath52;
            NPC.value = Item.buyPrice(0, 2);
            NPC.knockBackResist = 0.1f;
            NPC.aiStyle = -1;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 1200;
            NPC.Redemption().EvEDamageScale = 10;

            if (KingdomArea.timeBroken)
            {
                NPC.friendly = true;
                NPC.dontTakeDamage = true;
            }

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= 2f;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice;
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 15; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>());

                /*for (int i = 0; i < 4; i++)
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/RyoganTimeshifterGore" + (i + 1)).Type, 1);
                for (int i = 0; i < 8; i++)
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/RyoganTimeshifterGore5").Type, 1);*/
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Sandnado);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableKnockback();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(origin);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            origin = reader.ReadVector2();
        }
        public override bool CheckActive() => false;

        private int runCooldown;
        private Vector2 origin;
        private bool originSet;
        public override void AI()
        {
            if (!originSet)
            {
                origin = NPC.Center;
                originSet = true;
                NPC.netUpdate = true;
            }
            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            switch (AIState)
            {
                case ActionState.Event:
                    switch (TimerRand)
                    {
                        default:
                            SwapAnimation(IDLE);
                            if (!NPC.AnyNPCs(NPCType<TimeBubble>()))
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<TimeBubble>(), NPC.whoAmI);
                            else
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y = 4;
                            }

                            NPC.dontTakeDamage = true;
                            break;
                        case 1:
                            if (spinny)
                            {
                                NPC.velocity = NPC.velocity.RotatedBy(.1f);
                            }
                            else
                                NPC.velocity *= .96f;

                            if (AITimer++ == 5)
                            {
                                SwapAnimation(IDLE);

                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.0");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.1");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.2");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.3");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.4");
                                string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.5");
                                string s7 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.6");
                                string s8 = "";
                                string s9 = "";
                                string s10 = "";

                                if (player.RedemptionPlayerBuff().ChickenForm)
                                {
                                    s6 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.5Chicken");
                                    s7 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.6Chicken");
                                    s8 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.7Chicken");
                                    s9 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.8Chicken");
                                    s10 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.9Chicken");
                                }

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble));
                                if (player.RedemptionPlayerBuff().ChickenForm)
                                {
                                    chain.Add(new(NPC, s7, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s8, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s9, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s10, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble, endID: 2));
                                }
                                else
                                    chain.Add(new(NPC, s7, Color.White, Color.Gray, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 5)
                            {
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                            }
                            if (AITimer >= 5000)
                            {
                                SwapAnimation(IDLE);
                                TimerRand = Main.rand.Next(180, 300);
                                NPC.dontTakeDamage = false;
                                NPC.target = player.whoAmI;
                                AITimer = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    if (KingdomArea.timeBroken)
                    {
                        NPC.friendly = true;
                        NPC.dontTakeDamage = true;
                    }

                    NPC.velocity *= 0.9f;
                    clockOpacity -= .05f;
                    if (AITimer++ >= TimerRand)
                    {
                        bool foundPos = false;
                        int attempts = 0;
                        while (!foundPos && attempts++ < 100)
                        {
                            moveTo = origin + RedeHelper.PolarVector(Main.rand.Next(60, 300), RedeHelper.RandomRotation());
                            if (!Collision.SolidCollision(moveTo - new Vector2(16), 32, 32))
                                foundPos = true;
                        }
                        AITimer = 0;
                        TimerRand = Main.rand.Next(180, 300);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }
                    SightCheck();
                    break;

                case ActionState.Wander:
                    if (KingdomArea.timeBroken)
                    {
                        NPC.friendly = true;
                        NPC.dontTakeDamage = true;
                    }

                    if (AITimer++ >= TimerRand || NPC.DistanceSQ(moveTo) < 20 * 20)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(180, 300);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }
                    clockOpacity -= .05f;
                    NPC.LookByVelocity();

                    NPC.Move(moveTo, 3, 10);
                    SightCheck();
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 600) || (NPC.friendly && NPC.HasPlayerTarget))
                    {
                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    clockOpacity -= .05f;
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    AITimer++;
                    if (AITimer >= 360)
                    {
                        moveTo = NPC.Center;

                        AIState = ActionState.Shoot;
                        if (Main.rand.NextBool() && NPC.HasPlayerTarget)
                            AIState = ActionState.Reverse;

                        AITimer = 0;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.position.Y += (float)Math.Sin(AITimer / 40) * 4;
                    NPC.position.X += (float)Math.Sin(AITimer / 80) * 12;

                    NPC.Move(attacker.Center + new Vector2(0, -200), NPC.DistanceSQ(attacker.Center) > 800 * 800 ? 14 : 10, 30);
                    break;
                case ActionState.Shoot:
                    if (NPC.ThreatenedCheck(ref runCooldown, 600))
                    {
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);
                    clockOpacity += .01f;

                    switch (TimerRand)
                    {
                        default:
                            moveTo = NPC.Center;
                            NPC.velocity *= .9f;
                            if (NPC.velocity.Length() < 1)
                            {
                                SwapAnimation(FRONT);
                                if (NPC.life <= NPC.lifeMax / 2)
                                    NPC.velocity.X = 8;
                                else
                                    NPC.velocity.X = 4;
                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            for (int p = 0; p < Main.maxProjectiles; p++)
                            {
                                Projectile proj = Main.projectile[p];
                                if (!proj.active || !proj.friendly || proj.hostile || proj.type == Type || proj.Redemption().TechnicallyMelee)
                                    continue;

                                if (MiscHelper.CheckCircularCollision(moveTo, 185, proj.Hitbox))
                                {
                                    if (!proj.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune && proj.Distance(moveTo) < 800)
                                    {
                                        if (proj.GetGlobalProjectile<TimeStopProjectile>().TimeFrozen <= 0)
                                            SoundEngine.PlaySound(CustomSounds.TemporalGears, proj.position);
                                        proj.GetGlobalProjectile<TimeStopProjectile>().TimeFrozen = 60;
                                    }
                                }
                            }
                            if (NPC.life <= NPC.lifeMax / 2)
                                NPC.velocity = NPC.velocity.RotatedBy(.2f);
                            else
                                NPC.velocity = NPC.velocity.RotatedBy(.1f);

                            int firerate = 30;
                            if (NPC.life <= NPC.lifeMax / 2)
                                firerate = 15;
                            if (AITimer++ >= 10 && AITimer % firerate == 0)
                            {
                                Shoot(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(80, 140), RedeHelper.RandomRotation()), ProjectileType<SilverwoodHourglass_Proj>(), NPC.damage, Vector2.Zero, SoundID.AbigailUpgrade);
                            }
                            if (AITimer >= 120)
                            {
                                SwapAnimation(IDLE);
                                AIState = ActionState.Alert;
                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Reverse:
                    if (NPC.ThreatenedCheck(ref runCooldown, 600))
                    {
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);
                    clockOpacity += .01f;

                    switch (TimerRand)
                    {
                        default:
                            moveTo = NPC.Center;
                            NPC.velocity *= .9f;
                            if (NPC.velocity.Length() < 1)
                            {
                                SwapAnimation(RAISED);
                                NPC.velocity *= 0;
                                TimerRand = 1;
                            }
                            break;
                        case 1:
                            for (int p = 0; p < Main.maxProjectiles; p++)
                            {
                                Projectile proj = Main.projectile[p];
                                if (!proj.active || !proj.friendly || proj.hostile || proj.type == Type || proj.Redemption().TechnicallyMelee)
                                    continue;

                                if (MiscHelper.CheckCircularCollision(moveTo, 185, proj.Hitbox))
                                {
                                    if (!proj.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune && proj.Distance(moveTo) < 800)
                                    {
                                        if (proj.GetGlobalProjectile<TimeStopProjectile>().TimeFrozen <= 0)
                                            SoundEngine.PlaySound(CustomSounds.TemporalGears, proj.position);
                                        proj.GetGlobalProjectile<TimeStopProjectile>().TimeFrozen = 60;
                                    }
                                }
                            }
                            if (AITimer++ == 80)
                            {
                                SoundEngine.PlaySound(SoundID.AbigailSummon with { Pitch = -.3f }, NPC.position);
                                player.GetModPlayer<TimeReversePlayer>().StartReverse(400);
                                player.AddBuff(BuffType<TimeReverseDebuff>(), 800);
                            }
                            int firerate = 60;
                            if (NPC.life <= NPC.lifeMax / 2)
                                firerate = 30;
                            if (AITimer >= 60 && AITimer % firerate == 0 && AITimer < 240)
                            {
                                NPC.Shoot(player.Center + RedeHelper.PolarVector(Main.rand.Next(80, 140), RedeHelper.RandomRotation()), ProjectileType<TimeCrosshair_Proj>(), NPC.damage, Vector2.Zero, NPC.whoAmI);
                            }
                            if (AITimer >= 480)
                            {
                                SwapAnimation(IDLE);
                                AIState = ActionState.Alert;
                                AITimer = 0;
                                TimerRand = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Defeat:
                    clockOpacity -= .05f;
                    switch (TimerRand)
                    {
                        default:
                            NPC.LookAtEntity(player);

                            SoundEngine.PlaySound(CustomSounds.TemporalGears, player.position);
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ProjectileType<TimeBubble_Proj>(), 0, 0, player.whoAmI);

                            player.ClearBuff(BuffType<TimeReverseDebuff>());

                            player.AddBuff(BuffType<TimeFrozenDebuff>(), 300);
                            player.immune = true;
                            player.immuneTime = 300;
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer < 180 && NPC.DistanceSQ(attacker.Center) < 150 * 150)
                                NPC.Move(attacker.Center, 6, 30, false, true);
                            else if (NPC.DistanceSQ(attacker.Center) >= 200 * 200)
                                NPC.Move(attacker.Center, 10, 30);
                            else
                                NPC.velocity *= 0.96f;

                            player.AddBuff(BuffType<TimeFrozenDebuff>(), 20);

                            if (AITimer++ == 5)
                            {
                                SwapAnimation(IDLE);

                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Defeat0");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Defeat1");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Defeat2");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Defeat3");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Defeat4");
                                string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Defeat5");

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.Gray, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 5)
                            {
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                            }
                            if (AITimer >= 5000)
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    KingdomArea.timeshifterFriendly = true;
                                    if (Main.netMode != NetmodeID.SinglePlayer)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                player.ClearBuff(BuffType<TimeFrozenDebuff>());
                                foreach (Projectile bubble in Main.ActiveProjectiles)
                                {
                                    if (bubble.type != ProjectileType<TimeBubble_Proj>())
                                        continue;

                                    bubble.timeLeft = 60;
                                }

                                Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
                                NPC.NPCLoot();

                                SwapAnimation(IDLE);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Following;
                                NPC.life = NPC.lifeMax;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Following:
                    NPC.LookAtEntity(player);
                    NPC.friendly = true;
                    NPC.dontTakeDamage = true;

                    Vector2 barrierPos = (new Point(474, 240) + SoullessArea.Offset).ToWorldCoordinates();

                    switch (TimerRand)
                    {
                        default:
                            if (KingdomArea.PlayerInKeep(player) && player.Center.Y < (300 + SoullessArea.Offset.Y) * 16)
                            {
                                if (NPC.DistanceSQ(attacker.Center) < 100 * 100)
                                    NPC.Move(attacker.Center, 6, 50, false, true);
                                else if (NPC.DistanceSQ(attacker.Center) >= 300 * 300)
                                    NPC.Move(attacker.Center, 10, 50);
                                else
                                    NPC.velocity *= 0.96f;
                            }
                            else
                                NPC.velocity *= 0.92f;

                            if (player.DistanceSQ(barrierPos) < 200 * 200)
                            {
                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            if (NPC.DistanceSQ(barrierPos) < 100 * 100)
                                NPC.Move(attacker.Center, 6, 50, false, true);
                            else if (NPC.DistanceSQ(barrierPos) >= 300 * 300)
                                NPC.Move(attacker.Center, 10, 50);
                            else
                                NPC.velocity *= 0.96f;

                            if (AITimer++ == 5)
                            {
                                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Barrier0");
                                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Barrier1");
                                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Barrier2");
                                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Barrier3");
                                string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Barrier4");
                                string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.Timeshifter.Barrier5");

                                DialogueChain chain = new();
                                chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s2, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s3, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s4, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s5, Color.White, Color.Gray, voice, .04f, 2f, 0, false, bubble: Bubble))
                                     .Add(new(NPC, s6, Color.White, Color.Gray, voice, .04f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer >= 5)
                            {
                                NPC.direction = 1;
                                NPC.spriteDirection = NPC.direction;

                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                            }
                            if (AITimer >= 5000)
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    KingdomArea.timeBroken = true;
                                    if (Main.netMode != NetmodeID.SinglePlayer)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                SwapAnimation(IDLE);
                                TimerRand = 2;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            Vector2 pos = new((SoullessArea.Offset.X + 301) * 16, (SoullessArea.Offset.Y + 148) * 16 + 16);
                            if (NPC.DistanceSQ(pos) > 40 * 40)
                            {
                                NPC.Move(pos, 20, 50);
                            }
                            else
                            {
                                NPC.active = false;
                            }
                            break;
                    }
                    break;
            }
            clockOpacity = MathHelper.Clamp(clockOpacity, 0, 1);
            handRot = MathHelper.Lerp(0, MathHelper.PiOver2, TimerRand2++ / 1800);
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter % 5 == 0)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y > 3)
                    NPC.frame.Y = 0;
            }
            if (AIState is ActionState.Event)
            {
                if (bubbleCounter++ >= 3)
                {
                    bubbleCounter = 0;
                    bubbleFrameX++;
                    if (bubbleFrameX > (bubbleFrameY is 4 ? 1 : 4))
                    {
                        bubbleFrameX = 0;
                        if (bubbleFrameY >= 4)
                            bubbleFrameY = 0;
                        else
                            bubbleFrameY++;

                        if (bubbleFrameY2 >= 4)
                            bubbleFrameY2 = 0;
                        else
                            bubbleFrameY2++;

                        if (bubbleFrameY3 >= 4)
                            bubbleFrameY3 = 0;
                        else
                            bubbleFrameY3++;
                    }
                }

            }
            NPC.rotation = NPC.velocity.X * 0.05f;
        }
        bool spinny;
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            Player player = GetAnyPlayerTarget();
            switch (signature)
            {
                case "a":
                    NPC.LookAtEntity(player);
                    NPC.velocity = NPC.DirectionTo(player.Center) * 5;
                    SwapAnimation(RAISED);
                    EmoteBubble.NewBubble(87, new WorldUIAnchor(NPC), 120);
                    break;
                case "b":
                    SwapAnimation(IDLE);
                    EmoteBubble.NewBubble(16, new WorldUIAnchor(NPC), 120);
                    break;
                case "c":
                    if (!spinny)
                        NPC.velocity.X = 4;
                    spinny = !spinny;
                    break;
                case "d":
                    NPC.velocity = NPC.DirectionFrom(player.Center) * 5;
                    NPC.LookByVelocity();
                    break;
                case "e":
                    NPC.velocity = NPC.DirectionFrom(player.Center) * 5;
                    SwapAnimation(FRONT);
                    NPC.LookAtEntity(player);
                    EmoteBubble.NewBubble(EmoteID.CritterSkeleton, new WorldUIAnchor(NPC), 120);
                    break;
                case "f":
                    SwapAnimation(IDLE);
                    break;
                case "g":
                    EmoteBubble.NewBubble(EmoteID.DebuffSilence, new WorldUIAnchor(NPC), 120);
                    break;
                case "h":
                    NPC.LookAtEntity(player);
                    NPC.velocity = NPC.DirectionTo(player.Center) * 5;
                    break;
                case "i":
                    EmoteBubble.NewBubble(EmoteID.EmoteConfused, new WorldUIAnchor(NPC), 120);
                    break;
                case "j":
                    NPC.velocity = NPC.DirectionFrom(player.Center) * 5;
                    SwapAnimation(FRONT);
                    NPC.LookAtEntity(player);
                    EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 120);
                    break;
                case "k":
                    SwapAnimation(RAISED);
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 4999;
            if (ID == 2)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    KingdomArea.timeshifterFriendly = true;
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendData(MessageID.WorldData);
                }

                Main.BestiaryTracker.Chats.SetWasChatWithDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
                NPC.NPCLoot();

                SwapAnimation(IDLE);
                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.Following;
                NPC.life = NPC.lifeMax;
                NPC.netUpdate = true;
            }
        }

        public override bool CheckDead()
        {
            if (AIState is ActionState.Defeat)
            {
                NPC.life = 1;
                return false;
            }
            else
            {
                NPC.dontTakeDamage = true;
                NPC.life = 1;
                AITimer = 0;
                TimerRand = 0;
                TimerRand2 = 0;
                AIState = ActionState.Defeat;
                NPC.netUpdate = true;
                return false;
            }
        }

        int aniType;
        const short IDLE = 0, FRONT = 1, RAISED = 2;
        private void SwapAnimation(int type = 0)
        {
            aniType = type;
        }
        static readonly float c = 1f / 255f;
        Color innerColor = new(241 * c * 0.5f, 215 * c * 0.5f, 108 * c * 0.5f, 0.5f);
        Color borderColor = new(201 * c, 96 * c, 28 * c, 1f);
        int bubbleFrameX;
        int bubbleFrameY;
        int bubbleFrameY2 = 2;
        int bubbleFrameY3 = 4;
        int bubbleCounter;
        float clockOpacity;
        float handRot;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (clockOpacity > 0)
            {
                Texture2D magicRing = Request<Texture2D>("Redemption/Textures/magic_02").Value;
                Texture2D handMinute = Request<Texture2D>("Redemption/Textures/magic_hand2").Value;
                Texture2D handHour = Request<Texture2D>("Redemption/Textures/magic_hand1").Value;
                spriteBatch.Draw(magicRing, moveTo - screenPos, null, new Color(241, 215, 108, 0) * clockOpacity, 0, magicRing.Size() / 2, NPC.scale, 0, 0);
                spriteBatch.Draw(handMinute, moveTo - screenPos, null, new Color(241, 215, 108, 0) * clockOpacity, handRot * 12, handMinute.Size() / 2, NPC.scale, 0, 0);
                spriteBatch.Draw(handHour, moveTo - screenPos, null, new Color(241, 215, 108, 0) * clockOpacity, handRot, handHour.Size() / 2, NPC.scale, 0, 0);
            }

            Texture2D orb = Request<Texture2D>(Texture + "_Orb").Value;

            spriteBatch.Draw(orb, NPC.Center - new Vector2(-3 * NPC.spriteDirection, 43) - screenPos, null, NPC.GetAlpha(Color.White.WithAlpha(0f)), NPC.rotation, orb.Size() / 2, NPC.scale, 0, 0);
            if (AIState is not ActionState.Event || TimerRand is not 0)
            {
                Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
                spriteBatch.Draw(flare, NPC.Center - new Vector2(-3 * NPC.spriteDirection, 43) - screenPos, null, NPC.GetAlpha(Color.White.WithAlpha(0f)) * Main.rand.NextFloat(.9f, 1f), 0, flare.Size() / 2, NPC.scale, 0, 0);
            }

            int frameOffset = aniType switch
            {
                FRONT => 4,
                RAISED => 8,
                _ => 0,
            };
            Rectangle armRect = armsAni.Frame(1, 12, 0, NPC.frame.Y + frameOffset);
            Rectangle rect = texture.Frame(1, Main.npcFrameCount[NPC.type], 0, NPC.frame.Y);
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(texture, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), rect, NPC.GetAlpha(drawColor) * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                spriteBatch.Draw(armsAni.Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY) - new Vector2(0, 3), armRect, NPC.GetAlpha(drawColor) * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), NPC.rotation, new Vector2(armRect.Width, armRect.Height) / 2, NPC.scale, effects, 0);
            }

            Effect ShieldEffect = Request<Effect>("Redemption/Effects/Shield").Value;
            Texture2D HexagonTexture = Request<Texture2D>("Redemption/Empty").Value;
            if (AIState is ActionState.Event && TimerRand is 0)
            {
                ShieldEffect.Parameters["offset"]?.SetValue(Vector2.Zero);
                ShieldEffect.Parameters["sampleTexture"]?.SetValue(HexagonTexture);
                ShieldEffect.Parameters["time"]?.SetValue(Main.GlobalTimeWrappedHourly * 6);
                ShieldEffect.Parameters["border"]?.SetValue(Color.Multiply(borderColor, Main.rand.NextFloat(50f, 101f) / 100f * 0.6f).ToVector4());
                ShieldEffect.Parameters["inner"]?.SetValue(Color.Multiply(innerColor, 0.6f).ToVector4());

                spriteBatch.End();
                ShieldEffect.Parameters["sinMult"]?.SetValue(10f);
                ShieldEffect.Parameters["spriteRatio"]?.SetValue(new Vector2(texture.Width / 2f / HexagonTexture.Width, texture.Height / 2f / HexagonTexture.Height));
                ShieldEffect.Parameters["conversion"]?.SetValue(new Vector2(1f / (texture.Width / 2), 1f / (texture.Height / 2)));
                ShieldEffect.Parameters["frameAmount"]?.SetValue(1f);
                spriteBatch.BeginDefault(true);
                ShieldEffect.CurrentTechnique.Passes[0].Apply();
            }
            spriteBatch.Draw(texture, NPC.Center - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            if (AIState is ActionState.Event && TimerRand is 0)
            {
                spriteBatch.End();
                ShieldEffect.Parameters["spriteRatio"]?.SetValue(new Vector2(armsAni.Value.Width / 2f / HexagonTexture.Width, armsAni.Value.Height / 2f / HexagonTexture.Height));
                ShieldEffect.Parameters["conversion"]?.SetValue(new Vector2(1f / (armsAni.Value.Width / 2), 1f / (armsAni.Value.Height / 2)));
                spriteBatch.BeginDefault(true);
                ShieldEffect.CurrentTechnique.Passes[0].Apply();
            }
            spriteBatch.Draw(armsAni.Value, NPC.Center - new Vector2(0, 3) - screenPos, armRect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(armRect.Width, armRect.Height) / 2, NPC.scale, effects, 0);

            if (AIState is ActionState.Event && TimerRand is 0)
            {
                spriteBatch.End();
                spriteBatch.BeginAdditive();
                Texture2D radial = Request<Texture2D>("Redemption/Textures/BubbleShield2").Value;
                Rectangle radialRect = radial.Frame(5, 5, bubbleFrameX, bubbleFrameY);
                spriteBatch.Draw(radial, NPC.Center - screenPos, radialRect, new Color(241, 215, 108, 100), NPC.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, NPC.scale * 1.5f, 0, 0);
                spriteBatch.Draw(radial, NPC.Center - screenPos, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY2), new Color(241, 215, 108, 100), NPC.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, NPC.scale * 1.5f, 0, 0);
                spriteBatch.Draw(radial, NPC.Center - screenPos, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY3), new Color(241, 215, 108, 100), NPC.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, NPC.scale * 1.5f, 0, 0);
            }

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }
        public void SightCheck()
        {
            if (NPC.friendly)
                return;
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, false))
            {
                NPC.target = gotPlayer;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<TimeshifterFigurine>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<SilverwoodHourglass>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<ToxicAngel>(), 1, 2, 3));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CommonEnemyUICollectionInfoProvider provider = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], true);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.RyoganTimeshifter"))
            });
        }
    }
    public class TimeBubble : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 200;
            NPC.height = 200;
            NPC.friendly = false;
            NPC.lifeMax = 80000;
            NPC.HitSound = CustomSounds.CrystalHit;
            NPC.DeathSound = CustomSounds.ClockBreak;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.chaseable = false;
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            NPC npc = Main.npc[(int)NPC.ai[0]];
            if (!npc.active || npc.type != NPCType<RyoganTimeshifter>())
                npc.active = false;

            NPC.Center = npc.Center;

            if (Collision.CanHitLine(Main.LocalPlayer.position, Main.LocalPlayer.width, Main.LocalPlayer.height, NPC.position, NPC.width, NPC.height))
            {
                npc.chaseable = true;
                npc.dontTakeDamage = false;
            }
            else
            {
                npc.chaseable = false;
                npc.dontTakeDamage = true;
            }
        }
        public override void OnKill()
        {
            NPC npc = Main.npc[(int)NPC.ai[0]];
            npc.ai[2] = 1;
            npc.netUpdate = true;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 60; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Sandnado);
                for (int i = 0; i < 200; i++)
                {
                    RedeParticleManager.CreateQuadParticle(NPC.Center, RedeHelper.PolarVector(20, RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.5f, 1.5f)), new Color(241, 215, 108).WithAlpha(0f), new Color(201, 96, 28).WithAlpha(0f) * 0, 120, .97f);
                    RedeParticleManager.CreateQuadParticle(NPC.Center, RedeHelper.PolarVector(10, RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.5f, 1.5f)), new Color(241, 215, 108, 0), new Color(201, 96, 28, 0), 300, .97f, 1, Main.rand.NextFloat(.5f, 1.5f));
                }
            }
            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Sandnado);
        }
    }
    public class TimeBubble_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Textures/BubbleShield2";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 5000;
            Projectile.alpha = 255;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override void AI()
        {
            if (Projectile.frameCounter++ >= 3)
            {
                Projectile.frameCounter = 0;
                bubbleFrameX++;
                if (bubbleFrameX > (bubbleFrameY is 4 ? 1 : 4))
                {
                    bubbleFrameX = 0;
                    if (bubbleFrameY >= 4)
                        bubbleFrameY = 0;
                    else
                        bubbleFrameY++;

                    if (bubbleFrameY2 >= 4)
                        bubbleFrameY2 = 0;
                    else
                        bubbleFrameY2++;

                    if (bubbleFrameY3 >= 4)
                        bubbleFrameY3 = 0;
                    else
                        bubbleFrameY3++;
                }
            }

            Player player = Main.player[Projectile.owner];
            Projectile.Center = player.Center;

            if (Projectile.timeLeft <= 60)
                Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.timeLeft / 60f);
            else
            {
                Projectile.alpha -= 20;
                Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);
            }
        }
        int bubbleFrameX;
        int bubbleFrameY;
        int bubbleFrameY2 = 2;
        int bubbleFrameY3 = 4;
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Asset<Texture2D> radial = TextureAssets.Projectile[Type];
            Rectangle radialRect = radial.Frame(5, 5, bubbleFrameX, bubbleFrameY);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radialRect, new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY2), new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY3), new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}