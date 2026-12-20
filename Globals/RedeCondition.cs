using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Items.Armor.Vanity.TBot;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Bastion.ObsidianWatcher;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.HM;
using Redemption.NPCs.Lab;
using Redemption.NPCs.Minibosses.FowlEmperor;
using Redemption.NPCs.Minibosses.SkullDigger;
using Redemption.NPCs.PreHM;
using Redemption.WorldGeneration;
using SubworldLibrary;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Globals
{
    public static class RedeConditions
    {
        public static Condition DownedThorn = new("Mods.Redemption.Conditions.DownedThorn", () => RedeBossDowned.downedThorn);
        public static Condition DownedErhan = new("Mods.Redemption.Conditions.DownedErhan", () => RedeBossDowned.downedErhan);
        public static Condition DownedADD = new("Mods.Redemption.Conditions.DownedADD", () => RedeBossDowned.downedADD);
        public static Condition DownedBehemoth = new("Mods.Redemption.Conditions.DownedBehemoth", () => RedeBossDowned.downedBehemoth);
        public static Condition DownedBlisterface = new("Mods.Redemption.Conditions.DownedBlisterface", () => RedeBossDowned.downedBlisterface);
        public static Condition DownedEaglecrestGolem = new("Mods.Redemption.Conditions.DownedEaglecrestGolem", () => RedeBossDowned.downedEaglecrestGolem);
        public static Condition DownedFowlEmperor = new("Mods.Redemption.Conditions.DownedFowlEmperor", () => RedeBossDowned.downedFowlEmperor);
        public static Condition DownedFowlMorning = new("Mods.Redemption.Conditions.DownedFowlMorning", () => RedeBossDowned.downedFowlMorning);
        public static Condition DownedJanitor = new("Mods.Redemption.Conditions.DownedJanitor", () => RedeBossDowned.downedJanitor);
        public static Condition DownedKeeper = new("Mods.Redemption.Conditions.DownedKeeper", () => RedeBossDowned.downedKeeper);
        public static Condition DownedMACE = new("Mods.Redemption.Conditions.DownedMACE", () => RedeBossDowned.downedMACE);
        public static Condition DownedNebuleus = new("Mods.Redemption.Conditions.DownedNebuleus", () => RedeBossDowned.downedNebuleus);
        public static Condition DownedOmega1 = new("Mods.Redemption.Conditions.DownedOmega1", () => RedeBossDowned.downedOmega1);
        public static Condition DownedOmega2 = new("Mods.Redemption.Conditions.DownedOmega2", () => RedeBossDowned.downedOmega2);
        public static Condition DownedOmega3 = new("Mods.Redemption.Conditions.DownedOmega3", () => RedeBossDowned.downedOmega3);
        public static Condition DownedOmega4 = new("Mods.Redemption.Conditions.DownedOmega4", () => RedeBossDowned.downedOmega4);
        public static Condition DownedPZ = new("Mods.Redemption.Conditions.DownedPZ", () => RedeBossDowned.downedPZ);
        public static Condition DownedSeed = new("Mods.Redemption.Conditions.DownedSeed", () => RedeBossDowned.downedSeed);
        public static Condition DownedSkullDigger = new("Mods.Redemption.Conditions.DownedSkullDigger", () => RedeBossDowned.downedSkullDigger);
        public static Condition DownedVolt = new("Mods.Redemption.Conditions.DownedVolt", () => RedeBossDowned.downedVolt);
        public static Condition DownedSlayer = new("Mods.Redemption.Conditions.DownedSlayer", () => RedeBossDowned.downedSlayer);
        public static Condition DownedBuck = new("Mods.Redemption.Conditions.DownedBuck", () => RedeBossDowned.downedBuck);
        public static Condition DownedDemonSpirit = new("Mods.Redemption.Conditions.DownedDemonSpirit", () => RedeQuest.demonSpiritVar >= 3);
        public static Condition DownedSpiritZealot = new("Mods.Redemption.Conditions.DownedSpiritZealot", () => RedeQuest.spiritZealotVar >= 3);
        public static Condition DownedBobTheBlob = new("Mods.Redemption.Conditions.DownedBobTheBlob", () => RedeBossDowned.downedBobTheBlob);
        public static Condition DownedEntombedAutomaton = new("Mods.Redemption.Conditions.DownedEntombedAutomaton", () => RedeBossDowned.downedEntombedAutomaton);
        public static Condition DownedOrSavedGorbav = new("Mods.Redemption.Conditions.DownedOrSavedGorbav", () => RedeQuest.balvathGatekeeperVar is 11 or 6);
        public static Condition DownedHandyman = new("Mods.Redemption.Conditions.DownedHandyman", () => SoullessArea.soullessInts[1] >= 7);
        public static Condition DownedWanderer = new("Mods.Redemption.Conditions.DownedWanderer", () => SoullessArea.soullessInts[3] >= 5);
        public static Condition FinishedAqueducts = new("Mods.Redemption.Conditions.FinishedAqueducts", () => SoullessArea.soullessBools[8]);
        public static Condition DownedTheCoffin = new("Mods.Redemption.Conditions.DownedTheCoffin", () => RedeQuest.spiritAutomatonQuest);
        public static Condition DownedPriestAutomaton = new("Mods.Redemption.Conditions.DownedPriestAutomaton", () => RedeBossDowned.downedChurchAutomaton);
        public static Condition DownedTimeshifter = new("Mods.Redemption.Conditions.DownedTimeshifter", () => KingdomArea.timeshifterFriendly);
        public static Condition DownedTwinfaceSoulless = new("Mods.Redemption.Conditions.DownedTwinfaceSoulless", () => SoullessArea.soullessInts[0] >= 2);
        public static Condition DownedVV = new("Mods.Redemption.Conditions.DownedVV", () => RedeBossDowned.downedVV);
        public static Condition DownedSpacePaladin = new("Mods.Redemption.Conditions.DownedSpacePaladin", () => RedeBossDowned.downedSpacePaladin);
        public static Condition DownedErthel = new("Mods.Redemption.Conditions.DownedErthel", () => RedeQuest.templarSmithVar == 11);
        public static Condition BroughtCat = new("Mods.Redemption.Conditions.BroughtCat", () => NPC.boughtCat);
        public static Condition IsTBotHead = new("Mods.Redemption.Conditions.IsTBotHead", () => Main.LocalPlayer.IsTBotHead());
        public static Condition IsJanitor = new("Mods.Redemption.Conditions.IsJanitor", () => BasePlayer.HasChestplate(Main.LocalPlayer, ItemType<JanitorOutfit>(), true) && BasePlayer.HasLeggings(Main.LocalPlayer, ItemType<JanitorPants>(), true));
        public static Condition KeycardGiven = new("Mods.Redemption.Conditions.KeycardGiven", () => RedeWorld.keycardGiven);
        public static Condition NukeDropped = new("Mods.Redemption.Conditions.NukeDropped", () => RedeBossDowned.nukeDropped);
        public static Condition NukeDroppedOrDownedMechBossAll = new("Mods.Redemption.Conditions.NukeDroppedOrDownedMechBossAll", () => RedeBossDowned.nukeDropped || Condition.DownedMechBossAny.IsMet());
        public static Condition IsFinlandDay = new("Mods.Redemption.Conditions.IsFinlandDay", () => Redemption.FinlandDay);
        public static Condition IsNotFinlandDay = new("Mods.Redemption.Conditions.IsNotFinlandDay", () => !Redemption.FinlandDay);
        public static Condition MoRTomorrow = new("Mods.Redemption.Conditions.MoRTomorrow", () => Redemption.MoRTomorrowDay);
        public static Condition InMoonlight = new("Mods.Redemption.Conditions.InMoonlight", () => !Main.dayTime && Main.moonPhase != 4);
        public static Condition RepairedByFallen = new("Mods.Redemption.Conditions.RepairedByFallen", () => false);
        public static Condition RepairedByHollowfire = new("Mods.Redemption.Conditions.RepairedByHollowfire", () => false);
        public static Condition RepairedByBuck = new("Mods.Redemption.Conditions.RepairedByBuck", () => false);
        public static Condition ForgedByHollowfire = new("Mods.Redemption.Conditions.ForgedByHollowfire", () => false);
        public static Condition ForgedByTemplar = new("Mods.Redemption.Conditions.ForgedByTemplar", () => false);
        public static Condition ForgedByCalavia = new("Mods.Redemption.Conditions.ForgedByCalavia", () => false);
        public static Condition DownedEarlyGameBossAndMoR = new("Mods.Redemption.Conditions.DownedEarlyGameBossAndMoR", () => NPC.downedBoss1 || NPC.downedSlimeKing || RedeBossDowned.downedThorn || RedeBossDowned.downedErhan);
        public static Condition DownedEoCOrBoCOrKeeper = new("Mods.Redemption.Conditions.DownedEoCOrBoCOrKeeper", () => NPC.downedBoss2 || RedeBossDowned.downedKeeper);
        public static Condition DownedSkeletronOrSeed = new("Mods.Redemption.Conditions.DownedSkeletronOrSeed", () => NPC.downedBoss3 || RedeBossDowned.downedSeed);
        public static Condition HasSpiritWalker = new("Mods.Redemption.Conditions.HasSpiritWalker", () => Main.LocalPlayer.RedemptionAbility().Spiritwalker);
        public static Condition DeadRingerGiven = new("Mods.Redemption.Conditions.DeadRingerGiven", () => RedeWorld.deadRingerGiven);
        public static Condition PocketOpusGiven = new("Mods.Redemption.Conditions.PocketOpusGiven", () => RedeWorld.pocketOpusGiven);
        public static Condition InSoullessCaverns = new("Mods.Redemption.Conditions.InSoullessCaverns", () => Main.LocalPlayer.InModBiome<SoullessBiome>());
        public static Condition ForestNymphTrust = new("Mods.Redemption.Conditions.ForestNymphTrust", () => RedeQuest.forestNymphVar > 0);
        public static Condition OldTophat = new("Mods.Redemption.Conditions.OldTophat", () => Main.LocalPlayer.HasItemInAnyInventory(ItemType<CruxCardTied>()) || RedeGen.HangingTiedPoint.X == 0);
        public static Condition CosmicLocketCutscene = new("Mods.Redemption.Conditions.CosmicLocketCutscene", () => RedeWorld.cosmicLocketCutscene);
        public static Condition ElementBookObtained = new("Mods.Redemption.Conditions.ElementBookObtained", () => RedeQuest.adviceSeen[(int)RedeQuest.Advice.Elements]);
        public static Condition ElementBookQuest = new("Mods.Redemption.Conditions.ElementBookQuest", () => RedeQuest.bonusQuestComplete);
        public static Condition InSavanna = new("Mods.Redemption.Conditions.InSavanna", () => InSavannaBiome());
        public static Condition NotInSavanna= new("Mods.Redemption.Conditions.NotInSavanna", () => !InSavannaBiome());
        public static Condition MetJoe = new("Mods.Redemption.Conditions.MetJoe", () => KingdomArea.joeRep > 0);
        public static Condition InDeepSpace = new("Mods.Redemption.Conditions.InDeepSpace", () => Main.LocalPlayer.InModBiome<SpaceBiome>());
        public static Condition TemplarsLeft = new("Mods.Redemption.Conditions.TemplarsLeft", () => RedeQuest.TemplarsLeft);
        public static Condition DownedErthelOrTemplarsLeft = new("Mods.Redemption.Conditions.DownedErthelOrTemplarsLeft", () => RedeQuest.templarSmithVar == 11 || RedeQuest.TemplarsLeft);
        public static Condition NeverTrue = new("Mods.Redemption.Conditions.NeverTrue", () => false);
        public static Condition AlwaysTrue = new("Mods.Redemption.Conditions.AlwaysTrue", () => true);

        private static bool InSavannaBiome()
        {
            if (!CrossMod.CrossMod.Reforged.Enabled)
                return false;

            if (CrossMod.CrossMod.Reforged.TryFind("SavannaBiome", out ModBiome savanna))
                return Main.LocalPlayer.InModBiome(savanna);
            return false;
        }
    }

    public class DecapitationCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && (NPCLists.SkeletonHumanoid.Contains(info.npc.type) || NPCLists.Humanoid.Contains(info.npc.type)))
            {
                return info.npc.Redemption().decapitated;
            }
            return false;
        }
        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => "Drops when decapitated";
    }
    public class AndroidHeadCondition(int id = 0) : IItemDropRuleCondition
    {
        protected int ID = id;
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && info.npc.type == NPCType<Android>() && info.npc.ai[3] == ID)
            {
                return info.npc.Redemption().decapitated;
            }
            return false;
        }
        public bool CanShowItemDropInUI() => ID == 0;
        public string GetConditionDescription() => "Drops when decapitated";
    }
    public class CloakedDuelistHoodCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && info.npc.type == NPCType<SkeletonDuelist>() && (info.npc.ModNPC as SkeletonDuelist).HeadType == 12)
            {
                return info.npc.Redemption().decapitated;
            }
            return false;
        }
        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => "Drops when decapitated";
    }
    public class LostSoulCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info) => false;
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Appears as an NPC";
    }
    public class OnFireCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info) => false;
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped while on fire";
    }
    public class TeddyCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && info.npc.type == NPCType<SkullDigger>() && !(info.npc.ModNPC as SkullDigger).KeeperSpawn)
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped when spawned naturally in the caverns";
    }
    public class RoosterPaintingCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && info.npc.ModNPC is FowlEmperor fowl && fowl.empowered)
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped while the boss is empowered";
    }
    public class YoyosTidalWake : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !info.npc.SpawnedFromStatue && info.player.ZoneBeach && Terraria.NPC.downedMechBossAny && SubworldSystem.Current == null)
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped from enemies at the beach after any mech boss is defeated";
    }
    public class CavernKeyCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !info.npc.SpawnedFromStatue && (info.player.ZoneNormalCaverns || (info.player.ZoneRockLayerHeight && info.player.ZoneGlowshroom)) && Main.hardMode)
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => "Dropped from enemies in the Caverns";
    }
    public class SoulCandleCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !info.npc.SpawnedFromStatue && info.player.HasBuff<SoulboundBuff>())
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => "Dropped from enemies while Soulbound";
    }
    public class OutSoullessCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !info.npc.SpawnedFromStatue && !info.player.InModBiome<SoullessBiome>())
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped while outside the Soulless Caverns";
    }
    public class InSoullessCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !info.npc.SpawnedFromStatue && info.player.InModBiome<SoullessBiome>())
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped while inside the Soulless Caverns";
    }
    public class KeyringCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !info.npc.SpawnedFromStatue && info.player.InModBiome<SoullessBiome>() && !info.player.HasItemInAnyInventory(ItemType<PrisonKeyring>()))
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped while you don't have the item";
    }
    public class PrisonKeyCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && SoullessArea.soullessInts[1] >= 7)
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped after leaving the Soulless Prison";
    }
    public class EggCrackerCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && Terraria.NPC.AnyNPCs(NPCType<FowlEmperor>()))
                return true;

            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped while the Fowl Emperor is alive";
    }
    public class GoldenGatewayCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !RedeBossDowned.GoldenGateway)
                return true;
            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped before the Golden Gateway was activated";
    }
    public class OSBagCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && RedeBossDowned.omega4Death >= 4)
                return true;
            return false;
        }
        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => "";
    }
    public class NotOwnedCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && !info.player.HasItem(info.item))
                return true;
            return false;
        }
        public bool CanShowItemDropInUI() => false;
        public string GetConditionDescription() => "";
    }
    public class ChummyChudCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (!info.IsInSimulation && info.npc.ModNPC != null && info.npc.ModNPC is ObsidianWatcher watcher)
            {
                return watcher.ConstantTimer >= 3600 * 5;
            }
            return false;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Dropped after fighting the boss for 5 minutes";
    }
    public class SludgeSpoonCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (info.IsInSimulation || info.npc.type != NPCType<OozeBlob>())
                return false;

            int num = (info.npc.ModNPC as OozeBlob).consumed + 1;

            int num2 = 300 / (num * 2);
            if (num2 < 1)
                num2 = 1;

            return info.player.RollLuck(num2) == 0;
        }
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => "Droprate increased based on how many other Ooze Blobs it has absorbed";
    }
    public class SludgeSpoonDrop : ItemDropWithConditionRule
    {
        public SludgeSpoonDrop(IItemDropRuleCondition condition, int itemId, int chanceDenominator = 1, int amountDroppedMinimum = 1, int amountDroppedMaximum = 1, int chanceNumerator = 1) : base(itemId, chanceDenominator, amountDroppedMinimum, amountDroppedMaximum, condition, chanceNumerator)
        {
        }

        public override void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
        {
            DropRateInfoChainFeed ratesInfo2 = ratesInfo.With(1f);
            ratesInfo2.AddCondition(condition);
            float num = chanceNumerator / (float)300f;
            float dropRate = num * ratesInfo2.parentDroprateChance;
            drops.Add(new DropRateInfo(itemId, amountDroppedMinimum, amountDroppedMaximum, dropRate, ratesInfo2.conditions));
            Chains.ReportDroprates(ChainedRules, num, drops, ratesInfo2);
        }
    }
}
