using Redemption.Base;
using Redemption.Items.Lore;
using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Furniture.SlayerShip;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.HM.Ranged;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.Items.Weapons.HM.Summon;
using Redemption.Tiles.Containers;
using Redemption.Tiles.Furniture.SlayerShip;
using Redemption.Tiles.Tiles;
using Redemption.Walls;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Redemption.WorldGeneration
{
    public class SlayerShipClear : MicroBiome
    {
        public override bool Place(Point origin, StructureMap structures)
        {
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            GenUtils.ClearTrees(new Point16(133, 58), origin);

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShipClear");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile);
            gen.Generate(origin.X, origin.Y, true, false);

            return true;
        }
    }
    public class SlayerShip : MicroBiome
    {
        public static List<int> holochestMainLoot;
        public static List<int> holochestDatalogLoot;
        public static int holochestDatalogRand;
        public override bool Place(Point origin, StructureMap structures)
        {
            Mod mod = Redemption.Instance;
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(0, 255, 255)] = TileType<SlayerShipPanelTile>(),
                [new Color(255, 255, 0)] = TileType<JunkMetalTile>(),
                [new Color(100, 100, 100)] = TileType<MetalSupportBeamTile>(),
                [new Color(220, 255, 255)] = TileType<HalogenLampTile>(),
                [new Color(255, 0, 255)] = TileType<ShipGlassTile>(),
                [new Color(255, 0, 0)] = TileType<ElectricHazardTile>(),
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(0, 255, 0)] = WallType<SlayerShipPanelWallTile>(),
                [new Color(255, 0, 0)] = WallType<JunkMetalWall>(),
                [new Color(0, 0, 255)] = WallType<DangerTapeWallTile>(),
                [Color.Black] = -1
            };

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShip");
            TexGenData texWalls = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShipWalls");
            TexGenData texSlopes = TexGen.GetTextureForGen("Redemption/WorldGeneration/SlayerShipSlopes");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWalls, colorToWall, null, texSlopes);
            gen.Generate(origin.X, origin.Y, true, false);


            WorldGen.PlaceObject(origin.X + 91, origin.Y + 27, (ushort)TileType<SlayerChairTile>(), false, WorldGen.genRand.Next(4));
            WorldGen.PlaceObject(origin.X + 84, origin.Y + 36, (ushort)TileType<SlayerFabricatorTile>());
            WorldGen.PlaceObject(origin.X + 103, origin.Y + 50, (ushort)TileType<CyberTeleporterTile>());

            WorldGen.PlaceObject(origin.X + 94, origin.Y + 27, (ushort)TileType<CyberWorkBenchTile>());
            WorldGen.PlaceObject(origin.X + 94, origin.Y + 26, (ushort)TileType<CyberTechTile>());
            WorldGen.PlaceObject(origin.X + 100, origin.Y + 27, (ushort)TileType<CyberClockTile>());

            WorldGen.PlaceObject(origin.X + 63, origin.Y + 48, (ushort)TileType<CyberTableTile>());
            WorldGen.PlaceObject(origin.X + 65, origin.Y + 48, (ushort)TileType<CyberChairTile>());
            WorldGen.PlaceObject(origin.X + 63, origin.Y + 46, (ushort)TileType<CyberDeskLampTile>());

            WorldGen.PlaceObject(origin.X + 56, origin.Y + 48, (ushort)TileType<CyberTableTile>());
            WorldGen.PlaceObject(origin.X + 54, origin.Y + 48, (ushort)TileType<CyberChairTile>(), direction: 1);
            WorldGen.PlaceObject(origin.X + 56, origin.Y + 46, (ushort)TileType<CyberCandleTile>());

            holochestMainLoot = new List<int> {
                ItemType<HyperTechRevolvers>(), ItemType<CyberChakram>(), ItemType<AndroidHologram>(), ItemType<Biocontainer>(), ItemType<GlobalDischarge>(), ItemType<MortalCoil>()
            };
            holochestDatalogLoot = new List<int> {
                ItemType<Datalog>(), ItemType<Datalog2>(), ItemType<Datalog3>(), ItemType<Datalog4>()
            };
            holochestDatalogRand = Main.rand.Next(6);
            ShipChest(origin.X + 45, origin.Y + 44);
            ShipChest(origin.X + 52, origin.Y + 48, 1);
            ShipChest(origin.X + 81, origin.Y + 39, 2);
            ShipChest(origin.X + 101, origin.Y + 39, 3);
            ShipChest(origin.X + 53, origin.Y + 41, 4);
            ShipChest(origin.X + 55, origin.Y + 41, 5);
            ShipChest(origin.X + 58, origin.Y + 41, 6);
            ShipChest(origin.X + 60, origin.Y + 41, 7);
            ShipChest(origin.X + 108, origin.Y + 50, 8);
            GenVars.structures.AddProtectedStructure(new Rectangle(origin.X, origin.Y, 133, 58));
            return true;
        }
        public static void ShipChest(int x, int y, int id = 0)
        {
            int PlacementSuccess = WorldGen.PlaceChest(x, y, (ushort)TileType<HolochestTile>(), false, 1);

            int[] HoloChestLoot = new int[]
                {   ItemType<Datalog5>(),
                    ItemType<Datalog6>(),
                    ItemType<Datalog7>(),
                    ItemType<Datalog8>(),
                    ItemType<Datalog9>(),
                    ItemType<Datalog10>(),
                    ItemType<Datalog11>(),
                    ItemType<Datalog12>(),
                    ItemType<Datalog13>(),
                    ItemType<Datalog14>(),
                    ItemType<Datalog15>(),
                    ItemType<Datalog16>(),
                    ItemType<Datalog17>(),
                    ItemType<Datalog18>(),
                    ItemType<Datalog19>(),
                    ItemType<Datalog20>(),
                    ItemType<Datalog21>(),
                    ItemType<Datalog22>(),
                    ItemType<Datalog24>(),
                    ItemType<Datalog25>(),
                    ItemType<Datalog26>(),
                    ItemType<Datalog27>(),
                    ItemType<Datalog28>()
            };
            int[] HoloChestLoot2 = new int[]
            {   ItemType<ScrapMetal>(),
                ItemType<AIChip>(),
                ItemType<Capacitor>(),
                ItemType<Plating>()
            };
            if (PlacementSuccess >= 0)
            {
                Chest chest = Main.chest[PlacementSuccess];

                Item item0 = chest.item[0];
                UnifiedRandom genRand0 = WorldGen.genRand;
                int[] array0 = new int[]
                { ItemType<HyperTechRevolvers>(), ItemType<CyberChakram>(), ItemType<AndroidHologram>(), ItemType<Biocontainer>(), ItemType<GlobalDischarge>(), ItemType<MortalCoil>() };

                if (holochestMainLoot == null || holochestMainLoot.Count == 0)
                {
                    item0.SetDefaults(Utils.Next(genRand0, array0), false);
                    item0.Prefix(-1);
                }
                else
                {
                    int ID = holochestMainLoot[Main.rand.Next(0, holochestMainLoot.Count)];
                    item0.SetDefaults(ID, false);
                    item0.Prefix(-1);
                    holochestMainLoot.Remove(ID);
                }

                chest.item[1].SetDefaults(Utils.Next(WorldGen.genRand, HoloChestLoot2));
                chest.item[1].stack = WorldGen.genRand.Next(1, 3);

                chest.item[2].SetDefaults(Utils.Next(WorldGen.genRand, HoloChestLoot2));
                chest.item[2].stack = WorldGen.genRand.Next(1, 3);

                chest.item[3].SetDefaults(ItemType<CarbonMyofibre>());
                chest.item[3].stack = WorldGen.genRand.Next(8, 12);

                if (id < holochestDatalogRand || holochestDatalogLoot == null || holochestDatalogLoot.Count == 0)
                    chest.item[4].SetDefaults(Utils.Next(WorldGen.genRand, HoloChestLoot));
                else
                {
                    int ID = holochestDatalogLoot[Main.rand.Next(0, holochestDatalogLoot.Count)];
                    chest.item[4].SetDefaults(ID, false);
                    holochestDatalogLoot.Remove(ID);
                }
                if (WorldGen.genRand.NextBool(2))
                {
                    chest.item[5].SetDefaults(ItemType<EnergyCell>());
                    chest.item[5].stack = WorldGen.genRand.Next(2, 5);
                }
            }
        }
    }
}
