using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Kingdom;
using Redemption.Particles;
using Redemption.Tiles.Plants;
using Redemption.UI;
using Redemption.WorldGeneration;
using ReLogic.Utilities;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        public enum ActionState
        {
            PlayerKilled = -1,
            Start,
            Idle,
            Wall_Idle,
            MidairMove,
            GuardBroken,
            // Physical
            ChargeSlash,
            DrillRush,
            RapidStabs,
            EmeraldGreatblade,
            ForwardSpike,
            DownwardThrust,
            EmeraldGrab,
            RapidDrillRush,
            // Magical
            EmeraldSlab,
            EmeraldWardTrap,
            EmeraldStream,
            PsychicSlash,
            CastBarrier,
            EmeraldGleam,
            TimeBubble,
            ThrowBasalts,
            GiantEmeraldPillar,
            EmeraldSkewer,
            ChronoBlitz,
            ChronoBlitzLite,
            // Phase
            Phase2Transition,
            Phase3Transition,
            //Desperation
            Desperation_EmeraldGreatblade,
            Desperation_GiantEmeraldPillar,
            Desperation_ChronoArmada,
            Desperation_EmeraldGleam,
            Desperation_RapidDrillRush,
            Desperation_EmeraldSlab,
            Desperation_TimeBubble,
            // Defeat
            Defeat
        }

        #region Fields
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float AttackVariant => ref NPC.ai[3];

        private Vector2 oldVelocity;
        public Vector2[] oldPos = new Vector2[7];
        public float[] oldRot = new float[7];

        public Vector2[] oldPillarPos = new Vector2[7];
        public float[] oldPillarRot = new float[7];

        private static readonly SoundStyle voice = CustomSounds.CuteVoice with { Pitch = -0.8f };

        private SlotId _slideSound = SlotId.Invalid;

        public int phase;

        private Vector2 shootDirection;
        private Vector2 targetOffset;
        private Vector2 targetPos;
        private bool parried;
        private bool wackyRotation;
        private bool gleamFlare;
        private float clockTimer;
        int magicCooldown;
        bool halfHealth;
        int drillHitStun;
        public bool skipMusic;

        public int GuardPointMax;
        #endregion

        public override void SetDefaults()
        {
            NPC.lifeMax = 800000;
            NPC.defense = 250;
            NPC.damage = 230;
            NPC.width = 28;
            NPC.height = 52;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 10f;
            NPC.SpawnWithHigherTime(30);
            NPC.value = Item.buyPrice(0, 20, 0, 0);
            NPC.boss = true;
            NPC.Redemption().EvEDamageScale = 10;
            NPC.BossBar = GetInstance<FoolBoss_P2_HealthBar>();
            GuardPointMax = NPC.lifeMax / 50;
            NPC.RedemptionGuard().GuardBroken = true;

            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool2B");

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Arcane] *= .9f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Blood] *= 1.1f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= 0.8f;
        }
        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = NPC.Hitbox;
        }

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (phase <= 0 && NPC.life <= NPC.lifeMax / 2)
                modifiers.FinalDamage *= 0.1f;
            if (phase <= 1 && NPC.life <= NPC.lifeMax / 10)
                modifiers.SetMaxDamage(1);

            if (NPC.RedemptionGuard().GuardPoints >= 0 && !NPC.RedemptionGuard().GuardBroken)
            {
                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo n) => NPC.RedemptionGuard().GuardHit(ref n, NPC, SoundID.DD2_WitherBeastCrystalImpact, .25f, false, DustID.Stone, CustomSounds.EarthBoom, 10, 1, 50000);
            }
        }
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (aniType != COUNTER_STANCE)
                return;

            if (item.noMelee || item.damage <= 0)
                return;

        }
        private readonly List<int> projBlocked = new();
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (ProjectileID.Sets.CultistIsResistantTo[projectile.type])
                modifiers.FinalDamage *= .75f;

            if (aniType != COUNTER_STANCE)
                return;
        }
        public override bool ModifyCollisionData(Rectangle victimHitbox, ref int immunityCooldownSlot, ref MultipliableFloat damageMultiplier, ref Rectangle npcHitbox)
        {
            if (aniType == DRILLRUSH)
                npcHitbox = new((int)(NPC.Center.X - NPC.width / 2), (int)(NPC.Center.Y - NPC.width / 2), NPC.width, NPC.width);

            return base.ModifyCollisionData(victimHitbox, ref immunityCooldownSlot, ref damageMultiplier, ref npcHitbox);
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            if (aniType == DRILLRUSH)
                return true;

            return false;
        }
        public override bool CanHitNPC(NPC target)
        {
            if (aniType == DRILLRUSH)
                return true;

            return false;
        }
        public override bool SpecialNPCTargets(NPC target)
        {
            return NPC.type == NPCType<BloodSkeleton>() || NPC.type == NPCType<BloodAmalgam>() || NPC.type == NPCType<BloodskullGhost>() || NPC.type == NPCType<SpineTentacle_Large>() || NPC.type == NPCType<SpineTentacle_Small>() || NPC.type == NPCType<BloodBludgeon>();
        }
        private void SlashHitVisuals(Entity target)
        {
            SoundEngine.PlaySound(CustomSounds.Slash2, target.position);
            if (target is Player player)
                player.RedemptionScreen().ScreenShakeIntensity += 5;

            Vector2 directionTo = target.DirectionTo(NPC.Center);
            for (int i = 0; i < 4; i++)
                Dust.NewDustPerfect(target.Center + directionTo * 10 + NPC.velocity, DustType<DustSpark2>(), directionTo.RotatedBy(Main.rand.NextFloat(-0.01f, 0.01f) + 3.14f + NPC.spriteDirection * MathHelper.PiOver4) * Main.rand.NextFloat(4f, 5f) + (NPC.velocity / 2), 0, new Color(242, 245, 191) * .8f, 2f);

            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings
            {
                PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox),
                MovementVector = Vector2.Zero
            });
        }
        public static float DesperationDamageReduction(Player target)
        {
            float value = target.statLife / (float)target.statLifeMax2;
            value = MathHelper.Clamp(value, 0.2f, 1);
            return value;
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (AIState is ActionState.DrillRush or ActionState.RapidDrillRush or ActionState.Desperation_RapidDrillRush)
            {
                modifiers.FinalDamage *= 0.25f;
                modifiers.ScalingArmorPenetration += 0.25f;
                modifiers.Knockback.Base += 2f;
            }
            if (AIState == ActionState.ForwardSpike)
                modifiers.Knockback *= 0;

            if (AIState >= ActionState.Desperation_EmeraldGreatblade && AIState <= ActionState.Desperation_TimeBubble)
                modifiers.FinalDamage *= DesperationDamageReduction(target);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (AIState == ActionState.ChargeSlash)
            {
                SlashHitVisuals(target);
            }
            if (AIState == ActionState.ForwardSpike)
            {
                SlashHitVisuals(target);
                SoundEngine.PlaySound(CustomSounds.Slam2, target.Center);
                SoundEngine.PlaySound(CustomSounds.Slam1, target.Center);

                player.RedemptionScreen().ScreenShakeIntensity += 25;

                target.AddBuff(BuffType<StunnedDebuff>(), 10);
                target.velocity = NPC.Center.DirectionTo(target.Center) * 40 + Vector2.UnitY * 40;

                for (int i = 0; i < 8; i++)
                {
                    Vector2 pos = target.Center;
                    Vector2 vel = target.velocity.SafeNormalize(default).RotatedBy(1.57f).RotateRandom(.35f) * Main.rand.NextFloat(20, 40) * (i < 4 ? 1 : -1);
                    RedeParticleManager.CreateImpactParticle(pos + vel, vel, .75f, Color.White, 8, -0.6f, 5);
                }
            }
            if (AIState is ActionState.DrillRush or ActionState.RapidDrillRush or ActionState.Desperation_RapidDrillRush)
            {
                drillHitStun = 5;
                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact.WithPitchOffset(-0.2f), NPC.position);
                for (int i = 0; i < 10; i++)
                {
                    Vector2 dir = NPC.Center.DirectionTo(target.Center);
                    Vector2 vel = dir.RotateRandom(.75f) * -Main.rand.NextFloat(4, 12);
                    Vector2 pos = NPC.Center + dir * 25;
                    Dust d = Dust.NewDustPerfect(pos, DustType<DustSpark>(), vel);
                    d.color = new Color(232, 177, 18);
                    d.noGravity = true;
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit)
        {
            if (AIState == ActionState.ChargeSlash)
            {
                SlashHitVisuals(target);
            }
            if (AIState is ActionState.DrillRush or ActionState.RapidDrillRush or ActionState.Desperation_RapidDrillRush)
            {
                drillHitStun = 5;
                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact with { Volume = 1f, Pitch = -.4f }, NPC.position);
                SoundEngine.PlaySound(SoundID.Item23, NPC.position);
                for (int i = 0; i < 10; i++)
                {
                    Vector2 dir = NPC.Center.DirectionTo(target.Center);
                    Vector2 vel = dir.RotateRandom(.75f) * -Main.rand.NextFloat(4, 12);
                    Vector2 pos = NPC.Center + dir * 25;
                    Dust d = Dust.NewDustPerfect(pos, DustType<DustSpark>(), vel);
                    d.color = new Color(232, 177, 18);
                    d.noGravity = true;
                }
            }
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance * 0.6f);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < 4; i++)
                Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
            KingdomArea.silentKingdom = 60;

            if (!RedeBossDowned.downedFool)
            {
                RedeWorld.Alignment -= 10;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.DylithDefeat"), 240, 30, 0, Color.DarkGoldenrod);
            }

            NPC.SetEventFlagCleared(ref RedeBossDowned.downedFool, -1);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            KingdomArea.foolP2RematchReady = false;
            KingdomArea.foolRematchReady = false;
            if (RedeBossDowned.foolDeath < 7)
            {
                RedeBossDowned.foolDeath = 7;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            GenUtils.ObjectPlace(622 + SoullessArea.Offset.X, 239 + SoullessArea.Offset.Y, TileType<CrystalMagnoliaTile>());
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.BossBag(ItemType<FoolBag>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<FoolTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<FoolRelic>()));

            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<PocketClock>(), 4));

            LeadingConditionRule notExpertRule = new(new Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemType<ReversedCrown>(), 7));

            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<EmeraldOpus>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<KingsEmeraldGreatblade>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<EmeraldJavelin>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<EmeraldCutter>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<StrungGemstones>()));

            npcLoot.Add(notExpertRule);
        }
        public override bool BlacklistNPCTargets(NPC target) => target.townNPC || NPCLists.GoodEnemy.Contains(target.type);
        public override bool? CanFallThroughPlatforms() => true;
        public override bool CheckDead()
        {
            if (AIState is ActionState.Defeat)
            {
                if (TimerRand >= 2)
                    return true;
                NPC.life = 1;
                return false;
            }
            else
            {
                NPC.life = 1;
                return false;
            }
        }
        public override bool CheckActive() => false;

    }
}