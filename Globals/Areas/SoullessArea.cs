using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.Critters;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.PostML;
using Redemption.NPCs.Soulless;
using Redemption.NPCs.Soulless.Leviathan;
using Redemption.NPCs.Soulless.VV;
using Redemption.Tiles.Tiles;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Redemption.Globals.RedeNet;
using static Terraria.NPC.NPCNameFakeLanguageCategoryPassthrough;

namespace Redemption.Globals
{
    public class SoullessArea : ModSystem
    {
        /// <summary>
        /// [0] - Prison Key Obtained
        /// <br/> [1, 3, 4, 5] - Crumble Tiles
        /// <br/> [2] - Lift Fall
        /// <br/> [6] - Gust Puzzle Complete
        /// <br/> [7] - Lost Light Portal
        /// <br/> [8] - Opening last portcullis of Aqueducts
        /// </summary>
        public static bool[] soullessBools = new bool[9];

        // For changing music in Shadow Forest to pre-chase track
        public static bool forestDeerSeen;

        /// <summary>
        /// [0] - Twinface Soulless
        /// <br/> [1] - Stalker Events
        /// <br/> [2] - Stalker Silence & Chase
        /// <br/> [3] - Spectral Tree Stage
        /// <br/> [4] - Shadow Forest Lanterns Lit
        /// </summary>
        public static int[] soullessInts = new int[5];

        public static bool[] angelUnlock = new bool[7];
        public static bool[] figurineReadyToCollect = new bool[3];

        public static bool VVPuppetinaReunited;

        public static int keyEventTimer;
        public static int updateCounter;
        public static int spectralOilCount;

        public readonly static Point Offset = new(40, 140);
        public readonly static Rectangle stalkerZone = new((200 + Offset.X) * 16, (950 + Offset.Y) * 16, 423 * 16, 187 * 16);
        public readonly static Rectangle stalkerZone2 = new((315 + Offset.X) * 16, (1141 + Offset.Y) * 16, 331 * 16, 146 * 16);
        public readonly static Rectangle candleZoneAqua = new((644 + Offset.X) * 16, (1392 + Offset.Y) * 16, 320 * 16, 332 * 16);
        public readonly static Rectangle aquaZone = new(Offset.X * 16, (1462 + Offset.Y) * 16, 1040 * 16, 338 * 16);
        public readonly static Rectangle notAquaZone = new((485 + Offset.X) * 16, (1462 + Offset.Y) * 16, 158 * 16, 54 * 16);
        public readonly static Rectangle candleZoneTemple = new((1334 + Offset.X) * 16, (1259 + Offset.Y) * 16, 234 * 16, 75 * 16);
        public readonly static Rectangle ShadowForestArea = new((708 + Offset.X) * 16, (755 + Offset.Y) * 16, 626 * 16, 163 * 16);
        public readonly static Rectangle ShadowForestArea2 = new((805 + Offset.X) * 16, (876 + Offset.Y) * 16, 486 * 16, 110 * 16);
        public readonly static Rectangle WardenArena = new((Offset.X + 1448) * 16, (Offset.Y + 1050) * 16, 194 * 16, 151 * 16);
        public readonly static Rectangle angelTempleArea = new((1480 + Offset.X) * 16, (1363 + Offset.Y) * 16, 162 * 16, 129 * 16);
        public readonly static Rectangle octaviaArea = new((1703 + Offset.X) * 16, (1163 + Offset.Y) * 16, 58 * 16, 26 * 16);
        public readonly static Rectangle hallwayLightArea = new((995 + Offset.X) * 16, (1058 + Offset.Y) * 16, 267 * 16, 22 * 16);
        public readonly static Rectangle leviathanIntroZone = new((Offset.X + 538) * 16, (Offset.Y + 1633) * 16, 80 * 16, 19 * 16);
        public readonly static Rectangle theatreRoom = new((Offset.X + 1470) * 16, (Offset.Y + 1435) * 16, 100 * 16, 52 * 16);

        public readonly static Rectangle aquaWaterReflectZone1 = new((598 + Offset.X) * 16, (1362 + Offset.Y) * 16, 380 * 16, 188 * 16);

        public readonly static Rectangle[] tunnelTransitionAreas = new Rectangle[2] { new((850 + Offset.X) * 16, (978 + Offset.Y) * 16, 16 * 16, 76 * 16), new((1030 + Offset.X) * 16, (1200 + Offset.Y) * 16, 30 * 16, 70 * 16) };

        public readonly static Rectangle[] SilenceAreas = new Rectangle[2] { new((924 + Offset.X) * 16, (1016 + Offset.Y) * 16, 514 * 16, 107 * 16), new((944 + Offset.X) * 16, (605 + Offset.Y) * 16, 178 * 16, 153 * 16) };

        public static bool PlayerInForest(Player player) => player.Hitbox.Intersects(ShadowForestArea) || player.Hitbox.Intersects(ShadowForestArea2);
        public static bool PlayerInCandleZone(Player player) => player.Hitbox.Intersects(candleZoneAqua) || player.Hitbox.Intersects(candleZoneTemple) || PlayerInForest(player);
        public static bool InSilenceArea(Rectangle rect) => rect.Intersects(SilenceAreas[0]) || rect.Intersects(SilenceAreas[1]);
        public static bool InAquaductArea(Player player) => (player.Hitbox.Intersects(candleZoneAqua) || player.Hitbox.Intersects(aquaZone)) && !player.Hitbox.Intersects(notAquaZone);

        private static void CrumbleArea(Rectangle rect, int xLeft, int xRight, int yTop, int yBottom, int boolID, int[] tiles)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.EarthBoom with { Volume = .5f }, rect.Center.ToVector2());

            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 8 - (Main.LocalPlayer.Distance(rect.Center.ToVector2()) / 64);
            for (int x = xLeft + Offset.X; x < xRight + Offset.X; x++)
            {
                for (int y = yTop + Offset.Y; y < yBottom + Offset.Y; y++)
                {
                    if (tiles.Contains(Framing.GetTileSafely(x, y).TileType))
                        WorldGen.KillTile(x, y, false, false, true);
                }
            }
            if (boolID != -1 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                soullessBools[boolID] = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
        public static void Update()
        {
            bool active = Main.LocalPlayer.InModBiome<SoullessBiome>();
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                foreach (Terraria.Player player in Main.ActivePlayers)
                {
                    if (player.InModBiome<SoullessBiome>())
                        active = true;
                }
            }
            if (!active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            foreach (Terraria.Player player in Main.ActivePlayers)
            {
                if (player.dead)
                    continue;

                // Crumbles ground under room to the left of starting area
                Rectangle b1 = new((275 + Offset.X) * 16, (832 + Offset.Y) * 16, 5 * 16, 10 * 16);
                if (!soullessBools[1] && player.Hitbox.Intersects(b1))
                {
                    CrumbleArea(b1, 275, 280, 836, 841, 1, new int[] { TileType<ShadestoneTile>() });
                    break;
                }
                // Crumbles ground into the Stalker's containment room
                Rectangle b2 = new((347 + Offset.X) * 16, (988 + Offset.Y) * 16, 7 * 16, 7 * 16);
                if (!soullessBools[3] && player.Hitbox.Intersects(b2))
                {
                    CrumbleArea(b2, 347, 354, 991, 999, 3, new int[] { TileType<ShadestoneTile>() });
                    break;
                }
                // If in Stalker Containment room
                Rectangle b3 = new((300 + Offset.X) * 16, (993 + Offset.Y) * 16, 40 * 16, 26 * 16);
                if (soullessInts[1] < 4 && player.Hitbox.Intersects(b3))
                {
                    // Applies stalker debuff for 3 seconds when in the Stalker containment room
                    if (soullessInts[1] == 0)
                    {
                        player.AddBuff(BuffType<StalkerDebuff>(), 180);
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            soullessInts[1] = 1;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }
                    }
                    // After collecting the Reinforced Prison Key and going back to room, gives Stalker debuff until soullessInts[1] is no longer 4
                    else if (soullessInts[1] == 3)
                    {
                        SoundStyle s = CustomSounds.SpookyNoise with { Pitch = -.2f };
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(s);

                        player.AddBuff(BuffType<StalkerDebuff>(), 1200);
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            soullessInts[1] = 4;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }
                    }
                    break;
                }
                // Stalker sequence
                if (soullessInts[1] is 4)
                {
                    // If player is trying to fly up the broken lift, force them back down, but only happens if they're below it already, so players still at the starting location and haven't reached the Stalker Zone aren't affected by the force
                    if (player.RedemptionSubworld().SoullessEvents[0] > 0 && player.position.Y < (970 + Offset.Y) * 16)
                    {
                        player.velocity.Y = MathHelper.Max(player.velocity.Y, 0);
                        player.velocity.Y += 2;
                    }
                    if (player.Hitbox.Intersects(stalkerZone))
                        player.AddBuff(BuffType<StalkerDebuff>(), 30);

                    // If player at the end of the tunnels of the chase sequence, break ground beneath them and break shadestone blocking the route right of the Shadestone Monolith, and spawn 2 Lost Lights to help guide to the monolith
                    Rectangle b4 = new((400 + Offset.X) * 16, (1093 + Offset.Y) * 16, 4 * 16, 4 * 16);
                    if (!soullessBools[4] && player.Hitbox.Intersects(b4))
                    {
                        CrumbleArea(b4, 400, 404, 1097, 1104, -1, new int[] { TileType<ShadestoneTile>() });
                        CrumbleArea(b4, 385, 395, 1052, 1055, 4, new int[] { TileType<ShadestoneTile>() });

                        RedeHelper.SpawnNPC(new EntitySource_WorldGen(), (396 + Offset.X) * 16, (1136 + Offset.Y) * 16, NPCType<LostLight>(), 1);
                        RedeHelper.SpawnNPC(new EntitySource_WorldGen(), (309 + Offset.X) * 16, (1084 + Offset.Y) * 16, NPCType<LostLight>(), 2);
                        break;
                    }
                }
                // Second Stalker sequence
                if (soullessInts[1] is 6)
                {
                    if (player.Hitbox.Intersects(stalkerZone2))
                        player.AddBuff(BuffType<StalkerDebuff>(), 30);
                }
                // Stalker defeat event, only applies to players already in the 2nd Stalker Zone
                else if (soullessInts[1] is 7 && player.RedemptionSubworld().SoullessEvents[0] is 2)
                {
                    RedeSystem.Silence = true;
                    // So players can't walk into the Stalker or fall down immediately during the cutscene where the Lost Light breaks the bridge
                    if (player.position.X < (561 + Offset.X) * 16 && player.position.X > (544 + Offset.X) * 16)
                    {
                        if (player.position.X < (552 + Offset.X) * 16)
                        {
                            player.velocity.X = MathHelper.Min(player.velocity.X, 0);
                            player.velocity.X -= 2;
                        }
                        else
                        {
                            player.velocity.X = MathHelper.Max(player.velocity.X, 0);
                            player.velocity.X += 2;
                        }
                    }
                }
                // Crumbles ground at the Aqueduct area between the 1st and 2nd water puzzles
                Rectangle b5 = new((770 + Offset.X) * 16, (1563 + Offset.Y) * 16, 14 * 16, 16 * 16);
                if (!soullessBools[5] && player.Hitbox.Intersects(b5))
                {
                    CrumbleArea(b5, 770, 783, 1563, 1579, 5, new int[] { TileType<ShadestoneTile>() });
                    break;
                }
                // Spawns Lost Lights while in the Hallway past the Ancient Mural, so that they can turn into the white gateway
                if (!soullessBools[7] && Main.rand.NextBool(10 + (NPC.CountNPCS(NPCType<LostLight>()) * 30)) && player.Hitbox.Intersects(hallwayLightArea) && NPC.CountNPCS(NPCType<LostLight>()) <= 8)
                {
                    int A = Main.rand.Next(-200, 200) * 6;
                    NPC.NewNPC(new EntitySource_SpawnNPC(), (int)player.Center.X + A, (int)player.Center.Y + A, NPCType<LostLight>(), 0, 11);
                }

                // Tunnel from Shadow Forest end to before Temple
                if (player.Hitbox.Intersects(tunnelTransitionAreas[0]))
                    player.GetModPlayer<PlayerTransition>().ActivatePosTransition(new Vector2((1045 + Offset.X) * 16, (1276 + Offset.Y) * 16), 30, true);
                else if (player.Hitbox.Intersects(tunnelTransitionAreas[1]))
                    player.GetModPlayer<PlayerTransition>().ActivatePosTransition(new Vector2((858 + Offset.X) * 16, (968 + Offset.Y) * 16), 30, true);
            }
            // Unlocks Angel destination of temple while in the zone near the statue
            if (!angelUnlock[5] && Main.LocalPlayer.Hitbox.Intersects(angelTempleArea))
            {
                angelUnlock[5] = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            // Upon collecting the Reinforced Prison Key in the first Stalker Zone, after 2 seconds
            if (soullessInts[1] is 2)
            {
                if (keyEventTimer++ >= 120)
                {
                    // Break the Shadestone in and to the right of Stalker containment room, along with blocking door left of room with Shadestone
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Dictionary<Color, int> colorToTile = new()
                        {
                            [new Color(0, 255, 0)] = TileType<ShadestoneTile>(),
                            [new Color(150, 150, 150)] = -2,
                            [Color.Black] = -1
                        };

                        TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/StalkerDestroy");
                        Point origin = new(286 + Offset.X, 995 + Offset.Y);
                        TexGen gen = TexGen.GetTexGenerator(tex, colorToTile);
                        gen.Generate(origin.X, origin.Y, false, true);
                    }

                    Main.LocalPlayer.AddBuff(BuffType<StalkerDebuff>(), 180);
                    Main.BlackFadeIn = 100;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 12;
                    SoundStyle s = CustomSounds.ElevatorImpact with { Volume = 0.3f, Pitch = -.5f };
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(s);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        soullessInts[1] = 3;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                }
            }
            // Everything below doesn't need to be checked every frame since the NPCs wouldn't despawn normally, so its checked every second
            if (!(updateCounter++ % 60 == 0))
                return;

            // If candle goes out in Shadow Forest, they come.
            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest && Main.LocalPlayer.RedemptionSubworld().candleDie && Main.rand.NextBool(2) && NPC.CountNPCS(NPCType<ShadowBlob_Small>()) <= 3)
            {
                Vector2 Pos = Main.LocalPlayer.Center + RedeHelper.PolarVector(1800, RedeHelper.RandomRotation());
                NPC.NewNPC(new EntitySource_SpawnNPC(), (int)Pos.X, (int)Pos.Y, NPCType<ShadowBlob_Small>(), Target: Main.LocalPlayer.whoAmI);
            }

            // Spawns the important NPCs, along with checking if they exist to respawn them if gone.
            // This is just in case of other mods forcing despawns, like HEROs Mod Disable Enemy Spawns button

            if (!NPC.AnyNPCs(NPCType<ShadestoneLift>()))
            {
                Point LiftPos = new((Offset.X + 608) * 16, ((Offset.Y + 822) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos.X, LiftPos.Y, NPCType<ShadestoneLift>(), 0, 0, 0, 863 + Offset.Y, 821 + Offset.Y);
                Point LiftPos2 = new((Offset.X + 334) * 16, ((Offset.Y + 763) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos2.X, LiftPos2.Y, NPCType<ShadestoneLift>(), 0, 0, 0, 787 + Offset.Y, 762 + Offset.Y);
                Point LiftPos3 = new((Offset.X + 923) * 16, ((Offset.Y + 1510) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos3.X, LiftPos3.Y, NPCType<ShadestoneLift>(), 0, 0, 0, 1509 + Offset.Y, 1439 + Offset.Y);
            }
            if (!NPC.AnyNPCs(NPCType<SlateLift>()))
            {
                Point LiftPos = new(((Offset.X + 954) * 16) + 8, (Offset.Y + 740) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos.X, LiftPos.Y, NPCType<SlateLift>(), 0, 0, 0, 738 + Offset.Y, 550 + Offset.Y);
            }
            if (!NPC.AnyNPCs(NPCType<ShadestoneLiftBig>()))
            {
                Point LiftPos = new((Offset.X + 492) * 16, ((Offset.Y + 1575) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos.X, LiftPos.Y, NPCType<ShadestoneLiftBig>(), 0, 0, 0, 1657 + Offset.Y, 1574 + Offset.Y);
            }
            if (!soullessBools[2] && !NPC.AnyNPCs(NPCType<ShadestoneLift2>()))
            {
                Point LiftPos3 = new((Offset.X + 510) * 16, ((Offset.Y + 863) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos3.X, LiftPos3.Y, NPCType<ShadestoneLift2>(), 0, 0, 0, 1026 + Offset.Y, 862 + Offset.Y);
            }
            if (!NPC.AnyNPCs(NPCType<RuhRoh>()))
            {
                Point GMaskPos = new((Offset.X + 573) * 16, (Offset.Y + 1036) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), GMaskPos.X, GMaskPos.Y, NPCType<RuhRoh>(), 0, 10);
                GMaskPos = new((Offset.X + 1299) * 16, (Offset.Y + 1383) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), GMaskPos.X, GMaskPos.Y, NPCType<RuhRoh>(), 0, 0, 1, 1631 + Offset.X, GMaskPos.X / 16);
                GMaskPos = new((Offset.X + 1629) * 16, (Offset.Y + 1355) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), GMaskPos.X, GMaskPos.Y, NPCType<RuhRoh>(), 0, 0, 0, 1367 + Offset.X, GMaskPos.X / 16);
            }
            if (!NPC.AnyNPCs(NPCType<GustMask>()))
            {
                Point Pos = new((Offset.X + 1365) * 16, (Offset.Y + 1283) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<GustMask>());
            }
            if (soullessInts[1] <= 1 && !NPC.AnyNPCs(NPCType<Handyman>()))
            {
                Point StalkerPos = new((Offset.X + 316) * 16, (Offset.Y + 1013) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), StalkerPos.X, StalkerPos.Y, NPCType<Handyman>());
            }
            if (soullessInts[1] == 4 && !NPC.AnyNPCs(NPCType<Handyman>()))
            {
                Point StalkerPos = new((Offset.X + 463) * 16, (Offset.Y + 1103) * 16);
                foreach (Terraria.Player player in Main.ActivePlayers)
                {
                    if (player.dead || !player.Hitbox.Intersects(stalkerZone))
                        continue;

                    NPC.NewNPC(new EntitySource_SpawnNPC(), StalkerPos.X, StalkerPos.Y, NPCType<Handyman>(), 0, 1, 0, 0, player.whoAmI);
                    break;
                }
            }
            if ((soullessInts[1] is 5 or 6) && !NPC.AnyNPCs(NPCType<Handyman>()))
            {
                Point StalkerPos = new((Offset.X + 378) * 16, (Offset.Y + 1209) * 16);
                foreach (Terraria.Player player in Main.ActivePlayers)
                {
                    if (player.dead)
                        continue;

                    NPC.NewNPC(new EntitySource_SpawnNPC(), StalkerPos.X, StalkerPos.Y, NPCType<Handyman>(), 0, 2, 0, 0, player.whoAmI);
                    break;
                }
            }
            if (soullessInts[1] <= 1 && !NPC.AnyNPCs(NPCType<SpookyEyes2>()))
            {
                for (int i = 0; i < 10; i++)
                {
                    Vector2 eyesPos = RedeHelper.RandomPosition(new Vector2(312 + Offset.X, 1074 + Offset.Y), new Vector2(332 + Offset.X, 1083 + Offset.Y)) * 16;
                    NPC.NewNPC(new EntitySource_SpawnNPC(), (int)eyesPos.X, (int)eyesPos.Y, NPCType<SpookyEyes2>());
                }
            }
            if (soullessInts[1] is 4 && soullessBools[4] && soullessInts[2] is 1 && !NPC.AnyNPCs(NPCType<LostLight>()))
                RedeHelper.SpawnNPC(new EntitySource_WorldGen(), (309 + Offset.X) * 16, (1084 + Offset.Y) * 16, NPCType<LostLight>(), 2);
            if (soullessInts[1] is 5 && !NPC.AnyNPCs(NPCType<SpookyEyes2>()))
            {
                for (int i = 0; i < 20; i++)
                {
                    Vector2 eyesPos = RedeHelper.RandomPosition(new Vector2(507 + Offset.X, 1178 + Offset.Y), new Vector2(527 + Offset.X, 1186 + Offset.Y)) * 16;
                    NPC.NewNPC(new EntitySource_SpawnNPC(), (int)eyesPos.X, (int)eyesPos.Y, NPCType<SpookyEyes2>());
                }
            }
            if (!NPC.AnyNPCs(NPCType<SoullessPortal2>()))
            {
                Point pos = new((Offset.X + 875) * 16, (Offset.Y + 1309) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<SoullessPortal2>());
                pos = new((Offset.X + 760) * 16, (Offset.Y + 958) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<SoullessPortal2>(), 0, 1);
                if (soullessBools[7])
                {
                    pos = new((Offset.X + 969) * 16, (Offset.Y + 1077) * 16);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<SoullessPortal2>(), 0, 2);
                }
            }
            if (!NPC.AnyNPCs(NPCType<SpectralTree>()))
            {
                Point pos = new((Offset.X + 1120) * 16, (Offset.Y + 970) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<SpectralTree>());
            }
            if (!NPC.AnyNPCs(NPCType<AbyssLevi>()))
            {
                Point LevPos = new((Offset.X + 594) * 16, (Offset.Y + 1686) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LevPos.X, LevPos.Y, NPCType<AbyssLevi>());
            }
            if (!NPC.AnyNPCs(NPCType<StageCurtains>()))
            {
                Point CurtainPos = new((Offset.X + 1520) * 16, (Offset.Y + 1483) * 16);
                NPC.NewNPC(new EntitySource_SpawnNPC(), CurtainPos.X, CurtainPos.Y, NPCType<StageCurtains>());
            }
            if (!RedeBossDowned.downedVV && !NPC.AnyNPCs(NPCType<VoidVentriloquist>()))
            {
                foreach (Player player in Main.ActivePlayers)
                {
                    if (player.dead || !player.Hitbox.Intersects(VoidVentriloquist.TheatreZone))
                        continue;

                    Point Pos = VoidVentriloquist.TheatreZone.Center + new Point(-10 * 16, 16 * 16);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<VoidVentriloquist>(), Target: player.whoAmI);
                }
            }
            if (RedeBossDowned.downedVV && !NPC.AnyNPCs(NPCType<VoidVentriloquist_NPC>()))
            {
                bool onScreenTheatre = false;
                foreach (Player player in Main.ActivePlayers)
                {
                    if (player.DistanceSQ(theatreRoom.Center.ToVector2()) < 4000 * 4000)
                    {
                        onScreenTheatre = true;
                        break;
                    }
                }
                if (!onScreenTheatre)
                {
                    Point Pos = VoidVentriloquist.TheatreZone.Center + new Point(-8 * 16, 8 * 16);
                    if (!NPC.AnyNPCs(NPCType<Puppetina_NPC>()))
                        NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Puppetina_NPC>());

                    if (VVPuppetinaReunited)
                        Pos = VoidVentriloquist.TheatreZone.Center + new Point(-20 * 16, 4 * 16);
                    else
                        Pos = new Point((1148 + Offset.X) * 16, (1661 + Offset.Y) * 16);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<VoidVentriloquist_NPC>());
                }
            }
        }

        public static void NPCSpawnPool(ref IDictionary<int, float> pool, ref NPCSpawnInfo spawnInfo)
        {
            if (!spawnInfo.Player.InModBiome<SoullessBiome>() || ArenaSystem.ArenaActive || NPC.AnyNPCs(NPCType<Warden_Saved>()))
                return;

            if (!spawnInfo.Player.Hitbox.Intersects(stalkerZone) && !spawnInfo.Player.Hitbox.Intersects(stalkerZone2) && !spawnInfo.Player.Hitbox.Intersects(candleZoneAqua) && !spawnInfo.Player.Hitbox.Intersects(theatreRoom))
            {
                Rectangle spawnPos = new(spawnInfo.SpawnTileX * 16, spawnInfo.SpawnTileY * 16, 16, 16);
                Rectangle shrineRect = octaviaArea;
                shrineRect.Inflate(16 * 16, 10 * 16);
                if (InSilenceArea(spawnPos) || spawnPos.Intersects(shrineRect) || spawnPos.Intersects(theatreRoom))
                    return;
                if (soullessBools[0] && !spawnInfo.Player.RedemptionSubworld().stalkerSilence)
                {
                    if (spawnInfo.Water)
                    {
                        pool.Add(NPCType<InkEel>(), .01f);
                        pool.Add(NPCType<AbyssStingerNPC>(), .01f);
                    }
                    else
                    {
                        pool.Add(NPCType<SoullessWanderer>(), .03f);
                        pool.Add(NPCType<SoullessDuelist>(), .03f);
                        pool.Add(NPCType<SoullessAssassin>(), .03f);
                        pool.Add(NPCType<ShadesoulNPC>(), .02f);
                        pool.Add(NPCType<Shadebug>(), .02f);

                        if (!spawnInfo.Player.RedemptionSubworld().inShadowForest)
                        {
                            if (!NPC.AnyNPCs(NPCType<SoullessMarionette_Doll>()))
                                pool.Add(NPCType<SoullessMarionette_Doll>(), .01f);

                            pool.Add(NPCType<LaughingMaskSmall>(), .01f);
                            pool.Add(NPCType<LaughingMaskMedium>(), .01f);
                            pool.Add(NPCType<LaughingMaskBig>(), .01f);
                        }
                        pool.Add(NPCType<AntiJohnSnail>(), .0005f);

                        if (spawnInfo.SpawnTileType == TileType<ShadestoneTile>() || spawnInfo.SpawnTileType == TileType<ShadestoneMossyTile>() || spawnInfo.SpawnTileType == TileType<ShadestoneGrassTile>())
                            pool.Add(NPCType<SoullessCritterSpawner>(), .02f);
                    }
                }

                pool.Add(NPCType<SpookyEyes>(), .02f);
                pool.Add(NPCType<Echo>(), .02f);
            }
        }

        public override void ClearWorld()
        {
            for (int k = 0; k < soullessBools.Length; k++)
                soullessBools[k] = false;
            for (int k = 0; k < soullessInts.Length; k++)
                soullessInts[k] = 0;
            for (int k = 0; k < angelUnlock.Length; k++)
                angelUnlock[k] = false;
            for (int k = 0; k < figurineReadyToCollect.Length; k++)
                figurineReadyToCollect[k] = false;
            forestDeerSeen = false;
            VVPuppetinaReunited = false;

            spectralOilCount = 0;
        }
        public override void SaveWorldData(TagCompound tag)
        {
            var lists = new List<string>();

            for (int k = 0; k < soullessBools.Length; k++)
            {
                if (soullessBools[k])
                    lists.Add("SBool" + k);
            }
            for (int k = 0; k < angelUnlock.Length; k++)
            {
                if (angelUnlock[k])
                    lists.Add("angelUnlock" + k);
            }
            for (int k = 0; k < figurineReadyToCollect.Length; k++)
            {
                if (figurineReadyToCollect[k])
                    lists.Add("figurineReady" + k);
            }
            if (forestDeerSeen)
                lists.Add("forestDeerSeen");
            if (VVPuppetinaReunited)
                lists.Add("VVPuppetinaReunited");

            tag["lists"] = lists;
            for (int k = 0; k < soullessInts.Length; k++)
                tag["SInt" + k] = soullessInts[k];

            tag["sOilCount"] = spectralOilCount;
        }
        public override void LoadWorldData(TagCompound tag)
        {
            var lists = tag.GetList<string>("lists");
            for (int k = 0; k < soullessBools.Length; k++)
                soullessBools[k] = lists.Contains("SBool" + k);
            for (int k = 0; k < soullessInts.Length; k++)
                soullessInts[k] = tag.GetInt("SInt" + k);
            for (int k = 0; k < angelUnlock.Length; k++)
                angelUnlock[k] = lists.Contains("angelUnlock" + k);
            for (int k = 0; k < figurineReadyToCollect.Length; k++)
                figurineReadyToCollect[k] = lists.Contains("figurineReady" + k);

            forestDeerSeen = lists.Contains("forestDeerSeen");
            VVPuppetinaReunited = lists.Contains("VVPuppetinaReunited");

            spectralOilCount = tag.GetInt("sOilCount");
        }
        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            for (int k = 0; k < soullessBools.Length; k++)
                flags[k] = soullessBools[k];
            writer.Write(flags);
            var flags2 = new BitsByte();
            for (int k = 0; k < angelUnlock.Length; k++)
                flags2[k] = angelUnlock[k];
            writer.Write(flags2);

            var flags3 = new BitsByte();
            flags3[0] = forestDeerSeen;
            flags3[1] = VVPuppetinaReunited;
            flags3[2] = figurineReadyToCollect[0];
            flags3[3] = figurineReadyToCollect[1];
            flags3[4] = figurineReadyToCollect[2];
            writer.Write(flags3);

            for (int k = 0; k < soullessInts.Length; k++)
                writer.Write(soullessInts[k]);

            writer.Write(spectralOilCount);
        }
        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            for (int k = 0; k < soullessBools.Length; k++)
                soullessBools[k] = flags[k];
            BitsByte flags2 = reader.ReadByte();
            for (int k = 0; k < angelUnlock.Length; k++)
                angelUnlock[k] = flags2[k];

            BitsByte flags3 = reader.ReadByte();
            forestDeerSeen = flags3[0];
            VVPuppetinaReunited = flags3[1];
            figurineReadyToCollect[0] = flags3[2];
            figurineReadyToCollect[1] = flags3[3];
            figurineReadyToCollect[2] = flags3[4];

            for (int k = 0; k < soullessInts.Length; k++)
                soullessInts[k] = reader.ReadInt32();

            spectralOilCount = reader.ReadInt32();
        }
        /// <summary>
        /// Syncs SoullessArea data. Can be called on clients or server, you must make sure only one of them calls it.
        /// </summary>
        public static void SyncData()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Redemption.Instance.GetPacket();
                packet.Write((byte)ModMessageType.SyncSoullessAreaFromClient);
                GetInstance<SoullessArea>().NetSend(packet);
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

            GetInstance<SoullessArea>().NetReceive(reader);
            NetMessage.SendData(MessageID.WorldData, ignoreClient: sender);
        }
    }
    public class SoullessAreaWall : GlobalWall
    {
        public override bool Drop(int i, int j, int type, ref int dropType)
        {
            if (!SubworldSystem.IsActive<SoullessSub>() || !Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                return base.Drop(i, j, type, ref dropType);

            // Walls that storywise wouldn't be in SC don't drop
            if (type is WallID.LargeBambooBlockWall or WallID.Ebonwood or WallID.AshWood or WallID.EchoWall)
                return false;
            return base.Drop(i, j, type, ref dropType);
        }
    }
}