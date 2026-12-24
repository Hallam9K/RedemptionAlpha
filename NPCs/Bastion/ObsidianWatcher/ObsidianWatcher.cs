using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Core;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Furniture.Paintings;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Quest;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Particles;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.ObsidianWatcher;

[AutoloadBossHead]
public partial class ObsidianWatcher : ModRedeNPC
{
    public Player Player => Main.player[NPC.target];

    public State AIState
    {
        get => (State)NPC.ai[0];
        set => NPC.ai[0] = (float)value;
    }

    public State NextState
    {
        get => (State)NPC.ai[1];
        set => NPC.ai[1] = (float)value;
    }

    public ref float AITimer => ref NPC.ai[2];
    public ref float SecondaryTimer => ref NPC.ai[3];
    public int ConstantTimer;

    public bool ShouldTarget;
    public bool Flying;
    private bool shouldRender;
    private Vector2 cachedPosition;
    public bool Blocking => AIState == State.Guard && SecondaryTimer < 2;
    public int GuardPointMax;
    public bool Empowered;
    public int Damage => NPC.damage + (Empowered.ToInt() * 25);

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 10;
        NPCID.Sets.TrailCacheLength[Type] = 7;
        NPCID.Sets.TrailingMode[Type] = 3;

        //NPCID.Sets.UsesNewTargetting[Type] = true;
        NPCID.Sets.BossBestiaryPriority.Add(Type);

        BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Demon);

        NPCID.Sets.NPCBestiaryDrawModifiers value = new();
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

        ElementID.NPCFire[Type] = true;
        ElementID.NPCShadow[Type] = true;

        NPCSets.UsesGuardPoints[Type] = true;
    }

    public override void SetDefaults()
    {
        NPC.Size = new Vector2(34, 52);
        NPC.damage = 60;
        NPC.defense = 22;
        NPC.lifeMax = 4200;
        NPC.HitSound = SoundID.NPCHit4;
        NPC.DeathSound = SoundID.NPCDeath43;
        NPC.aiStyle = -1;
        NPC.value = Item.buyPrice(0, 1);
        NPC.knockBackResist = 0f;
        NPC.behindTiles = true;
        NPC.boss = true;
        if (!Main.dedServ)
            Music = MusicID.OtherworldlyInvasion;

        GuardPointMax = 200;
        NPC.RedemptionGuard().GuardPoints = GuardPointMax;

        SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };
        DialogueBoxStyle = DEMON;

        HideBossBar = true;
        NPC.BossBar = GetInstance<ObsidianWatcherHealthbar>();
    }
    public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
    {
        NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
        NPC.damage = (int)(NPC.damage * 0.6f);
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
            new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.ObsidianWatcher").Value)
        });
    }

    public override bool CheckDead()
    {
        if (AIState != State.Death)
        {
            if (Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
            {
                NPC.life = 1;
                return false;
            }
            NPC.dontTakeDamage = true;
            NPC.life = 1;
            AITimer = 0;
            AIState = State.Death;
            SecondaryTimer = 0;
            afterImageOpacity = 0;
            NPC.netUpdate = true;
            return false;
        }

        return true;
    }

    public override void OnKill()
    {
        NPC.SetEventFlagCleared(ref RedeBossDowned.downedObsidianWatcher, -1);
    }

    public override void BossLoot(ref int potionType)
    {
        potionType = ItemID.RestorationPotion;
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<ObsidianWatcherRelic>()));
        npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<RoseOfTheWatchers>()));

        npcLoot.Add(ItemDropRule.Common(ItemType<ObsidianWatcherTrophy>()));
        npcLoot.Add(ItemDropRule.Common(ItemType<ObsidianWatcherMask>()));

        npcLoot.Add(ItemDropRule.Common(ItemType<ForgottenSwordFragment1>()));
        npcLoot.Add(ItemDropRule.Common(ItemType<ForgottenSwordFragment2>()));
        npcLoot.Add(ItemDropRule.Common(ItemID.ObsidianRose));
        npcLoot.Add(ItemDropRule.Common(ItemID.DemonScythe));
        npcLoot.Add(ItemDropRule.ByCondition(new NotOwnedCondition(), ItemType<RedHotSpice>()));

        npcLoot.Add(ItemDropRule.ByCondition(new ChummyChudCondition(), ItemType<ChummyChudPainting>()));
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        var boolPacket = byte.Flags(ShouldTarget, Flying, Empowered);
        writer.Write(boolPacket);
        writer.Write((byte)GuardPointMax);
        writer.Write(ConstantTimer);
        writer.WriteVector2(cachedPosition);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        var boolPacket = reader.ReadByte().GetFlags(2);
        ShouldTarget = boolPacket[0];
        Flying = boolPacket[1];
        Empowered = boolPacket[2];
        GuardPointMax = reader.ReadByte();
        ConstantTimer = reader.ReadInt32();
        cachedPosition = reader.ReadVector2();
    }

    public override bool CanHitPlayer(Player target, ref int cooldownSlot)
    {
        return Flying;
    }
    public override bool CanHitNPC(NPC target)
    {
        return Flying;
    }

    public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
    {
        base.ModifyIncomingHit(ref modifiers);

        if (Blocking)
        {
            modifiers.DisableCrit();
            modifiers.ModifyHitInfo += (ref info) => NPC.RedemptionGuard().GuardHit(ref info, NPC, CustomSounds.SwordClash with { Pitch = 0.3f }, 0.5f, true, DustID.Torch);
        }
    }

    private bool spawnedClashEffect;

    public override void HitEffect(NPC.HitInfo hit)
    {
        if (Blocking && !spawnedClashEffect)
        {
            RedeDraw.SpawnWarningSign(NPC.Center, Color.Lerp(Color.OrangeRed, Color.White, Main.rand.NextFloat(0.3f, 0.7f)), new Vector2(NPC.direction * 16, 4) + new Vector2(Main.rand.NextFloat(-2, 12f)).RotatedBy(NPC.spriteDirection == 1 ? -1.2f : MathF.PI - 0.4f), 0.5f, 0);
            spawnedClashEffect = true;
        }
    }

    public override void AI()
    {
        ConstantTimer++;
        if (!Blocking)
        {
            NPC.RedemptionGuard().GuardPoints = GuardPointMax;
            NPC.RedemptionGuard().GuardBroken = false;
        }

        if (Empowered)
        {
            var pos = Main.rand.NextVector2FromRectangle(new Rectangle((int)NPC.Left.X - 8, (int)NPC.Left.Y - 10, NPC.width + 16, NPC.height / 2 + 10));
            RedeParticleManager.CreateChargeParticle(pos, pos - new Vector2(0, NPC.height / 2f), 0.8f, demon_purple, Main.rand.Next(10, 20), NPC);
        }

        spawnedClashEffect = false;

        Lighting.AddLight(NPC.Center, 0.2f, 0.05f, 0);

        NPC.spriteDirection = NPC.direction;
        if (ShouldRetarget())
        {
            NPC.TargetClosest(false);
            ShouldTarget = false;
            
            if (ShouldRetarget() && AIState != State.Start)
            {
	            afterImageOpacity = 0;
	            AIState = State.Despawn;
	            AITimer = 0;
	            SecondaryTimer = 0;
	            NPC.netUpdate = true;
            }
        }

        if (NextState <= State.Guard)
        {
            NextState = State.MagicG;
            NPC.netUpdate = true;
        }

        if (AIState != State.Start && !BastionArea.obsidianTombOpened)
        {
            BastionArea.obsidianTombOpened = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        if (!Flying)
            Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);

        if (AnimationState == Animation.Air && NPC.frameCounter % 5 == 0 && NPC.frame.Y == NPC.frame.Height * 8)
            SoundEngine.PlaySound(SoundID.Item32, NPC.Center);

        AITimer++;
        switch (AIState)
        {
            case State.Start:
                DoStart();
                break;
            case State.Idle:
                ShouldTarget = true;
                DoIdle();
                break;
            case State.Guard:
                DoGuard();
                break;
            case State.Stab:
            case State.Dash:
                DoDash();
                break;
            case State.Spin:
                DoSpin();
                break;
            case State.MagicA:
                DoAirCast();
                break;
            case State.MagicG:
                DoGroundedCast();
                break;
            case State.Slam:
                DoSlam();
                break;
            case State.Death:
                DoDeath();
                break;
            
            case State.Despawn:
	            DoDespawn();
	            break;
        }

        NPC.spriteDirection = NPC.direction;
        if (AIState != State.Start)
            NPC.behindTiles = !Flying;
        shouldRender = true;
        
        NPC.dontTakeDamage = AIState is State.Start or State.Death or State.Despawn;
        HideBossBar = NPC.dontTakeDamage;
        if (!NPC.dontTakeDamage)
			NPC.noTileCollide = false;
        
        return;
        
        bool ShouldRetarget() => AIState is not State.Despawn and not State.Death && (!NPC.HasValidTarget || Player.dead || !Player.active || ShouldTarget);
    }
}