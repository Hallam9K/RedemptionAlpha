using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.PostML;
using Redemption.Particles;
using Redemption.Projectiles.Hostile;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Soulless
{
    public class SoullessWanderer : SoullessBase
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Throw
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 3;
            NPCID.Sets.TrailCacheLength[NPC.type] = 4;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 24;
            NPC.height = 48;
            NPC.damage = 80;
            NPC.friendly = false;
            NPC.defense = 12;
            NPC.lifeMax = 2750;
            NPC.HitSound = SoundID.NPCHit48;
            NPC.DeathSound = SoundID.NPCDeath50;
            NPC.value = 5000;
            NPC.knockBackResist = 0.4f;
            NPC.alpha = 255;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            Banner = NPC.type;
            BannerItem = ItemType<SoullessWandererBanner>();
            NPC.Redemption().visionRange = 600;

            NPC.Redemption().BlockFastForwardDialogue = true;

            NPC.GetGlobalNPC<NPCPhysChain>().glowTrail = true;
            Tendril1 = new LightTendrilScarfPhys();
            Tendril2 = new LightTendrilScarfPhys();
            Tendril3 = new LightTendrilScarfPhys();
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
                if (HasEyes && item.HasElement(ElementID.Holy))
                {
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.position);
                    modifiers.ModifyHitInfo += (ref NPC.HitInfo n) =>
                    {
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
                if (HasEyes && projectile.HasElement(ElementID.Holy))
                {
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.position);
                    modifiers.ModifyHitInfo += (ref NPC.HitInfo n) =>
                    {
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

        private int runCooldown;
        private bool powerUp;
        public override void OnSpawn(IEntitySource source)
        {
            ChoosePersonality();
            SetStats();

            TimerRand = Main.rand.Next(80, 280);
            NPC.alpha = 0;
        }
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            if (AIState != ActionState.Throw)
                NPC.LookByVelocity();
            if (SoullessArea.soullessInts[1] is 6 && player.Hitbox.Intersects(SoullessArea.stalkerZone2))
                NPC.ai[0] = 10;
            if (NPC.ai[0] is 10)
            {
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }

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
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1 * GetMoveSpeed(), 12, 12, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, interactDoorStyle: 2);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    if (NPC.velocity.Y == 0 && NPC.Sight(attacker, NPC.GetVisionRange(), false, true))
                    {
                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        NPC.frameCounter = 0;
                        NPC.velocity *= 0;
                        AIState = ActionState.Throw;
                        if (HasEyes && Main.rand.NextBool(2))
                            powerUp = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.2f, 2f * GetMoveSpeed(), 12, 12, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    break;

                case ActionState.Throw:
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

                    if (AniFrameY == 2 && AITimer++ < (powerUp ? 50 : 30))
                    {
                        NPC.LookAtEntity(attacker);
                        NPC.frameCounter = 0;
                    }
                    break;
            }
            if (HasEyes && Main.rand.NextBool(18))
            {
                int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 2);
                Main.dust[dust].velocity.Y = -2;
                Main.dust[dust].velocity.X = 0;
                Main.dust[dust].noGravity = true;
            }
            CustomFrames(60);
        }
        private void CustomFrames(int frameHeight)
        {
            if (AIState is ActionState.Throw)
            {
                if (++NPC.frameCounter >= 5)
                {
                    Entity attacker = Attacker();

                    NPC.frameCounter = 0;
                    AniFrameY++;
                    if (AniFrameY is 3)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, NPC.position);
                        NPC.velocity.X = 2 * NPC.spriteDirection;
                        int damage = NPC.RedemptionNPCBuff().disarmed ? NPC.damage / 3 : NPC.damage;
                        Shoot(NPC.Center, ProjectileType<ShadeJavelin_Proj>(), damage,
                            RedeHelper.PolarVector(powerUp ? 19 : 14, (attacker.Center - NPC.Center).ToRotation() - (0.16f * NPC.spriteDirection)), SoundID.Item1, 0, powerUp ? 1 : 0);
                    }
                    if (AniFrameY > 5)
                    {
                        AniFrameY = 0;
                        NPC.frame.Y = 0;
                        AITimer = 0;

                        if (NPC.velocity.Y == 0 && NPC.Sight(attacker, NPC.GetVisionRange(), false, true))
                        {
                            NPC.LookAtEntity(attacker);
                            if (HasEyes && Main.rand.NextBool(2))
                                powerUp = true;
                            else
                                powerUp = false;
                        }
                        else
                            AIState = ActionState.Alert;
                    }
                }
                HeadOffsetY = SetHeadOffsetY(ref frameHeight);
                HeadOffsetX = SetHeadOffsetX(ref frameHeight);
                return;
            }
            powerUp = false;
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        private int AniFrameY;
        public override void FindFrame(int frameHeight)
        {
            if (HasEyes)
            {
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = Tendril1;
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[1] = Tendril2;
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[2] = Tendril3;

                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = -NPC.spriteDirection;
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[1] = -NPC.spriteDirection;
                NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[2] = -NPC.spriteDirection;

                NPCPhysChain chains = NPC.GetGlobalNPC<NPCPhysChain>();
                NPCPhysChain.ModifyChainPhysics(NPC, Tendril1, ref chains.bodyPhysChainPositions[0], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[0], NPC), new Vector2(-5, -16f));
                NPCPhysChain.ModifyChainPhysics(NPC, Tendril1, ref chains.bodyPhysChainPositions[1], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[1], NPC), new Vector2(0, 0));
                NPCPhysChain.ModifyChainPhysics(NPC, Tendril1, ref chains.bodyPhysChainPositions[2], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[2], NPC), new Vector2(-9, 16f));
            }

            HeadY = MaskType switch
            {
                MaskState.Angry => 1,
                MaskState.Happy => 2,
                _ => 0,
            };

            if (AIState is ActionState.Throw)
                return;
            AniFrameY = 0;

            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                    NPC.frame.Y = 0;
                else
                {
                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 5 or <= -5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 2 * frameHeight)
                            NPC.frame.Y = 0 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 2 * frameHeight;
            }
            HeadOffsetY = SetHeadOffsetY(ref frameHeight);
            HeadOffsetX = SetHeadOffsetX(ref frameHeight);
        }
        public override int SetHeadOffsetY(ref int frameHeight)
        {
            if (AIState is ActionState.Throw)
            {
                return AniFrameY switch
                {
                    4 => -2,
                    5 => -2,
                    _ => 0,
                };
            }
            else
            {
                return (NPC.frame.Y / frameHeight) switch
                {
                    1 => -2,
                    _ => 0,
                };
            }
        }
        public override int SetHeadOffsetX(ref int frameHeight)
        {
            if (AIState is ActionState.Throw)
            {
                return AniFrameY switch
                {
                    0 => 2,
                    1 => 2,
                    3 => -2,
                    4 => -4,
                    5 => -4,
                    _ => 0,
                };
            }
            return 0;
        }

        public int GetNearestNPC()
        {
            float nearestNPCDist = -1;
            int nearestNPC = -1;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == NPC.whoAmI || target.dontTakeDamage || target.type == NPCID.OldMan)
                    continue;

                if (!NPCLists.Soulless.Contains(target.type) && (target.lifeMax <= 5 || (!target.friendly && !NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[target.type])))
                    continue;

                if (nearestNPCDist != -1 && !(target.Distance(NPC.Center) < nearestNPCDist))
                    continue;

                nearestNPCDist = target.Distance(NPC.Center);
                nearestNPC = target.whoAmI;
            }

            return nearestNPC;
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = GetNearestNPC();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), false, true))
            {
                SoundEngine.PlaySound(SoundID.NPCHit48, NPC.position);
                NPC.target = gotPlayer;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
            if (Main.rand.NextBool(MaskType == MaskState.Angry ? 600 : 1800))
            {
                if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true))
                {
                    SoundEngine.PlaySound(SoundID.NPCHit48, NPC.position);
                    NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                    moveTo = NPC.FindGround(20);
                    AITimer = 0;
                    AIState = ActionState.Alert;
                }
                return;
            }
        }
        public void ChoosePersonality()
        {
            WeightedRandom<MaskState> choice = new(Main.rand);
            choice.Add(MaskState.Normal, .75);
            choice.Add(MaskState.Happy, 1);
            choice.Add(MaskState.Angry, .75);

            MaskType = choice;
            if (Main.rand.NextBool(10) && SubworldSystem.IsActive<SoullessSub>())
                HasEyes = true;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            Texture2D head = Request<Texture2D>("Redemption/NPCs/Soulless/Soulless_Masks").Value;
            Texture2D glow = Request<Texture2D>(NPC.ModNPC.Texture + "_Glow").Value;
            Texture2D throwAni = Request<Texture2D>(NPC.ModNPC.Texture + "_Throw").Value;
            Texture2D throwGlow = Request<Texture2D>(NPC.ModNPC.Texture + "_Throw_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int HeightH = head.Height / 3;
            int WidthH = head.Width / 3;
            int yH = HeightH * (int)MaskType;
            int xH = WidthH * HeadX;
            Rectangle rectH = new(xH, yH, WidthH, HeightH);
            if (AIState is ActionState.Throw)
            {
                int Height = throwAni.Height / 6;
                int y = Height * AniFrameY;
                Rectangle rect = new(0, y, throwAni.Width, Height);
                Vector2 origin = new(throwAni.Width / 2f, Height / 2f);
                spriteBatch.Draw(throwAni, NPC.Center - screenPos - new Vector2(0, 5), new Rectangle?(rect), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

                if (HasEyes)
                {
                    for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        Vector2 oldPos = NPC.oldPos[i];
                        spriteBatch.Draw(throwGlow, oldPos + NPC.Size / 2f - screenPos - new Vector2(0, 5), new Rectangle?(rect), Color.White * 0.5f, NPC.rotation, origin, NPC.scale, effects, 0);
                    }
                    spriteBatch.Draw(throwGlow, NPC.Center - screenPos - new Vector2(0, 5), new Rectangle?(rect), NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(head, NPC.Center - screenPos, new Rectangle?(rectH), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2 + new Vector2((NPC.spriteDirection == 1 ? -32 : -26) + (HeadOffsetX * NPC.spriteDirection), -8 + HeadOffsetY), NPC.scale, effects, 0);
            }
            else
            {
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - new Vector2(0, 2) - screenPos, NPC.frame, NPC.IsABestiaryIconDummy ? drawColor : NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

                if (HasEyes)
                {
                    for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    {
                        Vector2 oldPos = NPC.oldPos[i];
                        spriteBatch.Draw(glow, oldPos - new Vector2(0, 2) + NPC.Size / 2f - screenPos, NPC.frame, NPC.GetAlpha(Color.White) * 0.5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                    }
                    spriteBatch.Draw(glow, NPC.Center - new Vector2(0, 2) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                }

                spriteBatch.Draw(head, NPC.Center - screenPos, new Rectangle?(rectH), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == 1 ? -32 : -26, -8 + HeadOffsetY), NPC.scale, effects, 0);
            }
            return false;
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void OnKill()
        {
            if (HasEyes)
            {
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<ShadesoulNPC>(), Main.rand.NextFloat(0, 0.4f));
            }
            else if (Main.rand.NextBool(3))
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<ShadesoulNPC>(), Main.rand.NextFloat(0, 0.2f));
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<Shadesoul>(), 3));
            npcLoot.Add(ItemDropRule.ByCondition(new OutSoullessCondition(), ItemType<ShadesoulGateway>(), 10));
            npcLoot.Add(ItemDropRule.ByCondition(new KeyringCondition(), ItemType<PrisonKeyring>(), 10));
            npcLoot.Add(ItemDropRule.Food(ItemType<Shadeshake>(), 150));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Soulless")),
                new SoullessBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Soulless2"))
            });
        }
    }
}