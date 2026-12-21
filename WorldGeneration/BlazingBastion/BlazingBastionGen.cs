using Microsoft.CodeAnalysis.CSharp.Syntax;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Items.Materials.HM;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.Tiles.Containers;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.Tiles.Furniture.Templar;
using Redemption.Tiles.Natural.SpiritCorpses;
using Redemption.Tiles.Tiles;
using Redemption.Walls;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Redemption.WorldGeneration
{
    public class BlazingBastion : MicroBiome
    {
        private readonly int WIDTH = 295;
        private readonly int HEIGHT = 155;
        public override bool Place(Point origin, StructureMap structures)
        {
            Mod mod = Redemption.Instance;
            bool placed = false;
            bool nearEnd = false;
            int attempts = 0;
            Point16 bridgeDims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BastionBridgeMid", mod);
            Point16 pillarDims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BastionBridgePillar", mod);

            int nothingPlaced = 0;
            bool watchtowerPlaced = false;
            int bridgesPlaced = 0;
            while (true)
            {
                if (watchtowerPlaced && bridgesPlaced == 0)
                    bridgesPlaced = 1;
                while (!placed && attempts++ < Main.maxTilesX / 2)
                {
                    int nearEndNum = 1100;
                    int endNum = 500;
                    if (Main.maxTilesX <= 5000 && RedeGen.bastionLeftSide)
                    {
                        nearEndNum -= 200;
                        endNum -= 200;
                    }

                    int tilesX = Main.maxTilesX / 2 + (RedeGen.bastionLeftSide ? -Main.maxTilesX / 4 : Main.maxTilesX / 4) + (RedeGen.bastionLeftSide ? -attempts : attempts);
                    int tilesY = Main.UnderworldLayer + 65;
                    if (RedeGen.bastionLeftSide ? tilesX < endNum : tilesX > Main.maxTilesX - endNum)
                        break;

                    if (!WorldGen.InWorld(tilesX, tilesY))
                        continue;

                    while (!(WorldGen.SolidTile(tilesX, tilesY) || Framing.GetTileSafely(tilesX, tilesY).LiquidType == LiquidID.Lava) && tilesY <= Main.maxTilesY - 30)
                        tilesY++;

                    if (tilesY > Main.maxTilesY - 30)
                        continue;

                    int segNum = WorldGen.genRand.Next(3, 7);
                    if (nearEnd)
                        segNum = 6;

                    bool blacklist = false;
                    bool noBridge = false;
                    for (int x = 0; x < bridgeDims.X * segNum; x++)
                    {
                        for (int y = 0; y < bridgeDims.Y; y++)
                        {
                            int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                            bool blacklistUnderworldHouses = nothingPlaced == 0 && (type == TileID.ObsidianBrick || type == TileID.HellstoneBrick);
                            bool blacklistBlacklistedTiles = nothingPlaced <= 1 && TileLists.BlacklistTiles.Contains(type);
                            if (blacklistUnderworldHouses || blacklistBlacklistedTiles)
                            {
                                blacklist = true;
                                break;
                            }
                            if (!WorldGen.InWorld(tilesX + x, tilesY + y) || !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y)))
                            {
                                blacklist = true;
                                break;
                            }
                            if (!nearEnd && CrossMod.CrossMod.Calamity.Enabled)
                            {
                                if (CrossMod.CrossMod.Calamity.TryFind("BrimstoneSlab", out ModTile brimstoneSlab) && type == brimstoneSlab.Type)
                                    noBridge = true;
                                //if (CrossMod.CrossMod.Calamity.TryFind("BrimstoneSlag", out ModTile brimstoneSlag) && type == brimstoneSlag.Type)
                                //noBridge = true;
                                //if (CrossMod.CrossMod.Calamity.TryFind("ScorchedRemains", out ModTile scorchedRemains) && type == scorchedRemains.Type)
                                //noBridge = true;
                            }
                        }
                    }
                    if (blacklist)
                        continue;

                    Vector2 origin2 = new(tilesX, tilesY - WorldGen.genRand.Next(2, 6));
                    PlaceBridge(mod, segNum, origin2, bridgeDims, pillarDims, bridgesPlaced, noBridge);
                    bridgesPlaced++;
                    watchtowerPlaced = true;

                    attempts += (bridgeDims.X * segNum) + WorldGen.genRand.Next(20, 61);
                    if (!nearEnd && RedeGen.bastionLeftSide ? origin2.X < nearEndNum : origin2.X > Main.maxTilesX - nearEndNum)
                        nearEnd = true;

                    if (RedeGen.bastionLeftSide ? origin2.X < endNum : origin2.X > Main.maxTilesX - endNum)
                        placed = true;
                }
                if (bridgesPlaced < 2 && nothingPlaced < 2)
                {
                    nearEnd = false;
                    attempts = 0;
                    placed = false;
                    nothingPlaced++;
                    continue;
                }
                break;
            }

            PlaceRuinedTemplarCamp();

            PlaceBastionGateAndBazaar(mod);

            return true;
        }

        void PlaceBastionGateAndBazaar(Mod mod)
        {
            if (midBridgeSegments == null || midBridgeSegments.Count < 1)
                return;

            Point16 gateDims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BastionGate", mod);

            Point16 lastBridgeOrigin = midBridgeSegments[^1];
            int x = 17;
            int y = 5 - gateDims.Y;

            if (RedeGen.bastionLeftSide)
            {
                x -= 1 + gateDims.X;
                Point16 gateOrigin = new(lastBridgeOrigin.X + x, lastBridgeOrigin.Y + y);
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionGateL", gateOrigin, mod);
            }
            else
            {
                x += 1;
                Point16 gateOrigin = new(lastBridgeOrigin.X + x, lastBridgeOrigin.Y + y);
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionGate", gateOrigin, mod);
            }

            Point16 bazaarDims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BastionBazaar", mod);

            Point16 bazaarOrigin;
            x = 17;
            y = 5 - 11;

            if (RedeGen.bastionLeftSide)
            {
                x -= 17 + bazaarDims.X + 18;
                bazaarOrigin = new(lastBridgeOrigin.X + x, lastBridgeOrigin.Y + y);

                WorldUtils.Gen(bazaarOrigin.ToPoint() + new Point(bazaarDims.X / 2, 9), new Shapes.Mound((bazaarDims.X / 2) + 5, 25), Actions.Chain(
                [
                    new Actions.ClearTile()
                ]));
                WorldUtils.Gen(bazaarOrigin.ToPoint() + new Point(-20, -40), new Shapes.Rectangle(bazaarDims.X + 40, 52), Actions.Chain(
                [
                    new Actions.SetLiquid(0, 0)
                ]));

                GenUtils.ClearTrees(new Point16(bazaarDims.X + 40, 52), bazaarOrigin.ToPoint() + new Point(-20, -40));

                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionBazaarL", bazaarOrigin, mod);
            }
            else
            {
                x += 17 + 18;
                bazaarOrigin = new(lastBridgeOrigin.X + x, lastBridgeOrigin.Y + y);

                WorldUtils.Gen(bazaarOrigin.ToPoint() + new Point(bazaarDims.X / 2, 9), new Shapes.Mound((bazaarDims.X / 2) + 5, 25), Actions.Chain(
                [
                    new Actions.ClearTile()
                ]));
                WorldUtils.Gen(bazaarOrigin.ToPoint() + new Point(-20, -40), new Shapes.Rectangle(bazaarDims.X + 40, 52), Actions.Chain(
                [
                    new Actions.SetLiquid(0, 0)
                ]));

                GenUtils.ClearTrees(new Point16(bazaarDims.X + 40, 52), bazaarOrigin.ToPoint() + new Point(-20, -40));

                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionBazaar", bazaarOrigin, mod);
            }

            // Fill in pillars of Bazaar
            int pillarX = RedeGen.bastionLeftSide ? 105 : 6;
            for (int i = pillarX; i < pillarX + 6; i++)
            {
                for (int j = bazaarDims.Y; j < Main.maxTilesY - 20; j++)
                {
                    Point16 pos = new(bazaarOrigin.X + i, bazaarOrigin.Y + j);
                    if (WorldGen.InWorld(pos.X, pos.Y))
                    {
                        WorldGen.KillTile(pos.X, pos.Y);
                        WorldGen.PlaceTile(pos.X, pos.Y, TileType<DarkShinkiteBrickTile>(), true, true);
                        //WorldGen.SlopeTile(pos.X, pos.Y, 0);
                    }
                }
            }
            pillarX = RedeGen.bastionLeftSide ? 83 : 26;
            for (int i = pillarX; i < pillarX + 8; i++)
            {
                for (int j = bazaarDims.Y; j < Main.maxTilesY - 20; j++)
                {
                    Point16 pos = new(bazaarOrigin.X + i, bazaarOrigin.Y + j);
                    if (WorldGen.InWorld(pos.X, pos.Y))
                    {
                        WorldGen.KillTile(pos.X, pos.Y);
                        WorldGen.PlaceTile(pos.X, pos.Y, TileType<DarkShinkiteBrickTile>(), true, true);
                        //WorldGen.SlopeTile(pos.X, pos.Y, 0);
                    }
                }
            }
            pillarX = RedeGen.bastionLeftSide ? 49 : 60;
            for (int i = pillarX; i < pillarX + 8; i++)
            {
                for (int j = bazaarDims.Y; j < Main.maxTilesY - 20; j++)
                {
                    Point16 pos = new(bazaarOrigin.X + i, bazaarOrigin.Y + j);
                    if (WorldGen.InWorld(pos.X, pos.Y))
                    {
                        WorldGen.KillTile(pos.X, pos.Y);
                        WorldGen.PlaceTile(pos.X, pos.Y, TileType<DarkShinkiteBrickTile>(), true, true);
                        //WorldGen.SlopeTile(pos.X, pos.Y, 0);
                    }
                }
            }

            // Bastion
            Point16 bastionDims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BlazingBastion", mod);

            Point16 bastionOrigin;
            x = 0;
            y = Main.maxTilesY - 42 - bastionDims.Y;

            if (RedeGen.bastionLeftSide)
            {
                x -= bastionDims.X + 72;
                bastionOrigin = new(bazaarOrigin.X + bazaarDims.X + x, y);

                WorldUtils.Gen(bastionOrigin.ToPoint() + new Point(0, -40), new Shapes.Rectangle(bastionDims.X, bastionDims.Y - 40), Actions.Chain(
                [
                    new Actions.SetLiquid(0, 0)
                ]));

                GenUtils.ClearTrees(new Point16(bastionDims.X, bastionDims.Y - 40), bastionOrigin.ToPoint() + new Point(0, 0));

                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BlazingBastionL", bastionOrigin, mod);
            }
            else
            {
                x += 72;
                bastionOrigin = new(bazaarOrigin.X + x, y);

                WorldUtils.Gen(bastionOrigin.ToPoint() + new Point(0, -40), new Shapes.Rectangle(bastionDims.X, bastionDims.Y - 40), Actions.Chain(
                [
                    new Actions.SetLiquid(0, 0)
                ]));

                GenUtils.ClearTrees(new Point16(bastionDims.X, bastionDims.Y - 40), bastionOrigin.ToPoint() + new Point(0, 0));

                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BlazingBastion", bastionOrigin, mod);
            }

            for (int i = 0; i < bastionDims.X; i++)
            {
                for (int j = 0; j < bastionDims.Y; j++)
                {
                    int wallX = bastionOrigin.X + i;
                    int wallY = bastionOrigin.Y + j;
                    ushort wall = Framing.GetTileSafely(wallX, wallY).WallType;

                    if (wall == WallType<ShinkiteBrickWallTile>())
                        WorldGen.ReplaceWall(wallX, wallY, (ushort)WallType<ShinkiteBrickWallTileUnsafe>());
                    if (wall == WallType<ShinkiteBrickOrnateWallTile>())
                        WorldGen.ReplaceWall(wallX, wallY, (ushort)WallType<ShinkiteBrickOrnateWallTileUnsafe>());
                }
            }

            RedeGen.BastionPoint = bastionOrigin;
        }

        void PlaceRuinedTemplarCamp()
        {
            Point16 ruinedCampOrigin = Point16.Zero;
            int y = 0;
            if (CrossMod.CrossMod.Calamity.Enabled && CrossMod.CrossMod.Calamity.TryFind("BrimstoneSlab", out ModTile brimstoneSlab))
            {
                for (int x = 100; x < Main.maxTilesX - 100; x++)
                {
                    int tilesY = Main.UnderworldLayer + 50;

                    if (!WorldGen.InWorld(x, tilesY))
                        continue;

                    while (!(WorldGen.SolidTile(x, tilesY) || Framing.GetTileSafely(x, tilesY).LiquidType == LiquidID.Lava) && tilesY <= Main.maxTilesY - 30)
                        tilesY++;

                    if (tilesY > Main.maxTilesY - 30)
                        continue;

                    if (Framing.GetTileSafely(x, tilesY).TileType != brimstoneSlab.Type)
                        continue;

                    bool noSpace = false;
                    for (int i = -10; i < 10; i++)
                    {
                        if (!Framing.GetTileSafely(x + i, tilesY).HasTile || Framing.GetTileSafely(x + i, tilesY - 1).HasTile)
                        {
                            noSpace = true;
                            continue;
                        }
                    }
                    if (noSpace)
                        continue;

                    for (int i = -5; i < 5; i++)
                    {
                        for (int j = 1; j < 5; j++)
                        {
                            if (WorldGen.InWorld(x + i, tilesY - j))
                                WorldGen.KillTile(x + i, tilesY - j);
                        }
                    }

                    ruinedCampOrigin = new Point16(x + 15, tilesY);
                    y = ruinedCampOrigin.Y - 1;
                    break;
                }
            }
            else
            {
                if (midBridgeSegments == null || midBridgeSegments.Count < 1)
                    return;

                float multi = RedeGen.bastionLeftSide ? .4f : .6f;
                int ruinedCampSegment = (int)(midBridgeSegments.Count * multi);
                //if (ruinedCampSegment < 2)
                //    ruinedCampSegment = 2;

                ruinedCampOrigin = midBridgeSegments[ruinedCampSegment];
                y = ruinedCampOrigin.Y + 4;
            }

            WorldGen.PlaceObject(ruinedCampOrigin.X + 15, y, TileID.Campfire);
            WorldGen.PlaceObject(ruinedCampOrigin.X + 11, y, TileType<TemplarRemainsTile_Soulful>());
            for (int i = 0; i < 50; i++)
            {
                int i2 = i + WorldGen.genRand.Next(4, 15);
                i += WorldGen.genRand.Next(4, 15);

                var tentType = WorldGen.genRand.Next(3) switch
                {
                    1 => TileType<BrokenWhiteTentTile>(),
                    2 => TileType<BrokenGreenTentTile>(),
                    _ => TileType<BrokenBlueTentTile>(),
                };
                WorldGen.PlaceObject(ruinedCampOrigin.X + 15 + i, y, tentType, direction: WorldGen.genRand.NextBool() ? -1 : 1);

                tentType = WorldGen.genRand.Next(3) switch
                {
                    1 => TileType<BrokenWhiteTentTile>(),
                    2 => TileType<BrokenGreenTentTile>(),
                    _ => TileType<BrokenBlueTentTile>(),
                };
                WorldGen.PlaceObject(ruinedCampOrigin.X + 15 - i2, y, tentType, direction: WorldGen.genRand.NextBool() ? -1 : 1);
            }

            List<int[]> remains = [
                [TileType<TemplarRemainsTile1>(), WorldGen.genRand.NextBool() ? 0 : 2],
                [TileType<TemplarRemainsTile2>(), 0],
                [TileType<TemplarRemainsTile3>(), 0],
                [TileType<TemplarRemainsTile4>(), 0],
                [TileType<TemplarRemainsTile5>(), 0],
                [TileType<TemplarRemainsTile6>(), 0],
                [TileType<TemplarRemainsTile1>(), WorldGen.genRand.NextBool() ? 1 : 3],
                [TileType<TemplarRemainsTile2>(), 1],
                [TileType<TemplarRemainsTile3>(), 1],
                [TileType<TemplarRemainsTile4>(), 1],
                [TileType<TemplarRemainsTile5>(), 1],
                [TileType<TemplarRemainsTile6>(), 1],
            ];

            remains = Helpers.MiscHelper.RandomizeList<int[]>(remains);

            for (int i = 0; i < 50; i++)
            {
                if (remains == null || remains.Count <= 0)
                    break;

                for (int k = -1; k <= 1; k += 2)
                {
                    if (remains == null || remains.Count <= 0)
                        break;

                    if (!WorldGen.genRand.NextBool(5))
                        continue;

                    int[] ID = remains[Main.rand.Next(remains.Count)];

                    int type = ID[0];
                    int style = ID[1];

                    WorldGen.PlaceObject(ruinedCampOrigin.X + 15 + (i * k), y, type, false, style);

                    remains.Remove(ID);
                }
            }
        }

        private readonly List<Point16> midBridgeSegments = new();
        void PlaceBridge(Mod mod, int segNum, Vector2 origin, Point16 bridgeDims, Point16 pillarDims, int bridgeID, bool noBridge = false)
        {
            int endNum = 500;
            if (Main.maxTilesX <= 5000 && RedeGen.bastionLeftSide)
                endNum -= 200;

            if (noBridge && bridgeID != 0)
            {
                for (int i = 0; i < segNum - 2; i++)
                {
                    if (RedeGen.bastionLeftSide ? origin.X < endNum : origin.X > Main.maxTilesX - endNum)
                        break;

                    origin.X += bridgeDims.X;
                    midBridgeSegments.Add(origin.ToPoint16());
                }
                return;
            }
            for (int i = 0; i < segNum; i++)
            {
                GenUtils.ClearTrees(new Vector2(bridgeDims.X * segNum, 24).ToPoint16(), origin.ToPoint16() - new Point16(0, 20));

                WorldUtils.Gen(origin.ToPoint() - new Point(10 - (bridgeDims.X * i), 40), new Shapes.Rectangle(bridgeDims.X + 20, 57), Actions.Chain(
                [
                        new Actions.SetLiquid(0, 0)
                ]));

                int extra = 0;
                if (i == 0)
                    extra = bridgeDims.X / 2;
                else if (i == segNum - 1)
                    extra = -bridgeDims.X / 2;
                WorldUtils.Gen(origin.ToPoint() + new Point((bridgeDims.X / 2) + (bridgeDims.X * i) + extra, 4), new Shapes.Mound(bridgeDims.X, 20), Actions.Chain(
                [
                        new Actions.ClearTile()
                ]));
                WorldUtils.Gen(origin.ToPoint() + new Point((bridgeDims.X / 2) + (bridgeDims.X * i) + extra, 4), new Shapes.Circle(bridgeDims.X, WorldGen.genRand.Next(7, 26)), Actions.Chain(
                [
                        new Actions.ClearTile()
                ]));
            }
            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/BlazingBastion/BastionBridgeLeft", origin.ToPoint16(), mod);
            PlaceBridgePillar(mod, origin, bridgeDims, pillarDims);
            bool specialPlaced = false;
            Point16 specialOrigin = origin.ToPoint16();

            for (int i = 0; i < segNum - 2; i++)
            {
                if (RedeGen.bastionLeftSide ? origin.X < endNum : origin.X > Main.maxTilesX - endNum)
                    break;

                origin.X += bridgeDims.X;
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionBridgeMid", origin.ToPoint16(), mod);
                PlaceBridgePillar(mod, origin, bridgeDims, pillarDims);

                midBridgeSegments.Add(origin.ToPoint16());

                if (bridgeID == 0 && !specialPlaced)
                {
                    specialOrigin = origin.ToPoint16() + new Point16(-33, -38);
                    specialPlaced = true;
                }
            }
            origin.X += bridgeDims.X;
            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/BlazingBastion/BastionBridgeRight", origin.ToPoint16(), mod);
            PlaceBridgePillar(mod, origin, bridgeDims, pillarDims);

            if (bridgeID == 0)
            {
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionWatchtower", specialOrigin, mod);

                RedeGen.BastionWatchtowerPoint = specialOrigin;

                if (RedeGen.bastionLeftSide)
                {
                    Point16 ballista = specialOrigin + new Point16(62, 14);
                    if (WorldGen.InWorld(ballista.X, ballista.Y))
                        WorldGen.KillTile(ballista.X, ballista.Y);
                }
                else
                {
                    Point16 ballista = specialOrigin + new Point16(40, 14);
                    if (WorldGen.InWorld(ballista.X, ballista.Y))
                        WorldGen.KillTile(ballista.X, ballista.Y);
                }
            }

        }

        static void PlaceBridgePillar(Mod mod, Vector2 origin, Point16 bridgeDims, Point16 pillarDims)
        {
            int pillarNum = WorldGen.genRand.Next(3, 7);
            for (int i = 0; i < pillarNum; i++)
            {
                Point16 pillarOrigin = new((int)origin.X + 15, (int)origin.Y + bridgeDims.Y + (pillarDims.Y * i));
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionBridgePillar", pillarOrigin, mod);
                if (i == pillarNum - 1)
                {
                    int randX = WorldGen.genRand.Next(pillarDims.X, pillarDims.X + 5);
                    int randY = WorldGen.genRand.Next(5, 11);
                    WorldUtils.Gen(pillarOrigin.ToPoint() + new Point(pillarDims.X, pillarDims.Y) - new Point(randX / 2, randY / 2), new Shapes.Circle(randX, randY), Actions.Chain(
                    [
                            new Actions.SetSlope((int)SlopeType.Solid),
                            new Actions.PlaceTile(TileID.Ash)
                    ]));
                }
            }
            for (int i = (int)origin.X; i < origin.X + bridgeDims.X; i++)
            {
                for (int j = (int)origin.Y - 20; j < origin.Y + bridgeDims.Y; j++)
                {
                    if (WorldGen.genRand.NextBool(10))
                        WorldGen.PlacePot(i, j - 1, 28, Main.rand.Next(13, 16));
                }
            }
        }

        public static void PlaceGodslayerChest(int x, int y)
        {
            int PlacementSuccess = WorldGen.PlaceChest(x, y, (ushort)TileType<GodslayerChestTile>(), false, 1);

            int[] SecondLoot = [
                ItemID.HellfireTreads, ItemID.MoltenCharm, ItemID.MoltenQuiver, ItemID.FireGauntlet, ItemID.FlameWings ];
            int[] PotionLoot = [
                ItemID.SpelunkerPotion, ItemID.FeatherfallPotion, ItemID.ManaRegenerationPotion, ItemID.ObsidianSkinPotion, ItemID.MagicPowerPotion, ItemID.InvisibilityPotion, ItemID.HunterPotion, ItemID.HeartreachPotion ];
            int[] PotionLoot2 = [
                ItemID.GravitationPotion, ItemID.ThornsPotion, ItemID.WaterWalkingPotion, ItemID.ObsidianSkinPotion, ItemID.BattlePotion, ItemID.TeleportationPotion, ItemID.InfernoPotion, ItemID.LifeforcePotion ];
            int[] PotionLoot3 = [
                ItemID.RecallPotion, ItemID.PotionOfReturn ];
            int[] TorchLoot = [
                ItemID.DemonTorch, ItemID.SpelunkerGlowstick ];

            if (PlacementSuccess >= 0)
            {
                int slot = 0;
                Chest chest = Main.chest[PlacementSuccess];

                chest.item[slot].SetDefaults(ItemType<UnholyBladeFragment>());
                chest.item[slot++].stack = 1;
                chest.item[slot].SetDefaults(ItemType<UnholyHiltFragment>());
                chest.item[slot++].stack = 1;

                chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, SecondLoot));
                chest.item[slot++].stack = 1;

                if (RedeHelper.GenChance(.33f))
                {
                    chest.item[slot].SetDefaults(ItemID.Dynamite);
                    chest.item[slot++].stack = 1;
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(ItemID.HellstoneBar);
                    chest.item[slot++].stack = WorldGen.genRand.Next(15, 30);
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(ItemID.HellfireArrow);
                    chest.item[slot++].stack = WorldGen.genRand.Next(50, 75);
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(ItemID.GreaterHealingPotion);
                    chest.item[slot++].stack = WorldGen.genRand.Next(15, 21);
                }
                if (RedeHelper.GenChance(.75f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, PotionLoot));
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
                if (RedeHelper.GenChance(.66f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, PotionLoot2));
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
                if (RedeHelper.GenChance(.33f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, PotionLoot3));
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
                if (RedeHelper.GenChance(.5f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, TorchLoot));
                    chest.item[slot++].stack = WorldGen.genRand.Next(15, 30);
                }
                chest.item[slot].SetDefaults(ItemID.GoldCoin);
                chest.item[slot++].stack = WorldGen.genRand.Next(2, 5);
            }
        }
        public static void MiniTower(Point origin)
        {
            Mod mod = Redemption.Instance;
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(255, 0, 0)] = TileType<ShinkiteBrickTile>(),
                [new Color(0, 255, 0)] = TileID.HellstoneBrick,
                [new Color(0, 0, 255)] = TileID.ObsidianBrick,
                [new Color(255, 0, 255)] = TileID.RedStucco,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };
            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(0, 255, 0)] = WallID.HellstoneBrickUnsafe,
                [new Color(0, 0, 255)] = WallID.ObsidianBrickUnsafe,
                [Color.Black] = -1
            };

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/MiniTower1");
            TexGenData texWalls = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/MiniTower1_Walls");
            TexGenData texSlopes = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/MiniTower1_Slopes");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWalls, colorToWall, null, texSlopes);
            gen.Generate(origin.X, origin.Y, true, false);

            for (int i = origin.X; i < origin.X + 12; i++)
            {
                for (int j = origin.Y; j < origin.Y + 30; j++)
                {
                    switch (Framing.GetTileSafely(i, j).TileType)
                    {
                        case TileID.RedStucco:
                            Framing.GetTileSafely(i, j).ClearTile();
                            WorldGen.PlaceTile(i, j, TileID.Platforms, true, false, -1, 13);
                            break;
                    }
                }
            }
            GenUtils.ObjectPlace(origin.X + 1, origin.Y + 26, TileID.ClosedDoor, 19);
            GenUtils.ObjectPlace(origin.X + 10, origin.Y + 26, TileID.ClosedDoor, 19);
            GenUtils.ObjectPlace(origin.X + 3, origin.Y + 19, TileID.Lamps, 23);
            GenUtils.ObjectPlace(origin.X + 8, origin.Y + 19, TileID.Lamps, 23);
            GenUtils.ObjectPlace(origin.X + 2, origin.Y + 7, TileID.Chairs, 16);
            GenUtils.ObjectPlace(origin.X + 9, origin.Y + 7, TileID.Chairs, 16, 1);
            GenUtils.ObjectPlace(origin.X + 3, origin.Y + 4, TileID.Torches, 7);
            GenUtils.ObjectPlace(origin.X + 8, origin.Y + 4, TileID.Torches, 7);
            WorldGen.AddBuriedChest(origin.X + 6, origin.Y + 6, 0, false, 4);
        }
        public static void BigHouse(Point origin)
        {
            Mod mod = Redemption.Instance;
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(255, 0, 0)] = TileType<ShinkiteBrickTile>(),
                [new Color(150, 0, 0)] = TileType<ShinkiteBeamTile>(),
                [new Color(0, 255, 0)] = TileID.HellstoneBrick,
                [new Color(0, 0, 255)] = TileID.ObsidianBrick,
                [new Color(255, 0, 255)] = TileID.RedStucco,
                [new Color(255, 255, 0)] = TileID.YellowStucco,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };
            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(255, 0, 0)] = WallType<ShinkiteBrickWallTile>(),
                [new Color(0, 255, 0)] = WallID.HellstoneBrickUnsafe,
                [new Color(0, 0, 255)] = WallID.ObsidianBrickUnsafe,
                [Color.Black] = -1
            };

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/House1");
            TexGenData texWalls = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/House1_Walls");
            TexGenData texSlopes = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/House1_Slopes");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWalls, colorToWall, null, texSlopes);
            gen.Generate(origin.X, origin.Y, true, false);

            for (int i = origin.X; i < origin.X + 24; i++)
            {
                for (int j = origin.Y; j < origin.Y + 31; j++)
                {
                    switch (Framing.GetTileSafely(i, j).TileType)
                    {
                        case TileID.RedStucco:
                            Framing.GetTileSafely(i, j).ClearTile();
                            WorldGen.PlaceTile(i, j, TileID.Platforms, true, false, -1, 13);
                            break;
                        case TileID.YellowStucco:
                            Framing.GetTileSafely(i, j).ClearTile();
                            WorldGen.PlaceTile(i, j, TileID.Platforms, true, false, -1, 13);
                            WorldGen.SlopeTile(i, j, 2);
                            break;
                    }
                }
            }
            GenUtils.ObjectPlace(origin.X + 2, origin.Y + 27, TileID.ClosedDoor, 19);
            GenUtils.ObjectPlace(origin.X + 15, origin.Y + 27, TileID.ClosedDoor, 19);
            GenUtils.ObjectPlace(origin.X + 14, origin.Y + 17, TileID.ClosedDoor, 19);
            GenUtils.ObjectPlace(origin.X + 5, origin.Y + 29, TileID.Bookcases, 4);
            GenUtils.ObjectPlace(origin.X + 11, origin.Y + 29, TileID.WorkBenches, 14);
            GenUtils.ObjectPlace(origin.X + 10, origin.Y + 29, TileID.Chairs, 16, 1);
            GenUtils.ObjectPlace(origin.X + 8, origin.Y + 22, TileID.Candelabras, 25);
            GenUtils.ObjectPlace(origin.X + 19, origin.Y + 19, TileID.Beds, 8);
            GenUtils.ObjectPlace(origin.X + 19, origin.Y + 15, TileID.HangingLanterns, 32);
            GenUtils.ObjectPlace(origin.X + 7, origin.Y + 13, TileID.Pianos, 15);
            GenUtils.ObjectPlace(origin.X + 12, origin.Y + 12, TileID.Tables, 13);
            GenUtils.ObjectPlace(origin.X + 10, origin.Y + 12, TileID.Chairs, 16, 1);
            GenUtils.ObjectPlace(origin.X + 8, origin.Y + 5, TileID.PotsSuspended, 8);
            GenUtils.ObjectPlace(origin.X + 12, origin.Y + 10, TileID.Candles, 25);
            GenUtils.ObjectPlace(origin.X + 18, origin.Y + 29, TileID.Campfire, 2);
            GenUtils.ObjectPlace(origin.X + 11, origin.Y + 16, TileID.Banners, WorldGen.genRand.Next(14, 22));
            GenUtils.ObjectPlace(origin.X + 12, origin.Y + 25, TileID.Painting3X2, WorldGen.genRand.NextBool(2) ? 0 : WorldGen.genRand.Next(16, 18));
        }
        public static void House(Point origin)
        {
            Mod mod = Redemption.Instance;
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(255, 0, 0)] = TileType<ShinkiteBrickTile>(),
                [new Color(0, 255, 0)] = TileID.HellstoneBrick,
                [new Color(0, 0, 255)] = TileID.ObsidianBrick,
                [new Color(255, 0, 255)] = TileID.RedStucco,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };
            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(255, 0, 0)] = WallType<ShinkiteBrickWallTile>(),
                [new Color(0, 255, 0)] = WallID.HellstoneBrickUnsafe,
                [new Color(0, 0, 255)] = WallID.ObsidianBrickUnsafe,
                [Color.Black] = -1
            };

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/House2");
            TexGenData texWalls = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/House2_Walls");
            TexGenData texSlopes = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/House2_Slopes");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWalls, colorToWall, null, texSlopes);
            gen.Generate(origin.X, origin.Y, true, false);

            for (int i = origin.X; i < origin.X + 19; i++)
            {
                for (int j = origin.Y; j < origin.Y + 21; j++)
                {
                    switch (Framing.GetTileSafely(i, j).TileType)
                    {
                        case TileID.RedStucco:
                            Framing.GetTileSafely(i, j).ClearTile();
                            WorldGen.PlaceTile(i, j, TileID.Platforms, true, false, -1, 13);
                            break;
                    }
                }
            }
            GenUtils.ObjectPlace(origin.X + 2, origin.Y + 17, TileID.ClosedDoor, 19);
            GenUtils.ObjectPlace(origin.X + 16, origin.Y + 17, TileID.ClosedDoor, 19);
            GenUtils.ObjectPlace(origin.X + 9, origin.Y + 19, TileID.Tables, 13);
            GenUtils.ObjectPlace(origin.X + 7, origin.Y + 19, TileID.Chairs, 16, 1);
            GenUtils.ObjectPlace(origin.X + 11, origin.Y + 19, TileID.Chairs, 16);
            GenUtils.ObjectPlace(origin.X + 9, origin.Y + 17, TileID.Candles, 25);
            GenUtils.ObjectPlace(origin.X + 4, origin.Y + 12, TileID.Lamps, 23);
            GenUtils.ObjectPlace(origin.X + 14, origin.Y + 12, TileID.Lamps, 23);
            GenUtils.ObjectPlace(origin.X + 9, origin.Y + 5, TileID.Chandeliers, 32);
            GenUtils.ObjectPlace(origin.X + 5, origin.Y + 12, TileID.GrandfatherClocks, 17);
            GenUtils.ObjectPlace(origin.X + 12, origin.Y + 12, TileID.Benches, 10);
            GenUtils.ObjectPlace(origin.X + 5, origin.Y + 14, TileID.Banners, WorldGen.genRand.Next(14, 22));
            GenUtils.ObjectPlace(origin.X + 13, origin.Y + 14, TileID.Banners, WorldGen.genRand.Next(14, 22));
            if (WorldGen.genRand.NextBool(2))
                GenUtils.ObjectPlace(origin.X + 9, origin.Y + 8, TileID.Painting3X2, WorldGen.genRand.NextBool(2) ? 0 : WorldGen.genRand.Next(16, 18));
        }
    }
}