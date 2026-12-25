using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals.Players;
using Redemption.Items.Quest;
using Redemption.NPCs.Friendly.Ragnos;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.Tiles.Natural;
using Redemption.WorldGeneration;
using SubworldLibrary;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using static Redemption.Globals.RedeNet;

namespace Redemption.Globals
{
    public class RedeQuest : ModSystem
    {
        public static int[] wayfarerVars = new int[2];
        public static bool[] voltVars = new bool[4];
        public static int shadesoulVar; // Also used for lategame Skull Digger things
        public static int forestNymphVar;
        public static int calaviaVar;
        public static byte nebVar;

        /// <summary>
        /// (1) - Intro Dialogue Finished
        /// <br/> (2) - Waves Defeated
        /// <br/> (3) - Refused Joining Noza
        /// <br/> (4) - Accepted Joining Noza
        /// <br/> (5) - Accepted Task
        /// <br/> (6) - Given Godslayer to Noza
        /// </summary>
        public static byte demonSpiritVar;

        /// <summary>
        /// (1) - Intro Dialogue Finished
        /// <br/> (2) - Asked 'What?'
        /// <br/> (3) - Allow Entry
        /// <br/> (4) - Gate Opened Cutscene Finished
        /// <br/> (5) - Gave Book
        /// <br/> (6) - Told about Raid
        /// <br/> (7) - Ready to Fight Templars
        /// <br/> (10) - Fight
        /// <br/> (11) - Killed
        /// <br/> (12) - Killed, Told Noza (she doesnt even car.,,,,)
        /// </summary>
        public static byte balvathGatekeeperVar;
        public static bool balvathGatekeeperGaveBook;

        /// <summary>
        /// (1) - Intro Dialogue Finished
        /// <br/> (2) - First Interaction Dialogue Finished
        /// <br/> (3) - Spice Dialogue Finished
        /// <br/> (4) - Spoken Post-GG
        /// <br/> (5) - Spoken After Noza Gone
        /// </summary>
        public static byte hollowfireSmithVar;

        /// <summary>
        /// (1) - Requested Access with +Alignment but accepted Demon Spirit's task
        /// <br/> (2) - Noza Cutscene complete, lets you pass
        /// <br/> (10) - Killed Rhulek
        /// </summary>
        public static byte balvathBouncerVar;
        public static bool BastionAccess => balvathBouncerVar >= 2;

        public static bool templarsDistracted;

        public static bool demonSwindlerSpoken;

        /// <summary>
        /// (1) - Accepted Offer
        /// <br/> (2) - First Quest Told
        /// <br/> (3) - Stealing Info Quest Complete
        /// <br/> (4) - Second Quest Told
        /// <br/> (5) - Hikarite Invasion Quest Failed
        /// <br/> (6) - Hikarite Invasion Quest Complete
        /// <br/> (7) - Final Quest Told
        /// <br/> (8) - Final Quest Event
        /// <br/> (9) - Eymen Fight Ready
        /// <br/> (10) - Final Quest Complete
        /// <br/> (11) - Left Bastion for Takeover
        /// </summary>
        public static byte nozaVar;
        public static bool DemonHireable => nozaVar == 4;
        public static bool BastionDefend => (nozaVar is 7 or 8 or 9) && !RedeBossDowned.downedEymen;
        public static bool BastionDefendEvent => (nozaVar is 8 or 9) && !RedeBossDowned.downedEymen;

        public static bool HikariteSkyValid => nozaVar is 3 or 4 || eymenVar is 7 or 8 || TemplarsLeft;
        public static bool templarsUpgraded;

        /// <summary>
        /// (1) - Uranium Given
        /// <br/> (2) - Wiring Kit Given
        /// <br/> (3) - Plating Given
        /// <br/> (4) - AFTL Engine Given
        /// <br/> (5) - Revival
        /// </summary>
        public static int slayerRep;
        public static bool spiritAutomatonQuest;
        public static bool spiritTemplarQuest;

        /// <summary>
        /// (1) - Met Spirit Lady in Ice Biome
        /// (2) - N/A
        /// (3) - "Request" Dialogue Said
        /// (4, 5, 6) - Spirit Lady in Ice Biome Bauble Dialogue Said
        /// (7) - Reunited Cutscene Happening
        /// (8) - Conclusion
        /// </summary>
        public static byte spiritLadyVar;

        // Templars
        /// <summary>
        /// (1, 2, 3) - All for Dialogue if you killed Erhan but on Good Route
        /// <br/> (1) - "Hello?" Dialogue Said
        /// <br/> (2) - "I am" for killing Erhan Dialogue Said
        /// <br/> (3) - "It was" Dialogue Said
        /// <br/> (4) - Intro Dialogue Finished, asks to Pledge Allegiance
        /// <br/> (5) - Pledged Allegiance
        /// <br/> (6) - First Quest Told
        /// <br/> (7) - Ruined Templar Camp Quest Complete
        /// <br/> (8) - Second Quest Told
        /// <br/> (9) - Hikarite Defense Quest Complete
        /// <br/> (10) - Final Quest Told
        /// <br/> (11) - Final Quest Event
        /// <br/> (12) - Final Quest Noza Battle Ready
        /// <br/> (13) - Final Quest Sewers Ready
        /// <br/> (14) - Final Quest Complete
        /// <br/> (15) - Templars Gone
        /// </summary>
        public static byte eymenVar;
        public static bool BastionRaid => eymenVar >= 10 && !RedeBossDowned.downedNoza;
        public static bool BastionRaidEvent => eymenVar is 11 or 12 && !RedeBossDowned.downedNoza;
        public static bool EymenGone => (eymenVar >= 11 && eymenVar <= 13) || BastionDefendEvent;
        public static bool AfterSewers => eymenVar >= 14;
        public static bool TemplarsLeft => eymenVar >= 15 || nozaVar >= 11;

        /// <summary>
        /// (1) - Smithing Available Dialogue Said
        /// (2) - Given Heaven's Core
        /// <br/> (10) - Fought Once
        /// <br/> (11) - Killed
        /// </summary>
        public static byte templarSmithVar;
        public static bool DownedTemplarSmith => templarSmithVar == 11;

        /// <summary>
        /// (1) - 
        /// </summary>
        public static byte templarPriestVar;

        // Ragnos
        /// <summary>
        /// (1) - Ragnos Appears from Portal
        /// <br/> (2) - Ragnos Intro Cutscene Finished
        /// <br/> (3) - Ragnos Asks about Dylith
        /// <br/> (4) - Intro Dialogue Finished
        /// <br/> (5) - Gave Key, Accepted Quest
        /// <br/> (6) - Unlocked Chest
        /// <br/> (7) - Refuse Service
        /// <br/> (8) - Quest Complete, Service Active
        /// <br/> (9) - Ragnos helped defeat Golem
        /// <br/> (10) - Gave Euri to Eymen
        /// </summary>
        public static byte ragnosVar;
        public static bool ragnosYouAreAHorriblePerson;
        public static int ragnosKeyTimer;
        public static bool ragnosNewKey;
        public static bool ragnosDugFool;
        public static bool ragnosCutWires;

        public static bool RagnosQuestComplete => ragnosVar >= 7;
        public static bool RagnosHired => ragnosVar >= 8;
        public static bool RagnosGolemDefeat => ragnosVar >= 9;
        //

        public static byte spiritZealotVar;
        public static bool skivixQuest;
        public static bool demonSpiritQuest;

        /// <summary>
        /// (1) - Demon Spirit asks to hear him out
        /// <br/> (2) - Gives Fire Bouquet
        /// <br/> (3) - Give Skivix Fire Bouquet
        /// <br/> (4) - Talk to Demon Spirit after giving Skivix Fire Bouquet
        /// <br/> (10) - Give Demon Spirit Divorce Letter
        /// <br/> (11) - Talked to Skivix after giving letter
        /// <br/> (12) - Talked to Demon Spirit about protest, he refuses
        /// <br/> (13) - Talked to Demon Spirit about protest, he accepts
        /// <br/> (14) - Demon Spirit leaves to protest with Skivix
        /// <br/> (15) - Talked to Demon Spirit with Skivix protesting together
        /// <br/> (16) - Skivix rejecting Demon Spirit's help
        /// </summary>
        public static byte skivixVar;

        public static bool SkivixFindProtesters(Player player) => RedeBossDowned.GoldenGateway && skivixQuest && skivixVar <= 11 && player.RedemptionDialogue().GetTalkState(DialoguePlayer.TalkType.Skivix2);
        public static bool DemonSpiritLeftFort => skivixVar >= 14;

        public static bool[] floppyDiskUnlocked = new bool[15];

        public static bool[] adviceUnlocked = new bool[9];
        public static bool[] adviceSeen = new bool[20];

        // Second row is for the advice not needing unlocking, so adviceUnlocked and adviceSeen can use same enum numbers even though its different sized arrays
        // Add new unlockable advice before "Elements"
        public enum Advice : byte
        {
            UGPortal, ForestNymph, UkkoEye, EaglecrestGolem, Androids, StarSerpent, EymenNoza, FoolLeft, DemonFort,
            Elements, Insects, Invisibility, GuardPoints, DirtyWound, Fool, Chalice, Spirits, Undead, Slimes, Erhan
        }

        public static bool[] bonusDiscovered = new bool[20];
        public static bool bonusQuestComplete;
        public enum Bonuses : byte
        {
            Slash, Axe, Spear, Hammer, Clash, Explosive, Arcane, Fire, Water, Ice, Earth, Wind, Thunder, Holy, Shadow, Nature, Poison, Blood, Psychic, Celestial, Count
        }
        public static void SetBonusDiscovered(Bonuses bonus, bool sync = true)
        {
            if (bonusDiscovered[(int)bonus])
                return;

            if (adviceSeen[(int)Advice.Elements])
            {
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = .5f });
                InGameNotificationsTracker.AddNotification(new BookOfBonusesInGameNotification(ElementID.BonusPlainNameFromID((int)bonus), ElementID.BonusItemFromID((int)bonus)));
            }
            bonusDiscovered[(int)bonus] = true;
            if (sync)
                SyncData();
        }

        public override void PostUpdateWorld()
        {
            if (SubworldSystem.Current != null)
                return;

            WayfarerEvent();
            RagnosEvent();

            if (shadesoulVar == 0 && !Main.dayTime && Terraria.NPC.downedMoonlord)
            {
                shadesoulVar = 1;
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.PortalRumble");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.LightBlue);
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), Color.LightBlue);
            }
            if (calaviaVar == 0 && Main.dayTime && Terraria.NPC.downedBoss3)
            {
                Point originPoint = RedeGen.gathicPortalPoint.ToPoint();
                GenUtils.ObjectPlace(originPoint.X + 46, originPoint.Y + 17, TileID.Torches);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    calaviaVar = 1;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }

                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.PortalRumble");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.LightBlue);
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), Color.LightBlue);
            }
            if (ragnosKeyTimer > 0)
                ragnosKeyTimer -= (int)Main.dayRate;
        }

        static void WayfarerEvent()
        {
            if (Main.hardMode || RedeGen.newbCavePoint.X == 0)
                return;
            if (wayfarerVars[0] == 0 && Main.dayTime && RedeWorld.DayNightCount >= 1 && !RedeHelper.WayfarerActive())
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    wayfarerVars[0] = 1;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.PortalRumble");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.LightGreen);
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), Color.LightGreen);
            }
            if (wayfarerVars[0] == 2 && Main.dayTime && RedeWorld.DayNightCount >= 3 && !RedeHelper.WayfarerActive())
            {
                if (Main.time == 1)
                {
                    string w = Lang.GetNPCNameValue(NPCType<Zephos_Intro>());
                    if (WorldGen.crimson)
                        w = Lang.GetNPCNameValue(NPCType<Daerel_Intro>());
                    string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.Return", w);
                    if (Main.netMode == NetmodeID.Server)
                        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                    else if (Main.netMode == NetmodeID.SinglePlayer)
                        Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));

                    Vector2 anglonPortalPos = new(((RedeGen.newbCavePoint.X + 35) * 16) - 8, ((RedeGen.newbCavePoint.Y + 6) * 16) - 4);
                    int wayfarer = WorldGen.crimson ? NPCType<Daerel>() : NPCType<Zephos>();
                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, anglonPortalPos);
                    for (int i = 0; i < 30; i++)
                    {
                        int dust = Dust.NewDust(anglonPortalPos - new Vector2(12, 24), 24, 48, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                        Main.dust[dust].noGravity = true;
                        Color dustColor = new(Color.DarkOliveGreen.R, Color.DarkOliveGreen.G, Color.DarkOliveGreen.B) { A = 0 };
                        Main.dust[dust].color = dustColor;
                        Main.dust[dust].velocity *= 3f;
                    }
                    if (!RedeHelper.WayfarerActive())
                        LabArea.SpawnNPCInWorld(anglonPortalPos, wayfarer);
                }
            }
        }
        static void RagnosEvent()
        {
            if (!Main.hardMode || RedeGen.newbCavePoint.X == 0)
                return;

            // Ragnos cuts wires in golem room
            if (RagnosQuestComplete && !Terraria.NPC.downedGolemBoss && !ragnosCutWires)
            {
                for (int i = 50; i < Main.maxTilesX - 50; i++)
                    for (int j = (int)Main.rockLayer; j < Main.maxTilesY - 50; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (!tile.HasTile || tile.TileType != TileID.LihzahrdAltar)
                            continue;

                        for (int k = i - 60; k < i + 60; k++)
                        {
                            WorldGen.KillWire(k, j - 10);
                            WorldGen.KillWire2(k, j - 10);
                            WorldGen.KillWire3(k, j - 10);
                            WorldGen.KillWire4(k, j - 10);
                        }
                        break;
                    }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    ragnosCutWires = true;
                    SyncData();
                }
            }

            // Portal Rumbles
            if (ragnosVar == 0 && Main.dayTime && Main.time == 1 && !Terraria.NPC.AnyNPCs(NPCType<Ragnos>()))
            {
                // Dig up the Fool and spawn NPC Ragnos immediately if Fool hasn't been dug up yet
                if (!RedeBossDowned.foundNewb)
                {
                    for (int i = RedeGen.newbCavePoint.X; i < RedeGen.newbCavePoint.X + 60; i++)
                        for (int j = RedeGen.newbCavePoint.Y; j < RedeGen.newbCavePoint.Y + 82; j++)
                        {
                            Tile tile = Framing.GetTileSafely(i, j);
                            if (!tile.HasTile || tile.TileType != TileType<NewbMound>())
                                continue;

                            Main.LocalPlayer.PickTile(i, j, 200);
                            break;
                        }

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        ragnosVar = 2;
                        ragnosDugFool = true;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }

                    if (Terraria.NPC.downedGolemBoss)
                        return;
                    Vector2 anglonPortalPos = new(((RedeGen.newbCavePoint.X + 35) * 16) - 8, ((RedeGen.newbCavePoint.Y + 6) * 16) - 4);
                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, anglonPortalPos);
                    for (int i = 0; i < 30; i++)
                    {
                        int dust = Dust.NewDust(anglonPortalPos - new Vector2(12, 24), 24, 48, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                        Main.dust[dust].noGravity = true;
                        Color dustColor = new(Color.DarkOliveGreen.R, Color.DarkOliveGreen.G, Color.DarkOliveGreen.B) { A = 0 };
                        Main.dust[dust].color = dustColor;
                        Main.dust[dust].velocity *= 3f;
                    }
                    LabArea.SpawnNPCInWorld(anglonPortalPos, NPCType<Ragnos>());
                }
                else
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        ragnosVar = 1;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                }
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.PortalRumble");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.LightGreen);
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), Color.LightGreen);
            }
            if (Terraria.NPC.downedGolemBoss)
                return;
            // Ragnos reappears from portal after getting a new Elder Key
            if ((ragnosVar is 5 or 6) && Main.dayTime && ragnosNewKey && ragnosKeyTimer <= 0 && !Terraria.NPC.AnyNPCs(NPCType<Ragnos>()))
            {
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.Return", Lang.GetNPCNameValue(NPCType<Ragnos_Intro>()));
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));

                Vector2 anglonPortalPos = new(((RedeGen.newbCavePoint.X + 35) * 16) - 8, ((RedeGen.newbCavePoint.Y + 6) * 16) - 4);
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, anglonPortalPos);
                for (int i = 0; i < 30; i++)
                {
                    int dust = Dust.NewDust(anglonPortalPos - new Vector2(12, 24), 24, 48, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(Color.DarkOliveGreen.R, Color.DarkOliveGreen.G, Color.DarkOliveGreen.B) { A = 0 };
                    Main.dust[dust].color = dustColor;
                    Main.dust[dust].velocity *= 3f;
                }
                LabArea.SpawnNPCInWorld(anglonPortalPos, NPCType<Ragnos>());
            }
        }
        public override void ClearWorld()
        {
            for (int k = 0; k < wayfarerVars.Length; k++)
                wayfarerVars[k] = 0;
            for (int k = 0; k < voltVars.Length; k++)
                voltVars[k] = false;
            shadesoulVar = 0;
            forestNymphVar = 0;
            calaviaVar = 0;
            nebVar = 0;
            demonSpiritVar = 0;
            slayerRep = 0;
            spiritAutomatonQuest = false;
            spiritTemplarQuest = false;
            spiritLadyVar = 0;
            ragnosVar = 0;
            ragnosYouAreAHorriblePerson = false;
            ragnosNewKey = false;
            ragnosKeyTimer = 0;
            spiritZealotVar = 0;
            skivixQuest = false;
            demonSpiritQuest = false;
            skivixVar = 0;
            eymenVar = 0;
            balvathGatekeeperVar = 0;
            balvathBouncerVar = 0;
            demonSwindlerSpoken = false;
            nozaVar = 0;
            templarSmithVar = 0;
            hollowfireSmithVar = 0;
            templarsUpgraded = false;
            balvathGatekeeperGaveBook = false;

            for (int k = 0; k < floppyDiskUnlocked.Length; k++)
                floppyDiskUnlocked[k] = false;
            for (int k = 0; k < adviceUnlocked.Length; k++)
                adviceUnlocked[k] = false;
            for (int k = 0; k < adviceSeen.Length; k++)
                adviceSeen[k] = false;
            for (int k = 0; k < bonusDiscovered.Length; k++)
                bonusDiscovered[k] = false;
        }
        public override void SaveWorldData(TagCompound tag)
        {
            var lists = new List<string>();

            for (int k = 0; k < voltVars.Length; k++)
            {
                if (voltVars[k])
                    lists.Add("VV" + k);
            }
            for (int k = 0; k < floppyDiskUnlocked.Length; k++)
            {
                if (floppyDiskUnlocked[k])
                    lists.Add("fDiskU" + k);
            }
            for (int k = 0; k < adviceUnlocked.Length; k++)
            {
                if (adviceUnlocked[k])
                    lists.Add("AdviceU" + k);
            }
            for (int k = 0; k < adviceSeen.Length; k++)
            {
                if (adviceSeen[k])
                    lists.Add("AdviceS" + k);
            }
            for (int k = 0; k < bonusDiscovered.Length; k++)
            {
                if (bonusDiscovered[k])
                    lists.Add("bonusD" + k);
            }

            if (spiritAutomatonQuest)
                lists.Add("sAQuest");
            if (spiritTemplarQuest)
                lists.Add("sTemplarQuest");
            if (ragnosYouAreAHorriblePerson)
                lists.Add("ragnosYouAreAHorriblePerson");
            if (ragnosNewKey)
                lists.Add("ragnosNewKey");
            if (ragnosDugFool)
                lists.Add("ragnosDugFool");
            if (ragnosCutWires)
                lists.Add("ragnosCutWires");
            if (bonusQuestComplete)
                lists.Add("bonusQuestComplete");
            if (skivixQuest)
                lists.Add("skivixQuest");
            if (demonSpiritQuest)
                lists.Add("demonSpiritQuest");
            if (demonSwindlerSpoken)
                lists.Add("demonSwindlerSpoken");
            if (templarsUpgraded)
                lists.Add("templarsUpgraded");
            if (balvathGatekeeperGaveBook)
                lists.Add("balvathGatekeeperGaveBook");
            tag["lists"] = lists;

            for (int k = 0; k < wayfarerVars.Length; k++)
                tag["WV" + k] = wayfarerVars[k];
            tag["shadesoulVar"] = shadesoulVar;
            tag["FNV"] = forestNymphVar;
            tag["CV"] = calaviaVar;
            tag["NV"] = nebVar;
            tag["DSV"] = demonSpiritVar;
            tag["slayerRep"] = slayerRep;
            tag["SLV"] = spiritLadyVar;
            tag["ragnosVar"] = ragnosVar;
            tag["ragnosKeyTimer"] = ragnosKeyTimer;
            tag["spiritZealotVar"] = spiritZealotVar;
            tag["skivixVar"] = skivixVar;
            tag["eymenVar"] = eymenVar;
            tag["balvathGatekeeperVar"] = balvathGatekeeperVar;
            tag["balvathBouncerVar"] = balvathBouncerVar;
            tag["nozaVar"] = nozaVar;
            tag["templarSmithVar"] = templarSmithVar;
            tag["hollowfireSmithVar"] = hollowfireSmithVar;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            var lists = tag.GetList<string>("lists");
            for (int k = 0; k < voltVars.Length; k++)
                voltVars[k] = lists.Contains("VV" + k);
            spiritAutomatonQuest = lists.Contains("sAQuest");
            spiritTemplarQuest = lists.Contains("sTemplarQuest");
            ragnosYouAreAHorriblePerson = lists.Contains("ragnosYouAreAHorriblePerson");
            ragnosNewKey = lists.Contains("ragnosNewKey");
            ragnosDugFool = lists.Contains("ragnosDugFool");
            ragnosCutWires = lists.Contains("ragnosCutWires");
            bonusQuestComplete = lists.Contains("bonusQuestComplete");
            skivixQuest = lists.Contains("skivixQuest");
            demonSpiritQuest = lists.Contains("demonSpiritQuest");
            demonSwindlerSpoken = lists.Contains("demonSwindlerSpoken");
            templarsUpgraded = lists.Contains("templarsUpgraded");
            balvathGatekeeperGaveBook = lists.Contains("balvathGatekeeperGaveBook");

            for (int k = 0; k < floppyDiskUnlocked.Length; k++)
                floppyDiskUnlocked[k] = lists.Contains("fDiskU" + k);
            for (int k = 0; k < adviceUnlocked.Length; k++)
                adviceUnlocked[k] = lists.Contains("AdviceU" + k);
            for (int k = 0; k < adviceSeen.Length; k++)
                adviceSeen[k] = lists.Contains("AdviceS" + k);
            for (int k = 0; k < bonusDiscovered.Length; k++)
                bonusDiscovered[k] = lists.Contains("bonusD" + k);


            for (int k = 0; k < wayfarerVars.Length; k++)
                wayfarerVars[k] = tag.GetInt("WV" + k);
            shadesoulVar = tag.GetInt("shadesoulVar");
            forestNymphVar = tag.GetInt("FNV");
            calaviaVar = tag.GetInt("CV");
            nebVar = tag.GetByte("NV");
            demonSpiritVar = tag.GetByte("DSV");
            slayerRep = tag.GetInt("slayerRep");
            spiritLadyVar = tag.GetByte("SLV");
            ragnosVar = tag.GetByte("ragnosVar");
            ragnosKeyTimer = tag.GetInt("ragnosKeyTimer");
            spiritZealotVar = tag.GetByte("spiritZealotVar");
            skivixVar = tag.GetByte("skivixVar");
            eymenVar = tag.GetByte("eymenVar");
            balvathGatekeeperVar = tag.GetByte("balvathGatekeeperVar");
            balvathBouncerVar = tag.GetByte("balvathBouncerVar");
            nozaVar = tag.GetByte("nozaVar");
            templarSmithVar = tag.GetByte("templarSmithVar");
            hollowfireSmithVar = tag.GetByte("hollowfireSmithVar");
        }

        #region Netcode
        /// <summary>
        /// Syncs RedeQuest data. Can be called on clients or server, you must make sure only one of them calls it.
        /// </summary>
        public static void SyncData()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Redemption.Instance.GetPacket();
                packet.Write((byte)ModMessageType.SyncRedeQuestFromClient);
                GetInstance<RedeQuest>().NetSend(packet);
                packet.Send();
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        public static void ReceiveSyncDataFromClient(BinaryReader reader, int sender)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            GetInstance<RedeQuest>().NetReceive(reader);
            NetMessage.SendData(MessageID.WorldData, ignoreClient: sender);
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            for (int k = 0; k < voltVars.Length; k++)
                flags[k] = voltVars[k];
            writer.Write(flags);

            var flags2 = new BitsByte();
            flags2[0] = spiritAutomatonQuest;
            flags2[1] = ragnosYouAreAHorriblePerson;
            flags2[2] = ragnosNewKey;
            flags2[3] = ragnosDugFool;
            flags2[4] = ragnosCutWires;
            flags2[5] = bonusQuestComplete;
            flags2[6] = skivixQuest;
            flags2[7] = demonSpiritQuest;
            writer.Write(flags2);
            var flags3 = new BitsByte();
            flags3[0] = spiritTemplarQuest;
            flags3[1] = demonSwindlerSpoken;
            flags3[2] = templarsDistracted;
            flags3[3] = templarsUpgraded;
            flags3[4] = balvathGatekeeperGaveBook;
            writer.Write(flags3);

            //Utils.SendBitArray(new BitArray(adviceUnlocked), writer);
            //Utils.SendBitArray(new BitArray(adviceSeen), writer);

            #region Advice stuff (Evil Temporary Solution)
            var adviceUnlockedflags1 = new BitsByte();
            adviceUnlockedflags1[0] = adviceUnlocked[0];
            adviceUnlockedflags1[1] = adviceUnlocked[1];
            adviceUnlockedflags1[2] = adviceUnlocked[2];
            adviceUnlockedflags1[3] = adviceUnlocked[3];
            adviceUnlockedflags1[4] = adviceUnlocked[4];
            adviceUnlockedflags1[5] = adviceUnlocked[5];
            adviceUnlockedflags1[6] = adviceUnlocked[6];
            adviceUnlockedflags1[7] = adviceUnlocked[7];
            writer.Write(adviceUnlockedflags1);
            var adviceUnlockedflags2 = new BitsByte();
            adviceUnlockedflags2[0] = adviceUnlocked[8];
            writer.Write(adviceUnlockedflags2);

            var adviceSeenflags1 = new BitsByte();
            adviceSeenflags1[0] = adviceSeen[0];
            adviceSeenflags1[2] = adviceSeen[2];
            adviceSeenflags1[3] = adviceSeen[3];
            adviceSeenflags1[4] = adviceSeen[4];
            adviceSeenflags1[5] = adviceSeen[5];
            adviceSeenflags1[6] = adviceSeen[6];
            adviceSeenflags1[7] = adviceSeen[7];
            writer.Write(adviceSeenflags1);
            var adviceSeenflags2 = new BitsByte();
            adviceSeenflags2[0] = adviceSeen[8];
            adviceSeenflags2[1] = adviceSeen[9];
            adviceSeenflags2[2] = adviceSeen[10];
            adviceSeenflags2[3] = adviceSeen[11];
            adviceSeenflags2[4] = adviceSeen[12];
            adviceSeenflags2[5] = adviceSeen[13];
            adviceSeenflags2[6] = adviceSeen[14];
            adviceSeenflags2[7] = adviceSeen[15];
            writer.Write(adviceSeenflags2);
            var adviceSeenflags3 = new BitsByte();
            adviceSeenflags3[0] = adviceSeen[16];
            adviceSeenflags3[1] = adviceSeen[17];
            adviceSeenflags3[2] = adviceSeen[18];
            adviceSeenflags3[3] = adviceSeen[19];
            writer.Write(adviceSeenflags3);

            var bonusDiscoveredflags1 = new BitsByte();
            bonusDiscoveredflags1[0] = bonusDiscovered[0];
            bonusDiscoveredflags1[1] = bonusDiscovered[1];
            bonusDiscoveredflags1[2] = bonusDiscovered[2];
            bonusDiscoveredflags1[3] = bonusDiscovered[3];
            bonusDiscoveredflags1[4] = bonusDiscovered[4];
            bonusDiscoveredflags1[5] = bonusDiscovered[5];
            bonusDiscoveredflags1[6] = bonusDiscovered[6];
            bonusDiscoveredflags1[7] = bonusDiscovered[7];
            writer.Write(bonusDiscoveredflags1);
            var bonusDiscoveredflags2 = new BitsByte();
            bonusDiscoveredflags2[0] = bonusDiscovered[8];
            bonusDiscoveredflags2[1] = bonusDiscovered[9];
            bonusDiscoveredflags2[2] = bonusDiscovered[10];
            bonusDiscoveredflags2[3] = bonusDiscovered[11];
            bonusDiscoveredflags2[4] = bonusDiscovered[12];
            bonusDiscoveredflags2[5] = bonusDiscovered[13];
            bonusDiscoveredflags2[6] = bonusDiscovered[14];
            bonusDiscoveredflags2[7] = bonusDiscovered[15];
            writer.Write(bonusDiscoveredflags2);
            var bonusDiscoveredflags3 = new BitsByte();
            bonusDiscoveredflags3[0] = bonusDiscovered[16];
            bonusDiscoveredflags3[1] = bonusDiscovered[17];
            bonusDiscoveredflags3[2] = bonusDiscovered[18];
            bonusDiscoveredflags3[3] = bonusDiscovered[19];
            writer.Write(bonusDiscoveredflags3);

            var floppyDiskUnlockedflags = new BitsByte();
            floppyDiskUnlockedflags[0] = floppyDiskUnlocked[0];
            floppyDiskUnlockedflags[1] = floppyDiskUnlocked[1];
            floppyDiskUnlockedflags[2] = floppyDiskUnlocked[2];
            floppyDiskUnlockedflags[3] = floppyDiskUnlocked[3];
            floppyDiskUnlockedflags[4] = floppyDiskUnlocked[4];
            floppyDiskUnlockedflags[5] = floppyDiskUnlocked[5];
            floppyDiskUnlockedflags[6] = floppyDiskUnlocked[6];
            floppyDiskUnlockedflags[7] = floppyDiskUnlocked[7];
            writer.Write(floppyDiskUnlockedflags);
            var floppyDiskUnlockedflags2 = new BitsByte();
            floppyDiskUnlockedflags2[0] = floppyDiskUnlocked[8];
            floppyDiskUnlockedflags2[1] = floppyDiskUnlocked[9];
            floppyDiskUnlockedflags2[2] = floppyDiskUnlocked[10];
            floppyDiskUnlockedflags2[3] = floppyDiskUnlocked[11];
            floppyDiskUnlockedflags2[4] = floppyDiskUnlocked[12];
            floppyDiskUnlockedflags2[5] = floppyDiskUnlocked[13];
            floppyDiskUnlockedflags2[6] = floppyDiskUnlocked[14];
            writer.Write(floppyDiskUnlockedflags2);
            #endregion

            for (int k = 0; k < wayfarerVars.Length; k++)
                writer.Write(wayfarerVars[k]);
            writer.Write(shadesoulVar);
            writer.Write(forestNymphVar);
            writer.Write(calaviaVar);
            writer.Write(nebVar);
            writer.Write(demonSpiritVar);
            writer.Write(slayerRep);
            writer.Write(spiritLadyVar);
            writer.Write(ragnosVar);
            writer.Write(ragnosKeyTimer);
            writer.Write(spiritZealotVar);
            writer.Write(skivixVar);
            writer.Write(eymenVar);
            writer.Write(balvathGatekeeperVar);
            writer.Write(balvathBouncerVar);
            writer.Write(nozaVar);
            writer.Write(templarSmithVar);
            writer.Write(hollowfireSmithVar);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            for (int k = 0; k < voltVars.Length; k++)
                voltVars[k] = flags[k];

            BitsByte flags2 = reader.ReadByte();
            spiritAutomatonQuest = flags2[0];
            ragnosYouAreAHorriblePerson = flags2[1];
            ragnosNewKey = flags2[2];
            ragnosDugFool = flags2[3];
            ragnosCutWires = flags2[4];
            bonusQuestComplete = flags2[5];
            skivixQuest = flags2[6];
            demonSpiritQuest = flags2[7];
            BitsByte flags3 = reader.ReadByte();
            spiritTemplarQuest = flags3[0];
            demonSwindlerSpoken = flags3[1];
            templarsDistracted = flags3[2];
            templarsUpgraded = flags3[3];
            balvathGatekeeperGaveBook = flags3[4];

            //var adviceUnlockedData = Utils.ReceiveBitArray(adviceUnlocked.Length, reader);
            //adviceUnlockedData.CopyTo(adviceUnlocked, 0);
            //var adviceSeenData = Utils.ReceiveBitArray(adviceSeen.Length, reader);
            //adviceSeenData.CopyTo(adviceSeen, 0);

            #region Advice stuff (Evil Temporary Solution)
            BitsByte adviceUnlockedflags1 = reader.ReadByte();
            adviceUnlocked[0] = adviceUnlockedflags1[0];
            adviceUnlocked[1] = adviceUnlockedflags1[1];
            adviceUnlocked[2] = adviceUnlockedflags1[2];
            adviceUnlocked[3] = adviceUnlockedflags1[3];
            adviceUnlocked[4] = adviceUnlockedflags1[4];
            adviceUnlocked[5] = adviceUnlockedflags1[5];
            adviceUnlocked[6] = adviceUnlockedflags1[6];
            adviceUnlocked[7] = adviceUnlockedflags1[7];
            BitsByte adviceUnlockedflags2 = reader.ReadByte();
            adviceUnlocked[0] = adviceUnlockedflags2[8];

            BitsByte adviceSeenflags1 = reader.ReadByte();
            adviceSeen[0] = adviceSeenflags1[0];
            adviceSeen[1] = adviceSeenflags1[1];
            adviceSeen[2] = adviceSeenflags1[2];
            adviceSeen[3] = adviceSeenflags1[3];
            adviceSeen[4] = adviceSeenflags1[4];
            adviceSeen[5] = adviceSeenflags1[5];
            adviceSeen[6] = adviceSeenflags1[6];
            adviceSeen[7] = adviceSeenflags1[7];
            BitsByte adviceSeenflags2 = reader.ReadByte();
            adviceSeen[8] = adviceSeenflags2[0];
            adviceSeen[9] = adviceSeenflags2[1];
            adviceSeen[10] = adviceSeenflags2[2];
            adviceSeen[11] = adviceSeenflags2[3];
            adviceSeen[12] = adviceSeenflags2[4];
            adviceSeen[13] = adviceSeenflags2[5];
            adviceSeen[14] = adviceSeenflags2[6];
            adviceSeen[15] = adviceSeenflags2[7];
            BitsByte adviceSeenflags3 = reader.ReadByte();
            adviceSeen[16] = adviceSeenflags3[0];
            adviceSeen[17] = adviceSeenflags3[1];
            adviceSeen[18] = adviceSeenflags3[2];
            adviceSeen[19] = adviceSeenflags3[3];

            BitsByte bonusDiscoveredflags1 = reader.ReadByte();
            bonusDiscovered[0] = bonusDiscoveredflags1[0];
            bonusDiscovered[1] = bonusDiscoveredflags1[1];
            bonusDiscovered[2] = bonusDiscoveredflags1[2];
            bonusDiscovered[3] = bonusDiscoveredflags1[3];
            bonusDiscovered[4] = bonusDiscoveredflags1[4];
            bonusDiscovered[5] = bonusDiscoveredflags1[5];
            bonusDiscovered[6] = bonusDiscoveredflags1[6];
            bonusDiscovered[7] = bonusDiscoveredflags1[7];
            BitsByte bonusDiscoveredflags2 = reader.ReadByte();
            bonusDiscovered[8] = bonusDiscoveredflags2[0];
            bonusDiscovered[9] = bonusDiscoveredflags2[1];
            bonusDiscovered[10] = bonusDiscoveredflags2[2];
            bonusDiscovered[11] = bonusDiscoveredflags2[3];
            bonusDiscovered[12] = bonusDiscoveredflags2[4];
            bonusDiscovered[13] = bonusDiscoveredflags2[5];
            bonusDiscovered[14] = bonusDiscoveredflags2[6];
            bonusDiscovered[15] = bonusDiscoveredflags2[7];
            BitsByte bonusDiscoveredflags3 = reader.ReadByte();
            bonusDiscovered[16] = bonusDiscoveredflags3[0];
            bonusDiscovered[17] = bonusDiscoveredflags3[1];
            bonusDiscovered[18] = bonusDiscoveredflags3[2];
            bonusDiscovered[19] = bonusDiscoveredflags3[3];

            BitsByte floppyDiskUnlockedflags = reader.ReadByte();
            floppyDiskUnlocked[0] = floppyDiskUnlockedflags[0];
            floppyDiskUnlocked[1] = floppyDiskUnlockedflags[1];
            floppyDiskUnlocked[2] = floppyDiskUnlockedflags[2];
            floppyDiskUnlocked[3] = floppyDiskUnlockedflags[3];
            floppyDiskUnlocked[4] = floppyDiskUnlockedflags[4];
            floppyDiskUnlocked[5] = floppyDiskUnlockedflags[5];
            floppyDiskUnlocked[6] = floppyDiskUnlockedflags[6];
            floppyDiskUnlocked[7] = floppyDiskUnlockedflags[7];
            BitsByte floppyDiskUnlockedflags2 = reader.ReadByte();
            floppyDiskUnlocked[8] = floppyDiskUnlockedflags2[0];
            floppyDiskUnlocked[9] = floppyDiskUnlockedflags2[1];
            floppyDiskUnlocked[10] = floppyDiskUnlockedflags2[2];
            floppyDiskUnlocked[11] = floppyDiskUnlockedflags2[3];
            floppyDiskUnlocked[12] = floppyDiskUnlockedflags2[4];
            floppyDiskUnlocked[13] = floppyDiskUnlockedflags2[5];
            floppyDiskUnlocked[14] = floppyDiskUnlockedflags2[6];
            #endregion

            for (int k = 0; k < wayfarerVars.Length; k++)
                wayfarerVars[k] = reader.ReadInt32();
            shadesoulVar = reader.ReadInt32();
            forestNymphVar = reader.ReadInt32();
            calaviaVar = reader.ReadInt32();
            nebVar = reader.ReadByte();
            demonSpiritVar = reader.ReadByte();
            slayerRep = reader.ReadInt32();
            spiritLadyVar = reader.ReadByte();
            ragnosVar = reader.ReadByte();
            ragnosKeyTimer = reader.ReadInt32();
            spiritZealotVar = reader.ReadByte();
            skivixVar = reader.ReadByte();
            eymenVar = reader.ReadByte();
            balvathGatekeeperVar = reader.ReadByte();
            balvathBouncerVar = reader.ReadByte();
            nozaVar = reader.ReadByte();
            templarSmithVar = reader.ReadByte();
            hollowfireSmithVar = reader.ReadByte();
        }
        #endregion
    }
}
