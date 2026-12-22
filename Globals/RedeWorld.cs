using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals.UI;
using Redemption.Items.Usable.Summons;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.NPCs.Bosses.KSIII.Friendly;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Furniture.Templar;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration;
using Redemption.WorldGeneration.Misc;
using Redemption.WorldGeneration.Soulless;
using Redemption.WorldGeneration.Space;
using SubworldLibrary;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using static Redemption.Globals.RedeNet;

namespace Redemption.Globals
{
    public class RedeWorld : ModSystem
    {
        public static bool blobbleSwarm;
        public static int blobbleSwarmTimer;
        public static int blobbleSwarmCooldown;
        public static int DayNightCount;
        public static bool SkeletonInvasion;
        public static bool spawnSkeletonInvasion;
        public static bool spawnKeeper;
        public static bool labSafe;
        public static int labSafeMessageTimer;
        public static bool[] omegaTransmitReady = new bool[4];
        public static bool apidroidKilled;
        public static bool deadRingerGiven;
        public static bool newbGone;
        public static bool slayerMessageGiven;
        public static bool keycardGiven;
        public static bool[] spawnCleared = new bool[5];
        public static bool wastelandMessage;
        public static bool chaliceTalkedGG;
        public static bool alignmentGiven;
        public static bool routeLockedGood;
        public static bool cosmicLocketCutscene;
        public static bool pocketOpusGiven;
        public static bool slayerFirstSpoken;
        public static bool slicedMountain;
        public static bool foolSCSpawnPoint;
        public static bool timeArtifactObtained;

        public static bool templarChefMovedIn;

        public static bool HikariteSkyActive;

        private static int alignment;

        /// <summary>
        /// <br> The alignment. </br>
        /// <br> Setting it syncs automatically, can be set on clients or server. You must make sure that only one of them calls it. </br>
        /// <br> You can do <c>Alignment += 0</c> just to display the <c>"+0"</c> pop-up text. </br>
        /// </summary>
        public static int Alignment
        {
            get => alignment;
            set => SetAlignment(value, sync: true);
        }

        public override void PostWorldLoad()
        {
            if (RedeQuest.nozaVar == 8)
            {
                RedeQuest.nozaVar = 6;
                RedeQuest.SyncData();
            }
        }

        #region Nuke Shenanigans
        public static int nukeTimer = 1800;
        public static bool nukeCountdownActive = false;
        public static Vector2 nukeGroundZero = Vector2.Zero;
        private static readonly int nukeFireballRadius = 287;
        #endregion

        #region Subworld Updates
        public override void PreUpdateWorld()
        {
            if (SubworldSystem.AnyActive<Redemption>() && !SubworldSystem.IsActive<PlaygroundSub>())
            {
                Wiring.UpdateMech();
                Liquid.skipCount++;
                TileEntity.UpdateStart();
                foreach (TileEntity te in TileEntity.ByID.Values)
                    te.Update();
                TileEntity.UpdateEnd();
                if (Liquid.skipCount > 1)
                {
                    Liquid.UpdateLiquid();
                    Liquid.skipCount = 0;
                }
                for (int num = 0; num < 20; num++)
                {
                    int i = Main.rand.Next(10, 1800 - 10);
                    int j = Main.rand.Next(10, 1800 - 10);
                    ModTile tile = TileLoader.GetTile(Main.tile[i, j].TileType);

                    tile?.RandomUpdate(i, j);
                }
            }
            if (SubworldSystem.IsActive<SpaceSub>())
            {
                Main.numClouds = 0;
                Main.windSpeedCurrent = 0;
                Main.windSpeedTarget = 0;
                Main.cloudAlpha = 0;
                Main.cloudBGAlpha = 0;
                Main.raining = false;
                Main.maxRaining = 0f;
                Main.slimeRain = false;
                if (!CreativePowerManager.Instance.GetPower<CreativePowers.FreezeTime>().Enabled)
                    Main.time += Main.dayRate + 3f + (CreativePowerManager.Instance.GetPower<CreativePowers.ModifyTimeRate>().TargetTimeRate - 1);
                if (Main.time >= (Main.dayTime ? 54000 : 32400))
                {
                    Main.dayTime = !Main.dayTime;
                    Main.time = 0;
                }
            }
            if (SoullessSub.IsAnySoullessSubActive())
            {
                Main.numClouds = 0;
                if (!Main.LocalPlayer.InModBiome<RuinedKingdomBiome>())
                {
                    Main.windSpeedCurrent = 0;
                    Main.windSpeedTarget = 0;
                }
                Main.cloudAlpha = 0;
                Main.cloudBGAlpha = 0;
                Main.raining = false;
                Main.maxRaining = 0f;
                Main.slimeRain = false;
                Main.dayTime = true;
                Main.time = 40000;
            }

        }
        #endregion

        bool startDayNightUpdated;
        public override void PostUpdateWorld()
        {
            if (SubworldSystem.AnyActive())
                return;

            if (Main.time is >= 1 and <= 2)
            {
                if (!startDayNightUpdated)
                {
                    startDayNightUpdated = true;
                    if (Eymen.PhaseTwoVisuals && !NPC.AnyNPCs(NPCType<Eymen>()) && !NPC.AnyNPCs(NPCType<Eymen_Spirit>()))
                        Eymen.PhaseTwoVisuals = false;
                    if (!RedeQuest.HikariteSkyValid)
                        HikariteSkyActive = false;

                    DayNightCount++;
                    if (RedeQuest.calaviaVar >= 3 && RedeQuest.calaviaVar < 20 && RedeQuest.shadesoulVar is 0 && RedeBossDowned.downedCalavia && !NPC.AnyNPCs(NPCType<Calavia_NPC>()))
                    {
                        Vector2 gathicPortalPos = new((RedeGen.gathicPortalPoint.X + 53) * 16, (RedeGen.gathicPortalPoint.Y + 22) * 16);
                        LabArea.SpawnNPCInWorld(gathicPortalPos, NPCType<Calavia_NPC>());
                    }

                    // New Templars arrive if any disappeared
                    #region Templars Reappearing
                    if (Main.dayTime && RedeGen.templarSpawn && !RedeQuest.BastionDefendEvent && !RedeQuest.TemplarsLeft && !RedeBossDowned.downedEymen)
                    {
                        bool showMessage = false;
                        int templarCount = NPC.CountNPCS(NPCType<AnglonTemplar_DHN>());
                        while (templarCount < 5)
                        {
                            showMessage = true;

                            Vector2 pos = new(((RedeGen.TemplarPoint.X + 27) * 16) + 9, (RedeGen.TemplarPoint.Y + 38) * 16);
                            NPC.NewNPC(new EntitySource_WorldEvent(), (int)pos.X, (int)pos.Y, NPCType<AnglonTemplar_DHN>());
                            templarCount++;
                        }
                        if (!NPC.AnyNPCs(NPCType<TemplarPriest>()))
                        {
                            Vector2 pos = new(((RedeGen.TemplarPoint.X + 27) * 16) + 9, (RedeGen.TemplarPoint.Y + 38) * 16);
                            NPC.NewNPC(new EntitySource_WorldEvent(), (int)pos.X, (int)pos.Y, NPCType<TemplarPriest>());
                        }
                        if (!NPC.AnyNPCs(NPCType<TemplarChef>()))
                        {
                            Vector2 cookingPotPos = Vector2.Zero;
                            bool potFound = false;
                            for (int x = RedeGen.TemplarPoint.X - 300; x < RedeGen.TemplarPoint.X + 300; x++)
                            {
                                for (int y = 50; y < Main.worldSurface; y++)
                                {
                                    Tile tile = Framing.GetTileSafely(x, y);
                                    if (!tile.HasTile || tile.TileType != TileID.CookingPots)
                                        continue;

                                    potFound = true;
                                    cookingPotPos = new Vector2(x, y);
                                    break;
                                }
                            }
                            if (potFound && cookingPotPos != Vector2.Zero)
                                LabArea.SpawnNPCInWorld(cookingPotPos.ToWorldCoordinates() + new Vector2(0, 20), NPCType<TemplarChef>());
                        }

                        if (showMessage)
                        {
                            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.NewTemplars");
                            if (Main.netMode == NetmodeID.Server)
                                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                            else if (Main.netMode == NetmodeID.SinglePlayer)
                                Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));
                        }
                    }
                    // Spawn Templar Smith at a Brick Forge if none present
                    bool smithExists = NPC.AnyNPCs(NPCType<TemplarSmith>());
                    if (Main.dayTime && RedeGen.templarSpawn && RedeQuest.templarSmithVar <= 10 && GetAlignment() >= 0 && !RedeBossDowned.downedEymen && !smithExists)
                    {
                        Vector2 brickForgePos = Vector2.Zero;
                        bool forgeFound = false;
                        for (int x = RedeGen.TemplarPoint.X - 300; x < RedeGen.TemplarPoint.X + 300; x++)
                        {
                            for (int y = 50; y < Main.worldSurface; y++)
                            {
                                Tile tile = Framing.GetTileSafely(x, y);
                                if (!tile.HasTile || tile.TileType != TileType<TemplarForgeTile>())
                                    continue;
                                bool blocked = false;
                                for (int j = 0; j < 3; j++)
                                {
                                    if (Framing.GetTileSafely(x - 1, y + j).HasTile || Framing.GetTileSafely(x - 2, y + j).HasTile || Framing.GetTileSafely(x - 3, y + j).HasTile)
                                    {
                                        blocked = true;
                                        break;
                                    }
                                }
                                if (blocked)
                                    continue;

                                forgeFound = true;
                                brickForgePos = new Vector2(x, y);
                                break;
                            }
                        }
                        if (forgeFound && brickForgePos != Vector2.Zero)
                            LabArea.SpawnNPCInWorld(brickForgePos.ToWorldCoordinates() + new Vector2(-32, 40), NPCType<TemplarSmith>());
                    }
                    #endregion
                }
            }
            else
                startDayNightUpdated = false;

            #region Skeleton Invasion
            if (DayNightCount >= 10 && !Main.hardMode && !Main.IsFastForwardingTime())
            {
                if (Main.dayTime && Main.time == 1 && !WorldGen.spawnEye && !spawnSkeletonInvasion)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        if (!RedeBossDowned.downedSkeletonInvasion || (DayNightCount > 12 && DayNightCount % 3 == 0 && Main.rand.NextBool(8)))
                        {
                            spawnSkeletonInvasion = true;

                            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Event.SkeletonParty1") + (RedeBossDowned.downedSkeletonInvasion ? Language.GetTextValue("Mods.Redemption.StatusMessage.Event.Again") : "");
                            if (Main.netMode == NetmodeID.Server)
                                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(175, 75, 255));
                            else if (Main.netMode == NetmodeID.SinglePlayer)
                                Main.NewText(Language.GetTextValue(status), new Color(175, 75, 255));
                        }
                    }
                }
                if (!Main.dayTime && spawnSkeletonInvasion && Main.time > 1)
                {
                    string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Event.SkeletonParty2");
                    if (WorldGen.spawnEye || Main.bloodMoon || WorldGen.spawnHardBoss > 0)
                        status = Language.GetTextValue("Mods.Redemption.StatusMessage.Event.SkeletonParty3");
                    else
                        SkeletonInvasion = true;

                    if (Main.netMode == NetmodeID.Server)
                        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(175, 75, 255));
                    else if (Main.netMode == NetmodeID.SinglePlayer)
                        Main.NewText(Language.GetTextValue(status), new Color(175, 75, 255));

                    spawnSkeletonInvasion = false;
                    SyncData();
                }
            }
            if (SkeletonInvasion && (Main.time >= 16200 || Main.dayTime))
            {
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Event.SkeletonParty4");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(175, 75, 255));
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), new Color(175, 75, 255));

                RedeBossDowned.downedSkeletonInvasion = true;
                SkeletonInvasion = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            #endregion

            #region Keeper Summoning
            if (!Main.dayTime && Terraria.NPC.downedBoss1 && !Main.hardMode && !Main.IsFastForwardingTime())
            {
                if (Main.time == 1 && !WorldGen.spawnEye && !spawnKeeper)
                {
                    if (!RedeBossDowned.downedKeeper)
                    {
                        bool check = false;
                        for (int n = 0; n < Main.maxPlayers; n++)
                        {
                            Terraria.Player player = Main.player[n];
                            if (!player.active || player.statLifeMax < 200 || player.statDefense <= 10)
                                continue;

                            check = true;
                            break;
                        }
                        if (check && Main.rand.NextBool(4))
                        {
                            spawnKeeper = true;

                            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Keeper1");
                            if (Main.netMode == NetmodeID.Server)
                                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 255, 130));
                            else if (Main.netMode == NetmodeID.SinglePlayer)
                                Main.NewText(Language.GetTextValue(status), new Color(50, 255, 130));
                        }
                    }
                }
                if (spawnKeeper && Main.time > 4860)
                {
                    for (int k = 0; k < Main.maxPlayers; k++)
                    {
                        Player player = Main.player[k];
                        if (!player.active || player.dead || player.position.Y >= Main.worldSurface * 16.0)
                            continue;

                        int type = NPCType<Keeper>();

                        if (!RedeBossDowned.downedKeeper && !NPC.AnyNPCs(type))
                        {
                            NPC.SpawnOnPlayer(player.whoAmI, type);
                        }
                        spawnKeeper = false;
                        break;
                    }
                }
            }
            #endregion

            #region Fool Leaving
            if (!newbGone && Main.dayTime && NPC.downedGolemBoss && !RedeBossDowned.GoldenGateway && NPC.AnyNPCs(NPCType<Newb>()))
            {
                newbGone = true;
                SyncData();

                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.FoolLeft");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));
            }
            if (newbGone && Main.dayTime && RedeBossDowned.GoldenGateway && !RedeBossDowned.downedNebuleus && !NPC.AnyNPCs(NPCType<Newb>()))
            {
                newbGone = false;
                SyncData();

                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.FoolReturn");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));

                Vector2 anglonPortalPos = new(((RedeGen.newbCavePoint.X + 35) * 16) - 8, ((RedeGen.newbCavePoint.Y + 6) * 16) - 4);
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, anglonPortalPos);
                for (int i = 0; i < 30; i++)
                {
                    int dust = Dust.NewDust(anglonPortalPos, 24, 48, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(Color.DarkOliveGreen.R, Color.DarkOliveGreen.G, Color.DarkOliveGreen.B) { A = 0 };
                    Main.dust[dust].color = dustColor;
                    Main.dust[dust].velocity *= 3f;
                }
                if (RedeGen.newbCavePoint.X != -1)
                    LabArea.SpawnNPCInWorld(anglonPortalPos, NPCType<Newb>());
            }
            #endregion

            #region King Slayer III assist Moonlord
            if (!NPC.downedMoonlord && NPC.MoonLordCountdown > 0 && NPC.MoonLordCountdown == NPC.MaxMoonLordCountdown / 2 && RedeQuest.slayerRep >= 2 && !NPC.AnyNPCs(NPCType<KS3_Friendly>()) && !NPC.AnyNPCs(NPCType<KS3>()))
            {
                for (int k = 0; k < Main.maxPlayers; k++)
                {
                    Player player = Main.player[k];
                    if (!player.active || player.position.Y >= Main.worldSurface * 16.0)
                        continue;

                    int type = NPCType<KS3_Friendly>();

                    if (!NPC.AnyNPCs(type))
                    {
                        Vector2 newPos = new(Main.rand.Next(-400, -250), Main.rand.Next(-200, 50));
                        LabArea.SpawnNPCInWorld(player.Center + newPos, NPCType<KS3_Friendly>());
                        break;
                    }
                }

            }
            #endregion

            #region Hikarite Gem Spawn
            if (RedeBossDowned.GoldenGateway && HikariteSkyActive && Main.time % 1200 == 0 && Main.rand.NextBool(10) && RedeQuest.HikariteSkyValid && !NPC.AnyNPCs(NPCType<HikariteGem>()))
            {
                List<Point16> spawns = [];
                List<Point16> spawnsBackup = [];
                List<Point16> spawnsBackup2 = [];

                for (int x = 150; x < Main.maxTilesX - 150; ++x)
                {
                    int placeY = (int)Main.worldSurface - 200;

                    if (x > RedeGen.TemplarPoint.X - 300 && x < RedeGen.TemplarPoint.X + 300)
                        continue;

                    while (!WorldGen.SolidTile(x, placeY) && placeY <= Main.worldSurface)
                        placeY++;

                    if (placeY > Main.worldSurface)
                        continue;
                    Tile tile = Framing.GetTileSafely(x, placeY);
                    bool onTile = TileID.Sets.Hallow[tile.TileType];
                    if (!onTile)
                        continue;

                    if (tile.HasTile && !Framing.GetTileSafely(x, placeY - 1).HasTile && Framing.GetTileSafely(x, placeY - 1).LiquidAmount <= 0)
                    {
                        if (RedeGen.CheckFlat(x, placeY, 10, 3))
                            spawns.Add(new Point16(x, placeY));
                        else
                            spawnsBackup.Add(new Point16(x, placeY));
                    }
                }

                if (spawns.Count == 0)
                {
                    for (int x = 150; x < Main.maxTilesX - 150; ++x)
                    {
                        int placeY = (int)Main.worldSurface - 200;

                        if (x > RedeGen.TemplarPoint.X - 300 && x < RedeGen.TemplarPoint.X + 300)
                            continue;

                        while (!WorldGen.SolidTile(x, placeY) && placeY <= Main.worldSurface)
                            placeY++;

                        if (placeY > Main.worldSurface)
                            continue;
                        Tile tile = Framing.GetTileSafely(x, placeY);
                        bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || TileID.Sets.Conversion.Sand[tile.TileType] || TileID.Sets.Conversion.Snow[tile.TileType] || TileID.Sets.Conversion.Ice[tile.TileType] || TileID.Sets.Conversion.JungleGrass[tile.TileType] || TileID.Sets.Conversion.MushroomGrass[tile.TileType];
                        if (!onTile)
                            continue;

                        if (tile.HasTile && !Framing.GetTileSafely(x, placeY - 1).HasTile)
                        {
                            if (RedeGen.CheckFlat(x, placeY, 10, 3))
                                spawns.Add(new Point16(x, placeY));
                            else
                                spawnsBackup2.Add(new Point16(x, placeY));
                        }
                    }
                }

                Point16 spawnPos;
                if (spawns.Count > 0)
                    spawnPos = WorldGen.genRand.Next([.. spawns]);
                else
                {
                    if (spawnsBackup.Count > 0)
                        spawnPos = WorldGen.genRand.Next([.. spawnsBackup]);
                    else
                        spawnPos = WorldGen.genRand.Next([.. spawnsBackup2]);
                }

                NPC.NewNPC(new EntitySource_WorldEvent(), spawnPos.X * 16, 20 * 16, NPCType<HikariteGem>(), 0, spawnPos.Y * 16, -2);
                WorldGen.PlaceObject(spawnPos.X, spawnPos.Y - 1, TileType<HikariteGemSpawnerTile>());
            }
            #endregion

            #region Heaven's Core Falling
            float chance = 10 * (Main.maxTilesX / 4200f) * .1f / 8000f;
            if (Main.dayTime && RedeQuest.TemplarsLeft && GetAlignment() >= 0 && RedeHelper.Chance(chance))
            {
                bool check = false;
                for (int n = 0; n < Main.maxPlayers; n++)
                {
                    Player player = Main.player[n];
                    if (!player.active || !player.ZoneHallow)
                        continue;

                    check = true;
                    break;
                }
                if (check)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        List<Point16> spawns = [];
                        for (int x = 150; x < Main.maxTilesX - 150; ++x)
                        {
                            int placeY = (int)Main.worldSurface - 200;

                            while (!WorldGen.SolidTile(x, placeY) && placeY <= Main.worldSurface)
                                placeY++;

                            if (placeY > Main.worldSurface)
                                continue;
                            Tile tile = Framing.GetTileSafely(x, placeY);
                            bool onTile = TileID.Sets.Hallow[tile.TileType];
                            if (!onTile)
                                continue;

                            spawns.Add(new Point16(x, placeY));
                        }
                        Point16 spawnPos;
                        if (spawns.Count > 0)
                        {
                            spawnPos = WorldGen.genRand.Next([.. spawns]);
                            Projectile.NewProjectile(new EntitySource_WorldEvent(), new Vector2(spawnPos.X * 16, 10 * 16), new Vector2(Main.rand.NextFloat(-3, 3), 10), ProjectileType<HeavensCore_Proj>(), 1000, 5, Main.myPlayer);
                        }
                    }
                }
            }
            #endregion

            if (!wastelandMessage && RedeBossDowned.nukeDropped && NPC.downedMechBossAny)
            {
                wastelandMessage = true;
                SyncData();

                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.WastelandGrow");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 255, 130));
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), new Color(50, 255, 130));
            }

            if (NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3 && !labSafe)
            {
                if (labSafeMessageTimer++ >= 300)
                {
                    string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.LabOpen");
                    if (Main.netMode == NetmodeID.Server)
                        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.Cyan);
                    else if (Main.netMode == NetmodeID.SinglePlayer)
                        Main.NewText(Language.GetTextValue(status), Color.Cyan);

                    SoundStyle s = CustomSounds.LabSafeS with { Volume = 0.6f };
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(s);

                    labSafe = true;
                    SyncData();
                }
            }
            if (NPC.downedPlantBoss && !omegaTransmitReady[0])
            {
                omegaTransmitReady[0] = true;
                OmegaTransmitterMessage();
            }
            if (NPC.downedGolemBoss && !omegaTransmitReady[1])
            {
                omegaTransmitReady[1] = true;
                OmegaTransmitterMessage();
            }
            if (NPC.downedMoonlord && keycardGiven && !omegaTransmitReady[2])
            {
                omegaTransmitReady[2] = true;
                OmegaTransmitterMessage();
            }
            if (RedeBossDowned.downedNebuleus && !Main.dayTime && Main.time < 2000 && !omegaTransmitReady[3])
            {
                omegaTransmitReady[3] = true;
                OmegaTransmitterMessage();
            }
            if (blobbleSwarm)
            {
                blobbleSwarmTimer++;
                if (blobbleSwarmTimer > 180)
                {
                    blobbleSwarm = false;
                    blobbleSwarmTimer = 0;
                    blobbleSwarmCooldown = 86400;
                }
            }
            if (blobbleSwarmCooldown > 0)
                blobbleSwarmCooldown--;

            UpdateNukeCountdown();

            if (ConversionHandler.GenningWasteland)
            {
                int radiusLeft = (int)(ConversionHandler.WastelandCenter.X / 16f - ConversionHandler.Radius);
                int radiusRight = (int)(ConversionHandler.WastelandCenter.X / 16f + ConversionHandler.Radius);
                int radiusDown = (int)(ConversionHandler.WastelandCenter.Y / 16f + ConversionHandler.Radius);
                if (radiusLeft < 15) { radiusLeft = 15; }
                if (radiusRight > Main.maxTilesX - 15) { radiusRight = Main.maxTilesX - 15; }
                if (radiusDown > Main.maxTilesY - 15) { radiusDown = Main.maxTilesY - 15; }
                for (int i = 0; i < 6; i++)
                    ConversionHandler.GenWasteland(radiusLeft, radiusRight, radiusDown, ConversionHandler.WastelandCenter, ConversionHandler.Radius);
            }
        }

        public static void OmegaTransmitterMessage()
        {
            LocalizedText status = Language.GetText("Mods.Redemption.StatusMessage.Progression.OmegaCall");
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(status.ToNetworkText(), Color.IndianRed);
            else if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(status.Value, Color.IndianRed);
        }

        #region Warhead Countdown
        public static void UpdateNukeCountdown()
        {
            if (!nukeCountdownActive)
            {
                nukeTimer = 1800;
                return;
            }
            else if (nukeGroundZero == Vector2.Zero)
            {
                nukeCountdownActive = false;
                return;
            }
            else
            {
                --nukeTimer;
                if (nukeTimer <= -60)
                {
                    SoundEngine.PlaySound(CustomSounds.NukeExplosionFar);
                    Main.LocalPlayer.RedemptionScreen().Rumble(60 * 8, 5);
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 100;

                    RedeHelper.ProjectileExplosion(new EntitySource_TileBreak((int)nukeGroundZero.X, (int)nukeGroundZero.Y), nukeGroundZero, 0, 90, ProjectileType<NukeShockwave>(), 1, 80, nukeGroundZero.X, nukeGroundZero.Y);
                    HandleNukeExplosion();
                    WorldGen.KillTile((int)(nukeGroundZero.X / 16), (int)(nukeGroundZero.Y / 16), false, false, true);
                    ConversionHandler.ConvertWasteland(nukeGroundZero, nukeFireballRadius);

                    nukeCountdownActive = false;
                    nukeGroundZero = Vector2.Zero;
                    RedeBossDowned.nukeDropped = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }
            }
        }

        public static void HandleNukeExplosion()
        {
            for (int i = 0; i < Main.maxPlayers; ++i)
            {
                Terraria.Player player = Main.player[i];
                if (!player.active || player.dead)
                    continue;

                if (player.Distance(nukeGroundZero) < nukeFireballRadius * 16)
                {
                    NetworkText nukeDeathReason;

                    WeightedRandom<NetworkText> nukeDeaths = new(Main.rand);
                    nukeDeaths.Add(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Nuclear1", player.name), 5);
                    nukeDeaths.Add(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Nuclear2", player.name, Main.worldName), 5);
                    nukeDeaths.Add(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Nuclear3", player.name), 5);
                    nukeDeaths.Add(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Nuclear4", player.name), 5);
                    nukeDeaths.Add(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Nuclear5", player.name), 5);
                    nukeDeaths.Add(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Nuclear6", player.name), 1);

                    nukeDeathReason = nukeDeaths;

                    player.KillMe(PlayerDeathReason.ByCustomReason(nukeDeathReason), 999999, 1);
                }
                if (player.Distance(nukeGroundZero) < nukeFireballRadius * 2 * 16 && Collision.CanHit(player.position, player.width, player.height, nukeGroundZero, 1, 1))
                    player.AddBuff(BuffID.Blackout, 900, quiet: false);

            }
            for (int i = 0; i < Main.maxNPCs; ++i)
            {
                Terraria.NPC npc = Main.npc[i];
                if (!npc.active || npc.dontTakeDamage || npc.immortal)
                    continue;

                if (npc.Distance(nukeGroundZero) < nukeFireballRadius * 16 && Main.netMode != NetmodeID.MultiplayerClient)
                    npc.StrikeInstantKill();
            }
        }
        #endregion

        public override void OnWorldLoad()
        {
            if (Terraria.NPC.downedPlantBoss)
                omegaTransmitReady[0] = true;
            else
                omegaTransmitReady[0] = false;
            if (Terraria.NPC.downedGolemBoss)
                omegaTransmitReady[1] = true;
            else
                omegaTransmitReady[1] = false;
            if (Terraria.NPC.downedMoonlord)
                omegaTransmitReady[2] = true;
            else
                omegaTransmitReady[2] = false;
        }
        public override void OnWorldUnload()
        {
            omegaTransmitReady[0] = false;
            omegaTransmitReady[1] = false;
            omegaTransmitReady[2] = false;
        }
        public override void ClearWorld()
        {
            Redemption.TrailManager?.ClearAllTrails();
            if (!Main.dedServ)
                AdditiveCallManager.Unload();
            if (!Main.dedServ && UISystem.IsActive<ChatUI>())
                ChatUI.Clear();

            alignment = 0;
            DayNightCount = 0;
            SkeletonInvasion = false;
            spawnKeeper = false;
            spawnSkeletonInvasion = false;
            labSafe = false;
            apidroidKilled = false;
            deadRingerGiven = false;
            newbGone = false;
            slayerMessageGiven = false;
            keycardGiven = false;
            alignmentGiven = false;
            routeLockedGood = false;
            chaliceTalkedGG = false;
            cosmicLocketCutscene = false;
            pocketOpusGiven = false;
            slayerFirstSpoken = false;
            for (int i = 0; i < spawnCleared.Length; i++)
                spawnCleared[i] = false;
            wastelandMessage = false;
            nukeCountdownActive = false;
            nukeGroundZero = Vector2.Zero;
            nukeTimer = 1800;
            HikariteSkyActive = false;
            templarChefMovedIn = false;
            slicedMountain = false;
            timeArtifactObtained = false;
            omegaTransmitReady[3] = false;
            foolSCSpawnPoint = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            var lists = new List<string>();

            if (SkeletonInvasion)
                lists.Add("SkeletonInvasion");
            if (labSafe)
                lists.Add("labSafe");
            if (apidroidKilled)
                lists.Add("apidroidKilled");
            if (deadRingerGiven)
                lists.Add("deadRingerGiven");
            if (newbGone)
                lists.Add("newbGone");
            if (slayerMessageGiven)
                lists.Add("slayerMessageGiven");
            if (keycardGiven)
                lists.Add("keycardGiven");
            if (alignmentGiven)
                lists.Add("alignmentGiven");
            if (chaliceTalkedGG)
                lists.Add("chaliceTalkedGG");
            if (wastelandMessage)
                lists.Add("wastelandMessage");
            if (cosmicLocketCutscene)
                lists.Add("cLocketCutscene");
            if (HikariteSkyActive)
                lists.Add("HikariteSkyActive");
            if (templarChefMovedIn)
                lists.Add("templarChefMovedIn");
            if (pocketOpusGiven)
                lists.Add("pocketOpusGiven");
            if (routeLockedGood)
                lists.Add("routeLockedGood");
            if (omegaTransmitReady[3])
                lists.Add("omegaTransmit3");
            if (slayerFirstSpoken)
                lists.Add("slayerFirstSpoken");
            if (slicedMountain)
	            lists.Add("slicedMountain");
            if (foolSCSpawnPoint)
                lists.Add("foolSCSpawnPoint");
            if (timeArtifactObtained)
                lists.Add("timeArtifactObtained");

            tag["lists"] = lists;
            tag["alignment"] = alignment;
            tag["DayNightCount"] = DayNightCount;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            var lists = tag.GetList<string>("lists");

            SkeletonInvasion = lists.Contains("SkeletonInvasion");
            alignment = tag.GetInt("alignment");
            DayNightCount = tag.GetInt("DayNightCount");
            labSafe = lists.Contains("labSafe");
            apidroidKilled = lists.Contains("apidroidKilled");
            deadRingerGiven = lists.Contains("deadRingerGiven");
            newbGone = lists.Contains("newbGone");
            slayerMessageGiven = lists.Contains("slayerMessageGiven");
            keycardGiven = lists.Contains("keycardGiven");
            alignmentGiven = lists.Contains("alignmentGiven");
            chaliceTalkedGG = lists.Contains("chaliceTalkedGG");
            wastelandMessage = lists.Contains("wastelandMessage");
            cosmicLocketCutscene = lists.Contains("cLocketCutscene");
            HikariteSkyActive = lists.Contains("HikariteSkyActive");
            templarChefMovedIn = lists.Contains("templarChefMovedIn");
            pocketOpusGiven = lists.Contains("pocketOpusGiven");
            routeLockedGood = lists.Contains("routeLockedGood");
            omegaTransmitReady[3] = lists.Contains("omegaTransmit3");
            slayerFirstSpoken = lists.Contains("slayerFirstSpoken");
            slicedMountain = lists.Contains("slicedMountain");
            foolSCSpawnPoint = lists.Contains("foolSCSpawnPoint");
            timeArtifactObtained = lists.Contains("timeArtifactObtained");
        }

        #region Netcode
        /// <summary>
        /// Syncs RedeWorld data. Can be called on clients or server, you must make sure only one of them calls it.
        /// </summary>
        public static void SyncData()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Redemption.Instance.GetPacket();
                packet.Write((byte)ModMessageType.SyncRedeWorldFromClient);
                GetInstance<RedeWorld>().NetSend(packet);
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

            GetInstance<RedeWorld>().NetReceive(reader);
            NetMessage.SendData(MessageID.WorldData, ignoreClient: sender);
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = SkeletonInvasion;
            flags[1] = labSafe;
            flags[2] = apidroidKilled;
            flags[3] = deadRingerGiven;
            flags[4] = newbGone;
            flags[5] = slayerMessageGiven;
            flags[6] = keycardGiven;
            flags[7] = alignmentGiven;
            writer.Write(flags);
            var flags2 = new BitsByte();
            flags2[0] = wastelandMessage;
            flags2[1] = chaliceTalkedGG;
            flags2[2] = nukeCountdownActive;
            flags2[3] = cosmicLocketCutscene;
            flags2[4] = HikariteSkyActive;
            flags2[5] = templarChefMovedIn;
            flags2[6] = pocketOpusGiven;
            flags2[7] = routeLockedGood;
            writer.Write(flags2);
            var flags3 = new BitsByte();
            flags3[0] = omegaTransmitReady[3];
            flags3[1] = slayerFirstSpoken;
            flags3[2] = slicedMountain;
            flags3[3] = foolSCSpawnPoint;
            flags3[4] = timeArtifactObtained;
            writer.Write(flags3);

            writer.Write(DayNightCount);

            writer.Write(nukeTimer);
            writer.WriteVector2(nukeGroundZero);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            SkeletonInvasion = flags[0];
            labSafe = flags[1];
            apidroidKilled = flags[2];
            deadRingerGiven = flags[3];
            newbGone = flags[4];
            slayerMessageGiven = flags[5];
            keycardGiven = flags[6];
            alignmentGiven = flags[7];
            BitsByte flags2 = reader.ReadByte();
            wastelandMessage = flags2[0];
            chaliceTalkedGG = flags2[1];
            nukeCountdownActive = flags2[2];
            cosmicLocketCutscene = flags2[3];
            HikariteSkyActive = flags2[4];
            templarChefMovedIn = flags2[5];
            pocketOpusGiven = flags2[6];
            routeLockedGood = flags2[7];
            BitsByte flags3 = reader.ReadByte();
            omegaTransmitReady[3] = flags3[0];
            slayerFirstSpoken = flags3[1];
            slicedMountain = flags3[2];
            foolSCSpawnPoint = flags3[3];
            timeArtifactObtained = flags3[4];

            DayNightCount = reader.ReadInt32();

            nukeTimer = reader.ReadInt32();
            nukeGroundZero = reader.ReadVector2();
        }
        #endregion

        #region Alignment logic
        public static int GetAlignment(bool lockedAlignment = true)
        {
            if (!lockedAlignment || !RedeBossDowned.GoldenGateway)
                return alignment;

            int a = alignment;
            if (routeLockedGood)
                a = (int)MathHelper.Max(a, 0);
            else
                a = (int)MathHelper.Min(a, -1);
            return a;
        }

        /// <summary>
        /// <br> Sets the world alignment to a new value and syncs it, also displaying the specified popup text color. Normally you want to offset the current value. </br>
        /// <br> You can offset the property instead, for simplicity: (<c><see cref="Alignment"/> += 2</c>), where the floating text color defaults to <see cref="Color.Gold"/>.</br>
        /// <br> Can be called on clients or servers, you must make sure that only one of them calls it.</br>
        /// </summary>
        /// <param name="newValue"> The new alignment value. </param>
        /// <param name="floatingTextColor"> The floating text color, defaults to <see cref="Color.Gold"/>. Use <see cref="Color.Transparent"/> if you want to hide it. </param>
        /// <param name="sync"> Whether to sync this change, leave true except in <c>HandlePacket</c> </param>
        /// <param name="ignoreClient"> Don't send the alignment sync to a particular client, leave -1 except in <c>HandlePacket</c> </param>
        public static void SetAlignment(int newValue, Color? floatingTextColor = null, bool sync = true, int ignoreClient = -1)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                alignment = newValue;

                if (sync)
                    SyncAlignment(newValue, floatingTextColor, ignoreClient: ignoreClient);
            }
            else
            {
                int valueChange = newValue - alignment;
                alignment = newValue;

                string text = valueChange >= 0 ? $"+{valueChange}" : valueChange.ToString();
                Color color = floatingTextColor ?? Color.Gold;

                if (valueChange == 0)
                {
                    text = "+0";
                    color = floatingTextColor ?? Color.Gray;
                }

                RedeHelper.FloatingTextAllPlayers(text, color, dramatic: true);

                if (Main.netMode == NetmodeID.MultiplayerClient && sync)
                    SyncAlignment(newValue, floatingTextColor);
            }
        }

        // Sends alignment packet
        private static void SyncAlignment(int newValue, Color? floatingTextColor = null, int toClient = -1, int ignoreClient = -1)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                return;

            ModPacket packet = Redemption.Instance.GetPacket();
            packet.Write((byte)ModMessageType.SyncAlignment);

            packet.Write(newValue);

            packet.Write(floatingTextColor.HasValue);
            if (floatingTextColor.HasValue) packet.Write(floatingTextColor.Value.PackedValue);

            packet.Send(toClient, ignoreClient);
        }

        // Receive alignment packet, forwarded in SetAlignment
        public static void ReceiveSyncAlignment(BinaryReader reader, int sender)
        {
            int newValue = reader.ReadInt32();

            Color? floatingTextColor = null;
            if (reader.ReadBoolean()) floatingTextColor = new() { PackedValue = reader.ReadUInt32() };

            bool sync = Main.netMode == NetmodeID.Server;
            SetAlignment(newValue, floatingTextColor, sync, ignoreClient: sender);
        }

        // Send the alignment to the freshly joined client.
        // Here, we are NOT hijacking any packet, just sending an extra packet whenever FinishedConnectingToServer is sent
        public override bool HijackSendData(int whoAmI, int msgType, int remoteClient, int ignoreClient, NetworkText text, int number, float number2, float number3, float number4, int number5, int number6, int number7)
        {
            if (Main.netMode == NetmodeID.Server && msgType == MessageID.FinishedConnectingToServer && remoteClient >= 0 && remoteClient < 255)
            {
                SyncAlignment(alignment, Color.Transparent, toClient: remoteClient);
            }

            return false; // If this returns true bad things will happen.
        }

        #endregion
    }
}