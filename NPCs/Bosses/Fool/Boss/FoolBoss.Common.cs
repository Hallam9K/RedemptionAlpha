using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Trophies;
using Redemption.NPCs.Kingdom;
using Redemption.Tiles.Plants;
using Redemption.WorldGeneration;
using ReLogic.Utilities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool
{
    public partial class FoolBoss
    {
        public enum ActionState
        {
            PlayerKilled = -1,
            Start,
            Idle,
            // Physical
            SlashAttack,
            DashAttack,
            ShovelAttack,
            AirDash,
            WhirlwindSpin,
            TenebrousBlitz,
            JavelinSlam,
            CorkscrewToss,
            WhirlwindBlade,
            DoubleSpinAttack,
            KickOverheadAttack,
            XSlash,
            SprintSlash,
            // Magic
            EmeraldBurst,
            EmeraldGleam,
            EmeraldAsteroidShower,
            EmeraldSpikeWave,
            EarthenAuger,
            ColumnLaunch,
            CrystalPillar,
            // Parry
            Parry,
            StanceBreak,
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
        public ref float TimerRand2 => ref NPC.ai[3];

        public Vector2[] oldPos = new Vector2[7];
        public float[] oldrot = new float[7];

        private static readonly SoundStyle voice = CustomSounds.CuteVoice with { Pitch = -0.8f };

        private SlotId _slideSound = SlotId.Invalid;

        private bool parried;
        private bool faceLeft;
        private bool wackyRotation;
        private bool gleamFlare;
        int magicCooldown;
        bool halfHealth;
        Vector2 CamPos;
        #endregion

        public override void SetDefaults()
        {
            NPC.lifeMax = 820000;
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
            NPC.RedemptionGuard().GuardPoints = 10000;
            NPC.Redemption().EvEDamageScale = 10;

            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool1");

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Arcane] *= .9f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Blood] *= 1.1f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= 0.8f;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 0.8f;

            if (blocked && NPC.RedemptionGuard().GuardPoints >= 0)
            {
                ParryHit(ref modifiers);
            }
            blocked = false;
        }
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (NPC.RedemptionGuard().GuardBroken || (aniType != PARRY && aniType != PARRY_HIT) || NPC.frame.Y < 2)
                return;

            if (NPC.RightOf(player) && NPC.spriteDirection == 1 || (player.RightOf(NPC) && NPC.spriteDirection == -1))
                return;

            if (item.noMelee || item.damage <= 0)
                return;

            if (player.Redemption().meleeHitbox.Intersects(ParryBlockHitbox))
            {
                if (NPC.RedemptionGuard().GuardPoints >= 0)
                {
                    ParryHit(ref modifiers);
                    blocked = false;
                }
            }
        }
        private readonly List<int> projBlocked = new();
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (NPC.RedemptionGuard().GuardBroken || (aniType != PARRY && aniType != PARRY_HIT) || NPC.frame.Y < 2)
                return;

            Vector2 projImpact = projectile.Center - projectile.velocity;
            if (NPC.Center.RightOf(projImpact) && NPC.spriteDirection == 1 || (projImpact.RightOf(NPC.Center) && NPC.spriteDirection == -1))
                return;

            if (!projBlocked.Contains(projectile.whoAmI) && (!projectile.active || !ProjReflect.HostileReflectCheck(projectile, NPC, 10000)))
                return;

            Rectangle projectileHitbox = projectile.Hitbox;
            if (projectile.Redemption().swordHitbox != default)
                projectileHitbox = projectile.Redemption().swordHitbox;
            if (projectile.Colliding(projectileHitbox, ParryBlockHitbox))
            {
                projBlocked.Remove(projectile.whoAmI);
                if (!ProjReflect.ProjBlockBlacklist(projectile) && projectile.penetrate > 1)
                    projectile.timeLeft = Math.Min(projectile.timeLeft, 2);
                if (NPC.RedemptionGuard().GuardPoints >= 0)
                {
                    ParryHit(ref modifiers);
                    blocked = false;
                }
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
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
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            SlashHitVisuals(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit)
        {
            SlashHitVisuals(target);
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
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedFool, -1);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            KingdomArea.foolRematchReady = false;
            if (RedeBossDowned.foolDeath < 4)
                RedeBossDowned.foolDeath = 4;
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendData(MessageID.WorldData);
        }
        public override void OnKill()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            GenUtils.ObjectPlace(622 + SoullessArea.Offset.X, 239 + SoullessArea.Offset.Y, TileType<CrystalMagnoliaTile>());
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.ByCondition(new Conditions.IsExpert(), ItemType<ProtectorsDagger>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<FoolTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<FoolRelic>()));

            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<PocketClock>(), 4));

            npcLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<ReversedCrown>(), 7));
        }
        public override bool BlacklistNPCTargets(NPC target) => target.townNPC || NPCLists.GoodEnemy.Contains(target.type);
        public override bool? CanFallThroughPlatforms() => true;
        public override bool CheckDead()
        {
            if (AIState is ActionState.Defeat)
            {
                if (RedeWorld.GetAlignment() >= 0 && TimerRand >= 7)
                    return true;
                NPC.life = 1;
                return false;
            }
            else
            {
                bool inSpellAnim = aniType is DOWN_SPELL or UP_SPELL or SIDE_SPELL;
                if (RedeWorld.GetAlignment() < 0 && !(!inSpellAnim && NPC.velocity.Y == 0 && BaseAI.HitTileOnSide(NPC, 3, false)))
                {
                    NPC.life = 1;
                    return false;
                }
                ResetVars();

                gleamFlare = false;
                wackyRotation = false;
                NPC.rotation = 0;
                NPC.life = 1;
                TimerRand = 0;
                NPC.frame.X = 0;
                SwapAnimation(IDLE);
                AIState = ActionState.Defeat;
                NPC.netUpdate = true;
                return false;
            }
        }
        public override bool CheckActive() => false;

    }
}