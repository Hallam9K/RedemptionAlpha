using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Placeable.Trophies;
using Redemption.NPCs.Friendly;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.PreHM.EntombedAutomaton
{
    public class EntombedAutomaton : ModRedeNPC
    {
        public enum ActionState
        {
            StatueSpawn = -1,
            Idle,
            Wander,
            Alert,
            Block,
            Slash,
            Parry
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
            Main.npcFrameCount[NPC.type] = 15;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1,
                Position = new Vector2(18, 18),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            NPCSets.UsesGuardPoints[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 58;
            NPC.height = 76;
            NPC.damage = 40;
            NPC.friendly = false;
            NPC.defense = 15;
            NPC.lifeMax = 1200;
            NPC.HitSound = CustomSounds.MetalHit;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(0, 1, 0, 0);
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.rarity = 2;
            NPC.lavaImmune = true;
            NPC.Redemption().visionRange = 1200;
            NPC.RedemptionGuard().GuardPoints = NPC.lifeMax;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                RedeDraw.SpawnExplosion(NPC.Center, Color.Orange, scale: 2, shakeAmount: 10);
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
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<NiricBrassDust>());
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.MartianSaucerSpark);

                for (int i = 0; i < 5; i++)
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/EntombedAutomatonGore" + (i + 1)).Type, 1);
                Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/EntombedAutomatonGore4").Type, 1);
                for (int i = 0; i < 3; i++)
                {
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore6").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore7").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore8").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, RedeHelper.SpreadUp(10), Find<ModGore>("Redemption/AutomatonGore9").Type, 1);
                }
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
            if (AIState is ActionState.Block && NPC.frame.Y >= 11 && NPC.frame.Y <= 14 && !NPC.RedemptionGuard().GuardBroken)
            {
                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, CustomSounds.StoneHit, 0.25f, true, DustType<SlateRubbleDust>(), SoundID.NPCDeath43, 50, 1, NPC.lifeMax);

                if (AITimer >= 70)
                {
                    NPC.velocity.X = 0;

                    riposted = true;

                    for (int i = 0; i < 20; i++)
                    {
                        int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<DustSpark2>(), newColor: Color.IndianRed, Scale: 2f);
                        Main.dust[dust].velocity.Y = -2;
                        Main.dust[dust].velocity.X = 0;
                        Main.dust[dust].noGravity = true;
                    }
                    SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.position);
                    SoundEngine.PlaySound(CustomSounds.Reflect.WithPitchOffset(.5f), NPC.position);

                    SwapAnimation(SLASH_PREP);
                    AIState = ActionState.Parry;
                    TimerRand = 0;
                    AITimer = 0;

                    NPC.netUpdate = true;
                }
            }
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (!(AIState is ActionState.Block && NPC.frame.Y >= 11 && NPC.frame.Y <= 14 && !NPC.RedemptionGuard().GuardBroken))
                return;

            if (!ProjReflect.HostileReflectCheck(projectile, NPC, 10000) || ProjReflect.ProjBlockBlacklist(projectile, true))
                return;

            if (projectile.penetrate > 1)
                projectile.timeLeft = Math.Min(projectile.timeLeft, 1);
        }

        public override bool CheckActive() => false;

        private int runCooldown;
        private bool parried;
        private bool riposted;
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            bool parryActive = false;

            Vector2 hitboxOrigin = NPC.Center + new Vector2(42 * NPC.spriteDirection, 12);
            Rectangle SlashHitbox = new((int)hitboxOrigin.X - 85, (int)hitboxOrigin.Y - 8, 170, 16);

            switch (AIState)
            {
                case ActionState.StatueSpawn:
                    NPC.direction = (int)TimerRand;
                    NPC.spriteDirection = NPC.direction;

                    NPC.dontTakeDamage = true;

                    NPC.velocity *= 0;

                    int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<SlateRubbleDust>());
                    Main.dust[dust].velocity.X *= 0.5f;

                    if (AITimer++ == 60)
                    {
                        for (int i = 0; i < 15; i++)
                        {
                            int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateRubbleDust>(), Scale: 1.5f);
                        }

                        SoundEngine.PlaySound(CustomSounds.RockImpact, NPC.position);
                        crackOpacity += 1f;
                    }
                    if (AITimer == 120)
                    {
                        for (int i = 0; i < 15; i++)
                        {
                            int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateRubbleDust>(), Scale: 1.5f);
                            Main.dust[dustIndex2].velocity *= 2f;
                        }

                        SoundEngine.PlaySound(CustomSounds.RockImpact, NPC.position);
                        crackOpacity += 1f;
                    }
                    if (AITimer == 110)
                        SoundEngine.PlaySound(CustomSounds.CrumblingQuake, NPC.position);

                    if (AITimer >= 170)
                        crackOpacity += .1f;

                    if (AITimer >= 180)
                    {
                        NPC.dontTakeDamage = false;
                        for (int i = 0; i < 60; i++)
                        {
                            int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateRubbleDust>(), Scale: 2f);
                            Main.dust[dustIndex2].velocity *= 2f;
                        }

                        SoundEngine.PlaySound(CustomSounds.RockImpact.WithPitchOffset(-0.4f), NPC.position);

                        NPC.position.Y -= 14;
                        NPC.velocity = new Vector2(1 * NPC.spriteDirection, -3);

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    crackOpacity -= 0.02f;
                    crackOpacity = MathHelper.Clamp(crackOpacity, 0, 1);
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

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 0.8f, 8, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    AITimer++;

                    float speedBonus = riposted ? 2 : 1;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    if (NPC.DistanceSQ(attacker.Center) < 100 * 100)
                    {
                        NPCHelper.HorizontallyMove(NPC, NPCHelper.RunAwayVector(NPC, attacker), 0.08f, 2f + speedBonus, 6, 6, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    }
                    else if (NPC.DistanceSQ(attacker.Center) > 120 * 120 || !NPC.Sight(attacker, -1, false, true))
                    {
                        NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.08f, 3f + speedBonus, 6, 6, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    }
                    else
                    {
                        if (NPC.velocity.X < 1 && NPC.velocity.X > -1)
                            NPC.LookAtEntity(attacker);

                        if (NPC.velocity.Y == 0)
                            NPC.velocity.X *= .7f;

                        if (AITimer % 10 == 0 && !Main.rand.NextBool(3))
                        {
                            SwapAnimation(SLASH_PREP);
                            NPC.velocity.X = 0;
                            AITimer = 0;
                            AIState = ActionState.Slash;
                            NPC.netUpdate = true;
                            break;
                        }
                    }

                    if (aniType != IDLE && NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (AITimer % 180 == 0 && Main.rand.NextBool())
                    {
                        SwapAnimation(BLOCK);
                        NPC.velocity.X = 0;
                        AITimer = 0;
                        AIState = ActionState.Block;
                        NPC.netUpdate = true;
                        break;
                    }
                    break;
                case ActionState.Block:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0;

                    if (AITimer++ >= 240)
                    {
                        SwapAnimation(BLOCK_END, true);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Slash:
                    NPC.Redemption().ignoreNewTargeting = true;
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.8f;

                    if (AITimer++ == 30)
                    {
                        parried = false;

                        SwapAnimation(SLASH, true);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;

                        SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(-0.5f).WithVolumeScale(0.6f), NPC.position);

                        NPC.velocity.X += 4 * NPC.spriteDirection;
                    }

                    if (AITimer >= 33 && AITimer <= 36)
                    {
                        ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                        DamageInHitbox(SlashHitbox, NPC.damage, 6f, parried, 10);
                    }

                    if (AITimer >= 50)
                    {
                        SwapAnimation(IDLE);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Parry:
                    NPC.Redemption().ignoreNewTargeting = true;
                    NPC.LookAtEntity(attacker);
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.8f;

                    if (aniType == SLASH_PREP)
                        NPC.frameCounter++;

                    if (AITimer++ == 15)
                    {
                        parried = false;

                        SwapAnimation(SLASH, true);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;

                        SoundEngine.PlaySound(CustomSounds.Slice5.WithPitchOffset(-0.5f).WithVolumeScale(0.6f), NPC.position);

                        NPC.velocity.X += 12 * NPC.spriteDirection;
                    }

                    if (AITimer >= 17 && AITimer <= 20)
                    {
                        ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                        DamageInHitbox(SlashHitbox, NPC.damage, 6f, parried, 10);
                    }

                    if (AITimer >= 40)
                    {
                        SwapAnimation(IDLE);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
            }
            NPC.Redemption().CreateParryWindow(SlashHitbox, ref parryActive);

            if (riposted && Main.rand.NextBool(4))
            {
                int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<DustSpark2>(), newColor: Color.IndianRed, Scale: 2f);
                Main.dust[dust].velocity.Y = -2;
                Main.dust[dust].velocity.X = 0;
                Main.dust[dust].noGravity = true;
            }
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
                        if (NPC.velocity.X >= -0.01f && NPC.velocity.X <= 0.01f)
                            NPC.frame.Y = 8;
                        else
                        {
                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter is >= 5 or <= -5)
                            {
                                if ((NPC.frameCounter < 0 && NPC.spriteDirection == -1) || (NPC.frameCounter >= 0 && NPC.spriteDirection == 1))
                                    NPC.frame.Y++;
                                else
                                    NPC.frame.Y--;

                                NPC.frameCounter = 0;

                                if (NPC.frame.Y == 2 || NPC.frame.Y == 6)
                                    SoundEngine.PlaySound(CustomSounds.RockImpact.WithPitchOffset(-1f).WithVolumeScale(0.1f), NPC.position);

                                if (NPC.frame.Y < 0)
                                    NPC.frame.Y = 7;
                                if (NPC.frame.Y > 7)
                                    NPC.frame.Y = 0;
                            }
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.01f;
                        NPC.frame.Y = 0;
                    }
                    break;
                case BLOCK:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 8)
                        NPC.frame.Y = 8;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 14)
                            NPC.frame.Y = 13;
                    }
                    break;
                case BLOCK_END:
                    NPC.rotation = 0;
                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y--;
                        if (NPC.frame.Y < 8)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(IDLE);
                        }
                    }
                    break;
                case SLASH or SLASH_PREP:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 15)
                        NPC.frame.Y = 15;

                    if (NPC.frameCounter++ >= (aniType == SLASH_PREP ? 7 : 3))
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;

                        if (aniType == SLASH_PREP && NPC.frame.Y > 15 + 3)
                        {
                            NPC.frame.Y = 15 + 3;
                        }

                        if (NPC.frame.Y > 22)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(IDLE);
                        }
                    }
                    break;
            }
        }
        public int aniType;
        const short IDLE = 0, BLOCK = 1, BLOCK_END = 2, SLASH_PREP = 3, SLASH = 4;
        private void SwapAnimation(int type = 0, bool noResetFrame = false)
        {
            if (!noResetFrame)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = 0;
            }
            aniType = type;
        }

        Asset<Texture2D> slashTex;
        Asset<Texture2D> statueTex;
        float crackOpacity;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            slashTex ??= Request<Texture2D>(Texture + "_Slash");
            statueTex ??= Request<Texture2D>(Texture + "_Statue");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;

            Rectangle rect = TextureAssets.Npc[Type].Frame(1, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2 + new Vector2(-21 * NPC.spriteDirection, 9);

            if (AIState == ActionState.StatueSpawn)
            {
                float shakeAmt = AITimer / 120f;
                Vector2 shake = RedeHelper.Spread(shakeAmt);

                rect = statueTex.Frame(1, 2, 0, 0);
                origin = rect.Size() / 2 + new Vector2(-21 * NPC.spriteDirection, 9);
                spriteBatch.Draw(statueTex.Value, pos - new Vector2(0, 14) - screenPos + shake, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                rect = statueTex.Frame(1, 2, 0, 1);
                spriteBatch.Draw(statueTex.Value, pos - new Vector2(0, 14) - screenPos + shake, rect, NPC.ColorTintedAndOpacity(drawColor) * crackOpacity, NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            if (NPC.frame.Y >= 15)
            {
                rect = slashTex.Frame(1, 8, 0, NPC.frame.Y - 15);
                origin = rect.Size() / 2 + new Vector2(-28 * NPC.spriteDirection, 9);

                spriteBatch.Draw(slashTex.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

            return false;
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, true))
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
        public override void OnKill()
        {
            if (!RedeBossDowned.downedEntombedAutomaton)
            {
                RedeBossDowned.downedEntombedAutomaton = true;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.WorldData);
            }

            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(1.6f, 2.4f));
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<EntombedAutomatonFigurine>()));

            npcLoot.Add(ItemDropRule.Common(ItemType<GathicStone>(), 1, 50, 70));
            npcLoot.Add(ItemDropRule.Common(ItemType<GraveSteelAlloy>(), 1, 8, 16));
            npcLoot.Add(ItemDropRule.Common(ItemType<NiricPipe>(), 1, 6, 10));

            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>()));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], true);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundSnow,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.EntombedAutomaton"))
            });
        }
    }
}