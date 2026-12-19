using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Critters;
using Redemption.Particles;
using Redemption.Projectiles.Magic;
using Redemption.Projectiles.Misc;
using Redemption.Projectiles.Ranged;
using Redemption.Projectiles.Ritualist;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Globals.NPCs
{
    public class BuffNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool infested;
        public bool devilScented;
        public int infestedTime;
        public bool rallied;
        public bool moonflare;
        public bool dirtyWound;
        public int dirtyWoundTime;
        public bool spiderSwarmed;
        public int graveKeeperBonusNum;
        public int graveKeeperBonusCD;
        public int graveKeeperBonusCDMax = 60;
        public bool pureChill;
        public bool dragonblaze;
        public bool necroticGouge;
        public bool iceFrozen;
        public bool frozenFallen;
        public bool disarmed;
        public bool silverwoodArrow;
        public bool blackHeart;
        public bool bileDebuff;
        public bool electrified;
        public bool stunned;
        public bool infected;
        public int infectedTime;
        public bool dreamsong;
        public bool smashed;
        public bool lacerated;
        public bool hydraAcid;
        public bool incisored;
        public bool stoneskin;
        public bool brokenArmor;
        public bool sandDust;
        public bool badtime;
        public bool holyFire;
        public bool demonFlame;
        public bool ukonArrow;
        public bool bInfection;
        public bool roosterBoost;
        public bool contagionShard;
        public bool soaked;
        public bool candleIgnition;
        public int ignitionCount;
        public bool xeniumGas;
        public bool dilation;
        public bool cracked;
        public bool vlitched;
        public bool spooked;
        public float spookedTimer;
        public bool nozaWhipDebuff;
        public bool slumberEelDebuff;
        public bool cosmosChainsDebuff;
        public bool shackleWhipDebuff;
        public bool archpriestFeather;
        public bool clashedBuff;
        public int yinYang;
        public bool garethsHand;
        public int garethsHandRate = 60;
        public bool judgementScales;
        public bool wellFed4;
        public bool foxCurse;
        public bool burningEyeRingMarked;
        public bool crowned;

        public byte joeBuffID;
        public int effectsCounter;

        public override void ResetEffects(NPC npc)
        {
            devilScented = false;
            rallied = false;
            moonflare = false;
            spiderSwarmed = false;
            pureChill = false;
            dragonblaze = false;
            necroticGouge = false;
            iceFrozen = false;
            disarmed = false;
            silverwoodArrow = false;
            blackHeart = false;
            bileDebuff = false;
            electrified = false;
            stunned = false;
            dreamsong = false;
            smashed = false;
            lacerated = false;
            hydraAcid = false;
            incisored = false;
            stoneskin = false;
            brokenArmor = false;
            sandDust = false;
            badtime = false;
            holyFire = false;
            demonFlame = false;
            ukonArrow = false;
            bInfection = false;
            roosterBoost = false;
            contagionShard = false;
            soaked = false;
            candleIgnition = false;
            xeniumGas = false;
            dilation = false;
            cracked = false;
            vlitched = false;
            spooked = false;
            nozaWhipDebuff = false;
            shackleWhipDebuff = false;
            slumberEelDebuff = false;
            cosmosChainsDebuff = false;
            archpriestFeather = false;
            clashedBuff = false;
            garethsHand = false;
            judgementScales = false;
            wellFed4 = false;
            foxCurse = false;
            burningEyeRingMarked = false;
            crowned = false;

            joeBuffID = 0;
            effectsCounter++;
            if (effectsCounter >= 300)
                effectsCounter = 0;

            if (!npc.HasBuff(BuffType<CandleIgnition>()))
            {
                candleIgnition = false;
                ignitionCount = 0;
            }
            if (!npc.HasBuff(BuffType<InfestedDebuff>()))
            {
                infested = false;
                infestedTime = 0;
            }
            if (!npc.HasBuff(BuffType<DirtyWoundDebuff>()))
            {
                dirtyWound = false;
                dirtyWoundTime = 0;
            }
            if (!npc.HasBuff(BuffType<ViralityDebuff>()))
            {
                infected = false;
                infectedTime = 0;
            }
            if (!npc.HasBuff(BuffType<Spooked>()))
            {
                spooked = false;
                spookedTimer = 0;
            }
            if (graveKeeperBonusCD-- <= 0)
                graveKeeperBonusNum = 0;
        }

        #region Debuff Immunities
        public enum NPCDebuffImmuneType : byte
        {
            Demon,
            Cold,
            Inorganic,
            Infected,
            NoBlood,
            Hot
        }
        public static void NPCTypeImmunity(int Type, NPCDebuffImmuneType npcImmuneType)
        {
            switch (npcImmuneType)
            {
                case NPCDebuffImmuneType.Demon:
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.OnFire] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.ShadowFlame] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<InfestedDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<DragonblazeDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<MoonflareDebuff>()] = true;
                    break;
                case NPCDebuffImmuneType.Cold:
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Chilled] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<PureChillDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<IceFrozen>()] = true;
                    break;
                case NPCDebuffImmuneType.Hot:
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.OnFire] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.CursedInferno] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.ShadowFlame] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<DragonblazeDebuff>()] = true;
                    break;
                case NPCDebuffImmuneType.Inorganic:
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Bleeding] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.BloodButcherer] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<Spooked>()] = true;
                    break;
                case NPCDebuffImmuneType.Infected:
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BileDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<GreenRashesDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<GlowingPustulesDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<FleshCrystalsDebuff>()] = true;
                    break;
                case NPCDebuffImmuneType.NoBlood:
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Bleeding] = true;
                    NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.BloodButcherer] = true;
                    break;
            }
        }
        public override void SetStaticDefaults()
        {
            for (int i = 0; i < NPCLoader.NPCCount; i++)
            {
                if (NPCLists.Demon.Contains(i))
                {
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<InfestedDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<DragonblazeDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<MoonflareDebuff>()] = true;
                }
                if (NPCLists.Cold.Contains(i))
                {
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<PureChillDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<IceFrozen>()] = true;
                }
                if (NPCLists.Plantlike.Contains(i))
                {
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffID.Bleeding] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffID.BloodButcherer] = true;
                }
                if (NPCLists.Dragonlike.Contains(i))
                {
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<DragonblazeDebuff>()] = true;
                }
                if (NPCLists.Inorganic.Contains(i))
                {
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffID.Bleeding] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffID.BloodButcherer] = true;
                }
                if (NPCLists.Infected.Contains(i))
                {
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<BileDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<GreenRashesDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<GlowingPustulesDebuff>()] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffType<FleshCrystalsDebuff>()] = true;
                }
                if (NPCLists.IsSlime.Contains(i))
                {
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffID.Bleeding] = true;
                    NPCID.Sets.SpecificDebuffImmunity[i][BuffID.BloodButcherer] = true;
                }
            }
        }
        #endregion

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (infested)
            {
                infestedTime++;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= infestedTime / 120;
            }
            if (infected)
            {
                infectedTime++;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 500;

                if (damage < 100)
                    damage = 100;
            }
            if (dirtyWound)
            {
                dirtyWoundTime++;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= dirtyWoundTime / 500;

                if (npc.wet && !npc.lavaWet && npc.HasBuff(BuffType<DirtyWoundDebuff>()) && Main.netMode != NetmodeID.MultiplayerClient)
                    npc.DelBuff(npc.FindBuffIndex(BuffType<DirtyWoundDebuff>()));
            }
            if (moonflare)
            {
                int dot = 2;
                if (!Main.dayTime)
                {
                    if (Main.moonPhase == 0)
                        dot = 18;
                    else if (Main.moonPhase == 1 || Main.moonPhase == 7)
                        dot = 14;
                    else if (Main.moonPhase == 2 || Main.moonPhase == 6)
                        dot = 10;
                    else if (Main.moonPhase == 3 || Main.moonPhase == 5)
                        dot = 6;
                }
                if (npc.oiled)
                    dot *= 2;

                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= dot;
            }
            if (spiderSwarmed)
            {
                npc.lifeRegen -= 4;
            }
            if (pureChill)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 8;

                if (damage < 2)
                    damage = 2;
            }
            if (dragonblaze)
            {
                int dot = 12;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                if (NPCLists.Plantlike.Contains(npc.type) || NPCLists.Cold.Contains(npc.type) || NPCLists.IsSlime.Contains(npc.type))
                {
                    dot = 24;
                    if (npc.oiled)
                        dot *= 2;

                    npc.lifeRegen -= dot;

                    if (damage < 2)
                        damage = 2;
                }
                else
                {
                    if (npc.oiled)
                        dot *= 2;

                    npc.lifeRegen -= dot;
                }
            }
            if (silverwoodArrow)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                int arrowCount = 0;
                for (int i = 0; i < 1000; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (p.active && p.type == ProjectileType<SilverwoodArrow>() && p.ai[0] == 1f && p.ai[1] == npc.whoAmI)
                        arrowCount++;
                }
                npc.lifeRegen -= arrowCount * 7;
                if (damage < arrowCount * 8)
                    damage = arrowCount * 8;
            }
            if (blackHeart)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 400;
                if (damage < 40)
                    damage = 40;
            }
            if (bileDebuff || hydraAcid)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 10;
            }
            if (electrified)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= (int)(npc.velocity.Length() * 10);

                if (damage < 6)
                    damage = 6;
            }
            if (dreamsong)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                if (NPCLists.Soulless.Contains(npc.type))
                    npc.lifeRegen -= 1000;
                else
                    npc.lifeRegen -= 200;

                if (damage < 100)
                    damage = 100;
            }
            if (lacerated)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                float percent = 0.02f;
                if (npc.boss)
                    percent = 0.005f;
                npc.lifeRegen -= (int)(npc.lifeMax * percent);
                if (damage < (int)(npc.lifeMax * percent))
                    damage = (int)(npc.lifeMax * percent);
            }
            if (badtime)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= 4000;
                if (damage < 1)
                    damage = 1;
                if (npc.knockBackResist > 0)
                {
                    npc.velocity.X *= 0.4f;
                    npc.velocity.Y *= 0.4f;
                }
            }
            if (holyFire)
            {
                int dot = 200;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                if (npc.oiled)
                    dot *= 2;

                npc.lifeRegen -= dot;
                if (damage < dot / 20)
                    damage = dot / 20;
            }
            if (demonFlame)
            {
                int dot = 250;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                if (npc.oiled)
                    dot *= 2;

                npc.lifeRegen -= dot;
                if (damage < dot / 10)
                    damage = dot / 10;
            }
            if (ukonArrow)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                int arrowCount = 0;
                for (int i = 0; i < 1000; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (p.active && p.type == ProjectileType<UkonvasaraArrow>() && p.ai[0] == 1f && p.ai[1] == npc.whoAmI)
                        arrowCount++;
                }
                npc.lifeRegen -= arrowCount * 100;
                if (damage < arrowCount * 50)
                    damage = arrowCount * 50;
            }
            if (bInfection)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= 200;
                if (damage < 20)
                    damage = 20;
            }
            if (contagionShard)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                int shardCount = 0;
                for (int i = 0; i < 1000; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (p.active && p.type == ProjectileType<ContagionShard_Proj>() && p.ai[0] == 1f && p.ai[1] == npc.whoAmI)
                        shardCount++;
                }
                npc.lifeRegen -= shardCount * 8;
                if (damage < shardCount * 8)
                    damage = shardCount * 8;
            }
            if (candleIgnition)
            {
                int dot = 200;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                if (npc.oiled)
                    dot *= 2;

                npc.lifeRegen -= dot * ignitionCount;
                if (damage < dot * ignitionCount / 2)
                    damage = dot * ignitionCount / 2;
            }
            if (dilation)
            {
                int shardCount = 0;

                for (int i = 0; i < 1000; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (p.active && p.type == ProjectileType<AccretionBlade_Charge>() && p.ai[1] == npc.whoAmI)
                        shardCount++;
                }

                if (shardCount == 0)
                {
                    for (int j = 0; j < 4; j++)
                        Projectile.NewProjectile(null, npc.Center, Vector2.Zero, ProjectileType<AccretionBlade_Charge>(), 400, 0, Main.myPlayer, j, npc.whoAmI);
                }
            }
            if (joeBuffID == 3)
            {
                npc.lifeRegen += 300;
            }
            if (garethsHand)
            {
                if (effectsCounter % garethsHandRate == 0)
                {
                    npc.HealEffect(50);
                    npc.life += 50;
                    if (npc.life > npc.lifeMax)
                        npc.life = npc.lifeMax;

                    npc.netUpdate = true;
                }
            }
            if (foxCurse)
            {
                int dot = 99;
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= dot * 2;
                if (damage < 9)
                    damage = 9;
            }
        }
        public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (incisored)
                modifiers.ArmorPenetration += (player.GetModPlayer<RitualistPlayer>().SpiritLevel + 1) * 5;
            if (soaked && item.HasElement(ElementID.Ice))
                modifiers.FinalDamage *= 1.15f;
            if (xeniumGas)
                modifiers.FinalDamage *= 1.3f;
            if (burningEyeRingMarked)
                modifiers.FinalDamage *= 1.1f;
        }
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (incisored)
                modifiers.ArmorPenetration += (Main.player[projectile.owner].GetModPlayer<RitualistPlayer>().SpiritLevel + 1) * 5;
            if (soaked && projectile.HasElement(ElementID.Ice))
                modifiers.FinalDamage *= 1.15f;
            if (xeniumGas)
                modifiers.FinalDamage *= 1.3f;
            if (burningEyeRingMarked)
                modifiers.FinalDamage *= 1.1f;
        }
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (roosterBoost && Main.expertMode)
                modifiers.Knockback *= .8f;
            if (hydraAcid)
                modifiers.Defense.Flat -= 8;
            if (bileDebuff)
                modifiers.Defense.Flat -= 15;
            if (infected)
                modifiers.Defense.Flat -= 20;
            if (badtime)
                modifiers.Defense.Flat -= 99;
            if (infected)
                modifiers.FinalDamage *= 1.2f;
            if (infested)
            {
                if (modifiers.Defense.Flat > 0)
                    modifiers.Defense.Flat -= infestedTime / 120;
            }
            if (rallied || joeBuffID == 4)
                modifiers.FinalDamage *= 0.85f;
            if (roosterBoost && Main.expertMode)
                modifiers.FinalDamage *= 0.9f;
            if (stoneskin)
                modifiers.FinalDamage *= 0.75f;
            if (smashed)
                modifiers.FinalDamage *= 1.1f;
            if (brokenArmor)
                modifiers.Defense *= .5f;
            if (sandDust)
                modifiers.Defense *= .75f;
            if (cracked)
            {
                modifiers.Defense *= 0f;
                modifiers.FinalDamage *= 1.1f;
            }
            if (archpriestFeather)
            {
                int featherCount = 0;
                for (int i = 0; i < 1000; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (p.active && p.type == ProjectileType<ArchpriestFeather_Proj>() && p.ai[0] == 3f && p.ai[1] == npc.whoAmI)
                        featherCount++;
                }

                modifiers.Defense.Flat -= 25 * featherCount;
            }
            if (wellFed4)
                modifiers.Defense.Flat += 6;
            if (foxCurse)
                modifiers.Defense.Flat -= 36;
        }
        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (rallied || roosterBoost)
                modifiers.IncomingDamageMultiplier *= 1.15f;
            if (dragonblaze)
                modifiers.IncomingDamageMultiplier *= .85f;
            if (disarmed)
            {
                if (npc.boss)
                    modifiers.IncomingDamageMultiplier *= .75f;
                else
                    modifiers.IncomingDamageMultiplier /= 3;
            }
            if (garethsHand && !npc.Redemption().resetDamageDefense)
                modifiers.IncomingDamageMultiplier *= .5f;

            if (wellFed4)
                modifiers.IncomingDamageMultiplier *= 1.15f;
        }
        public override void ModifyHitNPC(NPC npc, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (rallied || roosterBoost)
                modifiers.FinalDamage *= 1.15f;
            if (dragonblaze)
                modifiers.FinalDamage *= .85f;
            if (disarmed)
            {
                if (npc.boss)
                    modifiers.FinalDamage *= .75f;
                else
                    modifiers.FinalDamage /= 3;
            }
            if (clashedBuff)
                modifiers.FinalDamage *= 5f;
            if (garethsHand && !npc.Redemption().resetDamageDefense)
                modifiers.SourceDamage *= .5f;

            if (wellFed4)
                modifiers.SourceDamage *= 1.15f;
        }
        public override void OnHitNPC(NPC npc, NPC target, NPC.HitInfo hit)
        {
            if (clashedBuff && npc.HasBuff<ClashParryBuff>() && Main.netMode != NetmodeID.MultiplayerClient)
            {
                npc.DelBuff(npc.FindBuffIndex(BuffType<ClashParryBuff>()));
            }
        }
        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (infected)
                drawColor = Color.Lerp(drawColor, new Color(32, 158, 88), 0.2f);
            if (infested)
                drawColor = Color.Lerp(drawColor, new Color(197, 219, 171), 0.2f);
            if (rallied || roosterBoost)
                drawColor = Color.Lerp(drawColor, new Color(200, 150, 150), 0.2f);
            if (pureChill)
            {
                drawColor = Color.Lerp(drawColor, new Color(180, 220, 220), 0.3f);
                if (Main.rand.NextBool(14))
                {
                    int sparkle = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y), npc.width, npc.height, DustType<SnowflakeDust>(), newColor: Color.White);
                    Main.dust[sparkle].velocity *= 0.5f;
                    Main.dust[sparkle].noGravity = true;
                }
            }
            if (moonflare)
            {
                drawColor = new Color(255, 255, 218);
                int intensity = 30;
                if (Main.moonPhase == 0)
                    intensity = 5;
                else if (Main.moonPhase == 1 || Main.moonPhase == 7)
                    intensity = 10;
                else if (Main.moonPhase == 2 || Main.moonPhase == 6)
                    intensity = 15;
                else if (Main.moonPhase == 3 || Main.moonPhase == 5)
                    intensity = 20;
                if (Main.rand.NextBool(intensity))
                {
                    int sparkle = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y), npc.width, npc.height, DustType<MoonflareDust>(), Scale: 2);
                    Main.dust[sparkle].velocity *= 0;
                    Main.dust[sparkle].noGravity = true;
                }
            }
            if (spiderSwarmed)
            {
                if (Main.rand.NextBool(10) && npc.alpha < 200)
                {
                    int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustType<SpiderSwarmerDust>(), npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f);
                    Main.dust[dust].noGravity = true;
                }
            }
            if (necroticGouge)
            {
                if (Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(npc.Hitbox), DustID.Blood, Vector2.UnitY * 2);
                }
            }
            if (dragonblaze)
            {
                drawColor = Color.Lerp(drawColor, new Color(220, 150, 150), 0.5f);
                if (Main.rand.NextBool(5) && !Main.gamePaused)
                {
                    RedeParticleManager.CreateEmberParticle(npc.RandAreaInEntity(), RedeHelper.SpreadUp(1), 1, new Color(240, 100, 46, 0), new Color(187, 25, 27, 0), new Color(131, 23, 64, 0), Main.rand.Next(90, 121));
                }
            }
            if (iceFrozen)
            {
                drawColor = new Color(0.4f, 1f, 1f, 0.8f);
                if (Main.rand.NextBool(30))
                {
                    int sparkle = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y), npc.width, npc.height, DustID.Ice, Scale: 1);
                    Main.dust[sparkle].velocity *= 0;
                    Main.dust[sparkle].noGravity = true;
                }
            }
            if (blackHeart)
            {
                if (Main.rand.NextBool(3) && npc.alpha < 200)
                {
                    int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustType<VoidFlame>(), 0, 0, Scale: 2f);
                    Main.dust[dust].velocity *= 0.1f;
                    Main.dust[dust].noGravity = true;
                }
            }
            if (bileDebuff)
            {
                if (Main.rand.NextBool(4))
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustID.GreenFairy, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default, 1.5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                    if (Main.rand.NextBool(4))
                    {
                        Main.dust[dust].noGravity = false;
                        Main.dust[dust].scale *= 0.5f;
                    }
                }
            }
            if (electrified)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                {
                    DustHelper.DrawParticleElectricity(new Vector2(npc.position.X, npc.position.Y + Main.rand.Next(0, npc.height)), new Vector2(npc.TopRight.X, npc.TopRight.Y + Main.rand.Next(0, npc.height)), .5f, 10, 0.2f);
                    DustHelper.DrawParticleElectricity(new Vector2(npc.TopRight.X, npc.TopRight.Y + Main.rand.Next(0, npc.height)), new Vector2(npc.position.X, npc.position.Y + Main.rand.Next(0, npc.height)), .5f, 10, 0.2f);
                }
            }
            if (dreamsong)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                {
                    RedeParticleManager.CreateSpiritParticle(RedeHelper.RandAreaInEntity(npc), RedeHelper.SpreadUp(1), 0.2f, RedeParticleManager.soulColors, Main.rand.Next(90, 121));
                }
            }
            if (lacerated)
            {
                if (Main.rand.NextBool(3) && npc.alpha < 200)
                    Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f);
            }
            if (hydraAcid)
            {
                drawColor = Color.Lerp(drawColor, new Color(77, 255, 247), 0.7f);
                if (Main.rand.NextBool(4))
                    Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustType<HydraAcidDust>(), npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, Alpha: 100);
            }
            if (holyFire && !Main.gamePaused)
            {
                if (Main.rand.NextBool(8))
                    RedeParticleManager.CreateGlowParticle(npc.RandAreaInEntity(), new Vector2(0, -1), 0.5f, Color.LightGoldenrodYellow, Main.rand.Next(10, 20));
                if (Main.rand.NextBool(16))
                    RedeParticleManager.CreateGlowParticle(npc.RandAreaInEntity(), new Vector2(0, -1), 0.5f, Color.Gold, Main.rand.Next(20, 40));
            }
            if (demonFlame && !Main.gamePaused)
            {
                if (Main.rand.NextBool(8))
                    RedeParticleManager.CreateGlowParticle(npc.RandAreaInEntity(), new Vector2(0, -1), 0.5f, Color.Red, Main.rand.Next(10, 20));
                if (Main.rand.NextBool(16))
                    RedeParticleManager.CreateGlowParticle(npc.RandAreaInEntity(), new Vector2(0, -1), 0.5f, Color.PaleVioletRed, Main.rand.Next(20, 40));
            }
            if (soaked)
            {
                drawColor = Color.Lerp(drawColor, new Color(100, 100, 255), 0.5f);
                if (Main.rand.NextBool(3))
                    Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustID.Water, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, Scale: 2);
            }
            if (candleIgnition)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                {
                    Vector2 pos = npc.RandAreaInEntity();
                    ParticleSystem.NewParticle(pos, Vector2.UnitY.RotatedByRandom(0.5f) * -1, new FlameParticle2(70, 0.9f, 0.98f, 1, -0.5f), Color.White, 0.08f);
                }
            }
            if (spooked)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                    RedeParticleManager.CreateGlowParticle(npc.RandAreaInEntity(), new Vector2(0, -1), 0.3f, Color.DarkGray, Main.rand.Next(50, 60));
            }
            if (vlitched)
            {
                if (Main.rand.NextBool(5) && !Main.gamePaused)
                {
                    int dir = Main.rand.NextBool() ? 1 : -1;
                    RedeParticleManager.CreateSpeedParticle(npc.RandAreaInEntity(), new Vector2(0, -dir * 5), 0.5f, Color.Red.WithAlpha(0));
                }
            }
            if (nozaWhipDebuff)
            {
                if (Main.rand.NextBool(3) && !Main.gamePaused)
                {
                    int dir = Main.rand.NextBool() ? 1 : -1;
                    RedeParticleManager.CreateSpeedParticle(npc.RandAreaInEntity(), new Vector2(0, -2).RotatedBy(dir * 0.1f), 0.5f, Color.Salmon.WithAlpha(0), 0.8f, 12);
                }
            }
            if (slumberEelDebuff)
            {
                if (Main.rand.NextBool(3) && !Main.gamePaused)
                {
                    Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustType<SoullessWaterSplash>(), npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, Alpha: 100);
                }
            }
            if (cosmosChainsDebuff)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                    RedeParticleManager.CreateRainbowParticle(npc.RandAreaInEntity(), Vector2.UnitX.RotateRandom(6.28f), 0.2f, Main.DiscoColor);
            }
            if (joeBuffID > 0)
            {
                var color = joeBuffID switch
                {
                    2 => Color.SkyBlue,
                    3 => Color.LimeGreen,
                    4 => Color.Gray,
                    5 => Color.Cyan,
                    _ => Color.Red,
                };
                if (Main.rand.NextBool(4) && !Main.gamePaused)
                    RedeParticleManager.CreateSpeedParticle(npc.RandAreaInEntity() - new Vector2(0, 4), new Vector2(0, -4), 1f, color.WithAlpha(0), 0.9f, 18);
            }
            if (yinYang != 0)
            {
                if (Main.rand.NextBool(3) && !Main.gamePaused)
                {
                    int dir = Main.rand.NextBool() ? 1 : -1;
                    Color c = yinYang is -1 ? Color.GhostWhite with { A = 0 } : Color.Black;
                    RedeParticleManager.CreateSpeedParticle(npc.RandAreaInEntity(), new Vector2(0, 4 * yinYang).RotatedBy(dir * 0.0f), 0.75f, c, 0.98f, 12);
                }
            }
            if (garethsHand)
            {
                if (Main.rand.NextBool(20))
                {
                    int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustType<HealDust>(), npc.velocity.X * 0.2f, npc.velocity.Y * 0.2f, Scale: 1);
                    Main.dust[dust].velocity.X = 0;
                    Main.dust[dust].velocity.Y -= 2;
                    Main.dust[dust].noGravity = true;
                }
            }
            if (foxCurse)
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                {
                    Vector2 pos = npc.RandAreaInEntity();
                    Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 40, 255), new Color(40, 255, 200));
                    ParticleSystem.NewParticle(pos, Vector2.UnitY.RotatedByRandom(0.5f) * -1, new FlameParticle2(70, 0.9f, 0.98f, 1, -0.5f), c, 0.08f);
                }
            }
            if (xeniumGas)
            {
                drawColor = Color.Lerp(drawColor, new Color(77, 255, 247), 0.4f);
                if (Main.rand.NextBool(20) && !Main.gamePaused)
                    Dust.NewDust(npc.position, npc.width, npc.height, DustType<XenoemiaDust>(), npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, Alpha: 100);
            }
            if (burningEyeRingMarked)
            {
                if (!Main.gamePaused)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 vel = Vector2.UnitX.RotateRandom(6.28f);
                        Vector2 pos = npc.Center + vel * npc.width;
                        Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.PaleVioletRed, Color.Red);
                        float scale = npc.width * 0.01f;
                        RedeParticleManager.CreateAdditiveGlowParticle(pos, vel * 2, new Vector2(scale, scale * 2), c, 18, entity: npc);
                    }
                }
            }
        }

        public override bool PreAI(NPC npc)
        {
            if (iceFrozen)
            {
                if (npc.noGravity && !npc.noTileCollide)
                    npc.velocity.Y += 0.5f;
                npc.position.X = npc.oldPosition.X;
                if (npc.noTileCollide)
                {
                    npc.position.Y = npc.oldPosition.Y;
                    npc.velocity.Y = 0;
                }
                npc.velocity.X = 0;

                npc.frameCounter = 0;

                if ((npc.velocity.Y == 0 || npc.collideY) && !frozenFallen)
                {
                    if (npc.oldVelocity.Y > 7)
                        BaseAI.DamageNPC(npc, (int)(npc.oldVelocity.Y * 20), 0, Main.LocalPlayer, true, true);
                    frozenFallen = true;
                }
                return false;
            }
            if (stunned)
            {
                if (npc.noGravity && !npc.noTileCollide)
                    npc.velocity.Y += 0.3f;
                npc.position.X = npc.oldPosition.X;
                if (npc.noTileCollide)
                {
                    npc.position.Y = npc.oldPosition.Y;
                    npc.velocity.Y = 0;
                }
                npc.velocity.X = 0;

                npc.frameCounter = 0;
                return false;
            }
            return base.PreAI(npc);
        }
        public override bool CanHitPlayer(NPC npc, Terraria.Player target, ref int cooldownSlot)
        {
            if (iceFrozen)
                return false;
            return true;
        }

        public override void PostAI(NPC npc)
        {
            if (moonflare)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    Terraria.NPC target = Main.npc[i];
                    if (!target.active || !target.CanBeChasedBy() || target.whoAmI == npc.whoAmI || target.RedemptionNPCBuff().moonflare)
                        continue;

                    if (!target.Hitbox.Intersects(npc.Hitbox))
                        continue;

                    target.AddBuff(BuffType<MoonflareDebuff>(), 360);
                }
            }
            if (infected)
            {
                if (infectedTime >= 360 && npc.lifeMax < 7500)
                {
                    BaseAI.DamageNPC(npc, 7500, 0, Main.LocalPlayer, true, true);
                    if (npc.HasBuff<ViralityDebuff>() && Main.netMode != NetmodeID.MultiplayerClient)
                        npc.DelBuff(npc.FindBuffIndex(BuffType<ViralityDebuff>()));
                }
                if (infectedTime >= 100)
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        Terraria.NPC target = Main.npc[i];
                        if (!target.active || !target.CanBeChasedBy() || target.whoAmI == npc.whoAmI || target.RedemptionNPCBuff().infected)
                            continue;

                        if (!target.Hitbox.Intersects(npc.Hitbox))
                            continue;

                        if (Main.rand.NextBool(75))
                            target.AddBuff(BuffType<ViralityDebuff>(), 420);
                    }
                }
            }
            if (pureChill && npc.knockBackResist > 0 && !npc.boss)
            {
                if (npc.noGravity)
                    npc.velocity.Y *= 0.94f;
                npc.velocity.X *= 0.94f;
            }
            if (soaked && npc.knockBackResist > 0 && !npc.boss)
            {
                if (npc.noGravity)
                    npc.velocity.Y *= 0.96f;
                if (!npc.noTileCollide)
                    npc.velocity.Y += 0.04f;

                npc.velocity.X *= 0.96f;
            }
        }
        public override void HitEffect(NPC npc, Terraria.NPC.HitInfo hit)
        {
            if (npc.life <= 0 && necroticGouge && npc.lifeMax > 5)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath19);
                for (int i = 0; i < 20; i++)
                {
                    int dustIndex4 = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y), npc.width, npc.height, DustID.Blood, Scale: 3f);
                    Main.dust[dustIndex4].velocity *= 5f;
                }
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = 0; i < 6; i++)
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, RedeHelper.SpreadUp(14), ProjectileType<Blood_Proj>(), npc.damage, 0, Main.myPlayer);
                }
            }
            if (iceFrozen && hit.Damage > 1)
            {
                SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact);
                Dust.NewDust(new Vector2(npc.position.X, npc.position.Y), npc.width, npc.height, DustID.Ice, Scale: 1);
            }
        }
        public override bool PreKill(NPC npc)
        {
            if (infested && infestedTime >= 60 && npc.lifeMax > 5)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath19, npc.position);
                for (int i = 0; i < 20; i++)
                {
                    int dustIndex4 = Dust.NewDust(new Vector2(npc.position.X, npc.position.Y), npc.width, npc.height, DustID.GreenBlood, Scale: 3f);
                    Main.dust[dustIndex4].velocity *= 5f;
                }
                int larvaCount = infestedTime / 180 + 1;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = 0; i < MathHelper.Clamp(larvaCount, 1, 8); i++)
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, RedeHelper.SpreadUp(8), ProjectileType<GrandLarvaFall>(), 0, 0, Main.myPlayer);
                }
            }
            if (infected && infectedTime >= 360 && npc.lifeMax > 5)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath19, npc.position);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ProjectileType<GasCanister_Gas>(), 0, 0, Main.myPlayer);
            }
            if (iceFrozen)
            {
                SoundEngine.PlaySound(SoundID.Item27, npc.position);
                for (int i = 0; i < 30; i++)
                {
                    int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Ice);
                    Main.dust[dust].velocity *= 3f;
                }
            }
            if (burningEyeRingMarked)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 vel = Vector2.UnitX.RotateRandom(6.28f) * 4;
                    for (int i = 0; i < 3; i++)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, vel.RotatedBy(MathHelper.ToRadians(120 * i) + Main.rand.NextFloat(-0.25f, 0.25f)), ProjectileType<BurningEyeRing_Proj>(), 500, 0, Main.myPlayer);
                    }
                }
            }
            return true;
        }
    }
}
