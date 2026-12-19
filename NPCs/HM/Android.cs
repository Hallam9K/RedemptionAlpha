using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.Particles;
using Redemption.Projectiles.Hostile;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Terraria.UI;
using Terraria.Utilities;

namespace Redemption.NPCs.HM
{
    public class Android : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Scan,
            Alert,
            RocketFist,
            Teleport
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];

        public ref float TimerRand => ref NPC.ai[2];
        public ref float Variant => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Android Mk.I");
            Main.npcFrameCount[NPC.type] = 19;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1f };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 46;
            NPC.friendly = false;
            NPC.damage = 40;
            NPC.defense = 40;
            NPC.lifeMax = 400;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.aiStyle = -1;
            NPC.value = 500;
            NPC.knockBackResist = 0.1f;
            NPC.chaseable = false;
            NPC.lavaImmune = true;
            Banner = NPC.type;
            BannerItem = ItemType<AndroidBanner>();
            NPC.Redemption().visionRange = 600;
        }
        private int runCooldown;
        public override void OnSpawn(IEntitySource source)
        {
            PickType();
            if (Variant == 2)
            {
                NPC.defense *= 10;
                NPC.lifeMax /= 4;
                NPC.life = NPC.lifeMax;
                NPC.GivenName = Language.GetTextValue("Mods.Redemption.NPCs.Android.ApidroidName");
            }

            TimerRand = Main.rand.Next(80, 120);
        }
        private NPC closeNPC;
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Slayer.Value : null;
        private static readonly SoundStyle voice = CustomSounds.RoboVoice2 with { Pitch = 0.8f };
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            if (Variant >= 10)
            {
                SlayerMessage(player);
                return;
            }

            Entity attacker = Attacker();
            if (CheckAttackerIsFriendly(attacker) && AIState > ActionState.Scan)
                NPC.chaseable = true;

            if (AIState is not ActionState.RocketFist)
                NPC.LookByVelocity();

            switch (AIState)
            {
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
                    if (Main.rand.NextBool(200) && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        if (NPC.DistanceSQ(player.Center) < 100 * 100)
                        {
                            TimerRand = 1;
                            AITimer = 0;
                            AIState = ActionState.Scan;
                        }
                        else if (RedeHelper.ClosestNPCToNPC(NPC, ref closeNPC, 100, NPC.Center) && !closeNPC.dontTakeDamage)
                        {
                            TimerRand = 0;
                            AITimer = 0;
                            AIState = ActionState.Scan;
                        }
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
                        TimerRand = Main.rand.Next(80, 120);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    if (Main.rand.NextBool(200) && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        if (NPC.DistanceSQ(player.Center) < 100 * 100)
                        {
                            TimerRand = 1;
                            AITimer = 0;
                            AIState = ActionState.Scan;
                            NPC.netUpdate = true;
                        }
                        else if (RedeHelper.ClosestNPCToNPC(NPC, ref closeNPC, 100, NPC.Center) && !closeNPC.dontTakeDamage)
                        {
                            TimerRand = 0;
                            AITimer = 0;
                            AIState = ActionState.Scan;
                            NPC.netUpdate = true;
                        }
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1.2f, 12, 16, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Scan:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    NPC.LookAtEntity(TimerRand >= 1 ? player : closeNPC);
                    AITimer++;
                    if (AITimer >= 200)
                    {
                        if (TimerRand is 2 && player.Redemption().slayerStarRating <= 1)
                        {
                            EmoteBubble.NewBubble(3, new WorldUIAnchor(NPC), 60);
                            runCooldown = 0;
                            AITimer = 0;
                            AIState = ActionState.Teleport;
                        }
                        else
                        {
                            moveTo = NPC.FindGround(20);
                            AITimer = 0;
                            TimerRand = Main.rand.Next(120, 260);
                            AIState = ActionState.Wander;
                            NPC.netUpdate = true;
                        }
                    }
                    if (AITimer == 10)
                        NPC.Shoot(NPC.Center + new Vector2(19 * NPC.spriteDirection, -8), ProjectileType<Scan_Proj>(), 0, Vector2.Zero, CustomSounds.BallFire, NPC.whoAmI);

                    if (AITimer == 180 && !Main.dedServ)
                    {
                        if (TimerRand >= 1)
                        {
                            string s = Language.GetTextValue("Mods.Redemption.Cutscene.AndroidScan.Human");
                            if (player.IsFullTBot())
                                s = Language.GetTextValue("Mods.Redemption.Cutscene.AndroidScan.Robot");
                            else if (player.RedemptionPlayerBuff().ChickenForm)
                                s = Language.GetTextValue("Mods.Redemption.Cutscene.AndroidScan.Chicken");

                            if (RedeWorld.GetAlignment() < 0)
                            {
                                s = Language.GetTextValue("Mods.Redemption.Cutscene.AndroidScan.Target");
                                TimerRand = 2;
                            }
                            Dialogue d1 = new(NPC, s + Language.GetTextValue("Mods.Redemption.Cutscene.AndroidScan.Scan"), Color.LightBlue, Color.DarkCyan, voice, .01f, .5f, .5f, true, bubble: Bubble); // 65
                            ChatUI.Display();
                            ChatUI.Add(d1);
                        }
                        else
                        {
                            string s = closeNPC.TypeName;
                            if (closeNPC.TypeName == "")
                                s = Language.GetTextValue("Mods.Redemption.Cutscene.AndroidScan.Unknown");
                            Dialogue d1 = new(NPC, s + Language.GetTextValue("Mods.Redemption.Cutscene.AndroidScan.Scan"), Color.LightBlue, Color.DarkCyan, voice, .01f, .5f, .5f, true, bubble: Bubble); // 65
                            ChatUI.Display();
                            ChatUI.Add(d1);
                        }
                    }
                    SightCheck();
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 3))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    else
                    {
                        for (int i = 0; i < Main.maxNPCs; i++)
                        {
                            NPC others = Main.npc[i];
                            if (!others.active || others.whoAmI == NPC.whoAmI || others.ai[0] >= 3)
                                continue;

                            if (others.type != Type && others.type != NPCType<PrototypeSilver>() && others.type != NPCType<SpacePaladin>())
                                continue;

                            if (NPC.DistanceSQ(others.Center) >= 600 * 600)
                                continue;

                            others.target = NPC.target;
                            others.ai[1] = 0;
                            others.ai[0] = 3;
                        }
                    }
                    if (NPC.life <= NPC.lifeMax / 3 && player.Redemption().slayerStarRating <= 1)
                    {
                        NPC.Shoot(NPC.Center, ProjectileType<PrototypeSilver_Shield>(), 0, Vector2.Zero, CustomSounds.ShieldActivate, NPC.whoAmI, 200);

                        EmoteBubble.NewBubble(3, new WorldUIAnchor(NPC), 60);
                        runCooldown = 0;
                        AITimer = 0;
                        AIState = ActionState.Teleport;
                    }

                    if (!NPC.Sight(attacker, NPC.GetVisionRange() + 200, true, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPC.DamageAttackers(0, 5);
                    if (Main.rand.NextBool(200) && NPC.velocity.Y == 0 && NPC.DistanceSQ(attacker.Center) > 60 * 60)
                    {
                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        NPC.frameCounter = 0;
                        NPC.velocity.X = 0;
                        AIState = ActionState.RocketFist;
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.15f, 2.6f, 12, 16, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;

                case ActionState.RocketFist:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 3))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        moveTo = NPC.FindGround(20);
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (NPC.frame.Y == 19 * 46 && AITimer++ < 30)
                    {
                        NPC.LookAtEntity(attacker);
                        NPC.frameCounter = 0;
                    }
                    break;

                case ActionState.Teleport:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (TimerRand != 2 && NPC.life > NPC.lifeMax / 3)
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        moveTo = NPC.FindGround(20);
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    AITimer++;
                    if (AITimer >= 20)
                    {
                        if (AITimer % 3 == 0)
                        {
                            int dust = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y - 800), NPC.width, NPC.height + 750, DustID.Frost);
                            Main.dust[dust].noGravity = true;
                        }
                    }
                    if (AITimer++ >= 180)
                    {
                        SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.1f }, NPC.position);
                        DustHelper.DrawDustImage(NPC.Center, DustID.Frost, 0.1f, "Redemption/Effects/DustImages/WarpShape", 2, true, 0);
                        for (int i = 0; i < 15; i++)
                        {
                            RedeParticleManager.CreateLightningParticle(NPC.RandAreaInEntity(), RedeHelper.SpreadUp(1), 3, RedeParticleManager.lightningColors);
                            int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Frost, Scale: 3f);
                            Main.dust[dust].velocity *= 6f;
                            Main.dust[dust].noGravity = true;
                        }
                        NPC.netUpdate = true;
                        if (player.Redemption().slayerStarRating <= 1 && !NPC.AnyNPCs(NPCType<SlayerSpawner>()))
                        {
                            player.Redemption().slayerStarRating++;
                            NPC.SetDefaults(NPCType<SlayerSpawner>());
                        }
                        else
                            NPC.active = false;
                    }
                    break;
            }
            CustomFrames(52);
        }
        private void CustomFrames(int frameHeight)
        {
            if (AIState is ActionState.RocketFist)
            {
                NPC.rotation = 0;
                if (NPC.frame.Y < 13 * frameHeight)
                    NPC.frame.Y = 13 * frameHeight;

                NPC.frameCounter++;
                if (NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y == 16 * frameHeight)
                    {
                        int var = (int)Variant;
                        if (var >= 3)
                            var = 0;

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.MissileFire1 with { Volume = 0.5f }, NPC.position);
                        Shoot(NPC.Center + new Vector2(19 * NPC.spriteDirection, -1), ProjectileType<Android_Proj>(), NPC.damage, new Vector2(14 * NPC.spriteDirection, 0), NPC.whoAmI, var);
                        NPC.velocity.X -= 3 * NPC.spriteDirection;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 3;
                    }
                    if (NPC.frame.Y > 18 * frameHeight)
                    {
                        AITimer = 0;
                        NPC.frameCounter = 0;
                        NPC.frame.Y = frameHeight;
                        AIState = ActionState.Alert;
                    }
                }
                return;
            }
        }
        private void SlayerMessage(Player player)
        {
            NPC.LookAtEntity(player);
            NPC.knockBackResist = 0;
            if (AITimer++ == 10)
            {
                DialogueChain chain = new();
                if (Variant == 11)
                {
                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3Message.Attacked1"), Color.LightBlue, Color.DarkCyan, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3Message.Attacked2"), Color.LightBlue, Color.DarkCyan, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3Message.Message"), Color.LightBlue, Color.DarkCyan, CustomSounds.RoboVoice2 with { Pitch = 0.2f }, .03f, 3f, .5f, true, bubble: Bubble, endID: 1));
                }
                else if (Variant == 12)
                {
                    NPC.dontTakeDamage = true;
                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3Message.Variant"), Color.LightBlue, Color.DarkCyan, voice, .03f, 2f, 0, false, bubble: Bubble));
                }
                else
                {
                    chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3Message.1"), Color.LightBlue, Color.DarkCyan, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3Message.2"), Color.LightBlue, Color.DarkCyan, voice, .03f, 2f, 0, false, bubble: Bubble))
                         .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.KS3Message.Message"), Color.LightBlue, Color.DarkCyan, CustomSounds.RoboVoice2 with { Pitch = 0.2f }, .03f, 3f, .5f, true, bubble: Bubble, endID: 1));
                }
                chain.OnEndTrigger += Chain_OnEndTrigger;
                ChatUI.Display();
                ChatUI.Add(chain);
            }
            if (Variant == 12 && AITimer >= 120)
            {
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<SlayerSpawner>(), 3);
                AITimer = 2000;
            }
            if (AITimer >= 2000)
            {
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.1f }, NPC.position);
                DustHelper.DrawDustImage(NPC.Center, DustID.Frost, 0.1f, "Redemption/Effects/DustImages/WarpShape", 2, true, 0);
                for (int i = 0; i < 15; i++)
                {
                    RedeParticleManager.CreateLightningParticle(NPC.RandAreaInEntity(), RedeHelper.SpreadUp(1), 3, RedeParticleManager.lightningColors);
                    int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Frost, Scale: 3f);
                    Main.dust[dust].velocity *= 6f;
                    Main.dust[dust].noGravity = true;
                }
                NPC.active = false;

                if (Variant != 12)
                {
                    RedeWorld.slayerMessageGiven = true;
                    RedeWorld.SyncData();
                }
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 2000;
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (Main.netMode != NetmodeID.Server)
                NPC.frame.Width = TextureAssets.Npc[NPC.type].Width() / 3;
            int var = (int)Variant;
            if (var >= 3)
                var = 0;
            NPC.frame.X = NPC.frame.Width * var;

            if (AIState is ActionState.Scan)
            {
                NPC.rotation = 0;
                NPC.frame.Y = 12 * frameHeight;
                return;
            }
            if (AIState is ActionState.RocketFist)
                return;

            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                    NPC.frame.Y = frameHeight;
                else
                {
                    if (NPC.frame.Y < 2 * frameHeight)
                        NPC.frame.Y = 2 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 2 or <= -2)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 11 * frameHeight)
                            NPC.frame.Y = 2 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 0;
            }
        }
        public void PickType()
        {
            if (Variant >= 10)
                return;
            WeightedRandom<int> choice = new(Main.rand);
            choice.Add(0, 10); // 71%
            choice.Add(1, 4); // 28%
            choice.Add(2, 0.04f); // .28%

            Variant = choice;
            NPC.netUpdate = true;
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer >= 0 && Main.player[gotPlayer].Redemption().slayerStarRating > 0)
            {
                if (NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), false, true))
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC others = Main.npc[i];
                        if (!others.active || others.whoAmI == NPC.whoAmI || others.ai[0] >= 3)
                            continue;

                        if (others.type != Type && others.type != NPCType<PrototypeSilver>() && others.type != NPCType<SpacePaladin>())
                            continue;

                        if (NPC.DistanceSQ(others.Center) >= 600 * 600)
                            continue;

                        others.target = gotPlayer;
                        others.ai[1] = 0;
                        others.ai[0] = 3;
                    }
                    NPC.target = gotPlayer;
                    moveTo = NPC.FindGround(20);
                    AITimer = 0;
                    AIState = ActionState.Alert;
                    NPC.netUpdate = true;
                }
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center + new Vector2(0, 1) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            spriteBatch.Draw(glow, NPC.Center + new Vector2(0, 1) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }

        public override bool CanHitNPC(NPC target) => AIState == ActionState.Alert;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.Alert;

        public override void OnKill()
        {
            if (Variant == 10)
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<SlayerSpawner>(), 1);
            else if (Variant == 11 && RedeQuest.slayerRep > 2)
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<SlayerSpawner>(), 2);
            if (Variant == 2)
            {
                RedeWorld.apidroidKilled = true;
                RedeWorld.SyncData();
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<CarbonMyofibre>(), 2, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ItemType<Plating>(), 4, 1, 2));
            npcLoot.Add(ItemDropRule.Common(ItemType<Capacitor>(), 4, 1, 1));
            npcLoot.Add(ItemDropRule.Common(ItemType<AIChip>(), 8, 1, 1));
            npcLoot.Add(ItemDropRule.Common(ItemType<EnergyCell>(), 20));
            npcLoot.Add(ItemDropRule.Food(ItemType<P0T4T0>(), 150));

            for (int i = 0; i < 3; i++)
            {
                AndroidHeadCondition decapitationDropCondition = new(i);
                IItemDropRule conditionalRule = new LeadingConditionRule(decapitationDropCondition);
                var itemType = i switch
                {
                    1 => ItemType<AndroidHead2>(),
                    2 => ItemType<AndroidHead3>(),
                    _ => ItemType<AndroidHead>(),
                };
                IItemDropRule rule = ItemDropRule.Common(itemType);
                conditionalRule.OnSuccess(rule);
                npcLoot.Add(conditionalRule);
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 10; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Electric);
                    Main.dust[dustIndex].velocity *= 5;
                }
                int var = (int)Variant;
                if (var >= 3)
                    var = 0;

                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/AndroidGore1" + (var + 1)).Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/AndroidGore2" + (var + 1)).Type, 1);
                for (int i = 0; i < 2; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/AndroidGore3" + (var + 1)).Type, 1);
                for (int i = 0; i < 2; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/AndroidGore4" + (var + 1)).Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Electric, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (Variant < 10 && AIState is ActionState.Idle or ActionState.Wander or ActionState.Scan)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            float multiplier = 1;
            if (spawnInfo.Player.InModBiome<SlayerShipBiome>())
                multiplier = 3;
            return SpawnCondition.OverworldDay.Chance * (Main.hardMode ? 0.05f : 0f) * multiplier;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.DayTime,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Android")),
                new AndroidBestiaryText(Language.GetTextValue("Mods.Redemption.Bestiary.Apidroid"))
            });
        }
    }
    public class AndroidBestiaryText : FlavorTextBestiaryInfoElement, IBestiaryInfoElement
    {
        public AndroidBestiaryText(string languageKey) : base(languageKey)
        {
        }

        public new UIElement ProvideUIElement(BestiaryUICollectionInfo info)
        {
            if (RedeWorld.apidroidKilled)
            {
                return base.ProvideUIElement(info);
            }
            return null;
        }
    }
}
