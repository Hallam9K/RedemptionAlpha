using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Placeable.Tiles;
using Redemption.NPCs.Friendly;
using Redemption.Projectiles.Hostile;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace Redemption.NPCs.PreHM
{
    public class AncientGladestoneGolem : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Threatened,
            PillarAttack,
            PillarJump
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];

        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 12;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1f,
                Position = new Vector2(0, 30),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            NPCSets.UsesGuardPoints[Type] = true;
            ElementID.NPCEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 54;
            NPC.height = 80;
            NPC.damage = 35;
            NPC.friendly = false;
            NPC.defense = 10;
            NPC.lifeMax = 125;
            NPC.HitSound = SoundID.DD2_WitherBeastCrystalImpact;
            NPC.DeathSound = SoundID.NPCDeath3;
            NPC.value = 5000;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            Banner = NPC.type;
            BannerItem = ItemType<AncientGladestoneGolemBanner>();
            NPC.RedemptionGuard().GuardPoints = NPC.lifeMax / 4;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
            NPC.Redemption().visionRange = 800;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 10; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Stone, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 8; i++)
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/AncientGladestoneGolemGore" + (i + 1)).Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Stone, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                SoundEngine.PlaySound(SoundID.Zombie63, NPC.position);
                AITimer = 0;
                AIState = ActionState.Threatened;
            }
        }
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (item.pick > 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.StoneHit, NPC.position);
                modifiers.FlatBonusDamage += item.pick / 2;
            }
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (!NPC.RedemptionGuard().GuardBroken)
            {
                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.DD2_WitherBeastCrystalImpact, .1f, false, DustID.Stone, default, 20, 2, 10);
            }
            else
                modifiers.FinalDamage *= 2;
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public int runCooldown;
        public override void OnSpawn(IEntitySource source)
        {
            TimerRand = Main.rand.Next(120, 280);
        }
        public override void AI()
        {
            Entity attacker = Attacker();
            NPC.LookByVelocity();

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.5f;
                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(15);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    int gotPlayer = NPC.FindClosestPlayer();
                    if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, true))
                    {
                        SoundEngine.PlaySound(SoundID.Zombie63, NPC.position);
                        NPC.target = gotPlayer;
                        moveTo = NPC.FindGround(15);
                        AITimer = 0;
                        AIState = ActionState.Threatened;
                        NPC.netUpdate = true;
                    }
                    if (NPC.lavaWet && Main.rand.NextBool(250) && NPC.velocity.Y == 0)
                    {
                        AITimer = 0;
                        NPC.frame.Y = 0;
                        AIState = ActionState.PillarJump;
                        NPC.netUpdate = true;
                    }
                    break;

                case ActionState.Wander:
                    gotPlayer = NPC.FindClosestPlayer();
                    if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, true))
                    {
                        SoundEngine.PlaySound(SoundID.Zombie63, NPC.position);
                        NPC.target = gotPlayer;
                        moveTo = NPC.FindGround(15);
                        AITimer = 0;
                        AIState = ActionState.Threatened;
                        NPC.netUpdate = true;
                    }

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 280);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 30, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.1f, 1, 10, 2, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Threatened:
                    if (NPC.ThreatenedCheck(ref runCooldown))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 30, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.1f, 3, 10, 1, NPC.Center.Y > attacker.Center.Y, attacker);

                    NPC.DamageAttackers(0, 7);

                    if (Main.rand.NextBool(100) && NPC.velocity.Y == 0)
                    {
                        int tilePosY = BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16);
                        int dist = (tilePosY * 16) - (int)attacker.Center.Y;

                        NPC.frame.Y = 0;

                        if (NPC.DistanceSQ(attacker.Center) < 300 * 300 && dist < 140 && attacker.active)
                            AIState = ActionState.PillarAttack;
                        else
                            AIState = ActionState.PillarJump;
                        NPC.netUpdate = true;
                    }
                    break;

                case ActionState.PillarAttack:
                    if (NPC.ThreatenedCheck(ref runCooldown))
                        AIState = ActionState.Wander;

                    NPC.velocity.X = 0;
                    break;

                case ActionState.PillarJump:
                    if (NPC.ThreatenedCheck(ref runCooldown))
                        AIState = ActionState.Wander;
                    break;
            }
            CustomFrames(88);
        }
        private void CustomFrames(int frameHeight)
        {
            Entity attacker = Attacker();
            switch (AIState)
            {
                case ActionState.PillarAttack:
                    NPC.rotation = NPC.velocity.X * 0.05f;
                    NPC.frame.X = NPC.frame.Width;
                    NPC.frameCounter++;
                    if (NPC.frameCounter > 5)
                    {
                        NPC.frame.Y += frameHeight;
                        NPC.frameCounter = 0;
                        if (NPC.frame.Y == frameHeight)
                        {
                            SoundEngine.PlaySound(SoundID.Zombie64, NPC.position);
                            int tilePosY = BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16);
                            Shoot(new Vector2(attacker.Center.X, (tilePosY * 16) + 55), ProjectileType<AncientGladestonePillar>(), NPC.damage, Vector2.Zero);
                        }
                        if (NPC.frame.Y == 7 * frameHeight)
                        {
                            SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                        }
                        if (NPC.frame.Y > 9 * frameHeight)
                            AIState = ActionState.Threatened;
                    }
                    return;
                case ActionState.PillarJump:
                    NPC.rotation = NPC.velocity.X * 0.05f;
                    NPC.frame.X = NPC.frame.Width;
                    if (NPC.frame.Y < 6 * frameHeight) { NPC.velocity.X = 0; }
                    NPC.frameCounter++;
                    if (NPC.frameCounter > 5)
                    {
                        NPC.frame.Y += frameHeight;
                        NPC.frameCounter = 0;
                        if (NPC.frame.Y == frameHeight)
                        {
                            SoundEngine.PlaySound(SoundID.Zombie64, NPC.position);
                            int tilePosY = BaseWorldGen.GetFirstTileFloor((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16);
                            Shoot(new Vector2(NPC.Center.X, (tilePosY * 16) + 55), ProjectileType<AncientGladestonePillar>(), NPC.damage, Vector2.Zero);
                        }
                        if (NPC.frame.Y == 6 * frameHeight)
                            NPC.velocity.X += NPC.spriteDirection == 1 ? Main.rand.Next(2, 7) : Main.rand.Next(-7, -2);
                        if (NPC.frame.Y == 7 * frameHeight)
                        {
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                        }
                        if (NPC.frame.Y > 9 * frameHeight)
                            AIState = ActionState.Threatened;
                    }
                    return;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (Main.netMode != NetmodeID.Server)
                NPC.frame.Width = TextureAssets.Npc[NPC.type].Width() / 2;
            if (AIState is ActionState.PillarAttack or ActionState.PillarJump)
                return;
            NPC.frame.X = 0;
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
                        if (NPC.frame.Y > 11 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                if (NPC.velocity.Y < 0)
                    NPC.frame.Y = 3 * frameHeight;
                else
                    NPC.frame.Y = 10 * frameHeight;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
        public override void OnKill()
        {
            if (Main.rand.NextBool(2))
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(0.4f, 0.8f));
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<GathicGladestone>(), 1, 4, 14));
            npcLoot.Add(ItemDropRule.Common(ItemType<AncientDirt>(), 1, 2, 8));
            npcLoot.Add(ItemDropRule.Common(ItemID.NightVisionHelmet, 30));
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>(), 2));
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            float baseChance = SpawnCondition.Cavern.Chance;
            float multiplier = TileLists.AncientTileArray.Contains(Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY).TileType) ? .04f : 0.006f;

            return baseChance * multiplier;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], false, 25);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AncientGladestoneGolem"))
            });
        }
    }
}