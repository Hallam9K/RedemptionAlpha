using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Projectiles.Hostile;
using Redemption.Textures;
using ReLogic.Content;
using ReLogic.Utilities;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ModLoader.Utilities;

namespace Redemption.NPCs.Bastion
{
    public class CinderWitness : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Open,
            Firing,
            Hired = 20,
            EymenVictim = 21,
            ReturnPortal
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
            Main.npcFrameCount[NPC.type] = 3;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Demon);
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            NPCSets.UsesGuardPoints[Type] = true;
            ElementID.NPCArcane[Type] = true;
            ElementID.NPCFire[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 9000;
            NPC.damage = 75;
            NPC.defense = 90;
            NPC.knockBackResist = 0f;
            NPC.value = 0;
            NPC.width = 30;
            NPC.height = 50;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.rarity = 1;
            NPC.HitSound = SoundID.DD2_WitherBeastCrystalImpact;
            NPC.DeathSound = SoundID.NPCDeath43;
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };
            Banner = NPC.type;
            BannerItem = ItemType<CinderWitnessBanner>();

            NPC.Redemption().visionRange = 1200;
            NPC.Redemption().EvEDamageScale = 6;
            NPC.RedemptionGuard().GuardPoints = NPC.lifeMax / 4;

            DialogueBoxStyle = DEMON;

            if (RedeQuest.DemonHireable || RedeQuest.BastionDefend)
            {
                NPC.friendly = true;
                NPC.dontTakeDamage = true;
            }
        }

        public override void OnSpawn(IEntitySource source)
        {
            randomInstanceTimerOffset = Main.rand.Next(120);
        }

        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        // Hiring
        public bool Hired;
        public override bool CheckActive() => !Hired;
        public override bool CanChat() => (RedeQuest.DemonHireable || (Hired && RedeQuest.nozaVar == 7)) && AIState is not ActionState.Firing and not ActionState.Open;
        public override string GetChat() => "...";
        public override bool NeedSaving() => Hired;
        public override void LoadData(TagCompound tag)
        {
            Hired = tag.GetBool("Hired");
        }
        public override void SaveData(TagCompound tag)
        {
            tag["Hired"] = Hired;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Hired);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Hired = reader.ReadBoolean();
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (!NPC.RedemptionGuard().GuardBroken)
            {
                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.DD2_WitherBeastCrystalImpact, .1f, false, DustID.GoldCoin, default, 20, 2, 1000);
            }

            if (Hired)
                modifiers.FinalDamage *= .5f;
        }
        //

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 2; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/CinderWitnessGore" + (i + 1)).Type, 1);

                    if (!NPC.RedemptionGuard().GuardBroken)
                    {
                        for (int i = 2; i < 7; i++)
                            Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/CinderWitnessGore" + (i + 1)).Type, 1);
                    }
                }
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Torch, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Torch);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                moveTo = NPC.Center;
                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.Open;
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.CinderWitnessOpen, NPC.Center);

                NPC.netUpdate = true;
            }
        }

        private SlotId _flightSound = SlotId.Invalid;
        private float _soundVolumeFadeProgress;

        private int runCooldown;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 1 * NPC.Opacity, .5f * NPC.Opacity, .2f * NPC.Opacity);

            Entity attacker = Attacker();

            NPC.LookByVelocity();
            NPC.rotation = NPC.velocity.X * 0.05f;

            if (Hired && RedeQuest.nozaVar is 5 or 6 or 9)
            {
                AITimer = 0;
                AIState = ActionState.ReturnPortal;
                Hired = false;
                NPC.netUpdate = true;
            }

            switch (AIState)
            {
                case ActionState.Idle:
                    if (shellOpeningProgress > 0f)
                    {
                        shellOpeningProgress -= 1f / 20f;

                        if (shellOpeningProgress < 0f)
                        {
                            shellOpeningProgress = 0f;
                        }
                    }

                    if (Hired)
                    {
                        AIState = ActionState.Hired;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.velocity *= 0.9f;
                    if (AITimer++ >= TimerRand)
                    {
                        bool foundPos = false;
                        int attempts = 0;
                        while (!foundPos && attempts++ < 100)
                        {
                            moveTo = NPC.Center + RedeHelper.PolarVector(Main.rand.Next(60, 300), RedeHelper.RandomRotation());
                            if (Collision.CanHitLine(NPC.position, NPC.width, NPC.height, moveTo - (NPC.Size / 2), NPC.width, NPC.height))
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
                    if (shellOpeningProgress > 0f)
                    {
                        shellOpeningProgress -= 1f / 20f;

                        if (shellOpeningProgress < 0f)
                        {
                            shellOpeningProgress = 0f;
                        }
                    }

                    if (AITimer++ >= TimerRand || NPC.DistanceSQ(moveTo) < 40 * 40)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 300);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.Move(moveTo, 4, 40);
                    SightCheck();
                    break;

                case ActionState.Open:
                    if (RedeQuest.BastionDefendEvent)
                        NPC.dontTakeDamage = false;

                    if (AITimer == 0)
                    {

                    }

                    if (shellOpeningProgress < 1f)
                    {
                        shellOpeningProgress += 1f / 20f;

                        if (shellOpeningProgress > 1f)
                        {
                            shellOpeningProgress = 1f;
                        }
                    }

                    SightCheck(true);
                    int deAggro = 1400;
                    if (Hired || (RedeQuest.eymenVar == 8 && NPC.Center.X < Main.worldSurface * 16))
                    {
                        deAggro = 9999;
                        NPC.noTileCollide = true;
                    }
                    if (NPC.ThreatenedCheck(ref runCooldown, 600, 0, deAggro))
                    {
                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    AITimer++;
                    if (AITimer >= 180)
                    {
                        AIState = ActionState.Firing;

                        AITimer = 0;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    bool canSee = NPC.Sight(attacker, -1, false, true, true);
                    if (NPC.DistanceSQ(attacker.Center) < 250 * 250 && canSee)
                        NPC.Move(attacker.Center + new Vector2(-100 * NPC.spriteDirection, 100), 8, 20, false, true);
                    else if (NPC.DistanceSQ(attacker.Center) >= 500 * 500 || !canSee)
                        NPC.Move(attacker.Center - new Vector2(-100 * NPC.spriteDirection, 100), 12, 40);
                    else if (canSee)
                        NPC.velocity *= 0.98f;
                    break;
                case ActionState.Firing:
                    if (shineStrength < 1f)
                    {
                        shineStrength += 1f / 60f;

                        if (shineStrength > 1f)
                        {
                            shineStrength = 1f;
                        }
                    }

                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 600))
                    {
                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (AITimer >= 90 && AITimer % 10 == 0)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, NPC.Center);

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            Vector2 shotVelocity = new Vector2(0f, -10f).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));

                            int damage = NPC.damage;
                            int type = ProjectileType<CinderWitnessBolt_Proj>();
                            Shoot(NPC.Center, type, damage, shotVelocity, knockback: 2);
                        }
                    }
                    canSee = NPC.Sight(attacker, -1, false, true, true);
                    if (NPC.DistanceSQ(attacker.Center) < 250 * 250 && canSee)
                        NPC.Move(attacker.Center + new Vector2(-100 * NPC.spriteDirection, 100), 8, 20, false, true);
                    else if (NPC.DistanceSQ(attacker.Center) >= 500 * 500 || !canSee)
                        NPC.Move(attacker.Center - new Vector2(-100 * NPC.spriteDirection, 100), 12, 40);
                    else if (canSee)
                        NPC.velocity *= 0.98f;

                    AITimer++;

                    if (AITimer >= 330)
                    {
                        AITimer = 0;

                        TimerRand = 0;
                        AIState = ActionState.Open;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Hired:

                    NPC.noTileCollide = false;
                    NPC.velocity *= 0.9f;

                    float overlapVelocity2 = 0.2f;
                    foreach (NPC other in Main.ActiveNPCs)
                    {
                        if (other.whoAmI != NPC.whoAmI && NPCLists.Demon.Contains(other.type) && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width + 40)
                        {
                            if (NPC.position.X < other.position.X)
                                NPC.velocity.X -= overlapVelocity2;
                            else
                                NPC.velocity.X += overlapVelocity2;
                        }
                    }

                    SightCheck();
                    break;

                case ActionState.EymenVictim:
                    NPC.velocity *= 0.9f;

                    Eymen.DemonIntroAI(NPC);
                    break;

                case ActionState.ReturnPortal:
                    NPC.velocity *= 0f;

                    if (AITimer++ == 5)
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<DemonPortal>(), 0, 1500, 0, NPC.whoAmI);

                    if (AITimer >= 60)
                        NPC.alpha += 2;

                    if (NPC.alpha >= 255)
                        NPC.active = false;
                    break;
            }

            if (AIState is ActionState.Open or ActionState.Firing)
            {
                if (_soundVolumeFadeProgress > 0f)
                {
                    _soundVolumeFadeProgress -= 1f / 40f;

                    if (_soundVolumeFadeProgress < 0f)
                    {
                        _soundVolumeFadeProgress = 0f;
                    }
                }

                if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_flightSound, out _))
                {
                    NPCAudioTracker tracker = new(NPC);
                    _flightSound = SoundEngine.PlaySound(CustomSounds.CinderWitnessScream, NPC.Center, soundInstance => SoundUpdateCallback(tracker, soundInstance));
                }
            }
            else
            {
                if (_soundVolumeFadeProgress < 1f)
                {
                    _soundVolumeFadeProgress += 1f / 40f;

                    if (_soundVolumeFadeProgress > 1f)
                    {
                        _soundVolumeFadeProgress = 1f;
                    }
                }
            }

            shellOpening = Helpers.MiscHelper.SinOvershootLerp(0f, 1f, shellOpeningProgress);

            if (AIState != ActionState.Firing && shineStrength > 0f)
            {
                shineStrength -= 1f / 20f;

                if (shineStrength < 0f)
                {
                    shineStrength = 0f;
                }
            }
        }

        private bool SoundUpdateCallback(NPCAudioTracker tracker, ActiveSound soundInstance)
        {
            soundInstance.Position = NPC.Center;
            soundInstance.Volume = MathHelper.Clamp(1f - _soundVolumeFadeProgress, 0f, 1f);
            return tracker.IsActiveAndInGame();
        }

        private void SightCheck(bool focused = false)
        {
            if (RedeQuest.DemonHireable || RedeQuest.BastionDefend)
            {
                int gotNPC2 = SSBase.GetNearestNPC(NPC, 10);
                if (gotNPC2 != -1 && NPC.Sight(Main.npc[gotNPC2], NPC.GetVisionRange() / (focused ? 10 : .5f), false, false))
                {
                    if (NPC.TranslatedTargetIndex != gotNPC2)
                    {
                        if (!focused)
                        {
                            AITimer = 0;
                            TimerRand = 0;
                        }
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.CinderWitnessOpen, NPC.Center);

                        moveTo = NPC.Center;
                        AIState = ActionState.Open;
                    }
                    NPC.target = Main.npc[gotNPC2].WhoAmIToTargettingIndex;
                    NPC.netUpdate = true;
                }
                return;
            }
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange() / (focused ? 10 : 1), false, true))
            {
                if (NPC.target != gotPlayer)
                {
                    if (!focused)
                    {
                        AITimer = 0;
                        TimerRand = 0;
                    }
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.CinderWitnessOpen, NPC.Center);

                    moveTo = NPC.Center;
                    AIState = ActionState.Open;
                }
                NPC.target = gotPlayer;
                NPC.netUpdate = true;
                return;
            }
            bool lineOfSight = RedeQuest.eymenVar != 8 && !RedeQuest.BastionRaidEvent;

            int gotNPC = SSBase.GetNearestNPC(NPC, 8, !NPC.friendly);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), false, lineOfSight))
            {
                if (NPC.TranslatedTargetIndex != gotNPC)
                {
                    if (!focused)
                    {
                        AITimer = 0;
                        TimerRand = 0;
                    }
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.CinderWitnessOpen, NPC.Center);

                    moveTo = NPC.Center;
                    AIState = ActionState.Open;
                }
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                NPC.netUpdate = true;
                return;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 3 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        Asset<Texture2D> glow;
        Asset<Texture2D> shell_bottomLeft;
        Asset<Texture2D> shell_bottomRight;
        Asset<Texture2D> shell_topLeft;
        Asset<Texture2D> shell_topRight;

        float shineStrength;
        float shellOpeningProgress = 0f;
        float shellOpening = 0f;

        private int randomInstanceTimerOffset = 0;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            glow ??= Request<Texture2D>(Texture + "_Glow");
            shell_bottomLeft ??= Request<Texture2D>(Texture + "_ShellBL");
            shell_bottomRight ??= Request<Texture2D>(Texture + "_ShellBR");
            shell_topLeft ??= Request<Texture2D>(Texture + "_ShellTL");
            shell_topRight ??= Request<Texture2D>(Texture + "_ShellTR");

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 coreOrigin = new(NPC.frame.Width / 2 + 11 * NPC.spriteDirection, NPC.frame.Height / 2 + 1);

            float idleFloat = (float)Math.Sin((Main.GlobalTimeWrappedHourly + randomInstanceTimerOffset) * 1f);

            Vector2 drawPos = NPC.Center + new Vector2(0f, 10f * idleFloat);

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, drawPos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, coreOrigin, NPC.scale, effects, 0);

            spriteBatch.Draw(glow.Value, drawPos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, coreOrigin, NPC.scale, effects, 0);

            if (!NPC.RedemptionGuard().GuardBroken)
            {
                float shellFloatOffset = (float)Math.Sin((Main.GlobalTimeWrappedHourly + randomInstanceTimerOffset) * 2f) * shellOpening;
                Vector2 shellVector = new Vector2(0f, 2f + -20f * shellOpening + 5f * shellFloatOffset) * shellOpening;

                float shellWidthModifier = NPC.spriteDirection == -1 ? 0f : 1f;

                spriteBatch.Draw(shell_bottomLeft.Value, drawPos - screenPos + new Vector2(2f * NPC.spriteDirection, -6f) + shellVector.RotatedBy(MathHelper.ToRadians(-105f * -NPC.spriteDirection)), null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(shell_bottomLeft.Width() - shell_bottomLeft.Width() * shellWidthModifier, 0f), NPC.scale, effects, 0);
                spriteBatch.Draw(shell_bottomRight.Value, drawPos - screenPos + new Vector2(0f, -6f) + shellVector.RotatedBy(MathHelper.ToRadians(105f * -NPC.spriteDirection)), null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(shell_bottomRight.Width() * shellWidthModifier, 0f), NPC.scale, effects, 0);

                spriteBatch.Draw(shell_topLeft.Value, drawPos - screenPos + new Vector2(-2f * NPC.spriteDirection, 0f) + shellVector.RotatedBy(MathHelper.ToRadians(-75f * -NPC.spriteDirection)), null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(shell_topLeft.Width() - shell_topLeft.Width() * shellWidthModifier, shell_topLeft.Height()), NPC.scale, effects, 0);
                spriteBatch.Draw(shell_topRight.Value, drawPos - screenPos + new Vector2(10f * NPC.spriteDirection, 0f) + shellVector.RotatedBy(MathHelper.ToRadians(75f * -NPC.spriteDirection)), null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(shell_topRight.Width() * shellWidthModifier, shell_topRight.Height()), NPC.scale, effects, 0);
            }

            if (shineStrength <= 0)
                return false;
            Asset<Texture2D> flare = CommonTextures.BigFlare;
            float scale = .5f * shineStrength * Main.rand.NextFloat(.8f, 1.2f);
            spriteBatch.Draw(flare.Value, drawPos - screenPos, null, NPC.GetAlpha(new Color(255, 213, 105).WithAlpha(0)) * shineStrength * Main.rand.NextFloat(.9f, 1f), 0, flare.Size() / 2, scale, 0, 0);

            return false;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Food(ItemType<DevilCake>(), 150));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CustomCollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], false, 5);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.CinderWitness").Value)
            });
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!RedeBossDowned.GoldenGateway || NPC.AnyNPCs(Type))
                return 0;
            float baseChance = SpawnCondition.Underworld.Chance;
            float questMulti = RedeQuest.DemonHireable ? 15 : 1;

            return baseChance * .01f * questMulti;
        }
    }
}