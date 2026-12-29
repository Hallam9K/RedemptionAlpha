using MonoMod.Cil;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Buffs.Cooldowns;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.PostML.Hikarite;
using Redemption.Items.Armor.PostML.Lightning;
using Redemption.Items.Armor.PostML.Vorti;
using Redemption.Items.Armor.PostML.Xenium;
using Redemption.NPCs.Bosses.Neb.Clone;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Critters;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.PostML;
using Redemption.NPCs.Soulless;
using Redemption.Particles;
using Redemption.Projectiles.Magic;
using Redemption.Projectiles.Melee;
using Redemption.Projectiles.Minions;
using Redemption.Projectiles.Minions.BloodBeckoner;
using Redemption.Projectiles.Misc;
using Redemption.Projectiles.Ranged;
using Redemption.Projectiles.Ritualist;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Misc;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Globals.Players
{
    public class BuffPlayer : ModPlayer
    {
        public bool infested;
        public bool devilScented;
        public int infestedTime;
        public bool charisma;
        public bool vendetta;
        public bool thornCirclet;
        public int thornCircletCooldown;
        public bool skeletonFriendly;
        public bool dirtyWound;
        public int dirtyWoundTime;
        public bool heartInsignia;
        public bool wellFed4;
        public bool spiderSwarmed;
        public bool greenRashes;
        public bool glowingPustules;
        public bool fleshCrystals;
        public bool hemorrhageDebuff;
        public bool necrosisDebuff;
        public bool shockDebuff;
        public bool antibodiesBuff;
        public int infectionTimer;
        public bool ensnared;
        public bool lantardPet;
        public bool erhanCross;
        public bool hairLoss;
        public bool bileDebuff;
        public bool spiritVenom;
        public bool snipped;
        public bool island;
        public bool trappedSoul;
        public int trappedSoulTimer;
        public float trappedSoulBoost;
        public bool mechSheath;
        public bool shellCap;
        public bool anglerPot;
        public bool zapField;
        public bool dreamsong;
        public bool dreamsongMusic;
        public bool shadowBinder;
        public int shadowBinderCharge;
        public bool lacerated;
        public bool shadevision;
        public bool shieldGenerator;
        public int shieldGeneratorLife = 250;
        public int shieldGeneratorCD;
        public float shieldGeneratorAlpha;
        public bool holyFire;
        public bool demonFlame;
        public int stunTimer;
        public int stunFrame;
        public bool bowString;
        public bool leatherSheath;
        public bool sandDust;
        public bool badtime;
        public bool powerCell;
        public bool sacredCross;
        public bool shellNecklace;
        public bool gracesGuidance;
        public bool forestCore;
        public bool infectionHeart;
        public int infectionHeartTimer;
        public bool maskOfGrief;
        public bool crystalKnowledge;
        public bool seaEmblem;
        public bool pureChill;
        public bool boilingBlood;
        public bool scarletSkullHaunted;
        public float lightningTimer;
        public bool foolHex;
        public bool titaniumScalpelBuff;
        public int titaniumScalpelDamage;
        public bool skirmish;
        public bool cosmicLocket;
        public bool hydraCorrosion;
        public bool wardbreaker;
        public bool erleasFlower;
        public bool spiderFriendly;
        public bool safetyPillow;
        public bool crackedDrillHead;
        public int crackedDrillHeadCD;
        public float hikariteCharge;
        public bool scorchedWings;
        public bool beelzebub;
        public bool garethsHand;
        public int garethsHandRate = 60;
        public bool vagrantsLantern;
        public bool judgementScales;
        public bool overclockShock;
        public bool necklaceOfSight;
        public bool emeraldPendant;
        public float emeraldPendantCharge;
        public bool potOfAshes;
        public bool skullOfBloodstone;
        public bool beastFangs;
        public bool dragonheartAmulet;
        public bool ironfurAmulet;
        public int ironfurAmuletBonus;
        public bool bewitchedFoxglove;
        public int bewitchedFoxgloveCount;
        public bool burningEyeRing;
        public bool protectorsDagger;
        public bool rowanAura;
        public int rowanCooldown;

        public bool skySquires;
        public bool pureIronBonus;
        public bool dragonLeadBonus;
        public bool xeniumBonus;
        public int hardlightBonus;
        public bool shinkiteHead;
        public bool vortiHead;
        public bool hikariteHead;
        public bool blastBattery;
        public bool xenomiteBonus;
        public bool lightningBonus;
        public bool shinkiteBonus;
        public bool vortiBonus;
        public bool hikariteBonus;
        public bool petrifiedBonus;
        public bool elderWoodBonus;
        public bool commonGuardBonus;

        public bool MetalSet;
        public bool WastelandWaterImmune;
        public bool ChickenForm;
        public bool cruxSpiritExtractor;
        public bool cruxSummonClass;

        public float TrueMeleeDamage = 1f;
        public float Visibility = 1f;
        public float knockbackResist = 1f;
        public float statSpiritScale = 1f;

        public float[] ElementalResistance = new float[15];
        public float[] ElementalDamage = new float[15];

        public bool HidePlayerStunVisual;

        public override void Load()
        {
	        IL_PlayerDrawLayers.DrawPlayer_21_Head += HideHair;
        }

        public override void ResetEffects()
        {
            HidePlayerStunVisual = false;

            devilScented = false;
            charisma = false;
            vendetta = false;
            thornCirclet = false;
            thornCircletCooldown--;
            skeletonFriendly = false;
            heartInsignia = false;
            MetalSet = false;
            spiderSwarmed = false;
            greenRashes = false;
            glowingPustules = false;
            fleshCrystals = false;
            hemorrhageDebuff = false;
            necrosisDebuff = false;
            shockDebuff = false;
            antibodiesBuff = false;
            skySquires = false;
            pureIronBonus = false;
            dragonLeadBonus = false;
            ensnared = false;
            lantardPet = false;
            erhanCross = false;
            hairLoss = false;
            bileDebuff = false;
            spiritVenom = false;
            WastelandWaterImmune = false;
            hardlightBonus = 0;
            xeniumBonus = false;
            lightningBonus = false;
            shinkiteBonus = false;
            snipped = false;
            island = false;
            trappedSoul = false;
            shinkiteHead = false;
            vortiHead = false;
            hikariteHead = false;
            mechSheath = false;
            TrueMeleeDamage = 1f;
            shellCap = false;
            anglerPot = false;
            zapField = false;
            dreamsong = false;
            dreamsongMusic = false;
            shadowBinder = false;
            lacerated = false;
            shadevision = false;
            ChickenForm = false;
            blastBattery = false;
            xenomiteBonus = false;
            shieldGenerator = false;
            holyFire = false;
            demonFlame = false;
            bowString = false;
            leatherSheath = false;
            sandDust = false;
            badtime = false;
            powerCell = false;
            sacredCross = false;
            shellNecklace = false;
            gracesGuidance = false;
            forestCore = false;
            infectionHeart = false;
            maskOfGrief = false;
            crystalKnowledge = false;
            pureChill = false;
            seaEmblem = false;
            boilingBlood = false;
            scarletSkullHaunted = false;
            foolHex = false;
            titaniumScalpelBuff = false;
            skirmish = false;
            cosmicLocket = false;
            vortiBonus = false;
            hikariteBonus = false;
            petrifiedBonus = false;
            elderWoodBonus = false;
            commonGuardBonus = false;
            Visibility = 1;
            hydraCorrosion = false;
            statSpiritScale = 1;
            wardbreaker = false;
            erleasFlower = false;
            spiderFriendly = false;
            safetyPillow = false;
            cruxSpiritExtractor = false;
            crackedDrillHead = false;
            crackedDrillHeadCD--;
            scorchedWings = false;
            beelzebub = false;
            garethsHand = false;
            if (Player.HeldItem.type != ItemType<VagrantsLantern>())
                vagrantsLantern = false;
            judgementScales = false;
            overclockShock = false;
            necklaceOfSight = false;
            if (!emeraldPendant)
                emeraldPendantCharge = 0;
            emeraldPendant = false;
            potOfAshes = false;
            skullOfBloodstone = false;
            beastFangs = false;
            dragonheartAmulet = false;
            ironfurAmulet = false;
            bewitchedFoxglove = false;
            burningEyeRing = false;
            protectorsDagger = false;
            rowanAura = false;
            rowanCooldown--;
            cruxSummonClass = false;

            knockbackResist = 1f;
            Player.RedemptionRad().protectionLevel = 0;

            for (int k = 0; k < ElementalResistance.Length; k++)
                ElementalResistance[k] = 0;
            for (int k = 0; k < ElementalDamage.Length; k++)
                ElementalDamage[k] = 0;
            if (!Player.HasBuff(BuffType<InfestedDebuff>()))
            {
                infested = false;
                infestedTime = 0;
            }
            if (!Player.HasBuff(BuffType<DirtyWoundDebuff>()))
            {
                dirtyWound = false;
                dirtyWoundTime = 0;
            }
        }

        public override void UpdateDead()
        {
            devilScented = false;
            spiderSwarmed = false;
            greenRashes = false;
            glowingPustules = false;
            fleshCrystals = false;
            hemorrhageDebuff = false;
            necrosisDebuff = false;
            shockDebuff = false;
            antibodiesBuff = false;
            ensnared = false;
            hairLoss = false;
            bileDebuff = false;
            trappedSoulTimer = 0;
            trappedSoulBoost = 0;
            shieldGenerator = false;
            shieldGeneratorAlpha = 0;
            lacerated = false;
            sandDust = false;
            badtime = false;
            infectionHeart = false;
            infectionHeartTimer = 0;
            lightningTimer = 0;
            foolHex = false;
            titaniumScalpelBuff = false;
            skirmish = false;
            hydraCorrosion = false;
            hikariteCharge = 0;
            scorchedWings = false;
            emeraldPendantCharge = 0;
            thornCircletCooldown = 0;
            rowanCooldown = 0;

            if (scarletSkullHaunted)
            {
                //Remove the Eye


            }
        }
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (Redemption.RedeSpecialAbility.JustPressed && Player.active && !Player.dead)
            {
                if (xenomiteBonus && !Player.HasBuff(BuffType<XenomiteCooldown>()))
                {
                    SoundEngine.PlaySound(SoundID.Item61, Player.position);
                    Player.AddBuff(BuffType<XenomiteCooldown>(), 20 * 60);
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<GasCanister>(), 0, 0, Main.myPlayer);
                }
                if (hardlightBonus != 0 && !Player.HasBuff(BuffType<HardlightCooldown>()))
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Alarm2, Player.position);

                    Player.AddBuff(BuffType<HardlightCooldown>(), 60 * 30);
                    Vector2 spawn = new(Player.Center.X + Main.rand.Next(-200, 201), Player.Center.Y - 800);
                    switch (hardlightBonus)
                    {
                        case 1: // Ritualist
                            spawn = new(Player.Center.X, Player.Center.Y - 800);
                            Projectile.NewProjectile(Player.GetSource_FromThis(), spawn, Vector2.Zero, ProjectileType<Hardlight_VacuumDrone>(), 0, 0, Main.myPlayer);
                            break;
                        case 2: // Magic
                            Projectile.NewProjectile(Player.GetSource_FromThis(), spawn, Vector2.Zero, ProjectileType<Hardlight_ManaDrone>(), 0, 0, Main.myPlayer);
                            break;
                        case 3: // Melee
                            for (int i = 0; i < 2; i++)
                            {
                                spawn = new(Player.Center.X + Main.rand.Next(-200, 201), Player.Center.Y - 800);
                                Projectile.NewProjectile(Player.GetSource_FromThis(), spawn, Vector2.Zero, ProjectileType<MiniSpaceship>(), 50, 1, Main.myPlayer, i);
                            }
                            break;
                        case 4: // Summoner
                            Projectile.NewProjectile(Player.GetSource_FromThis(), spawn, Vector2.Zero, ProjectileType<Hardlight_Magnet>(), 0, 0, Main.myPlayer);
                            for (int i = 0; i < 2; i++)
                            {
                                spawn = new(Player.Center.X + Main.rand.Next(-200, 201), Player.Center.Y - 800);
                                Projectile.NewProjectile(Player.GetSource_FromThis(), spawn, Vector2.Zero, ProjectileType<Hardlight_MissileDrone>(), 0, 0, Main.myPlayer);
                            }
                            break;
                        case 5: // Ranger
                            if (Player.whoAmI == Main.myPlayer)
                                Projectile.NewProjectile(Player.GetSource_FromThis(), Main.MouseWorld, Vector2.Zero, ProjectileType<Hardlight_SoSCrosshair>(), 400, 8, Main.myPlayer);
                            break;

                    }
                }
                if (lightningBonus && Player.HasBuff(BuffType<LightningChargedBuff>()))
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.ElectricNoise, Player.position);
                    Player.AddBuff(BuffType<ThunderBoltChargedBuff>(), 3 * 60);
                    Player.ClearBuff(BuffType<LightningChargedBuff>());
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<Thunderbolt>(), 5000, 0, Main.myPlayer);
                }
                if (vortiBonus && !Player.HasBuff(BuffType<SupernovaCooldown>()))
                {
                    Player.AddBuff(BuffType<SupernovaCooldown>(), 60 * 60);
                }
                if (xeniumBonus)
                {
                    if (Player.GetModPlayer<XeniumCannon_Player>().cannonOn)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ShootChange with { Pitch = -.1f }, Player.position);

                        Player.GetModPlayer<XeniumCannon_Player>().cannonOn = false;
                    }
                    else
                    {
                        Player.releaseUseItem = false;
                        Player.controlUseItem = false;

                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.owner != Main.myPlayer)
                                continue;

                            if (proj.ownerHitCheck || Player.heldProj == proj.whoAmI)
                                proj.Kill();
                        }

                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.ShootChange with { Pitch = -.2f }, Player.position);
                            DustHelper.DrawDustImage(Player.Center, DustID.GreenFairy, 0.1f, "Redemption/Effects/DustImages/WarpShape", 1.5f, true, 0);
                        }
                        Player.GetModPlayer<XeniumCannon_Player>().oldSelectedItem = Player.selectedItem;
                        Player.GetModPlayer<XeniumCannon_Player>().cannonOn = true;
                    }
                }
                if (hikariteBonus)
                {
                    if (hikariteCharge < HikariteHolyShield.MAX_BASH)
                    {
                        if (Player.ownedProjectileCounts[ProjectileType<HikariteHolyShield>()] < 1)
                        {
                            SoundEngine.PlaySound(CustomSounds.PlungingJavelin, Player.position);
                            SoundEngine.PlaySound(CustomSounds.Rouse.WithPitchOffset(1), Player.position);
                            Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<HikariteHolyShield>(), 0, 0, Main.myPlayer);
                        }
                    }
                    else
                    {
                        SoundEngine.PlaySound(CustomSounds.RapturousAdvent);

                        Vector2 pos = Vector2.Lerp(Player.RotatedRelativePoint(Player.MountedCenter), Player.Top, 0.75f);
                        for (int i = 0; i < 32; i++)
                        {
                            RedeParticleManager.CreateAdditiveGlowParticle(pos, RedeHelper.PolarVector(3, MathHelper.TwoPi / 32f * i), Vector2.One * 0.25f, Color.Yellow, 40);
                        }
                        Player.releaseUseItem = false;
                        Player.controlUseItem = false;

                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.owner != Main.myPlayer)
                                continue;

                            if (proj.ownerHitCheck || Player.heldProj == proj.whoAmI)
                                proj.Kill();
                        }

                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.Saint9 with { Volume = 0.25f }, Player.position);
                        }
                        Player.GetModPlayer<HolySword_Player>().oldSelectedItem = Player.selectedItem;
                        Player.GetModPlayer<HolySword_Player>().holySwordOn = true;
                    }
                }
                if (commonGuardBonus && !Player.HasBuff<CommonGuardFlagCooldown>())
                {
                    Player.AddBuff(BuffType<CommonGuardFlagCooldown>(), 600);

                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type != ProjectileType<CommonGuardFlag_Proj>() || proj.owner != Player.whoAmI)
                            continue;
                        proj.timeLeft = 2;
                    }

                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center - new Vector2(0, 96), Vector2.Zero, ProjectileType<CommonGuardFlag_Proj>(), 0, 0, Main.myPlayer);
                }
            }
        }
        public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
        {
            if (elderWoodBonus && (item.HasElementItem(ElementID.Nature) || item.HasElementItem(ElementID.Poison)))
            {
                reduce -= .5f;
            }
        }
        public override void UpdateEquips()
        {
            if (snipped)
            {
                if (Player.mount.CanFly())
                    Player.mount.Dismount(Player);

                Player.wingTimeMax /= 2;
                if (Player.wingTime > Player.wingTimeMax)
                    Player.wingTime = Player.wingTimeMax;
            }
            if (NPC.AnyNPCs(NPCType<Nebuleus2>()) || NPC.AnyNPCs(NPCType<Nebuleus2_Clone>()) || NPC.AnyNPCs(NPCType<OS>()))
                Player.wingTime = Player.wingTimeMax;

            if (foolHex)
            {
                if (Player.mount.CanFly())
                    Player.mount.Dismount(Player);

                Player.wingTime = 0;
                Player.wings = 0;
                Player.wingsLogic = 0;
                Player.rocketBoots = 0;
                Player.sandStorm = false;
                Player.blockExtraJumps = true;
                Player.spikedBoots = 0;
                Player.slowFall = false;
                Player.gravControl = false;
                Player.gravControl2 = false;

                if ((Player.HeldItem.createTile > -1 || Player.HeldItem.createWall > -1) && !ItemID.Sets.Torches[Player.HeldItem.type])
                {
                    if (Player.HeldItem.createTile != TileType<DoppelsSwordTile>())
                        Player.controlUseItem = false;
                }

                if (Player.miscEquips[4].type != ItemType<KeepHook>() || (ArenaSystem.ArenaActive && ArenaSystem.ArenaBoss is ArenaBoss.Fool))
                    Player.RemoveAllGrapplingHooks();
            }
            if (scorchedWings)
            {
                if (Player.mount.CanFly())
                    Player.mount.Dismount(Player);

                Player.wings = 0;
                Player.wingsLogic = 0;

                if (!ItemID.Sets.Torches[Player.HeldItem.type])
                    Player.noBuilding = true;
            }
        }
        public override void PostUpdateEquips()
        {
            if (scarletSkullHaunted && Player.ownedProjectileCounts[ProjectileType<HostileBloodBeckoner>()] == 0 && Player.whoAmI == Main.myPlayer)
            {
                Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, Vector2.Zero, ProjectileType<HostileBloodBeckoner>(), 80, 5f, Player.whoAmI);
            }

            if (trappedSoul)
            {
                if (trappedSoulTimer++ >= 600)
                {
                    trappedSoulBoost = 0;
                    Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ItemType<TrappedSoulBauble>())), Player.Center, Vector2.Zero, ProjectileType<SoulShockwave_Proj>(), 0, 0, Main.myPlayer);
                    trappedSoulTimer = 0;
                }
            }
            if (infectionHeart)
            {
                if (infectionHeartTimer++ >= 300)
                {
                    Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ItemType<HeartOfInfection>())), Player.Center, Vector2.Zero, ProjectileType<InfectionShockwave_Proj>(), 0, 0, Main.myPlayer);
                    infectionHeartTimer = 0;
                }
            }
            if (lightningBonus)
            {
                if (!Player.HasBuff<LightningChargedBuff>())
                {
                    bool foundTarget = false;
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        Terraria.NPC npc = Main.npc[i];
                        float distance = (npc.Center - Player.Center).Length();
                        if (!(distance < 2000) || !npc.active || (!npc.chaseable && npc.type != NPCID.CultistBoss) || npc.dontTakeDamage || npc.friendly || npc.lifeMax <= 5 || npc.Redemption().invisible || npc.immortal)
                            continue;

                        foundTarget = true;
                    }
                    if (foundTarget)
                        lightningTimer += 5 - MathHelper.Lerp(1, 4, Player.velocity.Length() / 30);
                }
                if (lightningTimer >= 3000)
                {
                    Player.AddBuff(BuffType<LightningChargedBuff>(), 7 * 60);
                    int p = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<UkonArrowStrike>(), 0, 0, Main.myPlayer, 0, 1);
                    Main.projectile[p].localAI[0] = 35;
                    Main.projectile[p].alpha = 0;
                    Main.projectile[p].position.Y -= 540;
                    Main.projectile[p].frame = 12;
                    Main.projectile[p].friendly = false;
                    Main.projectile[p].hostile = false;
                    Main.projectile[p].netUpdate = true;
                    lightningTimer = 0;
                }
            }
            if (shinkiteBonus)
            {
                if (Player.ownedProjectileCounts[ProjectileType<ShinkiteGraze>()] < 1 && Player.ownedProjectileCounts[ProjectileType<ShinkiteImp>()] < 5)
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<ShinkiteGraze>(), 0, 0, Main.myPlayer);
            }
            if (vortiBonus && !Player.HasBuff(BuffType<SupernovaCooldown>()))
            {
                if (Player.ownedProjectileCounts[ProjectileType<VortiStar1>()] < 1)
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<VortiStar1>(), 0, 0, Main.myPlayer);
                if (Player.ownedProjectileCounts[ProjectileType<VortiStar2>()] < 1)
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<VortiStar2>(), 0, 0, Main.myPlayer);
            }
            if (!hikariteBonus || Player.GetModPlayer<HolySword_Player>().holySwordOn)
                hikariteCharge = 0;

            if (beelzebub)
            {
                if (Player.ownedProjectileCounts[ProjectileType<BlueFly_Proj>()] < 20 && Main.rand.NextBool(100))
                {
                    Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ItemType<BeelzebubConcoction>())), Player.Center, Vector2.Zero, ProjectileType<BlueFly_Proj>(), 20, 0, Player.whoAmI);
                }
            }
            if (necklaceOfSight)
                Player.GetCritChance<GenericDamageClass>() += 6;
            if (emeraldPendant)
            {
                emeraldPendantCharge = MathHelper.Clamp(emeraldPendantCharge, 0, 50000);
                Player.statDefense += (int)(emeraldPendantCharge * 0.001f);
            }
            if (dragonheartAmulet)
            {
                if (ElementalDamage[ElementID.Fire] > 0)
                    ElementalDamage[ElementID.Fire] *= 0.5f;
                float critBonus = MathF.Max(0, ElementalDamage[ElementID.Fire]) * 100;
                Player.GetCritChance(DamageClass.Generic) += critBonus;
            }
            if (ironfurAmulet)
            {
                int defenseBonus = 0;
                while (ElementalResistance[ElementID.Ice] >= 0.04f)
                {
                    ElementalResistance[ElementID.Ice] -= 0.04f;
                    defenseBonus++;
                    if (defenseBonus >= 10)
                        break;
                }
                ironfurAmuletBonus = defenseBonus;
                Player.statDefense += defenseBonus;
            }
            if (bewitchedFoxglove)
            {
                while (ElementalDamage[ElementID.Nature] >= 0.04f)
                {
                    bewitchedFoxgloveCount += 1;
                    ElementalDamage[ElementID.Nature] -= 0.04f;
                    if (bewitchedFoxgloveCount >= 5)
                        break;
                }
            }
        }
        public override void PostUpdateBuffs()
        {
            #region Infection
            if (greenRashes)
            {
                infectionTimer++;
                if (antibodiesBuff)
                {
                    Player.ClearBuff(BuffType<GreenRashesDebuff>());
                    infectionTimer = 0;
                }
                if (infectionTimer >= 3600)
                {
                    Player.ClearBuff(BuffType<GreenRashesDebuff>());
                    Player.AddBuff(BuffType<GlowingPustulesDebuff>(), 10000);
                    infectionTimer = 0;
                }
            }
            else if (glowingPustules)
            {
                infectionTimer++;
                if (infectionTimer >= 3600)
                {
                    Player.ClearBuff(BuffType<GlowingPustulesDebuff>());
                    Player.AddBuff(BuffType<FleshCrystalsDebuff>(), 10000);
                    infectionTimer = 0;
                }
            }
            else if (fleshCrystals)
            {
                infectionTimer++;
                if (infectionTimer >= 3600)
                {
                    Player.AddBuff(BuffType<ShockDebuff>(), 10000);
                    infectionTimer = 0;
                }
            }
            else
            {
                if (infectionTimer >= 3000)
                    Player.AddBuff(BuffType<AntibodiesDebuff>(), 18000);
                infectionTimer = 0;
            }

            if (shockDebuff && !Main.dedServ)
            {
                Terraria.Graphics.Effects.Filters.Scene["MoR:FogOverlay"]?.GetShader().UseOpacity(0.3f).UseIntensity(1f)
                    .UseColor(Color.DarkOliveGreen).UseImage(CommonTextures.PerlinNoise.Value);
                Player.ManageSpecialBiomeVisuals("MoR:FogOverlay", shockDebuff);
            }
            #endregion

            if (Player.HasBuff<StunnedDebuff>())
            {
                if (stunTimer++ > 4)
                {
                    stunTimer = 0;
                    if (stunFrame++ >= 3)
                        stunFrame = 0;
                }
            }
            if (vagrantsLantern)
                Player.buffImmune[BuffID.Chilled] = true;
        }
        public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (thornCirclet && item.CountsAsClass(DamageClass.Magic))
            {
                if (thornCircletCooldown <= 0)
                {
                    thornCircletCooldown = 90;
                    for (int i = 0; i < Main.rand.Next(3, 6); i++)
                    {
                        int p = Projectile.NewProjectile(source, position, RedeHelper.PolarVector(Main.rand.NextFloat(7, 13), (Main.MouseWorld - Player.Center).ToRotation() + Main.rand.NextFloat(-0.2f, 0.2f)), ProjectileID.Stinger, 10, knockback, Main.myPlayer);
                        Main.projectile[p].DamageType = DamageClass.Magic;
                        Main.projectile[p].friendly = true;
                        Main.projectile[p].penetrate = 3;
                        Main.projectile[p].hostile = false;
                        Main.projectile[p].tileCollide = true;
                        Main.projectile[p].timeLeft = 200;
                        Main.projectile[p].usesLocalNPCImmunity = true;
                        Main.projectile[p].localNPCHitCooldown = -1;
                    }
                }
            }
            return base.Shoot(item, source, position, velocity, type, damage, knockback);
        }
        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            if (vendetta)
                npc.AddBuff(BuffID.Poisoned, 300);
            if (judgementScales && npc.HasElement(ElementID.Holy))
                Player.ClearBuff(BuffType<DamnationDebuff>());
            if (emeraldPendant)
                emeraldPendantCharge -= 10000;
        }
        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            if (judgementScales && proj.HasElement(ElementID.Holy))
                Player.ClearBuff(BuffType<DamnationDebuff>());
            if (emeraldPendant)
                emeraldPendantCharge -= 10000;
        }
        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (shellCap && proj.velocity.Y > 1 && proj.Bottom.Y < Player.Center.Y)
            {
                SoundEngine.PlaySound(SoundID.NPCHit38, Player.position);
                Player.noKnockback = true;
                modifiers.FinalDamage *= 0.75f;
            }
            modifiers.Knockback *= knockbackResist;

            if (!RedeConfigServer.Instance.ElementDisable)
            {
                #region Elemental Resistances
                float multiplier = 1;
                if (proj.HasElement(ElementID.Arcane))
                    multiplier *= 1 - ElementalResistance[ElementID.Arcane];
                if (proj.HasElement(ElementID.Fire))
                    multiplier *= 1 - ElementalResistance[ElementID.Fire];
                if (proj.HasElement(ElementID.Water))
                    multiplier *= 1 - ElementalResistance[ElementID.Water];
                if (proj.HasElement(ElementID.Ice))
                    multiplier *= 1 - ElementalResistance[ElementID.Ice];
                if (proj.HasElement(ElementID.Earth))
                    multiplier *= 1 - (ElementalResistance[ElementID.Earth]);
                if (proj.HasElement(ElementID.Wind))
                    multiplier *= 1 - ElementalResistance[ElementID.Wind];
                if (proj.HasElement(ElementID.Thunder))
                    multiplier *= 1 - ElementalResistance[ElementID.Thunder];
                if (proj.HasElement(ElementID.Holy))
                    multiplier *= 1 - ElementalResistance[ElementID.Holy];
                if (proj.HasElement(ElementID.Shadow))
                    multiplier *= 1 - ElementalResistance[ElementID.Shadow];
                if (proj.HasElement(ElementID.Nature))
                    multiplier *= 1 - ElementalResistance[ElementID.Nature];
                if (proj.HasElement(ElementID.Poison))
                    multiplier *= 1 - ElementalResistance[ElementID.Poison];
                if (proj.HasElement(ElementID.Blood))
                    multiplier *= 1 - ElementalResistance[ElementID.Blood];
                if (proj.HasElement(ElementID.Psychic))
                    multiplier *= 1 - ElementalResistance[ElementID.Psychic];
                if (proj.HasElement(ElementID.Celestial))
                    multiplier *= 1 - ElementalResistance[ElementID.Celestial];

                ElementalNPC.ElementalEffects(Player, proj, ref multiplier, ref modifiers);

                if (multiplier == 1)
                    return;

                multiplier = (int)Math.Round(multiplier * 100);
                multiplier /= 100;

                if (multiplier >= 1.1f)
                    CombatText.NewText(Player.getRect(), Color.IndianRed, multiplier + "x", true, true);
                else if (multiplier <= 0.9f)
                    CombatText.NewText(Player.getRect(), Color.CornflowerBlue, multiplier + "x", true, true);

                modifiers.FinalDamage *= multiplier;
                #endregion
            }
        }
        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (shellCap && npc.velocity.Y > 1 && npc.Bottom.Y < Player.Center.Y)
            {
                SoundEngine.PlaySound(SoundID.NPCHit38, Player.position);
                Player.noKnockback = true;
                modifiers.FinalDamage *= 0.75f;
            }
            modifiers.Knockback *= knockbackResist;

            if (!RedeConfigServer.Instance.ElementDisable)
            {
                #region Elemental Resistances
                float multiplier = 1;
                if (npc.HasElement(ElementID.Arcane))
                    multiplier *= 1 - ElementalResistance[ElementID.Arcane];
                if (npc.HasElement(ElementID.Fire))
                    multiplier *= 1 - ElementalResistance[ElementID.Fire];
                if (npc.HasElement(ElementID.Water))
                    multiplier *= 1 - ElementalResistance[ElementID.Water];
                if (npc.HasElement(ElementID.Ice))
                    multiplier *= 1 - ElementalResistance[ElementID.Ice];
                if (npc.HasElement(ElementID.Earth))
                    multiplier *= 1 - ElementalResistance[ElementID.Earth];
                if (npc.HasElement(ElementID.Wind))
                    multiplier *= 1 - ElementalResistance[ElementID.Wind];
                if (npc.HasElement(ElementID.Thunder))
                    multiplier *= 1 - ElementalResistance[ElementID.Thunder];
                if (npc.HasElement(ElementID.Holy))
                    multiplier *= 1 - ElementalResistance[ElementID.Holy];
                if (npc.HasElement(ElementID.Shadow) || (npc.netID is NPCID.BlackSlime or NPCID.BabySlime or NPCID.Slimeling))
                    multiplier *= 1 - ElementalResistance[ElementID.Shadow];
                if (npc.HasElement(ElementID.Nature) || (npc.netID is NPCID.JungleSlime))
                    multiplier *= 1 - ElementalResistance[ElementID.Nature];
                if (npc.HasElement(ElementID.Poison))
                    multiplier *= 1 - ElementalResistance[ElementID.Poison];
                if (npc.HasElement(ElementID.Blood))
                    multiplier *= 1 - ElementalResistance[ElementID.Blood];
                if (npc.HasElement(ElementID.Psychic))
                    multiplier *= 1 - ElementalResistance[ElementID.Psychic];
                if (npc.HasElement(ElementID.Celestial))
                    multiplier *= 1 - ElementalResistance[ElementID.Celestial];

                ElementalNPC.ElementalEffects(Player, npc, ref multiplier, ref modifiers);

                if (multiplier == 1)
                    return;

                multiplier = (int)Math.Round(multiplier * 100);
                multiplier /= 100;

                if (multiplier >= 1.1f)
                    CombatText.NewText(Player.getRect(), Color.IndianRed, multiplier + "x", true, true);
                else if (multiplier <= 0.9f)
                    CombatText.NewText(Player.getRect(), Color.CornflowerBlue, multiplier + "x", true, true);

                modifiers.FinalDamage *= multiplier;
                #endregion
            }
        }
        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (leatherSheath && target.life >= target.lifeMax && target.type != NPCID.TargetDummy)
                modifiers.SetCrit();

            if (protectorsDagger && item.CountsAsClass(DamageClass.Melee) && Player.HasBuff(BuffID.ParryDamageBuff))
                modifiers.SetCrit();

            modifiers.FinalDamage *= TrueMeleeDamage;
            if (item.axe > 0 || item.Redemption().TechnicallyAxe)
                modifiers.CritDamage += 1f;
            if (rowanAura)
                modifiers.FinalDamage *= .75f;
            if (garethsHand)
                modifiers.FinalDamage *= .5f;
        }
        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (protectorsDagger && proj.CountsAsClass(DamageClass.Melee) && Player.HasBuff(BuffID.ParryDamageBuff))
                modifiers.SetCrit();

            if (proj.Redemption().TechnicallyMelee)
            {
                if (leatherSheath && target.life >= target.lifeMax && target.type != NPCID.TargetDummy)
                    modifiers.SetCrit();

                modifiers.FinalDamage *= TrueMeleeDamage;
            }
            if (proj.Redemption().IsAxe)
                modifiers.CritDamage += 1f;
            if (rowanAura)
                modifiers.FinalDamage *= .75f;
            if (garethsHand)
                modifiers.FinalDamage *= .5f;
        }
        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
        }
        public override void ModifyItemScale(Item item, ref float scale)
        {
            if (protectorsDagger && item.CountsAsClass(DamageClass.Melee))
                scale *= 1.25f;
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ProjHelper.projOwners.TryGetValue(proj.whoAmI, out (Entity entity, IEntitySource source) value) && value.entity is NPC)
                return;

            if (charisma)
                target.AddBuff(BuffID.Midas, 300);
            if (pureIronBonus && Main.rand.NextBool(3))
                target.AddBuff(BuffType<PureChillDebuff>(), 300);
            if (dragonLeadBonus && Main.rand.NextBool(3))
                target.AddBuff(BuffType<DragonblazeDebuff>(), 300);
            if (mechSheath && proj.Redemption().TechnicallyMelee && Player.ownedProjectileCounts[ProjectileType<PhantomCleaver_F2>()] == 0 && RedeHelper.Chance(0.1f))
            {
                if (proj.CountsAsClass(DamageClass.Melee))
                    Projectile.NewProjectile(proj.GetSource_FromAI(), new Vector2(target.Center.X, target.position.Y - 200), Vector2.Zero, ProjectileType<PhantomCleaver_F2>(), damageDone / 2, proj.knockBack, Main.myPlayer, target.whoAmI);
            }
            if (shadowBinder)
            {
                if (target.life <= 0 && target.lifeMax >= 5000)
                {
                    for (int i = 0; i < 10; ++i)
                    {
                        Dust dust = Dust.NewDustDirect(target.position, target.width, target.height, DustID.DungeonSpirit, Scale: 2f);
                        dust.velocity = -Player.DirectionTo(dust.position) * 20;
                        dust.noGravity = true;
                    }
                    if (shadowBinderCharge < 100)
                        shadowBinderCharge += 1;
                }
            }
            if ((sacredCross || gracesGuidance) && hit.Crit && Main.rand.NextBool(2) && proj.type != ProjectileType<Lightmass>() && proj.HasElement(ElementID.Holy))
            {
                if (Player.ownedProjectileCounts[ProjectileType<Lightmass>()] < 20)
                {
                    SoundEngine.PlaySound(SoundID.Item101, Player.Center);
                    for (int i = 0; i < Main.rand.Next(3, 6); i++)
                        Projectile.NewProjectile(proj.GetSource_FromThis(), target.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), ProjectileType<Lightmass>(), 15, proj.knockBack / 4, Main.myPlayer, 0, 1);
                }
            }
            if (crystalKnowledge && Main.rand.NextBool(4) && proj.type != ProjectileType<ElementalCrystal>() && proj.GetFirstElement(true) != 0 && Player.ownedProjectileCounts[ProjectileType<ElementalCrystal>()] < 5)
            {
                Player.AddBuff(BuffType<CrystalKnowledgeBuff>(), 10);
                Projectile.NewProjectile(proj.GetSource_FromAI(), Player.Center, Vector2.Zero, ProjectileType<ElementalCrystal>(), 40, 1, Main.myPlayer, 0, proj.GetRandomElement(true));
            }
            if (seaEmblem && Main.rand.NextBool(3) && proj.HasElement(ElementID.Water))
                target.AddBuff(BuffType<SoakedDebuff>(), 600);
            if (target.life <= 0 && target.lifeMax > 5 && Main.rand.NextBool(6))
            {
                if (Main.player[proj.owner].HasBuff(BuffType<SoulboundBuff>()) && target.type != NPCID.DungeonSpirit && target.type != NPCType<LostSoulNPC>() && target.type != NPCType<ShadesoulNPC>())
                {
                    RedeHelper.SpawnNPC(target.GetSource_Loot(), (int)target.Center.X, (int)target.Center.Y, NPCType<LostSoulNPC>());
                }
                if (Main.player[proj.owner].ZoneDungeon && NPC.downedPlantBoss && Main.player[proj.owner].HasBuff(BuffType<SoulboundBuff>()) && target.type != NPCID.DungeonSpirit && target.type != NPCType<LostSoulNPC>() && target.type != NPCType<ShadesoulNPC>())
                {
                    RedeHelper.SpawnNPC(target.GetSource_Loot(), (int)target.Center.X, (int)target.Center.Y, NPCID.DungeonSpirit);
                }
                if (Main.player[proj.owner].HasBuff(BuffType<ShadeboundBuff>()) && target.type != NPCID.DungeonSpirit && target.type != NPCType<LostSoulNPC>() && target.type != NPCType<ShadesoulNPC>())
                {
                    RedeHelper.SpawnNPC(target.GetSource_Loot(), (int)target.Center.X, (int)target.Center.Y, NPCType<ShadesoulNPC>());
                }
            }
            if (safetyPillow && proj.Redemption().TechnicallyMelee && (proj.CountsAsClass(DamageClass.Melee) || proj.CountsAsClass<RitualistDaggerClass>()))
            {
                SoundEngine.PlaySound(SoundID.DoubleJump.WithVolumeScale(.5f), Player.position);
                Player.velocity -= (target.Center.DirectionFrom(Player.Center) * 10 * (1 - target.knockBackResist)) / 2;
            }
            if (crackedDrillHead && crackedDrillHeadCD <= 0 && Main.rand.NextBool(10) && Player.ownedProjectileCounts[ProjectileType<SpiritDrillHead>()] == 0)
            {
                Projectile.NewProjectile(proj.GetSource_FromAI(), Player.Center, RedeHelper.PolarVector(9, (Player.Center - target.Center).ToRotation()), ProjectileType<SpiritDrillHead>(), 400, 1, Main.myPlayer, target.whoAmI);
                crackedDrillHeadCD = 600;
            }
            if (thornCirclet && !proj.npcProj && proj.CountsAsClass(DamageClass.Melee) && Main.rand.NextBool(3))
            {
                if (target.life <= 0 && target.lifeMax > 5)
                {
                    for (int i = 0; i < Main.rand.Next(2, 4); i++)
                    {
                        int p = Projectile.NewProjectile(proj.GetSource_FromAI(), target.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), ProjectileType<ThornArrowSeed>(), 10, 3, proj.owner, 1);
                        Main.projectile[p].DamageType = DamageClass.Melee;
                        Main.projectile[p].netUpdate = true;
                    }
                }
            }
            if (emeraldPendant && proj.HasElement(ElementID.Earth))
                emeraldPendantCharge += damageDone;
        }
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (charisma)
                target.AddBuff(BuffID.Midas, 300);
            if (pureIronBonus && Main.rand.NextBool(3))
                target.AddBuff(BuffType<PureChillDebuff>(), 300);
            if (dragonLeadBonus && Main.rand.NextBool(3))
                target.AddBuff(BuffType<DragonblazeDebuff>(), 300);
            if (mechSheath && Player.ownedProjectileCounts[ProjectileType<PhantomCleaver_F2>()] == 0 && RedeHelper.Chance(0.1f))
            {
                if (item.CountsAsClass(DamageClass.Melee))
                    Projectile.NewProjectile(Player.GetSource_ItemUse(item), new Vector2(target.Center.X, target.position.Y - 200), Vector2.Zero, ProjectileType<PhantomCleaver_F2>(), damageDone / 2, item.knockBack, Main.myPlayer, target.whoAmI);
            }
            if (shadowBinder)
            {
                if (target.life <= 0 && target.lifeMax >= 5000)
                {
                    for (int i = 0; i < 10; ++i)
                    {
                        Dust dust = Dust.NewDustDirect(target.position, target.width, target.height, DustID.DungeonSpirit, Scale: 2f);
                        dust.velocity = -Player.DirectionTo(dust.position) * 20;
                        dust.noGravity = true;
                    }
                    if (shadowBinderCharge < 100)
                        shadowBinderCharge += 1;
                }
            }
            if ((sacredCross || gracesGuidance) && hit.Crit && Main.rand.NextBool(2) && item.HasElement(ElementID.Holy))
            {
                if (Player.ownedProjectileCounts[ProjectileType<Lightmass>()] < 10)
                {
                    SoundEngine.PlaySound(SoundID.Item101, Player.Center);
                    for (int i = 0; i < Main.rand.Next(3, 6); i++)
                        Projectile.NewProjectile(Player.GetSource_ItemUse(item), target.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), ProjectileType<Lightmass>(), 15, item.knockBack / 4, Main.myPlayer);
                }
            }
            if (crystalKnowledge && Main.rand.NextBool(4) && item.GetFirstElement(true) != 0 && Player.ownedProjectileCounts[ProjectileType<ElementalCrystal>()] < 5)
            {
                Player.AddBuff(BuffType<CrystalKnowledgeBuff>(), 10);
                Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.Center, Vector2.Zero, ProjectileType<ElementalCrystal>(), 40, 1, Main.myPlayer, 0, item.GetRandomElement(true));
            }
            if (seaEmblem && Main.rand.NextBool(3) && item.HasElement(ElementID.Water))
                target.AddBuff(BuffType<SoakedDebuff>(), 600);
            if (target.life <= 0 && target.lifeMax > 5 && Main.rand.NextBool(6))
            {
                if (Player.HasBuff(BuffType<SoulboundBuff>()) && target.type != NPCID.DungeonSpirit && target.type != NPCType<LostSoulNPC>() && target.type != NPCType<ShadesoulNPC>())
                {
                    RedeHelper.SpawnNPC(target.GetSource_Loot(), (int)target.Center.X, (int)target.Center.Y, NPCType<LostSoulNPC>());
                }
                if (Player.ZoneDungeon && NPC.downedPlantBoss && Player.HasBuff(BuffType<SoulboundBuff>()) && target.type != NPCID.DungeonSpirit && target.type != NPCType<LostSoulNPC>() && target.type != NPCType<ShadesoulNPC>())
                {
                    RedeHelper.SpawnNPC(target.GetSource_Loot(), (int)target.Center.X, (int)target.Center.Y, NPCID.DungeonSpirit);
                }
                if (Player.HasBuff(BuffType<ShadeboundBuff>()) && target.type != NPCID.DungeonSpirit && target.type != NPCType<LostSoulNPC>() && target.type != NPCType<ShadesoulNPC>())
                {
                    RedeHelper.SpawnNPC(target.GetSource_Loot(), (int)target.Center.X, (int)target.Center.Y, NPCType<ShadesoulNPC>());
                }
            }
            if (safetyPillow)
            {
                SoundEngine.PlaySound(SoundID.DoubleJump.WithVolumeScale(.5f), Player.position);
                Player.velocity -= (target.Center.DirectionFrom(Player.Center) * 10 * (1 - target.knockBackResist)) / 2;
            }
            if (crackedDrillHead && crackedDrillHeadCD <= 0 && Main.rand.NextBool(10))
            {
                Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.Center, RedeHelper.PolarVector(9, (Player.Center - target.Center).ToRotation()), ProjectileType<SpiritDrillHead>(), 400, 1, Main.myPlayer, target.whoAmI);
                crackedDrillHeadCD = 600;
            }
            if (thornCirclet && item.CountsAsClass(DamageClass.Melee) && Main.rand.NextBool(3))
            {
                if (target.life <= 0 && target.lifeMax > 5)
                {
                    for (int i = 0; i < Main.rand.Next(2, 4); i++)
                    {
                        int p = Projectile.NewProjectile(Player.GetSource_ItemUse(item), target.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-9, -5)), ProjectileType<ThornArrowSeed>(), 10, 3, Player.whoAmI, 1);
                        Main.projectile[p].DamageType = DamageClass.Melee;
                        Main.projectile[p].netUpdate = true;
                    }
                }
            }
            if (emeraldPendant && item.HasElement(ElementID.Earth))
                emeraldPendantCharge += damageDone;
        }
        public override void UpdateLifeRegen()
        {
            if (garethsHand)
            {
                if (Player.miscCounter % garethsHandRate == 0)
                    Player.Heal(25);
            }
        }
        public override void UpdateBadLifeRegen()
        {
            if (infested)
            {
                infestedTime++;
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= infestedTime / 120;
                if (Player.statDefense > 0)
                    Player.statDefense -= infestedTime / 120;
                if (infestedTime > 120)
                    Player.moveSpeed *= 0.8f;
            }
            if (dirtyWound)
            {
                dirtyWoundTime++;
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= dirtyWoundTime / 500;

                if (Player.wet && !Player.lavaWet)
                    Player.ClearBuff(BuffType<DirtyWoundDebuff>());
            }
            if (spiderSwarmed)
                Player.lifeRegen -= 4;
            if (ensnared)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= (int)(Player.velocity.Length() * 20);
            }
            if (bileDebuff)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;

                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 10;
                Player.statDefense -= 15;
            }
            if (spiritVenom)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;

                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 30;
            }
            if (overclockShock)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;

                Player.lifeRegenTime = 0;
                Player.lifeRegen -= (int)(Player.velocity.Length() * 10);
            }
            if ((Player.InModBiome<WastelandPurityBiome>() || Player.InModBiome<LabBiome>()) && Player.wet && !Player.lavaWet && !Player.honeyWet && !Player.RedemptionPlayerBuff().WastelandWaterImmune)
            {
                if (Player.lifeRegen > 10)
                    Player.lifeRegen = 10;

                Player.lifeRegenTime = 0;
                int DoT = 60;
                if (petrifiedBonus)
                    DoT = 10;
                Player.lifeRegen -= DoT;
            }
            if (lacerated)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= (int)(Player.statLifeMax2 * 0.04f);
            }
            if (holyFire)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;

                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 500;
            }
            if (demonFlame)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;

                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 500;
            }
            if (sandDust)
                Player.statDefense -= 8;
            if (badtime)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 1000;
                Player.statDefense -= 99;
            }
            if (pureChill)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;

                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 8;
            }
        }
        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (infested)
            {
                r = 0.5f;
                g = 1;
                b = 0.3f;
            }
            if (glowingPustules || fleshCrystals || shockDebuff)
            {
                r = 0.3f;
                g = 0.8f;
                b = 0.3f;
            }
            if (spiderSwarmed)
            {
                if (Main.rand.NextBool(10) && drawInfo.shadow == 0f)
                {
                    int dust = Dust.NewDust(drawInfo.Position, Player.width, Player.height, DustType<SpiderSwarmerDust>(), Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f);
                    Main.dust[dust].noGravity = true;
                    drawInfo.DustCache.Add(dust);
                }
            }
            if (Player.HasBuff(BuffType<StaticStunDebuff>()) || overclockShock)
            {
                if (Main.rand.NextBool(4) && drawInfo.shadow == 0f)
                {
                    int dust = Dust.NewDust(drawInfo.Position, Player.width, Player.height, DustID.Electric, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, default, 1.8f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                    drawInfo.DustCache.Add(dust);
                }
            }
            if (bileDebuff)
            {
                if (Main.rand.NextBool(4) && drawInfo.shadow == 0f)
                {
                    int dust = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), Player.width + 4, Player.height + 4, DustID.GreenFairy, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, default, 1.2f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                    drawInfo.DustCache.Add(dust);
                }
            }
            if (spiritVenom)
            {
                if (Main.rand.NextBool(4) && drawInfo.shadow == 0f)
                {
                    int dust = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), Player.width + 4, Player.height + 4, DustID.Venom, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, default, 1.2f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                    drawInfo.DustCache.Add(dust);
                }
                if (Main.rand.NextBool(4) && !Main.gamePaused && drawInfo.shadow == 0f)
                    RedeParticleManager.CreateGlowParticle(RedeHelper.RandAreaInEntity(Player), RedeHelper.Spread(2), .2f, Color.BlueViolet, Main.rand.Next(50, 60));
            }
            if (holyFire)
            {
                if (Main.rand.NextBool(4) && !Main.gamePaused && drawInfo.shadow == 0f)
                    RedeParticleManager.CreateGlowParticle(RedeHelper.RandAreaInEntity(Player), new Vector2(0, -1), 1f, Color.LightGoldenrodYellow, Main.rand.Next(50, 60));
            }
            if (demonFlame)
            {
                if (Main.rand.NextBool(4) && !Main.gamePaused && drawInfo.shadow == 0f)
                    RedeParticleManager.CreateGlowParticle(RedeHelper.RandAreaInEntity(Player), new Vector2(0, -1), 1f, Color.Red, Main.rand.Next(50, 60));
            }
            if (pureChill)
            {
                r = MathHelper.Lerp(r, .7f, 0.3f);
                g = MathHelper.Lerp(g, .85f, 0.3f);
                b = MathHelper.Lerp(b, .85f, 0.3f);
                if (Main.rand.NextBool(14))
                {
                    int sparkle = Dust.NewDust(drawInfo.Position, Player.width, Player.height, DustType<SnowflakeDust>(), newColor: Color.White);
                    Main.dust[sparkle].velocity *= 0.5f;
                    Main.dust[sparkle].noGravity = true;
                }
            }
            if (Player.HasBuff(BuffType<LightningChargedBuff>()))
            {
                if (Main.rand.NextBool(10) && !Main.gamePaused && drawInfo.shadow == 0f)
                {
                    DustHelper.DrawParticleElectricity(new Vector2(Player.position.X, Player.position.Y + Main.rand.Next(0, Player.height)), new Vector2(Player.TopRight.X, Player.TopRight.Y + Main.rand.Next(0, Player.height)), .5f, 10, 0.2f, 1);
                    DustHelper.DrawParticleElectricity(new Vector2(Player.TopRight.X, Player.TopRight.Y + Main.rand.Next(0, Player.height)), new Vector2(Player.position.X, Player.position.Y + Main.rand.Next(0, Player.height)), .5f, 10, 0.2f, 1);
                }
            }
            if (garethsHand)
            {
                if (Main.rand.NextBool(20) && drawInfo.shadow == 0f)
                {
                    int dust = Dust.NewDust(drawInfo.Position, Player.width, Player.height, DustType<HealDust>(), Player.velocity.X * 0.2f, Player.velocity.Y * 0.2f, Scale: 1);
                    Main.dust[dust].velocity.X = 0;
                    Main.dust[dust].velocity.Y -= 2;
                    Main.dust[dust].noGravity = true;
                    drawInfo.DustCache.Add(dust);
                }
            }
            if (emeraldPendant && emeraldPendantCharge > 0)
            {
                int num = (int)MathF.Max(1, 7 - emeraldPendantCharge / 10000);
                if (Main.rand.NextBool(num) && drawInfo.shadow == 0f && !Main.gamePaused)
                {
                    Vector2 bottom = drawInfo.Position + new Vector2(Main.rand.NextFloat() * Player.width, Player.height);
                    RedeParticleManager.CreateAdditiveGlowParticle(bottom, Vector2.UnitX * Main.rand.NextFloat(-1, 1), Vector2.One * 0.2f, Color.LightSeaGreen, 30, entity: Player);
                }
            }
        }


        // Check again in 1.4.5
        private static void HideHair(ILContext il)
        {
	        var c = new ILCursor(il);
	        ILLabel label = null;

	        c.GotoNext(MoveType.After, i => i.MatchLdsfld<ArmorIDs.Face.Sets>(nameof(ArmorIDs.Face.Sets.PreventHairDraw)));

	        c.GotoPrev(MoveType.After, i => i.MatchBrtrue(out label));

	        c.EmitLdarg0();
	        c.EmitLdfld(typeof(PlayerDrawSet).GetField(nameof(PlayerDrawSet.drawPlayer))!);
	        c.EmitCallvirt(typeof(Player).GetMethod(nameof(Player.GetModPlayer), [])!.MakeGenericMethod(typeof(BuffPlayer)));
	        c.EmitLdfld(typeof(BuffPlayer).GetField(nameof(hairLoss))!);
	        c.EmitBrtrue(label);
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
	        if (hairLoss)
	        {
		        drawInfo.fullHair = false;
		        drawInfo.hatHair = false;
		        drawInfo.hideHair = true;
	        }
        }

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
	        if (hairLoss)
		        PlayerDrawLayers.HairBack.Hide();
        }
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (BasePlayer.HasAccessory(Player, ItemType<EggShield>(), true, false))
                modifiers.Knockback *= 0.75f;

            if (shieldGenerator && shieldGeneratorCD <= 0)
            {
                void ModifyDamage(ref Player.HurtInfo info)
                {
                    if (info.Damage >= shieldGeneratorLife)
                    {
                        info.Damage -= shieldGeneratorLife;
                        shieldGeneratorLife -= info.Damage;
                        info.Damage *= 2;
                    }
                }
                modifiers.ModifyHurtInfo += ModifyDamage;
            }
        }
        public override bool ConsumableDodge(Player.HurtInfo info)
        {
            if (shieldGenerator && shieldGeneratorCD <= 0)
            {
                for (int k = 0; k < 30; k++)
                {
                    Vector2 vector;
                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                    vector.X = (float)(Math.Sin(angle) * 60);
                    vector.Y = (float)(Math.Cos(angle) * 60);
                    Dust dust2 = Main.dust[Dust.NewDust(Player.Center + vector, 2, 2, DustID.Frost)];
                    dust2.noGravity = true;
                    dust2.velocity = -Player.DirectionTo(dust2.position) * 6f;
                }
                if (info.Damage >= shieldGeneratorLife)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath56, Player.position);
                    shieldGeneratorAlpha = 0;
                    shieldGenerator = false;
                    shieldGeneratorCD = 3600;
                    shieldGeneratorLife = 250;
                    for (int k = 0; k < 30; k++)
                    {
                        Vector2 vector;
                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                        vector.X = (float)(Math.Sin(angle) * 60);
                        vector.Y = (float)(Math.Cos(angle) * 60);
                        Dust dust2 = Main.dust[Dust.NewDust(Player.Center + vector, 2, 2, DustID.Frost, Scale: 2)];
                        dust2.noGravity = true;
                        dust2.velocity = Player.DirectionTo(dust2.position) * 3f;
                    }
                    return false;
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.NPCHit34, Player.position);
                    info.SoundDisabled = true;
                    shieldGeneratorLife -= info.Damage;
                    Player.immune = true;
                    Player.immuneTime = (int)MathHelper.Max(Player.immuneTime, 30);
                    return true;
                }
            }
            if (titaniumScalpelBuff)
            {
                Player.Heal(info.Damage);
                Player.immune = true;
                Player.immuneTime = (int)MathHelper.Max(Player.immuneTime, 30);
                return true;
            }
            return base.ConsumableDodge(info);
        }
        public override void PostHurt(Player.HurtInfo info)
        {
            if (!shieldGenerator || shieldGeneratorCD > 0)
            {
                if (MetalSet)
                    SoundEngine.PlaySound(SoundID.NPCHit4, Player.position);
            }
        }
        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            if (infested && infestedTime >= 60)
            {
                if (damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                    damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Infested", Player.name));

                SoundEngine.PlaySound(SoundID.NPCDeath19, Player.position);
                for (int i = 0; i < 20; i++)
                {
                    int dustIndex4 = Dust.NewDust(new Vector2(Player.position.X, Player.position.Y), Player.width, Player.height, DustID.GreenBlood, Scale: 3f);
                    Main.dust[dustIndex4].velocity *= 5f;
                }
                int larvaCount = infestedTime / 180 + 1;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = 0; i < MathHelper.Clamp(larvaCount, 1, 8); i++)
                        Projectile.NewProjectile(Player.GetSource_Buff(Player.FindBuffIndex(BuffType<InfestedDebuff>())), Player.Center, RedeHelper.SpreadUp(8), ProjectileType<GrandLarvaFall>(), 0, 0, Main.myPlayer);
                }
            }
            if (boilingBlood)
            {
                if (damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                    damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.BoilingBlood", Player.name));

                SoundEngine.PlaySound(SoundID.NPCDeath51, Player.position);
                for (int i = 0; i < 40; i++)
                {
                    int dustIndex4 = Dust.NewDust(Player.position, Player.width, Player.height, DustID.Blood, 0f, 0f, 100, default, 3f);
                    Main.dust[dustIndex4].noGravity = true;
                    Main.dust[dustIndex4].velocity *= 5f;
                    dustIndex4 = Dust.NewDust(Player.position, Player.width, Player.height, DustID.LifeDrain, 0f, 0f, 100, default, 2f);
                    Main.dust[dustIndex4].velocity *= 3f;
                }
                if (Player.FindBuffIndex(BuffType<BoilingBloodDebuff>()) > -1)
                    RedeHelper.SpawnNPC(Player.GetSource_Buff(Player.FindBuffIndex(BuffType<BoilingBloodDebuff>())), (int)Player.Center.X, (int)Player.Center.Y, NPCType<BloodskullGhost>(), Player.whoAmI);
            }
            if (dirtyWound && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.DirtyWound", Player.name));

            if (spiderSwarmed && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Swarmed", Player.name));

            if ((fleshCrystals || shockDebuff) && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Xenomite", Player.name));

            if (Player.FindBuffIndex(BuffType<RadiationDebuff>()) != -1 && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Radiation", Player.name));

            if (Player.FindBuffIndex(BuffType<HolyFireDebuff>()) != -1 && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Incandesence", Player.name));

            if (Player.FindBuffIndex(BuffType<EnsnaredDebuff>()) != -1 && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Ensnared", Player.name));

            if (damageSource.SourceNPCIndex >= 0 && Main.npc[damageSource.SourceNPCIndex].type == NPCType<ShadowBlob_Small>())
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Wanderer" + (Main.rand.NextBool() ? 1 : 2), Player.name));

            return true;
        }
        public override void ModifyLuck(ref float luck)
        {
            if (skullOfBloodstone)
            {
                luck -= 0.5f;
            }
        }
        public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (skySquires && projectile.DamageType.CountsAsClass(DamageClass.Ranged) && projectile.owner == Player.whoAmI && projectile.friendly && !projectile.hostile && projectile.alpha < 255)
            {
                if (Main.rand.NextBool(3 * projectile.MaxUpdates))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 pos = boxPosition + new Vector2(boxWidth / 2, boxHeight / 2);
                        Vector2 vel = projectile.velocity + RedeHelper.Spread(2);
                        float minimum = MathF.Min(boxWidth / 2, boxHeight / 2);
                        Vector2 glowPos = pos + Main.rand.NextVector2Square(-minimum, minimum);
                        Color col = new Color(100, 100, 100, 255) * .5f;
                        float scale = Main.rand.NextFloat(0.2f, 0.4f) * MathF.Max(1, minimum / 8f);
                        int duration = Main.rand.Next(24, 32);
                        RedeParticleManager.CreateAdditiveGlowParticle(glowPos, vel, new Vector2(1f, 1f) * scale, col, duration, 0.8f);
                    }
                }
            }
        }
    }
}
