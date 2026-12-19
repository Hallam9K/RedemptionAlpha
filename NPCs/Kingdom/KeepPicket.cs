using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Usable;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Projectiles.Hostile;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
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
    public class KeepPicket : ModRedeNPC
    {
        public enum ActionState
        {
            GauntletStart = -3,
            Event = -1,
            Idle,
            Wander,
            Alert,
            Shoot,
            JumpShoot,
            JumpBack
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
            Main.npcFrameCount[NPC.type] = 10;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 44;
            NPC.height = 48;
            NPC.damage = 80;
            NPC.friendly = false;
            NPC.defense = 70;
            NPC.lifeMax = 21000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(0, 2, 40, 0);
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 1200;
            NPC.Redemption().EvEDamageScale = 10;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                RedeDraw.SpawnExplosion(NPC.Center, Color.Orange, scale: 1, shakeAmount: 10);
                for (int g = 0; g < 10; g++)
                {
                    int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, default, Main.rand.Next(61, 64));
                    Main.gore[goreIndex].scale = 1f;
                    Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                }
                for (int i = 0; i < 15; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);
                    Main.dust[dustIndex2].velocity *= 5f;
                }
                for (int i = 0; i < 15; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.GemEmerald);
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.MartianSaucerSpark);

                for (int i = 0; i < 5; i++)
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/KeepPicketGore" + (i + 1)).Type, 1);
                Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/KeepPicketGore1").Type, 1);
                Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/KeepPicketGore3").Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.MartianSaucerSpark);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.JumpShoot)
                modifiers.Knockback *= 0;
        }
        public override bool SpecialNPCTargets(NPC target)
        {
            return NPC.type == NPCType<BloodSkeleton>() || NPC.type == NPCType<BloodAmalgam>() || NPC.type == NPCType<SpineTentacle_Large>() || NPC.type == NPCType<SpineTentacle_Small>() || NPC.type == NPCType<BloodskullGhost>();
        }

        public override bool CheckActive() => false;

        public bool LeftOfHall() => TimerRand2 == 0 && NPC.Center.X < (SoullessArea.Offset.X + 196) * 16;
        public bool RightOfHall() => TimerRand2 == 0 && NPC.Center.X > (SoullessArea.Offset.X + 414) * 16;

        private int runCooldown;
        public float[] doorVars = new float[3];
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            switch (AIState)
            {
                case ActionState.GauntletStart:
                    NPC.dontTakeDamage = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.scale = 1.5f;
                            NPC.noGravity = true;
                            NPC.noTileCollide = true;

                            NPC.velocity = new Vector2(player.Center.X < NPC.Center.X ? -Main.rand.Next(2, 5) : Main.rand.Next(2, 5), -Main.rand.Next(9, 12));
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (player.Center.Y > NPC.Center.Y || NPC.Center.Y < KingdomArea.gauntletZones[(int)TimerRand2 - 1].Bottom - 300)
                            {
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                            {
                                NPC.noGravity = false;
                                NPC.noTileCollide = false;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            NPC.dontTakeDamage = false;

                            NPC.scale -= 0.01f;
                            NPC.scale = MathHelper.Max(NPC.scale, 1);
                            if (AITimer++ > 0 && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                NPC.target = player.whoAmI;
                                moveTo = NPC.FindGround(20);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                                NPC.scale = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Event:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    switch (TimerRand)
                    {
                        default:
                            if (NPC.Sight(player, 800, false))
                            {
                                TimerRand++;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.LookAtEntity(player);
                            if (AITimer++ == 5)
                                EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 120);
                            if (AITimer == 35)
                            {
                                for (int n = 0; n < Main.maxNPCs; n++)
                                {
                                    NPC other = Main.npc[n];
                                    if (!other.active || other.type != Type || other.ai[0] != -2)
                                        continue;

                                    EmoteBubble.NewBubble(EmoteID.CritterSkeleton, new WorldUIAnchor(other), 120);
                                    other.LookAtEntity(player);
                                }
                            }
                            if (AITimer >= 120)
                            {
                                for (int n = 0; n < Main.maxNPCs; n++)
                                {
                                    NPC other = Main.npc[n];
                                    if (!other.active || other.type != Type || other.ai[0] != -2)
                                        continue;

                                    other.target = player.whoAmI;
                                    other.ai[1] = 0;
                                    other.ai[0] = 2;
                                    other.netUpdate = true;
                                }
                                NPC.target = player.whoAmI;
                                moveTo = NPC.FindGround(20);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(20);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    SightCheck();
                    break;

                case ActionState.Wander:
                    SightCheck();

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 280);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, interactDoorStyle: 2);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1, 18, 12, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    SightCheck(true);

                    int deaggro = KingdomArea.gauntletID > 0 ? 9999 : 1800;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 0, deaggro))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, interactDoorStyle: 2);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    int shootChance;
                    if (NPC.DistanceSQ(attacker.Center) < 200 * 200)
                    {
                        shootChance = NPC.velocity.X == 0 ? 50 : 500;
                        NPCHelper.HorizontallyMove(NPC, NPCHelper.RunAwayVector(NPC, attacker), 0.3f, 7f, 30, 18, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    }
                    else if (NPC.DistanceSQ(attacker.Center) > 600 * 600 || !NPC.Sight(attacker, -1, false, true))
                    {
                        shootChance = NPC.velocity.X == 0 ? 50 : 100;
                        NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.3f, 7f, 30, 18, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    }
                    else
                    {
                        if (NPC.velocity.X < 1 && NPC.velocity.X > -1)
                            NPC.LookAtEntity(attacker);
                        shootChance = 50;
                        if (NPC.velocity.Y == 0)
                            NPC.velocity.X *= .8f;
                    }
                    if (SubworldSystem.IsActive<SoullessSub>() && (LeftOfHall() || RightOfHall()))
                        shootChance = 5;
                    if (NPC.velocity.Y == 0 && Main.rand.NextBool(shootChance) && NPC.Sight(attacker, 1000, false, true, true))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ShootChange with { Pitch = .2f }, NPC.position);
                        AITimer = 0;
                        if (!Main.rand.NextBool(4) && attacker.Bottom.Y < NPC.Center.Y - 4)
                        {
                            shootGlow = .2f;
                            NPC.LookAtEntity(attacker);
                            SwapAnimation(JUMPSHOOT);
                            AIState = ActionState.JumpShoot;
                            NPC.netUpdate = true;
                            bool far = NPC.DistanceSQ(attacker.Center) > 800 * 800;
                            NPC.velocity = new Vector2((far ? 4 : -4) * NPC.spriteDirection, -Main.rand.Next(6, 13));
                            break;
                        }
                        SwapAnimation(SHOOT);
                        AIState = ActionState.Shoot;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Shoot:
                    NPC.Redemption().ignoreNewTargeting = true;
                    deaggro = KingdomArea.gauntletID > 0 ? 9999 : 1800;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 0, deaggro))
                    {
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);
                    NPC.velocity.X *= 0.5f;

                    if (AITimer++ == 0)
                        shootGlow = 1;
                    if (AITimer is 40 or 45)
                    {
                        Shoot(new Vector2(NPC.Center.X + (25 * NPC.spriteDirection), NPC.Center.Y + 2), ProjectileType<PicketBolt_Proj>(), NPC.damage, new Vector2(8 * NPC.spriteDirection, Main.rand.NextFloat(-.01f, .01f)), SoundID.Item99);
                    }
                    if (AITimer >= 66)
                    {
                        if (SubworldSystem.IsActive<SoullessSub>() && (LeftOfHall() || RightOfHall()))
                        {
                            SwapAnimation(IDLE);
                            AIState = ActionState.JumpBack;
                            NPC.velocity = new Vector2(LeftOfHall() ? 10 : -10, -Main.rand.Next(10, 15));
                            break;
                        }
                        AITimer = 0;
                        if (attacker.Bottom.Y < NPC.Center.Y - 4 || attacker.Top.Y > NPC.Center.Y + 8)
                        {
                            NPC.LookAtEntity(attacker);
                            SwapAnimation(JUMPSHOOT);
                            AIState = ActionState.JumpShoot;
                            bool far = NPC.DistanceSQ(attacker.Center) > 800 * 800 || attacker.Top.Y > NPC.Center.Y + 8;
                            NPC.velocity = new Vector2((far ? 4 : -4) * NPC.spriteDirection, -Main.rand.Next(8, 15));
                            break;
                        }
                        SwapAnimation(IDLE);
                        AIState = ActionState.Alert;
                    }
                    break;
                case ActionState.JumpShoot:
                    NPC.Redemption().ignoreNewTargeting = true;
                    NPC.LookAtEntity(attacker);
                    if (AITimer++ >= 5 && AITimer % 15 == 0 && NPC.velocity.Y >= 0)
                    {
                        Shoot(new Vector2(NPC.Center.X + (25 * NPC.spriteDirection), NPC.Center.Y + 2), ProjectileType<PicketBolt_Proj>(), NPC.damage, new Vector2(8 * NPC.spriteDirection, Main.rand.NextFloat(-.01f, .01f)), SoundID.Item99);
                    }
                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    if (BaseAI.HitTileOnSide(NPC, 3, true, !NPC.Redemption().fallDownPlatform))
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);
                        AIState = ActionState.Alert;
                    }
                    break;
                case ActionState.JumpBack:
                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    if (BaseAI.HitTileOnSide(NPC, 3, true, !NPC.Redemption().fallDownPlatform))
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);
                        AIState = ActionState.Alert;
                    }
                    break;
            }
            shootGlow -= .03f;
            shootGlow = MathHelper.Max(shootGlow, 0);
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            switch (aniType)
            {
                case IDLE:
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X == 0)
                            NPC.frame.Y = 0;
                        else
                        {
                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter is >= 3 or <= -3)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                                if (NPC.frame.Y > 4 * frameHeight)
                                    NPC.frame.Y = 0;
                            }
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.05f;
                        NPC.frame.Y = 5 * frameHeight;
                    }
                    break;
                case SHOOT:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 6 * frameHeight)
                        NPC.frame.Y = 6 * frameHeight;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 7 * frameHeight)
                            NPC.frame.Y = 6 * frameHeight;
                    }
                    break;
                case JUMPSHOOT:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 8 * frameHeight)
                        NPC.frame.Y = 8 * frameHeight;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 9 * frameHeight)
                            NPC.frame.Y = 8 * frameHeight;
                    }
                    break;
            }
        }
        public int aniType;
        const short IDLE = 0, SHOOT = 1, JUMPSHOOT = 2;
        private void SwapAnimation(int type = 0)
        {
            NPC.frameCounter = 0;
            NPC.frame.Y = 0;
            aniType = type;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;

            if (AIState is ActionState.JumpShoot or ActionState.GauntletStart)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(drawColor) * 0.8f * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                }
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            spriteBatch.Draw(glow, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
        private float shootGlow;
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (shootGlow > 0)
            {
                Vector2 pos = new(NPC.Center.X + (25 * NPC.spriteDirection), NPC.Center.Y + 2);
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
                spriteBatch.Draw(glow, pos - screenPos, null, Color.LightGreen with { A = 0 } * (1 - shootGlow) * .7f, 0, glow.Size() / 2, NPC.scale * shootGlow, 0, 0);
            }
        }
        public void SightCheck(bool focused = false)
        {
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange() / (focused ? 10 : 1), !focused, true))
            {
                if (!focused)
                {
                    AITimer = 0;
                    TimerRand = 0;
                }
                moveTo = NPC.FindGround(20);
                AIState = ActionState.Alert;
                NPC.target = gotPlayer;
                NPC.netUpdate = true;
                return;
            }
            int gotNPC = SSBase.GetNearestNPC(NPC, 11);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), !focused, true))
            {
                if (!focused)
                {
                    AITimer = 0;
                    TimerRand = 0;
                }
                moveTo = NPC.FindGround(20);
                AIState = ActionState.Alert;
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                NPC.netUpdate = true;
                return;
            }
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void OnKill()
        {
            if (Main.rand.NextBool())
            {
                int chance = Main.rand.Next(1, 3);
                for (int i = 0; i < chance; i++)
                {
                    int npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Springlet>());
                    Main.npc[npc].velocity = RedeHelper.SpreadUp(10);
                }
            }

            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(.6f, 1.2f));
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<EvergoldKey>(), 3));
            npcLoot.Add(ItemDropRule.Common(ItemType<AncientAlloy>(), 1, 4, 8));
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>()));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], true, 5);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.KeepPicket"))
            });
        }
    }
}