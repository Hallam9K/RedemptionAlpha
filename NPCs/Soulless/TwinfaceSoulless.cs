using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Donator.Gonk;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.PostML;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class TwinfaceSoulless : SoullessBase
    {
        public enum ActionState
        {
            Start,
            Idle,
            Wander,
            Alert,
            Slash
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;
            NPCID.Sets.TrailCacheLength[NPC.type] = 4;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 24;
            NPC.height = 48;
            NPC.damage = 100;
            NPC.friendly = false;
            NPC.defense = 22;
            NPC.lifeMax = 8850;
            NPC.HitSound = SoundID.NPCHit48;
            NPC.DeathSound = SoundID.NPCDeath50;
            NPC.value = 9400;
            NPC.knockBackResist = 0.2f;
            NPC.alpha = 255;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            NPC.Redemption().visionRange = 600;
            NPC.Redemption().BlockFastForwardDialogue = true;

            NPC.GetGlobalNPC<NPCPhysChain>().glowTrail = true;
            Tendril1 = new RedTendrilScarfPhys();
            Tendril2 = new RedTendrilScarfPhys();
            Tendril3 = new RedTendrilScarfPhys();
        }
        private static IPhysChain Tendril1;
        private static IPhysChain Tendril2;
        private static IPhysChain Tendril3;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 6; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 40; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 3f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>());

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (!RedeConfigServer.Instance.ElementDisable)
            {
                if (item.HasElement(ElementID.Shadow))
                {
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.position);
                    modifiers.ModifyHitInfo += (ref NPC.HitInfo n) =>
                    {
                        NPC.lifeMax += n.Damage / 10;
                        if (NPC.life < NPC.lifeMax)
                            NPC.life += n.Damage / 10;
                        NPC.HealEffect(n.Damage / 10);

                        if (NPC.life > NPC.lifeMax)
                            NPC.life = NPC.lifeMax;

                        n.HideCombatText = true;
                        n.Damage = 0;
                        n.Knockback = 0;
                        NPC.life++;
                    };
                }
            }
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (!RedeConfigServer.Instance.ElementDisable)
            {
                if (projectile.HasElement(ElementID.Shadow))
                {
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.position);
                    modifiers.ModifyHitInfo += (ref NPC.HitInfo n) =>
                    {
                        NPC.lifeMax += n.Damage / 10;
                        if (NPC.life < NPC.lifeMax)
                            NPC.life += n.Damage / 10;
                        NPC.HealEffect(n.Damage / 10);

                        if (NPC.life > NPC.lifeMax)
                            NPC.life = NPC.lifeMax;

                        n.HideCombatText = true;
                        n.Damage = 0;
                        n.Knockback = 0;
                        NPC.life++;
                    };
                }
            }
        }

        public override bool CheckActive() => false;

        private int runCooldown;
        private int dodgeCooldown;
        private bool powerUp;
        private bool parried;
        public override void OnSpawn(IEntitySource source)
        {
            NPC.alpha = 0;
            NPC.spriteDirection = -1;
            if (SoullessArea.soullessInts[0] > 0 || AIState is ActionState.Idle)
            {
                AIState = ActionState.Idle;
                TimerRand = Main.rand.Next(80, 280);

                NPC.dontTakeDamage = false;
                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
            }
        }
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            if (AIState != ActionState.Slash)
                NPC.LookByVelocity();

            Rectangle SlashHitbox1 = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 52 : NPC.Center.X), (int)(NPC.Center.Y - 7), 52, 22);
            Rectangle SlashHitbox2 = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 66 : NPC.Center.X), (int)(NPC.Center.Y - 27), 66, 42);
            dodgeCooldown--;
            dodgeCooldown = (int)MathHelper.Max(0, dodgeCooldown);

            switch (AIState)
            {
                case ActionState.Start:
                    switch (TimerRand)
                    {
                        case 0:
                            if (NPC.DistanceSQ((new Vector2(447, 799) + SoullessArea.Offset.ToVector2()) * 16) < 20 * 20)
                            {
                                NPC.velocity.X = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            else
                                NPCHelper.HorizontallyMove(NPC, (new Vector2(447, 799) + SoullessArea.Offset.ToVector2()) * 16, 0.4f, 1, 12, 12, NPC.Center.Y > player.Center.Y);
                            break;
                        case 1:
                            if (AITimer++ >= 30 && AITimer % 10 == 0 && AITimer < 90)
                            {
                                SoundEngine.PlaySound(SoundID.NPCHit48, NPC.position);
                            }
                            if (AITimer >= 120)
                            {
                                RedeHelper.SpawnNPC(new EntitySource_WorldGen(), (474 + SoullessArea.Offset.X) * 16, (759 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>());
                                TimerRand = 2;
                                NPC.netUpdate = true;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    if (SoullessArea.soullessInts[0] < 1)
                                        SoullessArea.soullessInts[0] = 1;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                            }
                            break;
                        case 2:
                            if (NPC.DistanceSQ((new Vector2(534, 802) + SoullessArea.Offset.ToVector2()) * 16) < 20 * 20)
                            {
                                NPC.dontTakeDamage = false;
                                NPC.velocity.X = 0;
                                NPC.spriteDirection = -1;
                                AIState = ActionState.Idle;
                                TimerRand = Main.rand.Next(80, 280);
                                NPC.netUpdate = true;
                                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                            }
                            else
                                NPCHelper.HorizontallyMove(NPC, (new Vector2(534, 802) + SoullessArea.Offset.ToVector2()) * 16, 0.4f, 1, 12, 12, NPC.Center.Y > player.Center.Y);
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
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, interactDoorStyle: 2);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1, 12, 12, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, interactDoorStyle: 2);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange() + 200, false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    if (NPC.velocity.Y == 0 && NPC.Sight(attacker, 90, false, true))
                    {
                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        NPC.frameCounter = 0;
                        NPC.velocity *= 0;
                        AIState = ActionState.Slash;
                        if (Main.rand.NextBool(2))
                            powerUp = true;
                    }
                    if (NPC.velocity.Y == 0 && Main.rand.NextBool(60) && NPC.Sight(attacker, 200, false, true))
                    {
                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        NPC.frameCounter = 0;
                        NPC.velocity *= 0;
                        AIState = ActionState.Slash;
                        powerUp = true;
                    }

                    if (dodgeCooldown <= 0 && NPC.velocity.Y == 0)
                    {
                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (!proj.friendly || proj.damage <= 0 || proj.sentry || proj.minion || proj.velocity.Length() == 0)
                                continue;

                            if (!NPC.Sight(proj, 90 + (proj.velocity.Length() * 4), false, true))
                                continue;

                            for (int l = 0; l < 10; l++)
                            {
                                int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<VoidFlame>());
                                Main.dust[dust].velocity *= 0.2f;
                                Main.dust[dust].noGravity = true;
                            }
                            if (Main.rand.NextBool())
                                NPC.velocity.X *= -1;
                            NPC.velocity.X *= 2f;
                            NPC.velocity.Y -= Main.rand.NextFloat(1, 3);
                            dodgeCooldown = 40;
                            break;
                        }
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.2f, 3.5f, 12, 12, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    break;

                case ActionState.Slash:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        break;
                    }

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (AniFrameY == 4 && AITimer++ < (powerUp ? 20 : 10))
                    {
                        NPC.LookAtEntity(attacker);
                        NPC.frameCounter = 0;
                    }
                    if (AniFrameY is 6 or 10)
                    {
                        if (NPC.frameCounter == 0)
                            parried = false;
                        ProjHelper.SwordClashHostile(AniFrameY == 6 ? SlashHitbox1 : SlashHitbox2, NPC, ref parried);
                        DamageInHitbox(AniFrameY == 6 ? SlashHitbox1 : SlashHitbox2, NPC.damage, 6f, parried, 10);
                    }
                    break;
            }
            bool parryActive = false;
            if (AniFrameY is 6 or 10)
                parryActive = true;

            NPC.Redemption().CreateParryWindow(AniFrameY == 6 ? SlashHitbox1 : SlashHitbox2, ref parryActive);
            CustomFrames();
        }
        private void CustomFrames()
        {
            if (AIState is ActionState.Slash)
            {
                if (++NPC.frameCounter >= 3)
                {
                    NPC.frameCounter = 0;
                    AniFrameY++;
                    if (AniFrameY is 6 or 10)
                    {
                        SoundEngine.PlaySound(SoundID.Item19, NPC.position);
                        NPC.velocity.X = 4 * NPC.spriteDirection;
                        if (powerUp)
                        {
                            int damage = NPC.RedemptionNPCBuff().disarmed ? NPC.damage / 3 : NPC.damage;
                            if (AniFrameY is 6)
                                NPC.Shoot(NPC.Center, ProjectileType<TwinfaceSoulless_Slash_Proj>(), damage, new Vector2(26 * NPC.spriteDirection, 0), SoundID.DD2_PhantomPhoenixShot, NPC.whoAmI);
                            if (AniFrameY is 10)
                                NPC.Shoot(NPC.Center, ProjectileType<TwinfaceSoulless_Slash_Proj2>(), (int)(damage * 1.2f), new Vector2(36 * NPC.spriteDirection, 0), SoundID.DD2_PhantomPhoenixShot, NPC.whoAmI);
                        }
                    }
                    if (AniFrameY > 14)
                    {
                        AniFrameY = 0;
                        NPC.frame.Y = 0;
                        AITimer = 0;
                        if (powerUp)
                        {
                            NPC.velocity.X = -5 * NPC.spriteDirection;
                            NPC.velocity.Y -= 2;
                        }

                        Entity attacker = Attacker();
                        if (NPC.velocity.Y == 0 && NPC.Sight(attacker, 90, false, true))
                        {
                            NPC.LookAtEntity(attacker);
                            if (Main.rand.NextBool(2))
                                powerUp = true;
                            else
                                powerUp = false;
                        }
                        else
                            AIState = ActionState.Alert;
                    }
                }
                return;
            }
            powerUp = false;
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        private int AniFrameY;
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = Tendril1;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[1] = Tendril2;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[2] = Tendril3;

            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = -NPC.spriteDirection;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[1] = -NPC.spriteDirection;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[2] = -NPC.spriteDirection;

            if (Main.netMode != NetmodeID.Server)
            {
                NPCPhysChain chains = NPC.GetGlobalNPC<NPCPhysChain>();
                NPCPhysChain.ModifyChainPhysics(NPC, Tendril1, ref chains.bodyPhysChainPositions[0], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[0], NPC), new Vector2(-5, -16f));
                NPCPhysChain.ModifyChainPhysics(NPC, Tendril1, ref chains.bodyPhysChainPositions[1], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[1], NPC), new Vector2(0, 0));
                NPCPhysChain.ModifyChainPhysics(NPC, Tendril1, ref chains.bodyPhysChainPositions[2], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[2], NPC), new Vector2(-9, 16f));
            }

            if (AIState is ActionState.Slash)
                return;
            AniFrameY = 0;

            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    if (AIState is ActionState.Start && AITimer >= 30 && AITimer < 90)
                    {
                        if (NPC.frameCounter++ >= 5)
                        {
                            NPC.frameCounter = 0;
                            if (NPC.frame.Y == 0)
                                NPC.frame.Y = 5 * frameHeight;
                            else
                                NPC.frame.Y = 0;
                        }
                    }
                    else
                        NPC.frame.Y = 0;
                }
                else
                {
                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 5 or <= -5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 3 * frameHeight)
                            NPC.frame.Y = 0 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 4 * frameHeight;
            }
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), false, true))
            {
                SoundEngine.PlaySound(SoundID.NPCHit48, NPC.position);
                NPC.target = gotPlayer;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        private float drawTimer;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            Texture2D glow = Request<Texture2D>(NPC.ModNPC.Texture + "_Glow").Value;
            Texture2D heart = Request<Texture2D>(NPC.ModNPC.Texture + "_Heart").Value;
            Texture2D slashAni = Request<Texture2D>(NPC.ModNPC.Texture + "_Slash").Value;
            Texture2D slashGlow = Request<Texture2D>(NPC.ModNPC.Texture + "_Slash_Glow").Value;
            Texture2D slashHeart = Request<Texture2D>(NPC.ModNPC.Texture + "_Slash_Heart").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (AIState is ActionState.Slash)
            {
                int Height = slashAni.Height / 15;
                int y = Height * AniFrameY;
                Rectangle rect = new(0, y, slashAni.Width, Height);
                Vector2 origin = new(slashAni.Width / 2f, Height / 2f);
                spriteBatch.Draw(slashAni, NPC.Center - screenPos - new Vector2(0, 5), new Rectangle?(rect), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(slashGlow, oldPos + NPC.Size / 2f - screenPos - new Vector2(0, 5), new Rectangle?(rect), Color.White * 0.5f, NPC.rotation, origin, NPC.scale, effects, 0);
                }
                spriteBatch.Draw(slashGlow, NPC.Center - screenPos - new Vector2(0, 5), new Rectangle?(rect), NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0);
                RedeDraw.DrawTreasureBagEffect(spriteBatch, slashHeart, ref drawTimer, NPC.Center - screenPos - new Vector2(0, 5), new Rectangle?(rect), Color.White, NPC.rotation, origin, NPC.scale, effects);
            }
            else
            {
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - new Vector2(0, 5) - screenPos, NPC.frame, NPC.IsABestiaryIconDummy ? drawColor : NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(glow, oldPos - new Vector2(0, 5) + NPC.Size / 2f - screenPos, NPC.frame, Color.White * 0.5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                }
                spriteBatch.Draw(glow, NPC.Center - new Vector2(0, 5) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                RedeDraw.DrawTreasureBagEffect(spriteBatch, heart, ref drawTimer, NPC.Center - screenPos - new Vector2(0, 5), NPC.frame, Color.White, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects);
            }
            return false;
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool? CanBeHitByItem(Player player, Item item) => dodgeCooldown <= 30 ? null : false;
        public override bool? CanBeHitByProjectile(Projectile projectile) => dodgeCooldown <= 30 ? null : false;

        public override void OnKill()
        {
            for (int i = 0; i < 5; i++)
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<ShadesoulNPC>(), Main.rand.NextFloat(0, 0.8f));

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (NPC.target >= 0 && NPC.HasPlayerTarget && Main.player[NPC.target].InModBiome<SoullessBiome>())
            {
                if (SoullessArea.soullessInts[0] < 2)
                    SoullessArea.soullessInts[0] = 2;
            }
            else
            {
                RedeQuest.shadesoulVar = 2;
                RedeQuest.SyncData();
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            LeadingConditionRule inSoullessRule = new(new InSoullessCondition());
            inSoullessRule.OnSuccess(ItemDropRule.MasterModeCommonDrop(ItemType<TwinfaceFigurine>()));
            npcLoot.Add(inSoullessRule);

            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<Shadesoul>(), 1, 5, 5));
            npcLoot.Add(ItemDropRule.ByCondition(new OutSoullessCondition(), ItemType<ShadesoulGateway>()));
            npcLoot.Add(ItemDropRule.Food(ItemType<Shadeshake>(), 150));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], true, 1);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.TwinfaceSoulless"))
            });
        }
    }
    internal class RedTendrilScarfPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Soulless/Soulless_RedTendril").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 11;
        public int MaxFrames => 1;
        public int FrameCounterMax => 1;
        public bool Glow => true;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(-8, -6);

        public Vector2 OriginOffset(int index) //padding
        {
            switch (index)
            {
                case 0:
                    return new Vector2(0, 0);

                case 1:
                    return new Vector2(0, 0);

                case 2:
                    return new Vector2(0, 0);

                default:
                    return new Vector2(0, 0);
            }
        }

        public int Length(int index)
        {
            switch (index)
            {
                default:
                    return 5;
            }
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
                float windPower = 0.7f * dir * -10;

                // Wave in the wind
                force.X += 16f * -npc.spriteDirection;
                force.Y -= 10;
                force -= npc.velocity * 2;
                force.Y += (float)(Math.Sin(time * 1f * windPower - index * Math.Sign(force.X)) * 0.25f * windPower) * 6f * dir;
            }
            return force;
        }
    }
}