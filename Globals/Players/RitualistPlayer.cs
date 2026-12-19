using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.Cooldowns;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.PostML.BloodThresher;
using Redemption.Items.Armor.PostML.Shade;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.NPCs.Bosses.Thorn;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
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
    public class RitualistPlayer : ModPlayer
    {
        //general property
        public int SpiritLevel;
        public int SpiritLevelCap = 6;
        public int SpiritLevelMinCap = 0;
        public float SpiritGauge;
        public float SpiritGaugeMax = 600 * 28 - 1;
        public float SpiritGaugeCD;
        public float SpiritGaugeCDMax = 600;
        public float SpiritGaugeDraw;
        public float SpiritGaugeDrawBuffer;
        public float SpiritGaugeDrawMax = 600;
        public float SpiritDrain;

        //weapon effect
        public int daggerEffect = 0;
        public bool criesOfGriefSpecial;
        public bool OuijaBoardSpecial;

        //accessories effect
        public bool eerieSash;
        public int eerieSashCounter;
        public bool moonflareLantern;
        public bool thermalBattery;
        public bool warFireLantern;
        public bool criticade;
        public bool jungleTotem;
        public bool shadowflameTalisman;
        public bool spiritualRemedy;
        public bool bloodthirst;
        public bool spiritMonocle;
        public bool transcendentBinds;

        //potion effect
        public bool soulStealer;
        public bool solidSoul;
        public int solidSoulCD;

        //armor effect
        public bool soulSoldierBonus;

        public bool graveKeeperBonus;

        public bool devilishBonus;
        public float devilishBonusNum;
        public float devilishBonusCD;
        public float devilishBonusCDMax;

        public bool wanderingSoulBonus;
        public bool wanderingSoulLantern;

        public bool wispBonus;

        public bool omegaOverseerBonus;

        public bool blackholeBonus;
        public bool blackholeEffect;
        public int blackholeCount;

        public bool shadeBonus;
        public bool shadeConverter;

        public bool plagueSurgeonBonus;
        public int plagueSurgeonBonusNum;
        public int plagueSurgeonBonusCD;

        public bool bloodThresherBonus;
        //Tooltip
        public static bool SpiritLevelCheck(int level) => Main.LocalPlayer.GetModPlayer<RitualistPlayer>().SpiritLevel == level - 1;
        public static string SpiritLevelString(int level, string item) => Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelBonus", level) + Language.GetTextValue("Mods.Redemption.Items." + item + ".SpiritLevel" + level);
        public static string SpiritLevelString(int level, string item, params object[] args) => Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelBonus", level) + Language.GetTextValue("Mods.Redemption.Items." + item + ".SpiritLevel" + level, args);
        public static Color? SpiritLineColor(int level) => SpiritLevelCheck(level) ? null : (Main.LocalPlayer.GetModPlayer<RitualistPlayer>().SpiritLevel > level - 1 ? new Color(210, 240, 255) : new Color(150, 170, 200));
        public float UsableSpiritGauge(bool ignoreMinCap = false) => SpiritGaugeToRatio() - (ignoreMinCap ? 0 : SpiritLevelMinCap);
        public void ModifySpiritGauge(float ratio)
        {
            float currentRatio = SpiritGaugeToRatio();
            float targetRatio = MathHelper.Clamp(currentRatio + ratio, 0, SpiritLevelCap + 1);
            SpiritGauge = SpiritRatioToGauge(targetRatio);

            if (Player.HasBuff<CriticadeBuff>())
            {
                if (ratio < -6)
                {
                    Player.ClearBuff(BuffType<CriticadeBuff>());
                    return;
                }
                SpiritGauge = SpiritRatioToGauge(currentRatio);
            }
        }
        public float SpiritGaugeToRatio()
        {
            int y = 1;

            float x = SpiritGauge;
            for (int i = 1; x > 600 * i; i++)
            {
                x -= 600 * i;
                y++;
            }
            float r = x / (y * 600);

            return y - 1 + r;
        }
        public static float SpiritRatioToGauge(float ratio)
        {
            float result = 0;

            int sum = (int)ratio;
            float r = ratio - sum;

            for (int i = 1; i <= sum; i++)
            {
                result += 600 * i;
            }
            result += r * 600 * (sum + 1);

            return result;
        }
        public static float GetTotalSpiritScaleBonus(Player player)
        {
            if (!player.HeldItem.TryGetGlobalItem(out RedeItem redeItem))
                return 0;
            float spiritScale = redeItem.SpiritScalePrefix * player.RedemptionPlayerBuff().statSpiritScale;
            return spiritScale;
        }
        public static void SpawnRitSpirit(Mod mod, NPC npc, Player player, float scale = 1)
        {
            int spiritType = ItemType<RitSpirit>();
            if (player.GetModPlayer<RitualistPlayer>().shadeBonus)
                spiritType = ItemType<ShadeSpirit>();

            scale *= GetTotalSpiritScaleBonus(player);

            // Erhan bonus scale when fallen
            if (npc.ModNPC is not null && npc.ModNPC is Erhan erhan && erhan.AIState is Erhan.ActionState.Fallen && (int)erhan.TimerRand == 2)
            {
                scale *= 2;
            }

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                int s = Item.NewItem(player.GetSource_OnHit(npc), npc.Hitbox, spiritType, 1, false, 0, true);
                Main.item[s].scale = scale;
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var netMessage = mod.GetPacket();
                netMessage.Write((byte)RedeNet.ModMessageType.RitSpiritFromClient);
                netMessage.Write((byte)player.whoAmI);
                netMessage.Write((byte)npc.whoAmI);
                netMessage.Write(scale);
                netMessage.Send();
            }
        }
        public override void ResetEffects()
        {
            #region default
            SpiritDrain = 1 + SpiritLevel;
            SpiritLevelCap = 6;
            SpiritLevelMinCap = 0;
            SpiritGaugeCDMax = 600;
            #endregion

            #region accessories
            eerieSash = false;
            moonflareLantern = false;
            thermalBattery = false;
            warFireLantern = false;
            criticade = false;
            jungleTotem = false;
            shadowflameTalisman = false;
            spiritualRemedy = false;
            bloodthirst = false;
            spiritMonocle = false;
            transcendentBinds = false;
            #endregion

            #region ArmorBonus

            soulSoldierBonus = false;

            graveKeeperBonus = false;

            devilishBonus = false;
            devilishBonusCDMax = 60;

            wanderingSoulBonus = false;

            plagueSurgeonBonus = false;

            wispBonus = false;

            omegaOverseerBonus = false;

            blackholeBonus = false;

            shadeBonus = false;

            bloodThresherBonus = false;
            #endregion

            soulStealer = false;
            solidSoul = false;
        }
        public override void OnRespawn()
        {
            SpiritLevel = 0;
            SpiritGauge = 600 * SpiritLevelMinCap;
        }
        public override void PostUpdateEquips()
        {
            #region Spirit Monocle
            if (spiritMonocle)
                Player.GetCritChance<RitualistClass>() += (SpiritLevel + 1) * 2;
            #endregion

            #region Moonflare Lantern
            if (moonflareLantern && Player.ownedProjectileCounts[ProjectileType<MoonflareLantern_Proj>()] == 0)
                Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center + RedeHelper.PolarVector(30, Main.rand.NextFloat(-1.57f, 1.57f)), Vector2.Zero, ProjectileType<MoonflareLantern_Proj>(), 0, 0, Player.whoAmI);
            #endregion

            #region Thermal Battery
            if (thermalBattery && Player.ownedProjectileCounts[ProjectileType<ThermalBattery_Graze>()] <= 0)
                Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, Vector2.Zero, ProjectileType<ThermalBattery_Graze>(), 0, 0, Player.whoAmI);
            #endregion

            #region War Fire Lantern 
            if (warFireLantern && Player.ownedProjectileCounts[ProjectileType<WarFireLantern_Proj>()] <= 0)
                Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, Vector2.Zero, ProjectileType<WarFireLantern_Proj>(), 0, 0, Player.whoAmI);
            #endregion

            #region Devilish Armor
            if (devilishBonusCD <= 0)
                devilishBonusNum -= 1f;
            else
                devilishBonusCD--;
            devilishBonusCD = MathHelper.Clamp(devilishBonusCD, 0, devilishBonusCDMax);
            #endregion

            #region Criticade
            if (Player.HasBuff<CriticadeBuff>())
            {
                float totalCrit = Player.GetTotalCritChance<RitualistClass>();
                Player.GetDamage<RitualistClass>() += totalCrit / 100f;
                SpiritGauge = SpiritGaugeMax;
                SpiritGaugeCD = SpiritGaugeCDMax;
                SpiritGaugeDrawBuffer = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 30 / 30f, 15, 0);
            }
            else
            {
                if (SpiritGauge >= SpiritGaugeMax && Player.GetModPlayer<RitualistPlayer>().criticade)
                {
                    Player.AddBuff(BuffType<CriticadeBuff>(), 10 * 60);
                    if (!Main.dedServ)
                    {
                        SoundEngine.PlaySound(CustomSounds.ElectricSlash2 with { Pitch = .5f }, Player.position);
                        DustHelper.DrawDustImage(Player.Center, DustID.Electric, 2f, "Redemption/Effects/DustImages/Lightning", 3, true, 0);
                    }
                }
            }
            #endregion

            #region BloodThresher
            if (bloodThresherBonus)
            {
                if (Player.ownedProjectileCounts[ProjectileType<BloodThresher_Tail>()] < 1)
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ProjectileType<BloodThresher_Tail>(), 200, 1, Main.myPlayer);
            }
            #endregion
        }
        public override void PostUpdate()
        {
            if (!Player.RedemptionScreen().cutscene)
            {
                if (SpiritGaugeCD <= 0)
                    SpiritGauge -= SpiritDrain; //default drain
                else
                    SpiritGaugeCD -= 1;
            }

            SpiritGauge = MathHelper.Clamp(SpiritGauge, 600 * SpiritLevelMinCap, SpiritGaugeMax);
            SpiritGaugeCD = MathHelper.Clamp(SpiritGaugeCD, 0, SpiritGaugeCDMax);

            #region Managing gauge when level changes
            float ratio = SpiritGaugeToRatio() - SpiritLevel;
            if (SpiritGaugeDrawBuffer > 0)
            {
                SpiritGaugeDrawBuffer--;
                SpiritGaugeDraw = MathHelper.Lerp(1, ratio, 1 - SpiritGaugeDrawBuffer / 10);
            }
            else if (SpiritGaugeDrawBuffer < 0)
            {
                SpiritGaugeDrawBuffer++;
                SpiritGaugeDraw = MathHelper.Lerp(1, ratio, 1 + SpiritGaugeDrawBuffer / 10);
            }
            else
            {
                SpiritGaugeDrawBuffer = 0;
                SpiritGaugeDraw = ratio;
            }
            SpiritGaugeDraw = MathHelper.Clamp(SpiritGaugeDraw, 0, 1);

            if (ratio >= 1 && SpiritLevel < SpiritLevelCap)
            {
                IncreaseLevelEffects(ratio);
                SpiritGaugeDrawBuffer = 10;
            }
            else if (ratio < 0)
            {
                DecreaseLevelEffects(1 - ratio);
                SpiritGaugeDrawBuffer = -10;
            }
            #endregion

            SpiritLevel = (int)MathF.Min(SpiritGaugeToRatio(), SpiritLevelCap);
            solidSoulCD--;
        }
        public override void PostUpdateMiscEffects()
        {
            #region Plague Surgeon
            if (plagueSurgeonBonus)
            {
                if (Player.miscCounter % 60 == 0 && plagueSurgeonBonusNum > 0 && plagueSurgeonBonusCD-- <= 0)
                    plagueSurgeonBonusNum -= 5;

                Player.statLifeMax2 += plagueSurgeonBonusNum;
            }
            else
                plagueSurgeonBonusNum = 0;
            #endregion
        }
        private void IncreaseLevelEffects(float ratio)
        {
            if (soulSoldierBonus)
                Player.AddBuff(BuffType<SoulChargedBuff>(), 300);

            if (wanderingSoulBonus)
            {
                if (Player.ownedProjectileCounts[ProjectileType<WanderingSoulLantern>()] == 0)
                    Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center + RedeHelper.PolarVector(30, Main.rand.NextFloat(-1.57f, 1.57f)), Vector2.Zero, ProjectileType<WanderingSoulLantern>(), 0, 0, Player.whoAmI);
                else
                    wanderingSoulLantern = true;
            }

            daggerEffect += (int)ratio;
            daggerEffect = (int)MathF.Max((int)ratio, 0);

            //blazing balisong
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active || proj.type != ProjectileType<HellfireCharge_Proj>())
                    continue;

                proj.ai[1] = 1;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.SyncProjectile, number: i);
            }

            //Butterfly Knife
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active || proj.type != ProjectileType<ButterflyKnife_Scale>())
                    continue;

                proj.ai[1] = 1;
            }

            if (Player.GetModPlayer<ShadowflameTalisman_Player>().shadowflameTalisman)
                Player.GetModPlayer<ShadowflameTalisman_Player>().shadowflameTalisman = false;

            if (Player.GetModPlayer<RitualistPlayer>().blackholeEffect)
                Player.GetModPlayer<RitualistPlayer>().blackholeCount += (int)ratio;

            if (Player.RedemptionPlayerBuff().thornCirclet && Player.RedemptionPlayerBuff().thornCircletCooldown <= 0)
            {
                Player.RedemptionPlayerBuff().thornCircletCooldown = 120;

                for (int i = 0; i < 22; i++)
                    Dust.NewDust(Player.position, Player.width, Player.height, DustID.JungleGrass);

                SoundEngine.PlaySound(SoundID.Item17, Player.position);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = 0; i < 18; i++)
                    {
                        Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, RedeHelper.PolarVector(12, MathHelper.ToRadians(20) * i), ProjectileType<LeechingThornSeed_Friendly>(), 10, 3, Main.myPlayer);
                    }
                }
            }
            if (solidSoul)
                solidSoulCD = 600;
        }
        public void DecreaseLevelEffects(float ratio)
        {
            if (Player.GetModPlayer<ShadowflameTalisman_Player>().shadowflameTalisman)
                Player.GetModPlayer<ShadowflameTalisman_Player>().shadowflameTalisman = false;

            if (jungleTotem)
                IncreaseLevelEffects(ratio);

            if (Player.HeldItem.type == ItemType<CriesOfGrief>() && Player.channel)
                criesOfGriefSpecial = true;

            if (Player.HasItemInAnyInventory(ItemType<OuijaBoard>()) && SpiritLevel >= 2)
                OuijaBoardSpecial = true;
        }
        public static bool MortalOrDummyExceptBossActive(NPC target)
        {
            if (target.type == NPCID.TargetDummy && !RedeHelper.BossActive())
                return true;
            return !target.immortal;
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!proj.Redemption().RitDagger || proj.Redemption().RitDaggerNoSpirit || proj.DamageType != GetInstance<RitualistDaggerClass>() || !MortalOrDummyExceptBossActive(target))
                return;

            SpiritGaugeCD = SpiritGaugeCDMax;

            float spiritScale = proj.Redemption().SpiritScale * 0.01f;

            if (target.boss)
            {
                spiritScale *= 3;
            }

            #region by debuffs
            if (target.RedemptionNPCBuff().spooked)
            {
                spiritScale *= 1.25f;
            }
            if (target.RedemptionNPCBuff().vlitched)
            {
                spiritScale *= 2f;
            }
            #endregion

            #region by weapons
            if (proj.type == ProjectileType<KeepersKnife_AfterImage>())
            {
                spiritScale *= 0.5f;
            }
            if (proj.type == ProjectileType<TacticalKnife_Slash>())
            {
                spiritScale *= 1.5f;
            }
            if (proj.type == ProjectileType<DaggerOfOathkeeper_Proj2>())
            {
                spiritScale *= 0.25f;
            }
            if (proj.type == ProjectileType<ClockworkTuningFork_Slash>() && proj.ai[0] == 1)
            {
                spiritScale *= 0.25f;
            }
            if (proj.type == ProjectileType<HyperCleaver_Spin>())
            {
                spiritScale *= 2f;
            }
            if (proj.type == ProjectileType<BloodThresher_Tail>())
            {
                spiritScale = .5f;
            }
            #endregion
            #region by accessories
            if (eerieSash && ++eerieSashCounter % (9 - SpiritLevel) == 0)
            {
                SpawnRitSpirit(Mod, target, Player, spiritScale * 0.8f);
            }
            if (bloodthirst)
            {
                int heal = target.damage / 60;
                heal = (int)MathHelper.Clamp(heal, 1, 5);
                Player.Heal(heal);
            }
            #endregion

            #region by ArmorBonus
            if (graveKeeperBonus)
            {
                target.RedemptionNPCBuff().graveKeeperBonusCD = target.RedemptionNPCBuff().graveKeeperBonusCDMax;
                spiritScale *= 1 + 0.1f * MathF.Min(target.RedemptionNPCBuff().graveKeeperBonusNum++, 5);
            }
            if (devilishBonus)
            {
                devilishBonusCD = devilishBonusCDMax;
                devilishBonusNum++;
                devilishBonusNum = MathHelper.Clamp(devilishBonusNum, 0, 5);
                if (devilishBonusNum >= 4)
                {
                    Player.GetModPlayer<FireFountain_Player>().spawnCheck = true; 
                    devilishBonusNum = 0;
                }
            }
            if (wispBonus)
                target.AddBuff(BuffType<Spooked>(), 60);

            if (plagueSurgeonBonus)
            {
                plagueSurgeonBonusCD = 5;
                plagueSurgeonBonusNum += 5;

                const int PER_LEVEL = 10;
                if (plagueSurgeonBonusNum >= (SpiritLevel + 1) * PER_LEVEL)
                    plagueSurgeonBonusNum = (SpiritLevel + 1) * PER_LEVEL;
                else
                {
                    for (int k = 0; k < 20; k++)
                    {
                        Vector2 vector;
                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                        vector.X = (float)(Math.Sin(angle) * 40);
                        vector.Y = (float)(Math.Cos(angle) * 40);
                        Dust dust2 = Main.dust[Dust.NewDust(Player.Center + vector, 2, 2, DustType<HealDust>(), 0f, 0f, 100, default, .4f)];
                        dust2.noGravity = true;
                        dust2.velocity = -Player.Center.DirectionTo(dust2.position) * 3f;
                    }
                    Player.statLifeMax2 += 5;
                    Player.Heal(5);
                }
            }
            #endregion
            SpawnRitSpirit(Mod, target, Player, spiritScale);
        }
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (Redemption.RedeSpecialAbility.JustPressed && Player.active && !Player.dead)
            {
                if (blackholeBonus && !Player.HasBuff(BuffType<BlackholeBoost>()) && !Player.HasBuff(BuffType<BlackholeBuff>()) && SpiritLevel >= 5)
                {
                    ModifySpiritGauge(-7f);
                    Player.AddBuff(BuffType<BlackholeBuff>(), 10 * 60);
                    SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 5 }, Player.position);
                    Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, Vector2.Zero, ProjectileType<Blackhole>(), 1, 0, Player.whoAmI);
                }
                if (shadeBonus && UsableSpiritGauge(false) != 0)
                    Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, Vector2.Zero, ProjectileType<ShadeConverter>(), 0, 0, Player.whoAmI);
                if (bloodThresherBonus && UsableSpiritGauge() > 0)
                {
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.owner != Player.whoAmI || proj.type != ProjectileType<BloodThresher_Tail>() || proj.ai[0] > SpiritLevel)
                            continue;

                        proj.ai[0] = SpiritLevel;
                        proj.localAI[0] = 1800;
                    }
                    ModifySpiritGauge(-7);

                    SoundEngine.PlaySound(CustomSounds.BloodWard, Player.Center);
                    for (int i = 0; i < 10; i++)
                    {
                        Vector2 pos = Vector2.Lerp(Player.BottomLeft, Player.BottomRight, Main.rand.NextFloat());
                        Vector2 vel = Vector2.UnitY * Main.rand.NextFloat(3, 6);
                        Vector2 scale = new Vector2(0.4f, 0.01f);
                        RedeParticleManager.CreateWhiteGlowParticle(pos, -vel, scale, new Color(90, 10, 10), 30, entity: Player);
                        RedeParticleManager.CreateWhiteGlowParticle(pos, -vel, scale, new Color(90, 10, 10), 30, entity: Player);

                        int dustIndex4 = Dust.NewDust(Player.position, Player.width, Player.height, DustID.Blood, Scale: 2f);
                        Main.dust[dustIndex4].velocity *= 2f;
                    }
                }
            }
        }
        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (Player.HasBuff<CriticadeBuff>())
            {
                if (Main.rand.NextBool(6) && !Main.gamePaused && drawInfo.shadow == 0f)
                {
                    DustHelper.DrawParticleElectricity(new Vector2(Player.position.X, Player.position.Y + Main.rand.Next(0, Player.height)), new Vector2(Player.TopRight.X, Player.TopRight.Y + Main.rand.Next(0, Player.height)), .5f, 10, 0.2f);
                    DustHelper.DrawParticleElectricity(new Vector2(Player.TopRight.X, Player.TopRight.Y + Main.rand.Next(0, Player.height)), new Vector2(Player.position.X, Player.position.Y + Main.rand.Next(0, Player.height)), .5f, 10, 0.2f);
                }
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Player.HasBuff<CriticadeBuff>())
                modifiers.SetCrit();
        }
    }
}
