using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Items;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Lore;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Particles;
using ReLogic.Utilities;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    public enum ActionState
    {
        PlayerKilled = -1,
        Begin,
        Dialogue,
        GunAttacks,
        SpecialAttacks,
        PhysicalAttacks,
        BigGunAttacks,
        BladeAttacks,
        Phase2Transition,
        Phase3Transition,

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
    public ref float AttackChoice => ref NPC.ai[3];

    public Vector2[] oldPos = new Vector2[5];
    public float[] oldRotFArm = new float[5];
    public float[] oldRotBArm = new float[5];
    public float[] oldRot = new float[5];

    public float chance = 0.8f;
    public int phase;

    private const float gunRotLimit = (float)Math.PI / 2;
    public bool armRotAccountFullRot;
    public float armRotBack;
    public float armRotFront;
    private const float headRotLimit = (float)Math.PI / 6;
    public Vector2 ShootPos;
    public Vector2 TargetPos;

    public float TeleGlowTimer;
    public bool TeleGlow;
    public Vector2 TeleVector;
    public Vector2 oldTeleVector;
    public Vector2 TelePredictVector;
    public float TelePredictOpacity;

    public Vector2 CamPos;
    public Vector2 OldCamPos;

    public Vector2 SpawnPosition;

    private float zoomTimer;
    private int lockedIn = -1;
    private float slideCameraPositionY;

    private static readonly SoundStyle voice = CustomSounds.RoboVoice.WithPitchOffset(-0.3f);
    public readonly Vector2 modifier = new(0, -260);
    public readonly Vector2 modifierR = new(0, -140);

    private bool parried;
    private int SlashHitboxID;

    private SlotId _sawSound = SlotId.Invalid;

    private float DefaultGunRot => NPC.spriteDirection == 1 ? 0.2f : (float)Math.PI - 0.2f;
    private float DefaultWackyRot => NPC.spriteDirection == 1 ? 0 : (float)Math.PI;
    #endregion


    public override void SetDefaults()
    {
        NPC.lifeMax = 950000;
        NPC.defense = 250;
        NPC.damage = 220;
        NPC.width = 44;
        NPC.height = 108;
        NPC.aiStyle = -1;
        NPC.HitSound = SoundID.NPCHit42;
        NPC.npcSlots = 50f;
        NPC.SpawnWithHigherTime(30);
        NPC.knockBackResist = 0f;
        NPC.noGravity = true;
        NPC.boss = true;
        NPC.noTileCollide = true;
        NPC.dontTakeDamage = true;
        NPC.value = Item.buyPrice(0, 20);
        NPC.Redemption().EvEDamageScale = 10;

        SetFrameCounts(0, 0, 0, 0);
        SetOrigins(new Vector2(0, 10), new Vector2(10, 19), new Vector2(-3, -29), new Vector2(0, -36),
            new Vector2(2, -29));

        if (!Main.dedServ)
        {
            if (RedeBossDowned.omega4Death > 0)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal");
            else
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinalIntro");
        }
        SpawnModBiomes = new int[2] { GetInstance<LidenBiomeOmega>().Type, GetInstance<LidenBiome>().Type };
        NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= 1.25f;

        NPC.Redemption().BlockFastForwardDialogue = true;

        trailVector = new Vector2[trailLength];
    }

    #region Sync

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(chance);
        writer.Write(lockedIn);
        writer.Write(NPC.localAI[0]);
        writer.Write(NPC.localAI[1]);
        writer.WriteVector2(SpawnPosition);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        chance = reader.ReadSingle();
        lockedIn = reader.ReadInt32();
        NPC.localAI[0] = reader.ReadSingle();
        NPC.localAI[1] = reader.ReadSingle();
        SpawnPosition = reader.ReadVector2();
    }

    #endregion

    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
    {
        NPC.lifeMax = (int)(NPC.lifeMax * balance * 0.55f);
        NPC.damage = (int)(NPC.damage * 0.55f);
    }

    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        if (AIState == ActionState.BladeAttacks && AttackChoice == 4)
            return false;
        return NPC.velocity.Length() >= 13 && AIState != ActionState.PhysicalAttacks;
    }

    public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
    {
        if (AIState == ActionState.GunAttacks && AttackChoice == 6 && AITimer > 40)
        {
            modifiers.Knockback += Main.getGoodWorld ? 30 : 3;
            modifiers.HitDirectionOverride = NPC.velocity.X < 0 ? -1 : 1;
        }

        if (AIState == ActionState.PhysicalAttacks && AttackChoice == 3)
        {
            modifiers.Knockback += 6;
            modifiers.HitDirectionOverride = NPC.velocity.X < 0 ? -1 : 1;
        }

        if (AIState == ActionState.PhysicalAttacks && AttackChoice == 4 && TimerRand == 5) modifiers.Knockback += 3;
    }

    public override void SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        if (AIState == ActionState.GunAttacks && AttackChoice == 6 && AITimer > 40)
        {
            modifiers.FlatBonusDamage += 10;
            modifiers.Knockback += 30;
            modifiers.HitDirectionOverride = NPC.velocity.X < 0 ? -1 : 1;
        }

        if (AIState == ActionState.PhysicalAttacks && AttackChoice == 3)
        {
            modifiers.Knockback += 6;
            modifiers.HitDirectionOverride = NPC.velocity.X < 0 ? -1 : 1;
        }

        if (AIState == ActionState.PhysicalAttacks && AttackChoice == 4 && TimerRand == 5) modifiers.Knockback += 3;
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
    {
        if (AIState is ActionState.PhysicalAttacks)
        {
            if (AttackChoice == 3)
            {
                target.AddBuff(BuffType<StunnedDebuff>(), 60);
                for (var i = 0; i < 30; i++)
                {
                    var randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                    var randomVel = Main.rand.NextFloat(0.5f, 3f);
                    var direction = target.Center.DirectionFrom(NPC.Center);
                    var position = target.Center - direction * 10;
                    RedeParticleManager.CreateSpeedParticle(position,
                        direction.RotatedBy(randomRotation) * randomVel * 90, 2f, Color.Red.WithAlpha(0), 0.95f, 80,
                        extension: 180);
                }
            }

            if (AttackChoice == 4 && TimerRand != 5)
                for (var i = 0; i < 30; i++)
                {
                    var randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                    var randomVel = Main.rand.NextFloat(0.5f, 3f);
                    var direction = target.Center.DirectionFrom(NPC.Center);
                    var position = target.Center - direction * 10;
                    RedeParticleManager.CreateSpeedParticle(position,
                        direction.RotatedBy(randomRotation) * randomVel * 90, 2f, Color.Red.WithAlpha(0), 0.95f, 80,
                        extension: 180);
                }

            if (AttackChoice is 2 or 3)
            {
                SoundEngine.PlaySound(SoundID.NPCHit42.WithPitchOffset(-0.3f), target.position);
                for (var i = 0; i < 3; i++)
                {
                    var randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                    var randomVel = Main.rand.NextFloat(2f, 3f);
                    var direction = target.Center.DirectionFrom(NPC.Center);
                    var position = target.Center - direction * 10;
                    RedeParticleManager.CreateSpeedParticle(position,
                        direction.RotatedBy(randomRotation) * randomVel * 12, .8f, Color.White.WithAlpha(0));
                }
            }
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit)
    {
        if (AIState is ActionState.PhysicalAttacks)
        {
            if (AttackChoice == 3 && target.knockBackResist > 0)
                target.AddBuff(BuffType<StunnedDebuff>(), 30);
            if (AttackChoice is 2 or 3)
            {
                SoundEngine.PlaySound(SoundID.NPCHit42.WithPitchOffset(-0.3f), target.position);
                for (var i = 0; i < 3; i++)
                {
                    var randomRotation = Main.rand.NextFloat(-0.5f, 0.5f);
                    var randomVel = Main.rand.NextFloat(2f, 3f);
                    var direction = target.Center.DirectionFrom(NPC.Center);
                    var position = target.Center - direction * 10;
                    RedeParticleManager.CreateSpeedParticle(position,
                        direction.RotatedBy(randomRotation) * randomVel * 12, .8f, Color.White.WithAlpha(0));
                }
            }
        }
    }

    public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
    {
        boundingBox = NPC.Hitbox;
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.BossBagByCondition(new OSBagCondition(), ItemType<OmegaSlayerBag>()));

        npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<OmegaSlayerRelic>()));
        npcLoot.Add(ItemDropRule.Common(ItemType<OmegaSlayerTrophy>(), 10));

        npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<ModdedController>(), 4));

        npcLoot.Add(ItemDropRule.Common(ItemType<FloppyDisk4_1>()));

        LeadingConditionRule notExpertRule = new(new Conditions.NotExpert());

        notExpertRule.OnSuccess(ItemDropRule.MasterModeCommonDrop(ItemType<RagnosFigurine>()));

        notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemType<OmegaSlayerMask>(), 7));
        notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemType<RadianMask>(), 7));

        notExpertRule.OnSuccess(ItemDropRule.FewFromOptions(3, 1, ItemType<DarkLightChakram>(), ItemType<OmegaTechBlaster>(), ItemType<OmegaTechPistols>(), ItemType<OmegaGrenadeLauncher>(), ItemType<ObliteratorCannon>(), ItemType<HyperCleaver>(), ItemType<OmegaMagnetDrone>()));
        notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<OmegaZap>(), 20));
        notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<ThankYouLetter>()));

        npcLoot.Add(notExpertRule);
    }

    public override void BossLoot(ref int potionType)
    {
        potionType = ItemID.SuperHealingPotion;
    }

    public override void OnKill()
    {
        if (!RedeBossDowned.downedOmega4)
            RedeWorld.Alignment += 0;

        if (Main.netMode != NetmodeID.MultiplayerClient)
            RedeBossDowned.omega4Checkpoint = 0;

        NPC.SetEventFlagCleared(ref RedeBossDowned.downedOmega4, -1);
    }

    public override void HitEffect(NPC.HitInfo hit)
    {
        if (RedeBossDowned.omega4Death >= 4 && NPC.life <= 0)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.MissileExplosion, NPC.position);
            RedeDraw.SpawnExplosion(NPC.Center, Color.OrangeRed);

            for (int i = 0; i < 80; i++)
            {
                int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, 0f, 100, default, 3f);
                Main.dust[dustIndex].velocity *= 1.9f;
            }
            for (int i = 0; i < 45; i++)
            {
                int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.SparksMech, 0f, 0f, 100, default, 2f);
                Main.dust[dustIndex].velocity *= 1.8f;
            }
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0f, 0f, 100, default, 2f);
                Main.dust[dustIndex].velocity *= 1.8f;
            }
        }
        Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Electric, NPC.velocity.X * 0.5f,
            NPC.velocity.Y * 0.5f);
    }

    public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
    {
        modifiers.FinalDamage *= 0.75f;

        // Hit him enough when drones are out and he stops chillin' early
        if (AIState == ActionState.SpecialAttacks && AttackChoice is 6 or 7 && AITimer >= 60)
            TimerRand++;
    }

    public override bool BlacklistNPCTargets(NPC target)
    {
        return target.type == NPCType<OS_MissileDrone>() || target.type == NPCType<OS_Magnet>();
    }

    public override bool CheckDead()
    {
        if (RedeBossDowned.omega4Death >= 4)
        {
            if (phase >= 2)
                return true;
            NPC.life = 1;
            return false;
        }
        if (AIState == ActionState.Defeat && TimerRand >= 5)
            return true;

        NPC.life = 1;
        return false;
    }
}