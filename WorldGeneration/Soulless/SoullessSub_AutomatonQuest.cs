using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.Kingdom;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.Tiles.Furniture.Shade;
using Redemption.Tiles.Furniture.Silverwood;
using Redemption.Tiles.Natural;
using Redemption.Tiles.Ores;
using Redemption.Tiles.Tiles;
using Redemption.UI.LoadingScreens;
using Redemption.Walls;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Redemption.WorldGeneration.Soulless
{
    public class SoullessSub_AutomatonQuest : SoullessSub
    {
        private static SoullessSub_AutomatonQuest instance;
        public static new SoullessSub_AutomatonQuest Instance { get { instance ??= new(); return instance; } }

        public override int Width => 867;
        public override int Height => 444;
        public override bool NormalUpdates => false;
        public override bool ShouldSave => false;
        public override bool NoPlayerSaving => false;
        public override int ReturnDestination => SubworldSystem.GetIndex<SoullessSub>();

        public override void CopySubworldData()
        {
            SubworldSystem.CopyWorldData(nameof(RedeQuest.spiritAutomatonQuest), RedeQuest.spiritAutomatonQuest);
        }
        public override void ReadCopiedSubworldData()
        {
            RedeQuest.spiritAutomatonQuest = SubworldSystem.ReadCopiedWorldData<bool>(nameof(RedeQuest.spiritAutomatonQuest));
        }

        public override bool ChangeAudio()
        {
            if (Main.gameMenu)
            {
                Main.newMusic = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/SpiritRealm");
                return true;
            }
            return false;
        }
        public override Dictionary<MapColorType, Color> MapColors => new()
        {
            {MapColorType.SkyUpper, new Color(0, 0, 0)},
            {MapColorType.SkyLower, new Color(117, 38, 12)},
            {MapColorType.UndergroundUpper, new Color(20, 21, 34)},
            {MapColorType.UndergroundLower, new Color(20, 21, 34)},
            {MapColorType.CavernUpper, new Color(33, 18, 9)},
            {MapColorType.CavernLower, new Color(33, 18, 9)},
            {MapColorType.Underworld,  new Color(0, 0, 0)}
        };
        public override bool GetLight(Tile tile, int x, int y, ref FastRandom rand, ref Vector3 color)
        {
            color.X = 0.004f;
            color.Y = 0.004f;
            color.Z = 0.004f;
            return false;
        }
        public SoullessSub_AutomatonQuest()
        {
            LoadingScreen = new SpiritLoadingScreen();
        }
        public override List<GenPass> Tasks => new()
        {
            new SoullessPass0_AutomatonQuest(),
            new SoullessPass1_AutomatonQuest(),
            new SoullessPass2_AutomatonQuest(),
            new SoullessPassGems(),
            new SoullessPass3(),
            new SoullessPass5(),
            new SoullessPass6(),
            new SoullessPass7_AutomatonQuest()
        };
        public override void OnLoad()
        {
            fadeTimer = 0;
            if (RedeQuest.spiritAutomatonQuest && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int offsetX = SoullessArea.Offset.X;
                int offsetY = SoullessArea.Offset.Y;

                Point Pos = new((offsetX + 109) * 16, ((offsetY + 119) * 16) + 8);
                NPC.NewNPC(new EntitySource_WorldGen(), Pos.X, Pos.Y, NPCType<CoffinSkeleton>());
            }
            FadeEffect.ResetFade();
            FadeEffect.StartFadeIn(0.004, selfDraw: true);

            Main.LocalPlayer.RedemptionAbility().SpiritwalkerWeak = true;

            Main.cloudAlpha = 0;
            Main.numClouds = 0;
            Main.rainTime = 0;
            Main.raining = false;
            Main.maxRaining = 0f;
            Main.slimeRain = false;

            Main.dayTime = true;
            Main.time = 40000;
        }
        public override void OnUnload()
        {
            Main.LocalPlayer.RedemptionAbility().SpiritwalkerWeak = false;
        }

        private int fadeTimer;
        public override void Update()
        {
            Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive = true;
            if (RedeQuest.spiritAutomatonQuest && !NPC.AnyNPCs(NPCType<CoffinSkeleton>()))
            {
                Main.LocalPlayer.RedemptionScreen().cutscene = true;
                if (fadeTimer == 80 && !Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Magic5 with { Pitch = -.6f });
                if (fadeTimer++ >= 80)
                    MoonlordDeathDrama.RequestLight(1f, Main.LocalPlayer.Center);
                if (fadeTimer >= 200)
                {
                    fadeTimer = -80;
                    Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivateTransition("SoullessSub_AutomatonQuest");
                }
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            for (int n = 0; n < Main.maxPlayers; n++)
            {
                Player player = Main.player[n];
                if (!player.active || player.dead)
                    continue;

                if (Main.rand.NextBool(20))
                {
                    Projectile.NewProjectile(new EntitySource_WorldEvent(), player.position.X + Main.rand.Next(-1500, 1500), player.position.Y + Main.rand.Next(-1500, 1500), Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f), ProjectileType<DancingLights>(), 0, 0, Main.myPlayer);
                }
                if (Main.rand.NextBool(200))
                {
                    Vector2 randPos = RedeHelper.PolarVector(Main.rand.Next(200, 800), RedeHelper.RandomRotation());
                    int p = Projectile.NewProjectile(new EntitySource_WorldEvent(), player.Center, Vector2.Zero, ProjectileType<FadedVoice_Proj>(), 0, 0, Main.myPlayer, randPos.X, randPos.Y);
                    (Main.projectile[p].ModProjectile as FadedVoice_Proj).text = Language.GetTextValue("Mods.Redemption.Subworlds.MemoryVoices." + Main.rand.Next(16));
                    (Main.projectile[p].ModProjectile as FadedVoice_Proj).color = Color.LightCyan * .6f;
                }
            }
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;

            if (!NPC.AnyNPCs(NPCType<SlateLift2>()))
            {
                Point LiftPos = new((offsetX + 608) * 16, ((offsetY + 139) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos.X, LiftPos.Y, NPCType<SlateLift2>(), 0, 0, 0, 138 + offsetY, 96 + offsetY);
                Point LiftPos2 = new((offsetX + 334) * 16, ((offsetY + 38) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), LiftPos2.X, LiftPos2.Y, NPCType<SlateLift2>(), 0, 0, 0, 62 + offsetY, 37 + offsetY);
            }
            if (!RedeQuest.spiritAutomatonQuest && !NPC.AnyNPCs(NPCType<CoffinSkeleton>()))
            {
                Point Pos = new((offsetX + 109) * 16, ((offsetY + 119) * 16) + 8);
                NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<CoffinSkeleton>());
            }
        }
    }

    public class SoullessPass0_AutomatonQuest : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "";
            WorldGen.noTileActions = true;
            Main.spawnTileY = 131 + SoullessArea.Offset.Y;
            Main.spawnTileX = 656 + SoullessArea.Offset.X;
            Main.worldSurface = 0;
            Main.rockLayer = 0;
        }
        public SoullessPass0_AutomatonQuest() : base("Pre-Loading", 0f) { }
    }
    public class SoullessPass1_AutomatonQuest : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(20, 20, 20)] = TileType<BedrockTile>(),
                [new Color(200, 200, 100)] = TileType<AncientAlloyBrickTile>(),
                [new Color(200, 100, 200)] = TileType<AncientAlloyPipeTile>(),
                [new Color(100, 200, 200)] = TileType<EvergoldBrickTile>(),
                [new Color(200, 120, 100)] = TileType<AncientSlateTile>(),
                [new Color(240, 160, 140)] = TileType<MagmaSlateTile>(),
                [new Color(120, 120, 100)] = TileType<AncientSlateBrickTile>(),
                [new Color(120, 80, 100)] = TileType<AncientSlateBeamTile>(),
                [new Color(100, 80, 80)] = TileType<AncientSlatePillarTile>(),
                [new Color(100, 50, 30)] = TileType<AncientLushDirtTile>(),
                [new Color(100, 100, 30)] = TileType<AncientLushGrassTile>(),
                [new Color(100, 80, 30)] = TileType<OvergrownAncientSlateBrickTile>(),
                [new Color(255, 255, 150)] = TileType<SilverwoodTile>(),
                [new Color(255, 255, 50)] = TileType<SilverwoodFloorboardTile>(),
                [new Color(60, 60, 60)] = TileType<AncientChainTile>(),
                [new Color(70, 70, 70)] = TileType<AncientChainSolidTile>(),
                [new Color(255, 150, 50)] = TileType<SilverwoodBeamTile>(),
                [new Color(90, 80, 80)] = TileType<SlateRubbleTile>(),
                [new Color(255, 216, 0)] = TileType<SilverwoodLeafTile>(),
                [new Color(211, 98, 0)] = TileType<LivingSilverwoodTile>(),
                [new Color(175, 82, 0)] = TileType<LivingSilverwoodTwistedTile>(),
                [new Color(240, 240, 190)] = TileType<AncientSpikeTile>(),
                [new Color(180, 180, 140)] = TileID.BoneBlock,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(0, 0, 255)] = WallType<AncientSlateWallTile>(),
                [new Color(255, 0, 0)] = WallType<AncientSlateBrickWallTile>(),
                [new Color(100, 100, 100)] = WallType<LeadFenceBlackWall>(),
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/AutomatonQuest/AutomatonQuestTex");
            TexGenData texWalls = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/AutomatonQuest/AutomatonQuestTex_Walls");
            TexGenData texSlopes = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/AutomatonQuest/AutomatonQuestTex_Slopes");
            TexGenData texLiquids = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/AutomatonQuest/AutomatonQuestTex_Liquids");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWalls, colorToWall, texLiquids, texSlopes);
            gen.Generate(SoullessArea.Offset.X, SoullessArea.Offset.Y, true, false, progress);

        }
        public SoullessPass1_AutomatonQuest() : base("Loading", 1) { }
    }
    public class SoullessPass2_AutomatonQuest : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            int offsetX = SoullessArea.Offset.X;
            int offsetY = SoullessArea.Offset.Y;

            #region Platforms
            Dictionary<Color, int> colorToTile2 = new()
            {
                [new Color(255, 0, 0)] = TileID.RedStucco,
                [new Color(0, 255, 0)] = TileID.YellowStucco,
                [new Color(255, 0, 255)] = TileID.GreenStucco,
                [Color.Black] = -1
            };
            TexGenData platTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/AutomatonQuest/AutomatonQuestTex_Platforms");
            TexGen gen = TexGen.GetTexGenerator(platTex, colorToTile2);
            gen.Generate(offsetX, offsetY, true, false);

            for (int x = offsetX; x < offsetX + platTex.Width; x++)
            {
                for (int y = offsetY; y < offsetY + platTex.Height; y++)
                {
                    switch (Main.tile[x, y].TileType)
                    {
                        case TileID.RedStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<SilverwoodPlatformTile>(), true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 1);
                            break;
                        case TileID.YellowStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<SilverwoodPlatformTile>(), true, false, -1, 0);
                            WorldGen.SlopeTile(x, y, 2);
                            break;
                        case TileID.GreenStucco:
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceTile(x, y, TileType<SilverwoodPlatformTile>(), true, false, -1, 0);
                            break;
                    }
                }
            }
            #endregion

            progress.Set(.25f);

            TexGenData ObjectTex = TexGen.GetTextureForGen("Redemption/WorldGeneration/Soulless/AutomatonQuest/AutomatonQuestTex_Objects");
            Dictionary<Color, int> colorToObj = new()
            {
                [new Color(255, 0, 0)] = TileID.AmberGemspark,
                [new Color(150, 0, 0)] = TileID.AmethystGemspark,
                [new Color(100, 0, 0)] = TileID.DiamondGemspark,
                [new Color(0, 255, 0)] = TileID.EmeraldGemspark,
                [new Color(0, 150, 0)] = TileID.EmeraldGemsparkOff,
                [new Color(0, 100, 0)] = TileID.RubyGemspark,
                [new Color(255, 255, 0)] = TileID.RubyGemsparkOff,
                [new Color(255, 0, 255)] = TileID.SapphireGemspark,
                [new Color(0, 255, 255)] = TileID.TopazGemspark,
                [new Color(0, 100, 100)] = TileID.TopazGemsparkOff,
                [new Color(100, 0, 100)] = TileID.AmberGemsparkOff,
                [new Color(120, 120, 120)] = TileID.DiamondGemsparkOff,
                [new Color(180, 180, 180)] = TileID.SapphireGemsparkOff,
                [new Color(141, 134, 135)] = TileID.TeamBlockBlue,
                [new Color(247, 245, 213)] = TileID.TeamBlockGreen,
                [new Color(255, 66, 0)] = TileID.TeamBlockRed,
                [new Color(255, 66, 66)] = TileID.TeamBlockWhite,
                [new Color(255, 200, 66)] = TileID.TeamBlockYellow,
                [new Color(255, 66, 200)] = TileID.GrayStucco,
                [new Color(100, 120, 200)] = TileID.AntiPortalBlock,
                [new Color(233, 120, 233)] = TileID.SandStoneSlab,
                [new Color(220, 0, 0)] = TileID.StoneSlab,
                [new Color(200, 0, 0)] = TileID.AccentSlab,
                [Color.Black] = -1
            };
            TexGen gen2 = TexGen.GetTexGenerator(ObjectTex, colorToObj);
            gen2.Generate(offsetX, offsetY, true, false);


            #region Objects
            for (int x2 = offsetX; x2 < offsetX + ObjectTex.Width; x2++)
            {
                for (int y2 = offsetY; y2 < offsetY + ObjectTex.Height; y2++)
                {
                    switch (Main.tile[x2, y2].TileType)
                    {
                        case TileID.AmberGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodChairTile>(), 0, 1);
                            break;
                        case TileID.AccentSlab:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodChairTile>());
                            break;
                        case TileID.AmethystGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodTableTile>());
                            break;
                        case TileID.DiamondGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodBookcaseTile>());
                            break;
                        case TileID.EmeraldGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodLanternTile>());
                            break;
                        case TileID.EmeraldGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodChandelierTile>());
                            break;
                        case TileID.RubyGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodCandelabraTile>());
                            break;
                        case TileID.RubyGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodLampTile>());
                            break;
                        case TileID.SapphireGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestonePillar1Tile>());
                            break;
                        case TileID.TopazGemspark:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodSofaTile>());
                            break;
                        case TileID.TopazGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodWorkBenchTile>());
                            break;
                        case TileID.AmberGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadestonePillar2Tile>());
                            break;
                        case TileID.DiamondGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodSinkTile>());
                            break;
                        case TileID.SapphireGemsparkOff:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodCandleTile>());
                            break;
                        case TileID.TeamBlockBlue:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodDoorClosed>());
                            break;
                        case TileID.TeamBlockGreen:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodDresserTile>());
                            break;
                        case TileID.TeamBlockRed:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodBathtubTile>());
                            break;
                        case TileID.TeamBlockWhite:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodBedTile>(), 0, 1);
                            break;
                        case TileID.StoneSlab:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodBedTile>());
                            break;
                        case TileID.TeamBlockYellow:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodClockTile>());
                            break;
                        case TileID.GrayStucco:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<SilverwoodPianoTile>());
                            break;
                        case TileID.AntiPortalBlock:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileType<ShadesteelGateClose>());
                            break;
                        case TileID.SandStoneSlab:
                            Main.tile[x2, y2].ClearTile();
                            GenUtils.ObjectPlace(x2, y2, TileID.Books, WorldGen.genRand.Next(5));
                            break;
                    }
                }
            }
            #endregion

            progress.Set(.4f);

            GenUtils.ObjectPlace(440 + offsetX, 72 + offsetY, TileType<SilverwoodCandleTile>());
            GenUtils.ObjectPlace(240 + offsetX, 40 + offsetY, TileType<SilverwoodCandleTile>());
            GenUtils.ObjectPlace(524 + offsetX, 149 + offsetY, TileType<SilverwoodCandleTile>());
            GenUtils.ObjectPlace(554 + offsetX, 108 + offsetY, TileType<SilverwoodCandelabraTile>());
            GenUtils.ObjectPlace(276 + offsetX, 128 + offsetY, TileType<SilverwoodCandelabraTile>());
            GenUtils.ObjectPlace(300 + offsetX, 24 + offsetY, TileType<GiantEvergoldChain>());
            GenUtils.ObjectPlace(414 + offsetX, 112 + offsetY, TileType<GiantEvergoldChain>());
            GenUtils.ObjectPlace(540 + offsetX, 118 + offsetY, TileType<SilverwoodToiletTile>());

            GenUtils.ObjectPlace(274 + offsetX, 130 + offsetY, TileType<SilverwoodLongtableTile_End>(), 0, 1);
            GenUtils.ObjectPlace(275 + offsetX, 130 + offsetY, TileType<SilverwoodLongtableTile_Mid2>());
            GenUtils.ObjectPlace(277 + offsetX, 130 + offsetY, TileType<SilverwoodLongtableTile_Mid>());
            GenUtils.ObjectPlace(279 + offsetX, 130 + offsetY, TileType<SilverwoodLongtableTile_End>());

            GenUtils.ObjectPlace(652 + offsetX, 138 + offsetY, TileType<SilverwoodLongtableTile_End>(), 0, 1);
            GenUtils.ObjectPlace(653 + offsetX, 138 + offsetY, TileType<SilverwoodLongtableTile_End>());
            GenUtils.ObjectPlace(652 + offsetX, 136 + offsetY, TileType<SilverwoodCandelabraTile>());

            GenUtils.ObjectPlace(654 + offsetX, 75 + offsetY, TileType<SilverwoodSignTile>());
            GenUtils.ObjectPlace(617 + offsetX, 137 + offsetY, TileType<SilverwoodSignTile>());
            GenUtils.ObjectPlace(236 + offsetX, 90 + offsetY, TileType<SilverwoodSignTile>());
            GenUtils.ObjectPlace(504 + offsetX, 136 + offsetY, TileType<SilverwoodSignTile>());
            GenUtils.ObjectPlace(276 + offsetX, 128 + offsetY, TileType<AleHornTile>());

            GenUtils.ObjectPlace(602 + offsetX, 95 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(612 + offsetX, 137 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(338 + offsetX, 36 + offsetY, TileType<ShadesteelLeverTile>());
            GenUtils.ObjectPlace(328 + offsetX, 61 + offsetY, TileType<ShadesteelLeverTile>());

            progress.Set(.5f);
            for (int i = offsetX; i < 787 + offsetX; i++)
            {
                for (int j = offsetY; j < 264 + offsetY; j++)
                {
                    if (Framing.GetTileSafely(i, j).WallType is WallID.DiamondGemspark && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).WallColor = PaintID.ShadowPaint;
                    if ((Framing.GetTileSafely(i, j).TileType == TileType<ShadestonePillar1Tile>() || Framing.GetTileSafely(i, j).TileType == TileType<ShadestonePillar2Tile>() || Framing.GetTileSafely(i, j).TileType == TileType<ShadesteelGateClose>() || Framing.GetTileSafely(i, j).TileType == TileType<ShadesteelLeverTile>()) && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).TileColor = PaintID.BrownPaint;
                }
            }
            for (int i = 80 + offsetX; i < 140 + offsetX; i++)
            {
                for (int j = 111 + offsetY; j < 121 + offsetY; j++)
                {
                    if (Framing.GetTileSafely(i, j).WallType == WallType<LeadFenceBlackWall>() && WorldGen.InWorld(i, j))
                        Framing.GetTileSafely(i, j).WallColor = PaintID.ShadowPaint;
                }
            }
            progress.Set(.8f);
            for (int num = 0; num < 264; num++)
            {
                int xAxis = WorldGen.genRand.Next(787 + SoullessArea.Offset.X - 5);
                int yAxis = WorldGen.genRand.Next(264 + SoullessArea.Offset.Y - 5);
                for (int DecoX = xAxis; DecoX < xAxis + 5; DecoX++)
                {
                    for (int DecoY = yAxis; DecoY < yAxis + 5; DecoY++)
                    {
                        if (WorldGen.SolidTile(DecoX, DecoY) && WorldGen.SolidTile(DecoX - 1, DecoY) && WorldGen.SolidTile(DecoX + 1, DecoY))
                        {
                            if (WorldGen.genRand.NextBool(10))
                            {
                                if (Main.rand.NextBool())
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<BloodCrystalTile_Small>(), true, Main.rand.Next(2), 0, -1, Main.rand.NextBool() ? -1 : 1);
                                else
                                    WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<BloodCrystalTile_Small2>(), true, 0, 0, -1, Main.rand.NextBool() ? -1 : 1);
                            }
                            if (WorldGen.genRand.NextBool(10))
                            {
                                if (Main.rand.NextBool())
                                    WorldGen.PlaceObject(DecoX, DecoY + 1, TileType<BloodCrystalTile_SmallC>(), true, Main.rand.Next(2), 0, -1, Main.rand.NextBool() ? -1 : 1);
                                else
                                    WorldGen.PlaceObject(DecoX, DecoY + 1, TileType<BloodCrystalTile_Small2C>(), true, 0, 0, -1, Main.rand.NextBool() ? -1 : 1);
                            }
                        }
                    }
                }
            }
        }
        public SoullessPass2_AutomatonQuest() : base("Furnishing Caverns", 0.3f) { }
    }
    public class SoullessPass7_AutomatonQuest : GenPass
    {
        public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Smoothing Tiles";
            int[] TileArray = { TileType<ShadestoneTile>(),
                TileType<MasksTile>(),
                TileType<ShadestoneMossyTile>(),
                TileType<AncientLushDirtTile>(),
                TileType<AncientDirtTile>(),
                TileType<AncientLushGrassTile>(),
                TileType<AncientSlateTile>(),
                TileType<AncientSlateGemTile>(),
            };
            for (int i = SoullessArea.Offset.X; i < 787 + SoullessArea.Offset.X; i++)
            {
                for (int j = SoullessArea.Offset.Y; j < 264 + SoullessArea.Offset.Y; j++)
                {
                    progress.Set((float)(j + i * (264 + SoullessArea.Offset.Y)) / ((787 + SoullessArea.Offset.X) * (264 + SoullessArea.Offset.Y)));

                    if (TileArray.Contains(Framing.GetTileSafely(i, j).TileType) && WorldGen.InWorld(i, j))
                        BaseWorldGen.SmoothTiles(i, j, i + 1, j + 1);

                    if (Framing.GetTileSafely(i, j).TileType == TileType<SilverwoodPlatformTile>() && WorldGen.InWorld(i, j))
                        WorldGen.KillTile(i, j, true);
                }
            }
            WorldGen.noTileActions = false;
        }
        public SoullessPass7_AutomatonQuest() : base("Smoothing Tiles", 0.01f) { }
    }
}