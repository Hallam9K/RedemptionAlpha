using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Redemption.Globals
{
    public class RedeBossDowned : ModSystem
    {
        public static bool downedThorn;
        public static bool downedKeeper;
        public static bool downedSeed;
        public static bool keeperSaved;
        public static bool downedSkeletonInvasion;
        public static bool foundNewb;
        public static bool downedSlayer;
        public static bool downedOmega1;
        public static bool downedOmega2;
        public static bool downedOmega3;

        public static bool ErhanSlain => downedErhan && erhanDeath >= 3;
        public static bool CalaviaSlain => downedCalavia && RedeQuest.calaviaVar == 30;

        public static bool downedErhan;
        public static int erhanDeath;
        public static int slayerDeath;
        public static int slayerDeath2;
        public static int oblitDeath;
        public static int nebDeath;
        public static int ADDDeath;
        public static bool nukeDropped;
        public static bool downedPZ;
        public static bool downedNebuleus;
        public static bool downedADD;
        public static int downedGGBossFirst;
        public static bool downedWarden;
        public static bool wardenSaved;
        public static bool downedKeeperSoulless;
        public static bool GoldenGateway;
        public static bool downedFool;
        public static bool downedOmega4;

        // Minibosses
        public static bool downedSkullDigger;
        public static bool skullDiggerSaved;
        public static bool downedEaglecrestGolem;
        public static bool downedJanitor;
        public static bool downedBehemoth;
        public static bool downedBlisterface;
        public static bool downedVolt;
        public static bool downedMACE;
        public static bool voltBegin;
        public static bool downedFowlEmperor;
        public static bool downedFowlMorning;
        public static bool downedCalavia;
        public static bool downedAutomaton;
        public static bool downedAlrok;
        public static bool downedAlrokSpirit;
        public static bool downedVV;
        public static bool downedEymen;
        public static bool downedNoza;
        public static bool downedObsidianWatcher;

        // Elite Enemies & etc.
        public static bool downedBobTheBlob;
        public static bool downedSpacePaladin;
        public static bool downedTreebark;
        public static bool downedBuck;
        public static bool downedChurchAutomaton;
        public static bool downedEntombedAutomaton;

        /// <summary>
        /// (1) - Fight Intro Done
        /// (2) - Midphase Cutscene Done
        /// </summary>
        public static byte nozaDeath;

        /// <summary>
        /// (1, 2) - Intro, For changing Gareth tile to have no sword
        /// <br/>(3) - For Intro Bad Route Surprise Attack to only happen once
        /// <br/>(4) - Good Route Defeat
        /// <br/>(5) - Bad Route Intro, Reveals P2 Arena
        /// <br/>(6) - Bad Route Intro Finished
        /// <br/>(7) - Bad Route Defeat
        /// </summary>
        public static byte foolDeath;

        /// <summary>
        /// (1) - Intro Done
        /// <br/>(2) - Final Phase Reached
        /// </summary>
        public static byte VVDeath;

        public static byte omega4Death;
        public static byte omega4Checkpoint;

        public override void ClearWorld()
        {
            downedThorn = false;
            downedKeeper = false;
            downedSkullDigger = false;
            downedSeed = false;
            keeperSaved = false;
            skullDiggerSaved = false;
            downedSkeletonInvasion = false;
            downedEaglecrestGolem = false;
            foundNewb = false;
            downedSlayer = false;
            downedOmega1 = false;
            downedOmega2 = false;
            downedOmega3 = false;
            downedErhan = false;
            erhanDeath = 0;
            slayerDeath = 0;
            slayerDeath2 = 0;
            oblitDeath = 0;
            nebDeath = 0;
            ADDDeath = 0;
            omega4Death = 0;
            omega4Checkpoint = 0;
            nukeDropped = false;
            downedJanitor = false;
            downedBehemoth = false;
            downedBlisterface = false;
            downedVolt = false;
            downedMACE = false;
            voltBegin = false;
            downedPZ = false;
            downedNebuleus = false;
            downedADD = false;
            downedGGBossFirst = 0;
            downedFowlEmperor = false;
            downedFowlMorning = false;
            downedTreebark = false;
            downedCalavia = false;
            downedWarden = false;
            wardenSaved = false;
            downedAutomaton = false;
            downedKeeperSoulless = false;
            downedAlrok = false;
            downedAlrokSpirit = false;
            GoldenGateway = false;
            downedFool = false;
            downedOmega4 = false;
            downedVV = false;
            downedBuck = false;
            downedEymen = false;
            downedNoza = false;
            downedBobTheBlob = false;
            downedSpacePaladin = false;
            downedChurchAutomaton = false;
            downedEntombedAutomaton = false;
            downedObsidianWatcher = false;
            nozaDeath = 0;
            foolDeath = 0;
            VVDeath = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            var downed = new List<string>();

            if (downedThorn)
                downed.Add("downedThorn");
            if (downedKeeper)
                downed.Add("downedKeeper");
            if (downedSkullDigger)
                downed.Add("downedSkullDigger");
            if (downedSeed)
                downed.Add("downedSeed");
            if (keeperSaved)
                downed.Add("keeperSaved");
            if (skullDiggerSaved)
                downed.Add("skullDiggerSaved");
            if (downedSkeletonInvasion)
                downed.Add("downedSkeletonInvasion");
            if (downedEaglecrestGolem)
                downed.Add("downedEaglecrestGolem");
            if (foundNewb)
                downed.Add("foundNewb");
            if (downedSlayer)
                downed.Add("downedSlayer");
            if (downedOmega1)
                downed.Add("downedOmega1");
            if (downedOmega2)
                downed.Add("downedOmega2");
            if (downedOmega3)
                downed.Add("downedOmega3");
            if (downedErhan)
                downed.Add("downedErhan");
            if (nukeDropped)
                downed.Add("nukeDropped");
            if (downedJanitor)
                downed.Add("downedJanitor");
            if (downedBehemoth)
                downed.Add("downedBehemoth");
            if (downedBlisterface)
                downed.Add("downedBlisterface");
            if (downedVolt)
                downed.Add("downedVolt");
            if (downedMACE)
                downed.Add("downedMACE");
            if (voltBegin)
                downed.Add("voltBegin");
            if (downedPZ)
                downed.Add("downedPZ");
            if (downedNebuleus)
                downed.Add("downedNebuleus");
            if (downedADD)
                downed.Add("downedADD");
            if (downedFowlEmperor)
                downed.Add("downedFowlEmperor");
            if (downedFowlMorning)
                downed.Add("downedFowlMorning");
            if (downedTreebark)
                downed.Add("downedTreebark");
            if (downedCalavia)
                downed.Add("downedCalavia");
            if (downedWarden)
                downed.Add("downedWarden");
            if (wardenSaved)
                downed.Add("wardenSaved");
            if (downedAutomaton)
                downed.Add("downedAutomaton");
            if (downedKeeperSoulless)
                downed.Add("downedKeeperSoulless");
            if (downedAlrok)
                downed.Add("downedAlrok");
            if (downedAlrokSpirit)
                downed.Add("downedAlrokSpirit");
            if (GoldenGateway)
                downed.Add("GoldenGateway");
            if (downedFool)
                downed.Add("downedFool");
            if (downedOmega4)
                downed.Add("downedOmega4");
            if (downedVV)
                downed.Add("downedVV");
            if (downedBuck)
                downed.Add("downedBuck");
            if (downedEymen)
                downed.Add("downedEymen");
            if (downedNoza)
                downed.Add("downedNoza");
            if (downedBobTheBlob)
                downed.Add("downedBobTheBlob");
            if (downedSpacePaladin)
                downed.Add("downedSpacePaladin");
            if (downedChurchAutomaton)
                downed.Add("downedChurchAutomaton");
            if (downedEntombedAutomaton)
                downed.Add("downedEntombedAutomaton");
            if (downedObsidianWatcher)
                downed.Add("downedObsidianWatcher");

            tag["downed"] = downed;
            tag["erhanDeath"] = erhanDeath;
            tag["slayerDeath"] = slayerDeath;
            tag["slayerDeath2"] = slayerDeath2;
            tag["oblitDeath"] = oblitDeath;
            tag["nebDeath"] = nebDeath;
            tag["ADDDeath"] = ADDDeath;
            tag["downedGGBossFirst"] = downedGGBossFirst;
            tag["nozaDeath"] = nozaDeath;
            tag["foolDeath"] = foolDeath;
            tag["VVDeath"] = VVDeath;
            tag["omega4Death"] = omega4Death;
            tag["omega4Checkpoint"] = omega4Checkpoint;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            var downed = tag.GetList<string>("downed");

            downedThorn = downed.Contains("downedThorn");
            downedKeeper = downed.Contains("downedKeeper");
            downedSkullDigger = downed.Contains("downedSkullDigger");
            downedSeed = downed.Contains("downedSeed");
            keeperSaved = downed.Contains("keeperSaved");
            skullDiggerSaved = downed.Contains("skullDiggerSaved");
            downedSkeletonInvasion = downed.Contains("downedSkeletonInvasion");
            downedEaglecrestGolem = downed.Contains("downedEaglecrestGolem");
            foundNewb = downed.Contains("foundNewb");
            downedSlayer = downed.Contains("downedSlayer");
            downedOmega1 = downed.Contains("downedOmega1");
            downedOmega2 = downed.Contains("downedOmega2");
            downedOmega3 = downed.Contains("downedOmega3");
            downedErhan = downed.Contains("downedErhan");
            erhanDeath = tag.GetInt("erhanDeath");
            slayerDeath = tag.GetInt("slayerDeath");
            slayerDeath2 = tag.GetInt("slayerDeath2");
            oblitDeath = tag.GetInt("oblitDeath");
            nebDeath = tag.GetInt("nebDeath");
            ADDDeath = tag.GetInt("ADDDeath");
            nukeDropped = downed.Contains("nukeDropped");
            downedJanitor = downed.Contains("downedJanitor");
            downedBehemoth = downed.Contains("downedBehemoth");
            downedBlisterface = downed.Contains("downedBlisterface");
            downedVolt = downed.Contains("downedVolt");
            downedMACE = downed.Contains("downedMACE");
            voltBegin = downed.Contains("voltBegin");
            downedPZ = downed.Contains("downedPZ");
            downedNebuleus = downed.Contains("downedNebuleus");
            downedADD = downed.Contains("downedADD");
            downedGGBossFirst = tag.GetInt("downedGGBossFirst");
            downedFowlEmperor = downed.Contains("downedFowlEmperor");
            downedFowlMorning = downed.Contains("downedFowlMorning");
            downedTreebark = downed.Contains("downedTreebark");
            downedCalavia = downed.Contains("downedCalavia");
            downedWarden = downed.Contains("downedWarden");
            wardenSaved = downed.Contains("wardenSaved");
            downedAutomaton = downed.Contains("downedAutomaton");
            downedKeeperSoulless = downed.Contains("downedKeeperSoulless");
            downedAlrok = downed.Contains("downedAlrok");
            downedAlrokSpirit = downed.Contains("downedAlrokSpirit");
            GoldenGateway = downed.Contains("GoldenGateway");
            downedFool = downed.Contains("downedFool");
            downedOmega4 = downed.Contains("downedOmega4");
            downedVV = downed.Contains("downedVV");
            downedBuck = downed.Contains("downedBuck");
            downedEymen = downed.Contains("downedEymen");
            downedNoza = downed.Contains("downedNoza");
            downedBobTheBlob = downed.Contains("downedBobTheBlob");
            downedSpacePaladin = downed.Contains("downedSpacePaladin");
            downedChurchAutomaton = downed.Contains("downedChurchAutomaton");
            downedEntombedAutomaton = downed.Contains("downedEntombedAutomaton");
            downedObsidianWatcher = downed.Contains("downedObsidianWatcher");
            nozaDeath = tag.GetByte("nozaDeath");
            foolDeath = tag.GetByte("foolDeath");
            VVDeath = tag.GetByte("VVDeath");
            omega4Death = tag.GetByte("omega4Death");
            omega4Checkpoint = tag.GetByte("omega4Checkpoint");
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = downedThorn;
            flags[1] = downedKeeper;
            flags[2] = downedSkullDigger;
            flags[3] = downedSeed;
            flags[4] = keeperSaved;
            flags[5] = skullDiggerSaved;
            flags[6] = downedSkeletonInvasion;
            flags[7] = downedEaglecrestGolem;
            writer.Write(flags);
            var flags2 = new BitsByte();
            flags2[0] = foundNewb;
            flags2[1] = downedSlayer;
            flags2[2] = downedOmega1;
            flags2[3] = downedOmega2;
            flags2[4] = downedOmega3;
            flags2[5] = downedErhan;
            flags2[6] = nukeDropped;
            flags2[7] = downedJanitor;
            writer.Write(flags2);
            var flags3 = new BitsByte();
            flags3[0] = downedBehemoth;
            flags3[1] = downedBlisterface;
            flags3[2] = downedVolt;
            flags3[3] = downedMACE;
            flags3[4] = voltBegin;
            flags3[5] = downedPZ;
            flags3[6] = downedNebuleus;
            flags3[7] = downedADD;
            writer.Write(flags3);
            var flags4 = new BitsByte();
            flags4[0] = downedFowlEmperor;
            flags4[1] = downedFowlMorning;
            flags4[2] = downedTreebark;
            flags4[3] = downedCalavia;
            flags4[4] = downedWarden;
            flags4[5] = wardenSaved;
            flags4[6] = downedAutomaton;
            flags4[7] = downedKeeperSoulless;
            writer.Write(flags4);
            var flags5 = new BitsByte();
            flags5[0] = downedAlrok;
            flags5[1] = GoldenGateway;
            flags5[2] = downedFool;
            flags5[3] = downedOmega4;
            flags5[4] = downedAlrokSpirit;
            flags5[5] = downedVV;
            flags5[6] = downedBuck;
            flags5[7] = downedEymen;
            writer.Write(flags5);
            var flags6 = new BitsByte();
            flags6[0] = downedNoza;
            flags6[1] = downedBobTheBlob;
            flags6[2] = downedSpacePaladin;
            flags6[3] = downedChurchAutomaton;
            flags6[4] = downedEntombedAutomaton;
            flags6[5] = downedObsidianWatcher;
            writer.Write(flags6);

            writer.Write(erhanDeath);
            writer.Write(slayerDeath);
            writer.Write(slayerDeath2);
            writer.Write(oblitDeath);
            writer.Write(nebDeath);
            writer.Write(ADDDeath);
            writer.Write(downedGGBossFirst);
            writer.Write(nozaDeath);
            writer.Write(foolDeath);
            writer.Write(VVDeath);
            writer.Write(omega4Death);
            writer.Write(omega4Checkpoint);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            downedThorn = flags[0];
            downedKeeper = flags[1];
            downedSkullDigger = flags[2];
            downedSeed = flags[3];
            keeperSaved = flags[4];
            skullDiggerSaved = flags[5];
            downedSkeletonInvasion = flags[6];
            downedEaglecrestGolem = flags[7];
            BitsByte flags2 = reader.ReadByte();
            foundNewb = flags2[0];
            downedSlayer = flags2[1];
            downedOmega1 = flags2[2];
            downedOmega2 = flags2[3];
            downedOmega3 = flags2[4];
            downedErhan = flags2[5];
            nukeDropped = flags2[6];
            downedJanitor = flags2[7];
            BitsByte flags3 = reader.ReadByte();
            downedBehemoth = flags3[0];
            downedBlisterface = flags3[1];
            downedVolt = flags3[2];
            downedMACE = flags3[3];
            voltBegin = flags3[4];
            downedPZ = flags3[5];
            downedNebuleus = flags3[6];
            downedADD = flags3[7];
            BitsByte flags4 = reader.ReadByte();
            downedFowlEmperor = flags4[0];
            downedFowlMorning = flags4[1];
            downedTreebark = flags4[2];
            downedCalavia = flags4[3];
            downedWarden = flags4[4];
            wardenSaved = flags4[5];
            downedAutomaton = flags4[6];
            downedKeeperSoulless = flags4[7];
            BitsByte flags5 = reader.ReadByte();
            downedAlrok = flags5[0];
            GoldenGateway = flags5[1];
            downedFool = flags5[2];
            downedOmega4 = flags5[3];
            downedAlrokSpirit = flags5[4];
            downedVV = flags5[5];
            downedBuck = flags5[6];
            downedEymen = flags5[7];
            BitsByte flags6 = reader.ReadByte();
            downedNoza = flags6[0];
            downedBobTheBlob = flags6[1];
            downedSpacePaladin = flags6[2];
            downedChurchAutomaton = flags6[3];
            downedEntombedAutomaton = flags6[4];
            downedObsidianWatcher = flags6[5];

            erhanDeath = reader.ReadInt32();
            slayerDeath = reader.ReadInt32();
            slayerDeath2 = reader.ReadInt32();
            oblitDeath = reader.ReadInt32();
            nebDeath = reader.ReadInt32();
            ADDDeath = reader.ReadInt32();
            downedGGBossFirst = reader.ReadInt32();
            nozaDeath = reader.ReadByte();
            foolDeath = reader.ReadByte();
            VVDeath = reader.ReadByte();
            omega4Death = reader.ReadByte();
            omega4Checkpoint = reader.ReadByte();
        }
    }
}
