using Redemption.Base;
using Redemption.Globals;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Single;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Donator.gtoktas;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Tools.PreHM;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Usable.Summons;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.NPCs.Bastion.Skivix;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.NPCs.Bosses.KSIII.Friendly;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.NPCs.PreHM;
using Redemption.NPCs.Templar;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Bars;
using Redemption.Tiles.Containers;
using Redemption.Tiles.Furniture.ElderWood;
using Redemption.Tiles.Furniture.Lab;
using Redemption.Tiles.Furniture.Misc;
using Redemption.Tiles.Furniture.Templar;
using Redemption.Tiles.Natural;
using Redemption.Tiles.Natural.SpiritCorpses;
using Redemption.Tiles.Ores;
using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Redemption.Tiles.Trees;
using Redemption.Walls;
using SubworldLibrary;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;

namespace Redemption.WorldGeneration
{
    public class RedeGen : ModSystem
    {
        public static bool dragonLeadSpawn;
        public static bool cryoCrystalSpawn;
        public static bool shinkiteSpawn;
        public static bool templarSpawn;
        public static bool corpseCheck;
        public static bool bastionLeftSide;
        public static int clearTilesTimer;

        public static bool lidenAtHomeWorld;

        public static Point16 newbCavePoint;
        public static Point16 gathicPortalPoint;
        public static Point16 slayerShipPoint;
        public static Point16 HallOfHeroesPoint;
        public static Point16 LabPoint;
        public static Point16 BastionPoint;
        public static Point16 GoldenGatewayPoint;
        public static Point16 JoShrinePoint;
        public static Point16 SpiritAssassinPoint;
        public static Point16 SpiritCommonGuardPoint;
        public static Point16 SpiritOldManPoint;
        public static Point16 HangingTiedPoint;
        public static Point16 SpiritOldLadyPoint;
        public static Point16 SpiritDruidPoint;
        public static Point16 DemonFortPoint;
        public static Point16 ImpHutPoint;
        public static Point16 TemplarPoint;
        public static Point16 RuinedCampPoint;
        public static Point16 BastionWatchtowerPoint;

        public override void ClearWorld()
        {
            cryoCrystalSpawn = false;
            dragonLeadSpawn = false;
            shinkiteSpawn = false;
            templarSpawn = false;
            bastionLeftSide = false;
            newbCavePoint = Point16.Zero;
            gathicPortalPoint = Point16.Zero;
            slayerShipPoint = Point16.Zero;
            HallOfHeroesPoint = Point16.Zero;
            LabPoint = Point16.Zero;
            BastionPoint = Point16.Zero;
            GoldenGatewayPoint = Point16.Zero;
            JoShrinePoint = Point16.Zero;
            SpiritAssassinPoint = Point16.Zero;
            SpiritCommonGuardPoint = Point16.Zero;
            SpiritOldManPoint = Point16.Zero;
            HangingTiedPoint = Point16.Zero;
            SpiritOldLadyPoint = Point16.Zero;
            SpiritDruidPoint = Point16.Zero;
            DemonFortPoint = Point16.Zero;
            ImpHutPoint = Point16.Zero;
            TemplarPoint = Point16.Zero;
            RuinedCampPoint = Point16.Zero;
            BastionWatchtowerPoint = Point16.Zero;
            corpseCheck = false;

            lidenAtHomeWorld = false;
        }
        public override void PostWorldGen()
        {
            bool buddingBolinePlaced = false;
            for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
            {
                Chest chest = Main.chest[chestIndex];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX == 10 * 36)
                {
                    if (chest.item[1].type != ItemID.LivingMahoganyLeafWand && chest.item[1].type != ItemID.LivingMahoganyWand && chest.item[1].type != ItemID.BeeMinecart && chest.item[1].type != ItemID.Seaweed && (!buddingBolinePlaced || WorldGen.genRand.NextBool(3)))
                    {
                        chest.item[1].SetDefaults(ItemType<BuddingBoline>());
                        chest.item[1].Prefix(-1);
                        buddingBolinePlaced = true;
                    }
                }
            }
            bool seaEmblemPlaced = false;
            for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
            {
                Chest chest = Main.chest[chestIndex];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX == 17 * 36)
                {
                    if (!seaEmblemPlaced || WorldGen.genRand.NextBool(5))
                    {
                        chest.item[1].SetDefaults(ItemType<GildedSeaEmblem>());
                        chest.item[1].Prefix(-1);
                        seaEmblemPlaced = true;
                    }
                }
            }
            bool wickerManPlaced = false;
            for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
            {
                Chest chest = Main.chest[chestIndex];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX == 0)
                {
                    if (chest.item[1].type != ItemID.HerbBag && chest.item[1].type != ItemID.CanOfWorms && (!wickerManPlaced || WorldGen.genRand.NextBool(10)))
                    {
                        chest.item[1].SetDefaults(ItemType<WickerMan>());
                        chest.item[1].Prefix(-1);
                        wickerManPlaced = true;
                    }
                }
            }
            bool devilsPactPlaced = false;
            for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
            {
                Chest chest = Main.chest[chestIndex];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX == 4 * 36)
                {
                    if (!devilsPactPlaced || WorldGen.genRand.NextBool(7))
                    {
                        chest.item[0].SetDefaults(ItemType<DevilsPact>());
                        chest.item[0].Prefix(-1);
                        devilsPactPlaced = true;
                    }
                }
            }
            bool waterSconcePlaced = false;
            for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
            {
                Chest chest = Main.chest[chestIndex];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX == 2 * 36)
                {
                    if (chest.item[1].type != ItemID.ShadowKey && (!waterSconcePlaced || WorldGen.genRand.NextBool(7)))
                    {
                        chest.item[1].SetDefaults(ItemType<WaterSconce>());
                        chest.item[1].Prefix(-1);
                        waterSconcePlaced = true;
                    }
                }
            }
            bool cloudCallerPlaced = false;
            for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
            {
                Chest chest = Main.chest[chestIndex];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX == 13 * 36)
                {
                    if (!cloudCallerPlaced || WorldGen.genRand.NextBool(7))
                    {
                        for (int inventoryIndex = 0; inventoryIndex < 40; inventoryIndex++)
                        {
                            if (chest.item[inventoryIndex].type == ItemID.None)
                            {
                                chest.item[inventoryIndex].SetDefaults(ItemType<CloudCallersTalisman>());
                                cloudCallerPlaced = true;
                                break;
                            }
                        }
                    }
                }
            }
            bool spiderBootsPlaced = false;
            for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
            {
                Chest chest = Main.chest[chestIndex];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX == 15 * 36)
                {
                    if (!spiderBootsPlaced || WorldGen.genRand.NextBool())
                    {
                        chest.item[0].SetDefaults(ItemType<SpiderBoots>());
                        chest.item[0].Prefix(-1);
                        spiderBootsPlaced = true;
                    }
                }
            }
            if (Main.remixWorld)
            {
                for (int i = 0; i < Main.maxTilesX; i++)
                {
                    for (int j = 0; j < Main.maxTilesY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.TileType == TileType<ElectricHazardTile>())
                            tile.TileType = (ushort)TileType<RedLaserTile>();
                        else if (tile.TileType == TileType<RedLaserTile>())
                            tile.TileType = (ushort)TileType<ElectricHazardTile>();
                    }
                }
            }

            #region The Funnies
            if (RedeConfigServer.Instance.FunniSpiders)
            {
                for (int i = 0; i < Main.maxTilesX; i++)
                {
                    for (int j = 0; j < Main.maxTilesY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.TileType is TileID.Stone)
                            tile.TileType = (ushort)TileType<InfestedStoneTile>();
                    }
                }
            }
            if (RedeConfigServer.Instance.FunniWasteland)
            {
                bool placed = false;
                int attempts = 0;
                while (!placed && attempts++ < 100000)
                {
                    int placeX = WorldGen.genRand.Next((int)(Main.maxTilesX * .2f), (int)(Main.maxTilesX * .8f));

                    int placeY = (int)Main.worldSurface - 180;

                    if (placeX > Main.spawnTileX - 200 && placeX < Main.spawnTileX + 200)
                        continue;
                    // We go down until we hit a solid tile or go under the world's surface
                    while (!WorldGen.SolidTile(placeX, placeY) && placeY <= Main.worldSurface)
                    {
                        placeY++;
                    }
                    // If we went under the world's surface, try again
                    if (placeY > Main.worldSurface)
                        continue;
                    Tile tile = Framing.GetTileSafely(placeX, placeY);
                    if (!TileID.Sets.Conversion.Grass[tile.TileType] && !TileID.Sets.Conversion.Sand[tile.TileType] && !TileID.Sets.Conversion.Ice[tile.TileType] && tile.TileType != TileID.SnowBlock)
                        continue;
                    if (!CheckFlat(placeX, placeY, 2, 0))
                        continue;

                    Vector2 origin = new(placeX, placeY);

                    bool fail = false;
                    for (int x = -44; x <= 44; x++)
                    {
                        for (int y = -44; y <= 44; y++)
                        {
                            Point tileToWarhead = origin.ToPoint();
                            int type = Main.tile[tileToWarhead.X + x, tileToWarhead.Y + y].TileType;
                            if (Main.tile[tileToWarhead.X + x, tileToWarhead.Y + y] != null && Main.tile[tileToWarhead.X + x, tileToWarhead.Y + y].HasTile)
                            {
                                if (Main.tileDungeon[type] || type == 88 || type == 21 || type == 26 || type == 107 || type == 108 || type == 111 || type == 226 || type == 237 || type == 221 || type == 222 || type == 223 || type == 211)
                                    fail = true;
                                if (!TileLoader.CanExplode(tileToWarhead.X + x, tileToWarhead.Y + y))
                                    fail = true;
                            }
                        }
                    }
                    if (fail)
                        continue;

                    ConversionHandler.ConvertWasteland(origin * 16, 287);
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.NukeExplosion);
                    placed = true;
                }
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    RedeBossDowned.nukeDropped = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (RedeConfigServer.Instance.FunniAllWasteland)
            {
                for (int i = 0; i < Main.maxTilesX; i++)
                {
                    for (int j = 0; j < Main.maxTilesY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile || tile.WallType != WallID.None)
                            WorldGen.Convert(i, j, BleachedSolution_Proj.ConversionType, 1);

                        if (tile.HasTile)
                        {
                            if (tile.TileType != TileType<IrradiatedCorruptGrassTile>() && tile.TileType != TileType<IrradiatedCrimsonGrassTile>())
                                WorldGen.KillTile(i, j, true);
                            else if (Framing.GetTileSafely(i, j - 1).TileType != TileType<IrradiatedCorruptGrassTile>() && Framing.GetTileSafely(i, j - 1).TileType != TileType<IrradiatedCrimsonGrassTile>())
                                WorldGen.KillTile(i, j - 1, true);
                            if (j < (int)(Main.maxTilesY * .4f))
                                WorldGen.SpreadGrass(i, j, TileType<IrradiatedDirtTile>(), TileType<IrradiatedGrassTile>(), true, tile.BlockColorAndCoating());
                            ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                            if (tile2 != null)
                            {
                                for (int v = 0; v < 5; v++)
                                    tile2.RandomUpdate(i, j);
                            }
                        }
                    }
                }
                Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/AllWastelandHouse", Mod);
                Point16 house = new(Main.spawnTileX - (dims.X / 2), Main.spawnTileY - 15);
                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/AllWastelandHouse", house, Mod);
                for (int i = house.X - 1; i < house.X + dims.X + 1; i++)
                {
                    for (int j = house.Y - 1; j < house.Y + dims.Y; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile && tile.TileType is TileID.Trees or TileID.VanityTreeSakura or TileID.VanityTreeYellowWillow)
                            WorldGen.KillTile(i, j, noItem: true);
                    }
                }
                int guide = NPC.FindFirstNPC(NPCID.Guide);
                if (guide != -1)
                    Main.npc[guide].active = false;
                int num = NPC.NewNPC(new EntitySource_WorldGen(), (Main.spawnTileX + 5) * 16, Main.spawnTileY * 16, NPCType<TBot>());
                Main.npc[num].homeTileX = Main.spawnTileX + 5;
                Main.npc[num].homeTileY = Main.spawnTileY;
                Main.npc[num].direction = 1;
                Main.npc[num].homeless = true;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    lidenAtHomeWorld = true;
                    RedeBossDowned.nukeDropped = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }
            }
            else if (RedeConfigServer.Instance.FunniAncient)
            {
                for (int i = 0; i < Main.maxTilesX; i++)
                {
                    for (int j = 0; j < Main.maxTilesY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile)
                        {
                            if (tile.TileType is TileID.Grass)
                                tile.TileType = (ushort)TileType<AncientGrassTile>();
                            if (tile.TileType is TileID.Dirt)
                                tile.TileType = (ushort)TileType<AncientDirtTile>();
                            if (tile.TileType is TileID.GoldCoinPile)
                                tile.TileType = (ushort)TileType<AncientGoldCoinPileTile>();
                            if (tile.TileType is TileID.WoodBlock)
                                tile.TileType = (ushort)TileType<ElderWoodTile>();
                            if (TileID.Sets.Conversion.Moss[tile.TileType])
                                tile.TileType = (ushort)TileType<GathicGladestoneTile>();
                            if (tile.TileType == TileID.Stone || tile.TileType == TileType<InfestedStoneTile>())
                                tile.TileType = (ushort)TileType<GathicStoneTile>();
                            if (tile.TileType is TileID.GrayBrick)
                                tile.TileType = (ushort)TileType<GathicStoneBrickTile>();

                            if (tile.TileType != TileID.CorruptGrass && tile.TileType != TileID.CrimsonGrass && tile.TileType != TileID.JungleGrass && tile.TileType != TileID.MushroomGrass)
                                WorldGen.KillTile(i, j, true);
                            WorldGen.SpreadGrass(i, j, TileType<AncientDirtTile>(), TileType<AncientGrassTile>(), true, tile.BlockColorAndCoating());
                            ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                            if (tile2 != null)
                            {
                                for (int v = 0; v < 20; v++)
                                    tile2.RandomUpdate(i, j);
                            }
                            if (!Framing.GetTileSafely(i, j - 1).HasTile)
                            {
                                if (WorldGen.genRand.NextBool(30))
                                    GenUtils.PlaceSkeletalRemains(i, j);
                            }
                        }
                        if (tile.WallType is WallID.DirtUnsafe or WallID.DirtUnsafe1 or WallID.DirtUnsafe2 or WallID.DirtUnsafe3 or WallID.DirtUnsafe4 or WallID.Cave6Unsafe)
                            tile.WallType = (ushort)WallType<AncientDirtWallTile>();
                        if (tile.WallType is WallID.Wood)
                            tile.WallType = (ushort)WallType<ElderWoodWallTile>();
                        if (tile.WallType == WallID.Stone)
                            tile.WallType = (ushort)WallType<GathicStoneWallTile>();
                        if (tile.WallType == WallID.GrayBrick)
                            tile.WallType = (ushort)WallType<GathicStoneBrickWallTile>();
                    }
                }
                for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 4E-05); k++)
                {
                    int xAxis = WorldGen.genRand.Next(15, Main.maxTilesX - 15);
                    int yAxis = WorldGen.genRand.Next(15, (int)(Main.maxTilesY * .9f));
                    for (int DecoX = xAxis; DecoX < xAxis + 30; DecoX++)
                    {
                        for (int DecoY = yAxis; DecoY < yAxis + 30; DecoY++)
                        {
                            ushort type = Framing.GetTileSafely(DecoX, DecoY).TileType;
                            if ((type == TileType<GathicStoneTile>() || type == TileType<GathicGladestoneTile>() || type == TileType<GathicGladestoneBrickTile>() || type == TileType<GathicStoneBrickTile>()) && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                            {
                                if (!WorldGen.genRand.NextBool(3))
                                {
                                    switch (WorldGen.genRand.Next(3))
                                    {
                                        default:
                                            WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<GloomShroomFoliage>(), true, WorldGen.genRand.Next(5));
                                            break;
                                        case 1:
                                            WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<GloomShroomFoliage2>(), true, WorldGen.genRand.Next(3));
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }

                int guide = NPC.FindFirstNPC(NPCID.Guide);
                if (guide != -1)
                    Main.npc[guide].active = false;
                int num = NPC.NewNPC(new EntitySource_WorldGen(), (Main.spawnTileX + 5) * 16, Main.spawnTileY * 16, NPCType<Fallen>());
                Main.npc[num].homeTileX = Main.spawnTileX + 5;
                Main.npc[num].homeTileY = Main.spawnTileY;
                Main.npc[num].direction = 1;
                Main.npc[num].homeless = true;
            }
            if (RedeConfigServer.Instance.FunniJanitor)
            {
                for (int i = 0; i < Main.maxTilesX; i++)
                {
                    for (int j = 0; j < Main.maxTilesY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile)
                        {
                            if (tile.TileType == TileType<LabPlatingTileUnsafe>())
                                tile.TileType = (ushort)TileType<LabPlatingTile>();
                            if (tile.TileType == TileType<XenomiteShardTile>() || tile.TileType == TileType<HardenedSludgeTile>() || tile.TileType == TileType<BlackHardenedSludgeTile>() || tile.TileType == TileType<InfectedCorpse1Tile>() || tile.TileType == TileType<InfectedCorpse2Tile>() || tile.TileType == TileType<InfectedCorpse3Tile>())
                                WorldGen.KillTile(i, j, noItem: true);

                            if (tile.TileType == TileType<OpenVentTile>())
                            {
                                WorldGen.KillTile(i, j, noItem: true);
                                WorldGen.PlaceTile(i + 1, j, TileType<LargeVentTile>());
                            }
                            if (tile.TileType == TileType<BrokenLabBackDoorTile>())
                            {
                                WorldGen.KillTile(i, j, noItem: true);
                                WorldGen.PlaceTile(i + 1, j + 3, TileType<LabBackDoorTile>());
                            }
                        }
                        if (tile.WallType == WallType<HardenedSludgeWallTile>() || tile.WallType == WallType<BlackHardenedSludgeWallTile>())
                            tile.WallType = (ushort)WallType<LabPlatingWallTileUnsafe>();

                        if (tile.WallType == WallType<LabPlatingWallTileUnsafe>())
                            tile.WallType = (ushort)WallType<LabPlatingWallTile>();
                        if (tile.WallType == WallType<DangerTapeWallTile>())
                            tile.WallType = (ushort)WallType<DangerTapeWall2Tile>();

                        if (tile.TileType == TileType<LabTubeTile>() || tile.TileType == TileType<LabTankTile>())
                            Framing.GetTileSafely(i, j).TileColor = PaintID.CyanPaint;
                    }
                }
            }
            #endregion
        }
        public override void PostUpdateWorld()
        {
            if (SubworldSystem.Current != null)
                return;
            if (NPC.downedBoss3 && !dragonLeadSpawn && !cryoCrystalSpawn)
            {
                if (RedeWorld.GetAlignment() >= 0)
                {
                    cryoCrystalSpawn = true;
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GoodSkeletron");
                        if (Main.netMode == NetmodeID.Server)
                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.LightBlue);
                        else if (Main.netMode == NetmodeID.SinglePlayer)
                            Main.NewText(Language.GetTextValue(status), Color.LightBlue);

                        for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 0.01f); k++)
                        {
                            int i2 = WorldGen.genRand.Next(200, Main.maxTilesX - 200);
                            int j2 = WorldGen.genRand.Next((int)Main.worldSurface, (int)(Main.maxTilesY * .7f));
                            int tileUp = Framing.GetTileSafely(i2, j2 - 1).TileType;
                            int tileDown = Framing.GetTileSafely(i2, j2 + 1).TileType;
                            int tileLeft = Framing.GetTileSafely(i2 - 1, j2).TileType;
                            int tileRight = Framing.GetTileSafely(i2 + 1, j2).TileType;
                            if (!Framing.GetTileSafely(i2, j2).HasTile &&
                                (TileID.Sets.Conversion.Ice[tileUp] || TileID.Sets.Conversion.Ice[tileDown] || TileID.Sets.Conversion.Ice[tileLeft] || TileID.Sets.Conversion.Ice[tileRight]))
                            {
                                WorldGen.PlaceObject(i2, j2, TileType<CryoCrystalTile>(), true);
                                NetMessage.SendObjectPlacement(-1, i2, j2, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                            }
                        }

                        for (int i = 0; i < Main.maxTilesX; i++)
                        {
                            for (int j = 0; j < Main.maxTilesY; j++)
                            {
                                Tile tile = Framing.GetTileSafely(i, j);
                                if (tile.TileType == TileType<DragonLeadOre2Tile>())
                                    tile.TileType = TileID.Stone;
                            }
                        }
                    });
                }
                else
                {
                    dragonLeadSpawn = true;
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.BadSkeletron");
                        if (Main.netMode == NetmodeID.Server)
                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.Orange);
                        else if (Main.netMode == NetmodeID.SinglePlayer)
                            Main.NewText(Language.GetTextValue(status), Color.Orange);

                        for (int i = 0; i < Main.maxTilesX; i++)
                        {
                            for (int j = 0; j < Main.maxTilesY; j++)
                            {
                                Tile tile = Framing.GetTileSafely(i, j);
                                if (tile.TileType == TileType<DragonLeadOre2Tile>())
                                    tile.TileType = (ushort)TileType<DragonLeadOreTile>();
                            }
                        }
                    });
                }
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }

            if (clearTilesTimer > 0)
            {
                if (clearTilesTimer == 1)
                {
                    foreach (Item item in Main.ActiveItems)
                    {
                        if (item.Hitbox.Intersects(new Rectangle((TemplarPoint.X - 300) * 16, (TemplarPoint.Y + 100) * 16, 600 * 16, 200 * 16)))
                        {
                            item.TurnToAir(true);
                            item.active = false;
                        }
                        if (item.Hitbox.Intersects(new Rectangle((BastionPoint.X - 16) * 16, (BastionPoint.Y - 16) * 16, 206 * 16, 161 * 16)))
                        {
                            item.TurnToAir(true);
                            item.active = false;
                        }
                    }
                }
                clearTilesTimer--;
            }
            if (RedeBossDowned.GoldenGateway && !templarSpawn)
            {
                RedeGlobalTile.DisableTileDrops = true;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    // Place Colosseum
                    Vector2 arenaOrigin = new(ImpHutPoint.X - 42, ImpHutPoint.Y + 32);
                    Point16 size = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BastionColosseum", Mod);

                    while (!WorldGen.InWorld(Main.maxTilesX / 2, (int)arenaOrigin.Y + size.Y))
                    {
                        arenaOrigin.Y--;
                    }
                    if (bastionLeftSide)
                    {
                        while (!WorldGen.InWorld((int)arenaOrigin.X + size.X, (int)arenaOrigin.Y))
                        {
                            arenaOrigin.X--;
                        }
                    }
                    else
                    {
                        while (!WorldGen.InWorld((int)arenaOrigin.X, (int)arenaOrigin.Y))
                        {
                            arenaOrigin.X++;
                        }
                    }
                    StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BastionColosseum", arenaOrigin.ToPoint16(), Mod);
                    for (int x = (int)arenaOrigin.X; x < arenaOrigin.X + size.X; x++)
                    {
                        for (int y = (int)arenaOrigin.Y; y < arenaOrigin.Y + size.Y; y++)
                        {
                            WorldGen.KillTile(x, y, true);
                        }
                    }

                    // Skivix poof to respawn MAD
                    int skivix = NPC.FindFirstNPC(NPCType<Skivix>());
                    if (skivix >= 0 && Main.npc[skivix].active)
                        Main.npc[skivix].active = false;

                    // Casinofiy Bastion
                    if (bastionLeftSide)
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BlazingBastion2L", BastionPoint, Mod);
                    else
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/BlazingBastion2", BastionPoint, Mod);

                    Point16 bastionDims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BlazingBastion2", Mod);

                    for (int i = 0; i < bastionDims.X; i++)
                    {
                        for (int j = 0; j < bastionDims.Y; j++)
                        {
                            int wallX = BastionPoint.X + i;
                            int wallY = BastionPoint.Y + j;
                            ushort wall = Framing.GetTileSafely(wallX, wallY).WallType;

                            if (wall == WallType<ShinkiteBrickWallTile>())
                                WorldGen.ReplaceWall(wallX, wallY, (ushort)WallType<ShinkiteBrickWallTileUnsafe>());
                            if (wall == WallType<ShinkiteBrickOrnateWallTile>())
                                WorldGen.ReplaceWall(wallX, wallY, (ushort)WallType<ShinkiteBrickOrnateWallTileUnsafe>());
                        }
                    }

                    //Templar

                    int radius = 300;
                    Vector2 Center = TemplarPoint.ToVector2() * 16;
                    int radiusLeft = (int)(Center.X / 16f - radius);
                    int radiusRight = (int)(Center.X / 16f + radius);
                    int radiusUp = (int)(Center.Y / 16f - radius);
                    int radiusDown = (int)(Center.Y / 16f + radius);
                    if (radiusLeft < 0) { radiusLeft = 0; }
                    if (radiusRight > Main.maxTilesX) { radiusRight = Main.maxTilesX; }
                    if (radiusUp < 0) { radiusUp = 0; }
                    if (radiusDown > Main.maxTilesY) { radiusDown = Main.maxTilesY; }

                    float distRad = radius * 16f;
                    for (int x1 = radiusLeft; x1 <= radiusRight; x1++)
                    {
                        for (int y1 = radiusUp; y1 <= radiusDown; y1++)
                        {
                            double dist = Vector2.Distance(new Vector2(x1 * 16f + 8f, y1 * 16f + 8f), Center);
                            if (!WorldGen.InWorld(x1, y1, 0)) continue;
                            if (dist < distRad && Main.tile[x1, y1] != null)
                            {
                                GenUtils.ConvertEvilToPurityExceptHallow(x1, y1);
                            }
                        }
                    }

                    for (int i = TemplarPoint.X - 300; i < TemplarPoint.X + 300; i++)
                    {
                        for (int j = TemplarPoint.Y - 100; j < TemplarPoint.Y + 100; j++)
                        {
                            int type = Framing.GetTileSafely(i, j).TileType;
                            if (WorldGen.InWorld(i, j) && (type is TileID.LargePiles2Echo or TileID.LargePilesEcho or TileID.SmallPiles1x1Echo or TileID.SmallPiles2x1Echo or TileID.PlantDetritus2x2Echo or TileID.PlantDetritus3x2Echo or TileID.PotsEcho or TileID.Cobweb))
                                WorldGen.KillTile(i, j, noItem: true);
                        }
                    }

                    int templars = 5;

                    for (int i = TemplarPoint.X - 300; i < TemplarPoint.X + 300; i++)
                    {
                        for (int j = TemplarPoint.Y - 100; j < TemplarPoint.Y + 100; j++)
                        {
                            if (templars <= 0)
                                break;
                            int type = Framing.GetTileSafely(i, j).TileType;
                            if (WorldGen.InWorld(i, j) && type == TileType<TentMarkerTile>())
                            {
                                for (int x = i - 2; x < i + 2; x++)
                                {
                                    WorldGen.SlopeTile(x, j + 2, (int)SlopeType.Solid);
                                    if (!WorldGen.SolidTile(x, j + 2))
                                        WorldGen.PlaceTile(x, j + 2, TileID.WoodBlock, false, true);
                                }

                                WorldGen.KillTile(i, j + 1, noItem: true);
                                WorldGen.KillTile(i, j, noItem: true);
                                GenUtils.ObjectPlace(i, j + 1, TileType<TemplarTentTile>(), Main.rand.Next(6));

                                NPC.NewNPC(new EntitySource_WorldEvent(), i * 16, j * 16, NPCType<AnglonTemplar_DHN>());
                                templars--;
                                continue;
                            }
                        }
                    }

                    if (templars > 0)
                    {
                        foreach (NPC npc in Main.ActiveNPCs)
                        {
                            if (!npc.townNPC || npc.homeless || NPCID.Sets.IsTownPet[npc.type] || npc.homeTileX == -1 || npc.homeTileY == -1 || npc.type == NPCID.OldMan)
                                continue;

                            if (npc.homeTileX >= TemplarPoint.X - 200 && npc.homeTileX <= TemplarPoint.X + 200)
                            {
                                if (npc.homeTileY >= TemplarPoint.Y - 50 && npc.homeTileY <= TemplarPoint.Y + 50)
                                {
                                    NPC.NewNPC(new EntitySource_WorldEvent(), npc.homeTileX * 16, npc.homeTileY * 16, NPCType<AnglonTemplar_DHN>());
                                    templars--;
                                    continue;
                                }
                            }
                        }
                    }

                    Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/TemplarMessTent", Mod);
                    bool placed = false;
                    int attempts2 = 0;
                    int flatTries = 0;
                    Vector2 origin;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = Main.rand.Next(TemplarPoint.X - 300, TemplarPoint.X + 300);
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;
                        origin = new(placeX - 14, placeY - 8);

                        if (attempts2 >= (flatTries < 10 ? 150 : 300))
                        {
                            flatTries++;
                            attempts2 = 0;
                        }
                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < (flatTries < 10 ? 150 : 300))
                                placeX = TemplarPoint.X + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            if (!WorldGen.InWorld(placeX, placeY))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;

                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || TileID.Sets.Conversion.Ice[tile.TileType] || TileID.Sets.Conversion.JungleGrass[tile.TileType] || TileID.Sets.Conversion.Sand[tile.TileType] || TileID.Sets.Conversion.Snow[tile.TileType] || TileID.Sets.Conversion.Stone[tile.TileType];
                            if (flatTries < 100 && !onTile)
                                continue;

                            origin = new(placeX - 14, placeY - 8);
                            if (flatTries < 100 && !CheckFlat((int)origin.X, placeY, 16, 2 + flatTries))
                                continue;

                            if (flatTries < 100 && GenVars.structures != null && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y)))
                                continue;

                            bool whitelist = false;
                            for (int i = 0; i <= dims.X; i++)
                            {
                                for (int j = 0; j <= dims.Y; j++)
                                {
                                    int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                                    if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type))
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (flatTries < 100)
                            {
                                for (int i = 0; i <= dims.X; i++)
                                {
                                    for (int j = 0; j <= dims.Y; j++)
                                    {
                                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        GenUtils.ClearTrees(new Point16(dims.X, dims.Y), origin.ToPoint16());
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/TemplarMessTent", origin.ToPoint16(), Mod);

                        while (templars > 0)
                        {
                            NPC.NewNPC(new EntitySource_WorldEvent(), (placeX * 16) + Main.rand.Next(-40, 41), (placeY - 2) * 16, NPCType<AnglonTemplar_DHN>());
                            templars--;
                        }
                        NPC.NewNPC(new EntitySource_WorldEvent(), (placeX + 4) * 16, (placeY - 2) * 16, NPCType<TemplarChef>());

                        for (int i = 0; i <= dims.X; i++)
                        {
                            for (int j = 0; j <= dims.Y; j++)
                            {
                                if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType is not TileID.Grass and not TileID.GolfGrass)
                                    WorldGen.KillTile((int)origin.X + i, (int)origin.Y + j, true);

                                WorldGen.KillWall((int)origin.X + i, (int)origin.Y + j, true);
                            }
                        }

                        placed = true;
                    }

                    bool hasCommandTent = false;
                    for (int x = TemplarPoint.X; x < TemplarPoint.X + 100; x++)
                    {
                        for (int y = TemplarPoint.Y; y < TemplarPoint.Y + 100; y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<CommandTentTile>())
                                continue;

                            hasCommandTent = true;
                            break;
                        }
                    }

                    if (!hasCommandTent)
                    {
                        placed = false;
                        attempts2 = 0;
                        flatTries = 0;
                        while (!placed)
                        {
                            attempts2++;
                            int placeX = Main.rand.Next(TemplarPoint.X - 300, TemplarPoint.X + 300);
                            int placeY = (int)Main.worldSurface - 160;
                            bool fail = true;

                            if (attempts2 >= (flatTries < 10 ? 150 : 300))
                            {
                                flatTries++;
                                attempts2 = 0;
                            }
                            for (int m = -1; m <= 1; m += 2)
                            {
                                placeY = (int)Main.worldSurface - 160;

                                if (attempts2 < (flatTries < 10 ? 150 : 300))
                                    placeX = TemplarPoint.X + (m * attempts2);

                                if (Main.remixWorld || Main.zenithWorld)
                                    placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                                if (!WorldGen.InWorld(placeX, placeY))
                                    continue;

                                while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                    placeY--;

                                while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                                {
                                    placeY++;
                                }
                                // If we went under the world's surface, try again
                                if (placeY > Main.worldSurface)
                                    continue;

                                Tile tile = Framing.GetTileSafely(placeX, placeY);
                                bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || TileID.Sets.Conversion.Ice[tile.TileType] || TileID.Sets.Conversion.JungleGrass[tile.TileType] || TileID.Sets.Conversion.Sand[tile.TileType] || TileID.Sets.Conversion.Snow[tile.TileType] || TileID.Sets.Conversion.Stone[tile.TileType];
                                if ((flatTries < 100 && !onTile) || tile.TileType == TileType<TentTile>())
                                    continue;

                                if (flatTries < 100 && !CheckFlat(placeX - 8, placeY, 17, 2 + flatTries))
                                    continue;

                                if (flatTries < 100 && GenVars.structures != null && !GenVars.structures.CanPlace(new Rectangle(placeX - 8, placeY - 10, 17, 9)))
                                    continue;

                                bool whitelist = false;
                                for (int i = 0; i <= 17; i++)
                                {
                                    for (int j = 0; j <= 9; j++)
                                    {
                                        int type = Framing.GetTileSafely(placeX + i - 8, placeY + j - 10).TileType;
                                        if (!WorldGen.InWorld(placeX + i - 8, placeY + j - 10) || type == TileType<TentTile>() || TileLists.BlacklistTiles.Contains(type))
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                                if (flatTries < 100)
                                {
                                    for (int i = 0; i <= 17; i++)
                                    {
                                        for (int j = 0; j <= 9; j++)
                                        {
                                            if (Framing.GetTileSafely(placeX + i - 8, placeY + j - 10).LiquidAmount >= 255)
                                            {
                                                whitelist = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                                if (whitelist)
                                    continue;

                                fail = false;
                                break;
                            }
                            if (fail)
                                continue;

                            for (int i = placeX - 8; i < placeX + 10; i++)
                                for (int j = placeY - 10; j < placeY; j++)
                                {
                                    WorldGen.KillTile(i, j, noItem: true);
                                }

                            for (int x = placeX - 8; x < placeX + 9; x++)
                            {
                                WorldGen.SlopeTile(x, placeY, (int)SlopeType.Solid);
                                if (!WorldGen.SolidTile(x, placeY))
                                {
                                    WorldGen.PlaceTile(x, placeY, TileID.WoodBlock, false, true);
                                    WorldGen.PlaceWall(x, placeY + 1, WallID.WoodenFence);
                                    if (x % 3 == 0)
                                    {
                                        for (int i = 0; i < 20; i++)
                                            WorldGen.PlaceWall(x, placeY + 2 + i, WallID.WoodenFence);
                                    }
                                }
                            }

                            GenUtils.ObjectPlace(placeX, placeY - 1, TileType<CommandTentTile>());
                            placed = true;
                        }
                    }

                    // Blacksmith
                    placed = false;
                    attempts2 = 0;
                    flatTries = 0;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = Main.rand.Next(TemplarPoint.X - 300, TemplarPoint.X + 300);
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;

                        if (attempts2 >= (flatTries < 10 ? 150 : 300))
                        {
                            flatTries++;
                            attempts2 = 0;
                        }
                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < (flatTries < 10 ? 150 : 300))
                                placeX = TemplarPoint.X + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            if (!WorldGen.InWorld(placeX, placeY))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;

                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || TileID.Sets.Conversion.Ice[tile.TileType] || TileID.Sets.Conversion.JungleGrass[tile.TileType] || TileID.Sets.Conversion.Sand[tile.TileType] || TileID.Sets.Conversion.Snow[tile.TileType] || TileID.Sets.Conversion.Stone[tile.TileType];
                            if ((flatTries < 100 && !onTile) || tile.TileType == TileType<TentTile>())
                                continue;

                            if (flatTries < 100 && !CheckFlat(placeX - 3, placeY, 5, 2 + flatTries))
                                continue;

                            if (flatTries < 100 && GenVars.structures != null && !GenVars.structures.CanPlace(new Rectangle(placeX - 1, placeY - 4, 3, 4)))
                                continue;

                            bool whitelist = false;
                            for (int i = placeX - 3; i < placeX + 2; i++)
                            {
                                for (int j = placeY - 4; j < placeY; j++)
                                {
                                    int type = Framing.GetTileSafely(i, j).TileType;
                                    if (!WorldGen.InWorld(i, j) || TileLists.BlacklistTiles.Contains(type) || type == TileType<CommandTentTile>())
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (flatTries < 100)
                            {
                                for (int i = 0; i <= 3; i++)
                                {
                                    for (int j = 0; j <= 3; j++)
                                    {
                                        if (Framing.GetTileSafely(placeX + i - 1, placeY + j - 4).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        for (int i = placeX - 3; i < placeX + 2; i++)
                            for (int j = placeY - 3; j < placeY; j++)
                            {
                                WorldGen.KillTile(i, j, noItem: true);
                                if (i == placeX - 2 || i == placeX + 1)
                                    WorldGen.PlaceWall(i, j, WallID.WoodenFence);
                                else if (i > placeX - 2)
                                    WorldGen.PlaceWall(i, j, WallID.Sail);
                            }

                        for (int x = placeX - 3; x < placeX + 3; x++)
                        {
                            WorldGen.SlopeTile(x, placeY, (int)SlopeType.Solid);
                            if (!WorldGen.SolidTile(x, placeY))
                            {
                                WorldGen.PlaceTile(x, placeY, TileID.GrayBrick, false, true);
                                WorldGen.PlaceWall(x, placeY + 1, WallID.IronFence);
                                if (x % 3 == 0)
                                {
                                    for (int i = 0; i < 20; i++)
                                        WorldGen.PlaceWall(x, placeY + 2 + i, WallID.IronFence);
                                }
                            }
                        }

                        GenUtils.ObjectPlace(placeX, placeY - 1, TileType<TemplarForgeTile>());

                        NPC.NewNPC(new EntitySource_WorldEvent(), (placeX - 2) * 16, (placeY - 3) * 16, NPCType<TemplarSmith>());
                        placed = true;
                    }

                    Vector2 pos = new(((TemplarPoint.X + 27) * 16) + 9, ((TemplarPoint.Y + 38) * 16));
                    NPC.NewNPC(new EntitySource_WorldEvent(), (int)pos.X, (int)pos.Y, NPCType<TemplarPriest>());

                    clearTilesTimer = 60;
                    RedeGlobalTile.DisableTileDrops = false;
                });

                if (RedeWorld.GetAlignment() >= 0)
                {
                    string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GGTemplars");
                    if (Main.netMode == NetmodeID.Server)
                        ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.Gold);
                    else if (Main.netMode == NetmodeID.SinglePlayer)
                        Main.NewText(Language.GetTextValue(status), Color.Gold);
                }

                templarSpawn = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);

                if (!shinkiteSpawn)
                {
                    if (RedeWorld.GetAlignment() < 0)
                    {
                        ThreadPool.QueueUserWorkItem(_ =>
                        {
                            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GGShinkite");
                            if (Main.netMode == NetmodeID.Server)
                                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.OrangeRed);
                            else if (Main.netMode == NetmodeID.SinglePlayer)
                                Main.NewText(Language.GetTextValue(status), Color.OrangeRed);
                            for (int i = 0; i < Main.maxTilesX; i++)
                            {
                                for (int j = 0; j < Main.maxTilesY; j++)
                                {
                                    Tile tile = Framing.GetTileSafely(i, j);
                                    if (tile.TileType == TileType<ShinkiteTile2>())
                                        tile.TileType = (ushort)TileType<ShinkiteTile>();
                                }
                            }
                        });
                    }
                    shinkiteSpawn = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }
            }
        }

        /// <summary>
        /// Checks if the given area is more or less flattish.
        /// Returns false if the average tile height variation is greater than the threshold.
        /// Expects that the first tile is solid, and traverses from there.
        /// Use the weight parameters to change the importance of up/down checks. - Spirit Mod
        /// </summary>
        public static bool CheckFlat(int startX, int startY, int width, float threshold, int goingDownWeight = 0, int goingUpWeight = 0)
        {
            // Fail if the tile at the other end of the check plane isn't also solid
            if (!WorldGen.SolidTile(startX + width, startY)) return false;

            float totalVariance = 0;
            for (int i = 0; i < width; i++)
            {
                if (startX + i >= Main.maxTilesX) return false;

                // Fail if there is a tile very closely above the check area
                for (int k = startY - 1; k > startY - 100; k--)
                {
                    if (WorldGen.SolidTile(startX + i, k)) return false;
                }

                // If the tile is solid, go up until we find air
                // If the tile is not, go down until we find a floor
                int offset = 0;
                bool goingUp = WorldGen.SolidTile(startX + i, startY);
                offset += goingUp ? goingUpWeight : goingDownWeight;
                while ((goingUp && WorldGen.SolidTile(startX + i, startY - offset))
                    || (!goingUp && !WorldGen.SolidTile(startX + i, startY + offset)))
                {
                    offset++;
                }
                if (goingUp) offset--; // account for going up counting the first tile
                totalVariance += offset;
            }
            return totalVariance / width <= threshold;
        }

        private static void SpawnThornSummon()
        {
            bool placed1 = false;
            int attempts = 0;
            int placed2 = 0;
            int placeX2 = 0;
            while (!placed1 && attempts++ < 100000)
            {
                int placeX = Main.spawnTileX + WorldGen.genRand.Next(-600, 600);

                int placeY = (int)Main.worldSurface - 180;

                if (placeX > Main.spawnTileX - 100 && placeX < Main.spawnTileX + 100)
                    continue;

                while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                    placeY--;

                while (!WorldGen.SolidTile(placeX, placeY) && placeY <= Main.worldSurface)
                {
                    placeY++;
                }
                // If we went under the world's surface, try again
                if (placeY > Main.worldSurface)
                    continue;
                Tile tile = Framing.GetTileSafely(placeX, placeY);
                bool onTile = tile.TileType != TileID.Grass;
                if (Main.remixWorld || Main.zenithWorld)
                    onTile = tile.TileType != TileID.CorruptGrass && tile.TileType != TileID.CrimsonGrass && tile.TileType != TileID.CrimsonJungleGrass && tile.TileType != TileID.CorruptJungleGrass;
                if (onTile)
                    continue;
                if (!CheckFlat(placeX, placeY, 2, 0))
                    continue;

                WorldGen.PlaceObject(placeX, placeY - 1, TileType<HeartOfThornsTile>(), true);
                if (Framing.GetTileSafely(placeX, placeY - 1).TileType != TileType<HeartOfThornsTile>())
                    continue;
                placeX2 = placeX;
                attempts = 0;
                placed1 = true;
            }
            while (placed1 && placed2 < 30 && attempts++ < 100000)
            {
                int placeX3 = placeX2 + WorldGen.genRand.Next(-20, 20);

                int placeY = (int)Main.worldSurface - 200;
                // We go down until we hit a solid tile or go under the world's surface
                while (!WorldGen.SolidTile(placeX3, placeY) && placeY <= Main.worldSurface)
                    placeY++;
                // If we went under the world's surface, try again
                if (placeY > Main.worldSurface)
                    continue;
                Tile tile = Framing.GetTileSafely(placeX3, placeY);
                bool onTile = tile.TileType != TileID.Grass;
                if (Main.remixWorld || Main.zenithWorld)
                    onTile = tile.TileType != TileID.CorruptGrass && tile.TileType != TileID.CrimsonGrass && tile.TileType != TileID.CrimsonJungleGrass && tile.TileType != TileID.CorruptJungleGrass;
                if (onTile)
                    continue;
                switch (WorldGen.genRand.Next(2))
                {
                    case 0:
                        int rand = WorldGen.genRand.Next(2);
                        WorldGen.PlaceObject(placeX3, placeY - 1, TileType<ThornsTile>(), true, rand);
                        break;
                    case 1:
                        rand = WorldGen.genRand.Next(2);
                        WorldGen.PlaceObject(placeX3, placeY - 1, TileType<ThornsTile2>(), true, rand);
                        break;
                }
                placed2++;
            }
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int ShiniesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Shinies"));
            int UnderworldIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Underworld"));
            int FinalIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Final Cleanup"));
            int BuriedChestIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Buried Chests"));

            if (ShiniesIndex != -1)
            {
                tasks.Insert(ShiniesIndex + 2, new PassLegacy("P L A N T", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    progress.Message = "Generating P L A N T";
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 6E-05); k++)
                    {
                        int x = Main.maxTilesX;
                        int y = Main.maxTilesY;
                        int tilesX = WorldGen.genRand.Next(0, x);
                        int tilesY = WorldGen.genRand.Next((int)(y * .05f), (int)(y * .3));
                        if (Framing.GetTileSafely(tilesX, tilesY).TileType == TileID.Dirt)
                        {
                            WorldGen.OreRunner(tilesX, tilesY, WorldGen.genRand.Next(3, 5), WorldGen.genRand.Next(4, 6), (ushort)TileType<PlantMatterTile>());
                        }
                    }
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 8E-05); k++)
                    {
                        int x = Main.maxTilesX;
                        int y = Main.maxTilesY;
                        int tilesX = WorldGen.genRand.Next(0, x);
                        int tilesY = WorldGen.genRand.Next((int)(y * .05f), (int)(y * .5));
                        if (Framing.GetTileSafely(tilesX, tilesY).TileType == TileID.Mud)
                        {
                            WorldGen.OreRunner(tilesX, tilesY, WorldGen.genRand.Next(3, 5), WorldGen.genRand.Next(4, 8), (ushort)TileType<PlantMatterTile>());
                        }
                    }
                }));
                tasks.Insert(ShiniesIndex + 3, new PassLegacy("Infested Stone", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    progress.Message = "Hiding Spiders";
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 5E-05); k++)
                    {
                        int i2 = WorldGen.genRand.Next(0, Main.maxTilesX);
                        int j2 = WorldGen.genRand.Next((int)(Main.maxTilesY * .4f), (int)(Main.maxTilesY * .8f));
                        WorldGen.OreRunner(i2, j2, WorldGen.genRand.Next(3, 8), WorldGen.genRand.Next(3, 8), (ushort)TileType<InfestedStoneTile>());
                    }
                }));
                tasks.Insert(ShiniesIndex + 4, new PassLegacy("Dragon Fossils", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Dragon-Lead
                    progress.Message = "Generating dragon fossils";
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 2E-05); k++)
                    {
                        progress.Set(k / (Main.maxTilesX * Main.maxTilesY * 2E-04));
                        bool placed = false;
                        int attempts = 0;
                        while (!placed && attempts < 10000)
                        {
                            attempts++;

                            int index = WorldGen.genRand.Next(11);
                            Point16 dims = StructureHelper.API.MultiStructureGenerator.GetStructureDimensions("WorldGeneration/DragonLeadM", Mod, index);

                            int tilesX = WorldGen.genRand.Next(40, Main.maxTilesX - 40 - dims.X);
                            int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * .65f), (int)(Main.maxTilesY * .8));
                            if (!WorldGen.InWorld(tilesX, tilesY))
                                continue;

                            bool whitelist = false;
                            int stoneScore = 0;
                            int emptyScore = 0;
                            for (int x = 0; x < dims.X; x++)
                            {
                                for (int y = 0; y < dims.Y; y++)
                                {
                                    int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                    if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type))
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                    if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && (type == TileID.Stone || type == TileID.Dirt))
                                        stoneScore++;
                                    else if (!TileID.Sets.Ore[type])
                                        emptyScore++;
                                }
                            }
                            if (whitelist)
                                continue;
                            if (stoneScore < (int)(emptyScore * 1.5))
                                continue;

                            Point16 origin = new(tilesX, tilesY);
                            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/DragonLeadM", index, origin, Mod);

                            for (int x = 0; x < dims.X; x++)
                            {
                                for (int y = 0; y < dims.Y; y++)
                                {
                                    if (WorldGen.InWorld(tilesX + x, tilesY + y) && WorldGen.genRand.NextBool(10) && Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<DragonLeadOre2Tile>())
                                        Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = TileID.Stone;
                                }
                            }
                            placed = true;
                        }
                    }
                    #endregion
                }));
                tasks.Insert(UnderworldIndex + 5, new PassLegacy("Hardened Ash", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Shinkite Spikes
                    progress.Message = "Generating hardened ash";
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 2E-05); k++)
                    {
                        bool placed = false;
                        int attempts = 0;
                        while (!placed && attempts < 10000)
                        {
                            attempts++;

                            int index = WorldGen.genRand.Next(13);
                            Point16 dims = StructureHelper.API.MultiStructureGenerator.GetStructureDimensions("WorldGeneration/ShinkiteSpikes", Mod, index);

                            int tilesX = WorldGen.genRand.Next(40, Main.maxTilesX - 40 - dims.X);
                            int tilesY = Main.maxTilesY - 123 - 32;
                            if (!WorldGen.InWorld(tilesX, tilesY))
                                continue;

                            int ceiling = BaseWorldGen.GetFirstTileCeiling(tilesX, tilesY);
                            tilesY = ceiling - (dims.Y / 3);

                            bool whitelist = false;
                            int ashScore = 0;
                            int emptyScore = 0;
                            for (int x = 0; x < dims.X; x++)
                            {
                                for (int y = 0; y < dims.Y; y++)
                                {
                                    int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                    if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type))
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                    if (y < dims.Y / 3)
                                    {
                                        if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && type == TileID.Ash)
                                            ashScore++;
                                        else
                                            emptyScore++;
                                    }
                                }
                            }
                            if (whitelist)
                                continue;
                            if (ashScore < (emptyScore * 0.75f))
                                continue;

                            Point16 origin = new(tilesX, tilesY);
                            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/ShinkiteSpikes", index, origin, Mod);

                            placed = true;
                        }
                    }
                    #endregion
                }));
                tasks.Insert(ShiniesIndex + 5, new PassLegacy("Ancient Decal", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Ancient Decal
                    progress.Message = "Carving gathic caverns";
                    int multi = RedeConfigServer.Instance.FunniAncient ? 4 : 1;
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * (4E-06 * multi)); k++)
                    {
                        progress.Set(k / (int)(Main.maxTilesX * Main.maxTilesY * (4E-06 * multi)));
                        bool placed = false;
                        int attempts = 0;
                        while (!placed && attempts++ < 10000)
                        {
                            bool funni = RedeConfigServer.Instance.FunniAncient;
                            int tilesX = WorldGen.genRand.Next(50, Main.maxTilesX - 250);
                            int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * (funni ? .1f : .4f)), (int)(Main.maxTilesY * .8f));
                            if (!WorldGen.InWorld(tilesX, tilesY))
                                continue;

                            int roomNum = Main.rand.Next(2, 5);
                            bool blacklist = false;
                            int stoneScore = 0;
                            int emptyScore = 0;
                            for (int x = 0; x < 25 * roomNum; x++)
                            {
                                for (int y = 0; y < 25; y++)
                                {
                                    int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                    if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type))
                                    {
                                        blacklist = true;
                                        break;
                                    }
                                    if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && (type == TileID.Stone || type == TileID.Dirt))
                                        stoneScore++;
                                    else if (!TileID.Sets.Ore[type])
                                        emptyScore++;
                                }
                            }
                            if (blacklist)
                                continue;
                            if (stoneScore < (int)(emptyScore * 1.5))
                                continue;

                            Vector2 origin = new(tilesX, tilesY);
                            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/AncientDecalR", origin.ToPoint16(), Mod);
                            for (int i = 0; i < roomNum - 2; i++)
                            {
                                origin.X += 25;
                                StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/AncientDecalM", origin.ToPoint16(), Mod);
                            }
                            origin.X += 25;
                            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/AncientDecalL", origin.ToPoint16(), Mod);

                            for (int x = 0; x < 25 * roomNum; x++)
                            {
                                for (int y = 0; y < 25; y++)
                                {
                                    if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                    {
                                        WorldGen.GrowTreeWithSettings(tilesX + x, tilesY + y, ElderTree.Tree_Elder);

                                        if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                        {
                                            if (WorldGen.genRand.NextBool(8))
                                                GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                        }
                                        if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<ElderWoodPlatformTile>())
                                            WorldGen.KillTile(tilesX + x, tilesY + y, true);
                                        if (WorldGen.genRand.NextBool(5) && Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<AncientGoldCoinPileTile>() && Framing.GetTileSafely(tilesX + x, tilesY + y - 1).TileType != TileType<AncientGoldCoinPileTile>())
                                            WorldGen.KillTile(tilesX + x, tilesY + y, noItem: true);
                                    }
                                }
                            }
                            placed = true;
                        }
                    }
                    #endregion
                }));
                tasks.Insert(ShiniesIndex + 6, new PassLegacy("Icy Ancient Decal", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Frozen Ancient Decal
                    progress.Message = "Carving gathic caverns 2: Frozen Edition";
                    int multi = RedeConfigServer.Instance.FunniAncient ? 2 : 1;
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * (16E-07 * multi)); k++)
                    {
                        progress.Set(k / (int)(Main.maxTilesX * Main.maxTilesY * (16E-07 * multi)));
                        bool placed = false;
                        int attempts = 0;
                        while (!placed && attempts++ < 10000)
                        {
                            bool funni = RedeConfigServer.Instance.FunniAncient;
                            int tilesX = WorldGen.genRand.Next(60, Main.maxTilesX - 250);
                            int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * (funni ? .1f : .3f)), (int)(Main.maxTilesY * .8f));
                            if (!WorldGen.InWorld(tilesX, tilesY))
                                continue;

                            int roomNum = 1;
                            bool blacklist = false;
                            int iceScore = 0;
                            int emptyScore = 0;
                            for (int x = 0; x < 30 * roomNum; x++)
                            {
                                for (int y = 0; y < 30; y++)
                                {
                                    int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                    if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type))
                                    {
                                        blacklist = true;
                                        break;
                                    }
                                    if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && (type == TileID.IceBlock || type == TileID.SnowBlock))
                                        iceScore++;
                                    else if (!TileID.Sets.Ore[type])
                                        emptyScore++;
                                }
                            }
                            if (blacklist)
                                continue;
                            if (iceScore < (int)(emptyScore * 1.5))
                                continue;

                            Vector2 origin = new(tilesX, tilesY);
                            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/IceDecalR", origin.ToPoint16(), Mod);
                            for (int i = 0; i < roomNum; i++)
                            {
                                origin.X += 30;
                                StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/IceDecalM", origin.ToPoint16(), Mod);
                            }
                            origin.X += 30;
                            StructureHelper.API.Generator.GenerateStructure("WorldGeneration/IceDecalL", origin.ToPoint16(), Mod);

                            for (int x = 0; x < 30 * (roomNum + 2); x++)
                            {
                                for (int y = 0; y < 30; y++)
                                {
                                    if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                    {
                                        List<int> GathicTileArray = new() { TileType<GathicStoneTile>(), TileType<GathicStoneBrickTile>() };
                                        for (int n = 1; n < 3; n++)
                                        {
                                            bool gathic = false;
                                            bool tileUp = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x, tilesY + y - n).TileType);
                                            bool tileDown = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x, tilesY + y + n).TileType);
                                            bool tileLeft = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x - n, tilesY + y).TileType);
                                            bool tileRight = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x + n, tilesY + y).TileType);
                                            if (tileUp)
                                                gathic = true;
                                            else if (tileDown)
                                                gathic = true;
                                            else if (tileLeft)
                                                gathic = true;
                                            else if (tileRight)
                                                gathic = true;

                                            if (gathic && Main.rand.NextBool(n))
                                            {
                                                if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneTile>())
                                                    Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = (ushort)TileType<GathicColdstoneTile>();
                                                if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneBrickTile>())
                                                    Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = (ushort)TileType<GathicColdstoneBrickTile>();
                                            }
                                        }
                                        if (WorldGen.genRand.NextBool(3))
                                        {
                                            if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneTile>())
                                                Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = TileID.IceBlock;
                                            if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneBrickTile>())
                                                Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = TileID.IceBrick;
                                            if (Framing.GetTileSafely(tilesX + x, tilesY + y).WallType == WallType<GathicFroststoneWallTile>())
                                                Framing.GetTileSafely(tilesX + x, tilesY + y).WallType = WallID.IceUnsafe;
                                            if (Framing.GetTileSafely(tilesX + x, tilesY + y).WallType == WallType<GathicFroststoneBrickWallTile>())
                                                Framing.GetTileSafely(tilesX + x, tilesY + y).WallType = WallID.IceBrick;
                                        }
                                        if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                        {
                                            if (WorldGen.genRand.NextBool(8))
                                                GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                        }
                                    }
                                }
                            }
                            placed = true;
                        }
                    }
                    #endregion
                }));
            }
            if (BuriedChestIndex != -1)
            {
                tasks.Insert(BuriedChestIndex + 8, new PassLegacy("Jungle Totem", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    List<Point16> totemSpawns = [];
                    List<Point16> backupTotemSpawns = [];

                    for (int x = 200; x < Main.maxTilesX - 200; ++x)
                    {
                        for (int y = (int)Main.rockLayer - 50; y < Main.maxTilesY - 100; ++y)
                        {
                            Tile tile = Main.tile[x, y];

                            if (!tile.HasTile || tile.TileType is not TileID.RichMahogany)
                                continue;

                            bool blocked = false;
                            for (int i = -1; i <= 1; i++)
                            {
                                if (Main.tile[x + i, y - 1].HasTile && !Main.tileCut[Main.tile[x + i, y - 1].TileType] && !TileID.Sets.BreakableWhenPlacing[Main.tile[x + i, y - 1].TileType])
                                    blocked = true;
                                if (Main.tile[x + i, y - 2].HasTile && !Main.tileCut[Main.tile[x + i, y - 2].TileType] && !TileID.Sets.BreakableWhenPlacing[Main.tile[x + i, y - 1].TileType])
                                    blocked = true;
                            }
                            if (blocked)
                                continue;

                            if (Main.tile[x, y - 1].WallType == WallID.RichMaogany)
                                totemSpawns.Add(new Point16(x, y - 1));
                            else
                                backupTotemSpawns.Add(new Point16(x, y - 1));
                        }
                    }

                    var amount = BaseWorldGen.GetWorldSize() switch
                    {
                        2 => 5,
                        3 => 8,
                        _ => 2,
                    };
                    for (int i = 0; i < amount; i++)
                    {
                        Point16 place;
                        if (totemSpawns.Count == 0)
                        {
                            if (backupTotemSpawns.Count == 0)
                                break;

                            place = WorldGen.genRand.Next([.. backupTotemSpawns]);
                            GenUtils.ObjectPlace(place.X, place.Y, TileType<JungleTotemTile>());
                            backupTotemSpawns.Remove(place);
                            continue;
                        }

                        place = WorldGen.genRand.Next([.. totemSpawns]);
                        GenUtils.ObjectPlace(place.X, place.Y, TileType<JungleTotemTile>());
                        totemSpawns.Remove(place);
                    }
                }));
            }
            if (FinalIndex != -1)
            {
                if (CrossMod.CrossMod.NewBeginnings.Enabled)
                {
                    if ((bool)CrossMod.CrossMod.NewBeginnings.Instance.Call("PlayerHasOrigin", Main.LocalPlayer, "MoRSpiritWalker"))
                    {
                        tasks.Insert(FinalIndex + 1, new PassLegacy("Portals 2", delegate (GenerationProgress progress, GameConfiguration configuration)
                        {
                            UndergroundPortalGen(ref progress);
                        }));
                    }
                    if ((bool)CrossMod.CrossMod.NewBeginnings.Instance.Call("PlayerHasOrigin", Main.LocalPlayer, "MoRSkySquire"))
                    {
                        tasks.Insert(FinalIndex + 1, new PassLegacy("Jo Shrine", delegate (GenerationProgress progress, GameConfiguration configuration)
                        {
                            JoShrineGen(ref progress);
                        }));
                    }
                }

                tasks.Add(new PassLegacy("Abandoned Lab", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    WorldGen.noTileActions = true;
                    progress.Message = "Placing the Abandoned Lab in the island which is not\nactually canonically meant to be there but that'll change in 0.9";
                    Point16 origin = new((int)(Main.maxTilesX * 0.55f), (int)(Main.maxTilesY * 0.65f));
                    WorldUtils.Gen(origin.ToPoint(), new Shapes.Rectangle(289, 217), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));
                    LabPoint = origin;

                    AbandonedLab biome = new();
                    LabClear delete = new();
                    delete.Place(origin.ToPoint(), GenVars.structures);
                    biome.Place(origin.ToPoint(), GenVars.structures);
                }));
                tasks.Add(new PassLegacy("Anglon Ruins", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Anglon Ruins
                    progress.Message = "Ruining buildings...Chapel";
                    Mod mod = Redemption.Instance;

                    int randVariant = WorldGen.genRand.Next(3);

                    bool placed = false;
                    int attempts2 = 0;
                    int flatTries = 0;
                    Vector2 origin = Vector2.Zero;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = WorldGen.genRand.Next(0, Main.maxTilesX);
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;
                        origin = new(placeX - 25, placeY - 39);

                        if (attempts2 >= Main.maxTilesX / 2)
                        {
                            flatTries++;
                            attempts2 = 0;
                        }
                        if (flatTries < 100)
                            progress.Message = "Ruining buildings...Finding Flat Ground (" + attempts2 + "/" + Main.maxTilesX / 2 + ")";
                        else
                            progress.Message = "Ruining buildings...Finding literally anywhere to place this darn chapel";

                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < Main.maxTilesX / 2)
                                placeX = Main.spawnTileX + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            int spawnNear = flatTries > 10 ? 80 : Main.maxTilesX / 4;
                            if (!WorldGen.InWorld(placeX, placeY) || (placeX > Main.spawnTileX - spawnNear && placeX < Main.spawnTileX + spawnNear))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;
                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] && tile.TileType != TileID.JungleGrass;
                            if (!onTile)
                                continue;

                            origin = new(placeX - 20, placeY - 39);
                            if (flatTries < 100 && !CheckFlat((int)origin.X, placeY, 32, 2 + flatTries))
                                continue;

                            if (flatTries < 100 && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, 40, 47)))
                                continue;

                            bool whitelist = false;
                            for (int i = 0; i <= 68; i++)
                            {
                                for (int j = 0; j <= 47; j++)
                                {
                                    int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                                    if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type) || type == TileID.SnowBlock || type == TileID.Sand || type == TileType<HeartOfThornsTile>())
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (flatTries < 100)
                            {
                                for (int i = 0; i <= 68; i++)
                                {
                                    for (int j = 0; j <= 47; j++)
                                    {
                                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        progress.Message = "Ruining buildings...Chapel";

                        GenUtils.ClearTrees(new Point16(68, 47), origin.ToPoint16());

                        StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/RuinChapels", randVariant, origin.ToPoint16(), Mod);

                        TemplarPoint = origin.ToPoint16();
                        placed = true;
                    }

                    Point originPoint = TemplarPoint.ToPoint();

                    BaseWorldGen.SmoothTiles(originPoint.X, originPoint.Y, originPoint.X + 69, originPoint.Y + 48);
                    for (int i = originPoint.X - 1; i < originPoint.X + 69; i++)
                    {
                        for (int j = originPoint.Y - 1; j < originPoint.Y + 48; j++)
                        {
                            WorldGen.SpreadGrass(i, j);
                        }
                    }
                    WorldUtils.Gen(originPoint, new Shapes.Rectangle(68, 47), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));

                    for (int i = originPoint.X; i < originPoint.X + 68; i++)
                    {
                        for (int j = originPoint.Y; j < originPoint.Y + 47; j++)
                        {
                            WorldGen.GrowTree(i, j - 1);
                            if (WorldGen.genRand.NextBool(4))
                                WorldGen.PlacePot(i, j - 1);
                        }
                    }
                    GenVars.structures.AddProtectedStructure(new Rectangle(originPoint.X, originPoint.Y, 68, 47));

                    Point16 dims = StructureHelper.API.MultiStructureGenerator.GetStructureDimensions("WorldGeneration/Ruins3", Mod, randVariant);
                    placed = false;
                    attempts2 = 0;
                    flatTries = 0;
                    origin = Vector2.Zero;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = originPoint.X;
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;
                        origin = new(placeX - 8, placeY - 13);

                        if (attempts2 >= (flatTries >= 10000 ? 800 : 300))
                        {
                            flatTries++;
                            attempts2 = 0;
                        }
                        if (flatTries < 100)
                            progress.Message = "Ruining buildings...Finding Flat Ground (" + attempts2 + "/" + 300 + ")";
                        else
                            progress.Message = "Ruining buildings...Finding literally anywhere to place this darn ruin";

                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < (flatTries >= 10000 ? 800 : 300))
                                placeX = originPoint.X + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            if (!WorldGen.InWorld(placeX, placeY))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;
                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || tile.TileType == TileID.Stone || tile.TileType == TileID.JungleGrass;
                            if (!onTile)
                                continue;

                            origin = new(placeX - 8, placeY - 13);
                            if (flatTries < 100 && !CheckFlat((int)origin.X, placeY, dims.X, 2 + flatTries))
                                continue;

                            if (flatTries < 100 && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y)))
                                continue;

                            bool whitelist = false;
                            for (int i = 0; i <= dims.X; i++)
                            {
                                for (int j = 0; j <= dims.Y; j++)
                                {
                                    int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                                    if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type) || type == TileID.GrayBrick || type == TileID.StoneSlab || type == TileType<HeartOfThornsTile>())
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (flatTries < 100)
                            {
                                for (int i = 0; i <= dims.X; i++)
                                {
                                    for (int j = 0; j <= dims.Y; j++)
                                    {
                                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        progress.Message = "Ruining buildings...";

                        GenUtils.ClearTrees(dims, origin.ToPoint16());

                        StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/Ruins3", randVariant, origin.ToPoint16(), Mod);

                        placed = true;
                    }

                    BaseWorldGen.SmoothTiles((int)origin.X, (int)origin.Y, (int)origin.X + dims.X, (int)origin.Y + dims.Y);
                    for (int i = (int)origin.X - 1; i < (int)origin.X + dims.X + 1; i++)
                    {
                        for (int j = (int)origin.Y - 1; j < (int)origin.Y + dims.Y + 1; j++)
                        {
                            WorldGen.SpreadGrass(i, j);
                        }
                    }
                    WorldUtils.Gen(origin.ToPoint(), new Shapes.Rectangle(dims.X, dims.Y), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));

                    for (int i = (int)origin.X; i < (int)origin.X + dims.X; i++)
                    {
                        for (int j = (int)origin.Y; j < (int)origin.Y + dims.Y; j++)
                        {
                            WorldGen.GrowTree(i, j - 1);
                            if (WorldGen.genRand.NextBool(4))
                                WorldGen.PlacePot(i, j - 1);
                        }
                    }
                    GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));

                    dims = StructureHelper.API.MultiStructureGenerator.GetStructureDimensions("WorldGeneration/Ruins1", Mod, randVariant);
                    placed = false;
                    attempts2 = 0;
                    flatTries = 0;
                    origin = Vector2.Zero;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = originPoint.X;
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;
                        origin = new(placeX - 7, placeY - 13);

                        if (attempts2 >= (flatTries >= 10000 ? 800 : 300))
                        {
                            flatTries++;
                            attempts2 = 0;
                        }
                        if (flatTries < 100)
                            progress.Message = "Ruining buildings...Finding Flat Ground (" + attempts2 + "/" + 300 + ")";
                        else
                            progress.Message = "Ruining buildings...Finding literally anywhere to place this darn ruin";

                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < (flatTries >= 10000 ? 800 : 300))
                                placeX = originPoint.X + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            if (!WorldGen.InWorld(placeX, placeY))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;
                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || tile.TileType == TileID.Stone || tile.TileType == TileID.JungleGrass;
                            if (!onTile)
                                continue;

                            origin = new(placeX - 7, placeY - 13);
                            if (flatTries < 100 && !CheckFlat((int)origin.X, placeY, dims.X, 2 + flatTries))
                                continue;

                            if (flatTries < 100 && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y)))
                                continue;

                            bool whitelist = false;
                            for (int i = 0; i <= dims.X; i++)
                            {
                                for (int j = 0; j <= dims.Y; j++)
                                {
                                    int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                                    if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type) || type == TileID.GrayBrick || type == TileID.StoneSlab || type == TileType<HeartOfThornsTile>())
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (flatTries < 100)
                            {
                                for (int i = 0; i <= dims.X; i++)
                                {
                                    for (int j = 0; j <= dims.Y; j++)
                                    {
                                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        GenUtils.ClearTrees(dims, origin.ToPoint16());

                        StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/Ruins1", randVariant, origin.ToPoint16(), Mod);

                        placed = true;
                    }

                    BaseWorldGen.SmoothTiles((int)origin.X, (int)origin.Y, (int)origin.X + dims.X, (int)origin.Y + dims.Y);
                    for (int i = (int)origin.X - 1; i < (int)origin.X + dims.X + 1; i++)
                    {
                        for (int j = (int)origin.Y - 1; j < (int)origin.Y + dims.Y + 1; j++)
                        {
                            WorldGen.SpreadGrass(i, j);
                        }
                    }
                    WorldUtils.Gen(origin.ToPoint(), new Shapes.Rectangle(dims.X, dims.Y), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));

                    for (int i = (int)origin.X; i < (int)origin.X + dims.X; i++)
                    {
                        for (int j = (int)origin.Y; j < (int)origin.Y + dims.Y; j++)
                        {
                            WorldGen.GrowTree(i, j - 1);
                            if (WorldGen.genRand.NextBool(4))
                                WorldGen.PlacePot(i, j - 1);
                        }
                    }
                    GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));

                    dims = StructureHelper.API.MultiStructureGenerator.GetStructureDimensions("WorldGeneration/Ruins2", Mod, randVariant);
                    placed = false;
                    attempts2 = 0;
                    flatTries = 0;
                    origin = Vector2.Zero;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = originPoint.X;
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;
                        origin = new(placeX - 7, placeY - 9);

                        if (attempts2 >= (flatTries >= 10000 ? 800 : 300))
                        {
                            flatTries++;
                            attempts2 = 0;
                        }
                        if (flatTries < 100)
                            progress.Message = "Ruining buildings...Finding Flat Ground (" + attempts2 + "/" + 300 + ")";
                        else
                            progress.Message = "Ruining buildings...Finding literally anywhere to place this darn ruin";

                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < (flatTries >= 10000 ? 800 : 300))
                                placeX = originPoint.X + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            if (!WorldGen.InWorld(placeX, placeY))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;
                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || tile.TileType == TileID.Stone || tile.TileType == TileID.JungleGrass;
                            if (!onTile)
                                continue;

                            origin = new(placeX - 7, placeY - 9);
                            if (flatTries < 100 && !CheckFlat((int)origin.X, placeY, dims.X, 2 + flatTries))
                                continue;

                            if (flatTries < 100 && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y)))
                                continue;

                            bool whitelist = false;
                            for (int i = 0; i <= dims.X; i++)
                            {
                                for (int j = 0; j <= dims.Y; j++)
                                {
                                    int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                                    if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type) || type == TileID.GrayBrick || type == TileID.StoneSlab || type == TileType<HeartOfThornsTile>())
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (flatTries < 100)
                            {
                                for (int i = 0; i <= dims.X; i++)
                                {
                                    for (int j = 0; j <= dims.Y; j++)
                                    {
                                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        GenUtils.ClearTrees(dims, origin.ToPoint16());

                        StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/Ruins2", randVariant, origin.ToPoint16(), Mod);

                        placed = true;
                    }

                    BaseWorldGen.SmoothTiles((int)origin.X, (int)origin.Y, (int)origin.X + dims.X, (int)origin.Y + dims.Y);
                    for (int i = (int)origin.X - 1; i < (int)origin.X + dims.X + 1; i++)
                    {
                        for (int j = (int)origin.Y - 1; j < (int)origin.Y + dims.Y + 1; j++)
                        {
                            WorldGen.SpreadGrass(i, j);
                        }
                    }
                    WorldUtils.Gen(origin.ToPoint(), new Shapes.Rectangle(dims.X, dims.Y), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));

                    for (int i = (int)origin.X; i < (int)origin.X + dims.X; i++)
                    {
                        for (int j = (int)origin.Y; j < (int)origin.Y + dims.Y; j++)
                        {
                            WorldGen.GrowTree(i, j - 1);
                            if (WorldGen.genRand.NextBool(4))
                                WorldGen.PlacePot(i, j - 1);
                        }
                    }
                    GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));

                    dims = StructureHelper.API.MultiStructureGenerator.GetStructureDimensions("WorldGeneration/Ruins4", Mod, randVariant);
                    placed = false;
                    attempts2 = 0;
                    flatTries = 0;
                    origin = Vector2.Zero;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = originPoint.X;
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;
                        origin = new(placeX - 16, placeY - 27);

                        if (attempts2 >= (flatTries >= 10000 ? 800 : 300))
                        {
                            flatTries++;
                            attempts2 = 0;
                        }
                        if (flatTries < 100)
                            progress.Message = "Ruining buildings...Finding Flat Ground (" + attempts2 + "/" + 300 + ")";
                        else
                            progress.Message = "Ruining buildings...Finding literally anywhere to place this darn ruin";

                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < (flatTries >= 10000 ? 800 : 300))
                                placeX = originPoint.X + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            if (!WorldGen.InWorld(placeX, placeY))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while ((!WorldGen.SolidTile(placeX, placeY) || Framing.GetTileSafely(placeX, placeY).TileType == TileID.LeafBlock) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;
                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = TileID.Sets.Conversion.Grass[tile.TileType] || tile.TileType == TileID.Stone || tile.TileType == TileID.JungleGrass;
                            if (!onTile)
                                continue;

                            origin = new(placeX - 16, placeY - 27);
                            if (flatTries < 100 && !CheckFlat((int)origin.X + 9, placeY, 14, 2 + flatTries))
                                continue;

                            if (flatTries < 100 && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y)))
                                continue;

                            bool whitelist = false;
                            for (int i = 0; i <= dims.X; i++)
                            {
                                for (int j = 0; j <= dims.Y; j++)
                                {
                                    int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                                    if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type) || type == TileID.GrayBrick || type == TileID.StoneSlab || type == TileType<HeartOfThornsTile>())
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (flatTries < 100)
                            {
                                for (int i = 0; i <= dims.X; i++)
                                {
                                    for (int j = 0; j <= dims.Y; j++)
                                    {
                                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        GenUtils.ClearTrees(dims, origin.ToPoint16());

                        StructureHelper.API.MultiStructureGenerator.GenerateMultistructureSpecific("WorldGeneration/Ruins4", randVariant, origin.ToPoint16(), Mod);

                        placed = true;
                    }

                    BaseWorldGen.SmoothTiles((int)origin.X, (int)origin.Y, (int)origin.X + dims.X, (int)origin.Y + dims.Y);
                    for (int i = (int)origin.X - 1; i < (int)origin.X + dims.X + 1; i++)
                    {
                        for (int j = (int)origin.Y - 1; j < (int)origin.Y + dims.Y + 1; j++)
                        {
                            WorldGen.SpreadGrass(i, j);
                        }
                    }
                    WorldUtils.Gen(origin.ToPoint(), new Shapes.Rectangle(dims.X, dims.Y), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));

                    for (int i = (int)origin.X; i < (int)origin.X + dims.X; i++)
                    {
                        for (int j = (int)origin.Y; j < (int)origin.Y + dims.Y; j++)
                        {
                            WorldGen.GrowTree(i, j - 1);
                            if (WorldGen.genRand.NextBool(4))
                                WorldGen.PlacePot(i, j - 1);
                        }
                    }
                    GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));
                    #endregion
                }));
                tasks.Add(new PassLegacy("Special Ancient Decal", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Ancient Decal Special
                    progress.Message = "Putting spirits to rest..Assassin's Tomb";
                    bool placed = false;
                    int attempts = 0;

                    while (!placed && attempts++ < 10000)
                    {
                        if (attempts > 500)
                            progress.Message = "Putting spirits to rest..Assassin's Tomb\n(Attempts to find valid spot: " + attempts + "/2000)";
                        if (attempts > 2000)
                            progress.Message = "Putting spirits to rest..Assassin's Tomb\n(Failsafe: Ignoring other biome tiles)";

                        int tilesX = WorldGen.genRand.Next((int)(Main.maxTilesX * .3f), (int)(Main.maxTilesX * .7f));
                        int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * .4f), (int)(Main.maxTilesY * .7f));
                        if (!WorldGen.InWorld(tilesX, tilesY))
                            continue;

                        int roomNum = Main.rand.Next(4, 7);
                        bool blacklist = false;
                        int stoneScore = 0;
                        int emptyScore = 0;
                        for (int x = 0; x < 25 + (25 * roomNum); x++)
                        {
                            for (int y = 0; y < 39; y++)
                            {
                                bool a = !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y));
                                if (Main.remixWorld || Main.zenithWorld)
                                    a = false;

                                int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type) || TileID.Sets.Conversion.Sandstone[type] || a)
                                {
                                    blacklist = true;
                                    break;
                                }
                                bool onTile = type is TileID.Stone or TileID.Dirt;
                                if (Main.remixWorld || Main.zenithWorld)
                                    onTile = type is TileID.Stone or TileID.Dirt or TileID.Ebonstone or TileID.Crimstone;
                                if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && onTile)
                                    stoneScore++;
                                else if (!TileID.Sets.Ore[type])
                                    emptyScore++;
                            }
                        }
                        if (blacklist)
                            continue;
                        if (stoneScore < (emptyScore * 1.5f) && attempts < 2000)
                            continue;

                        Vector2 origin = new(tilesX, tilesY);
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/AncientDecalRSpirit1", origin.ToPoint16(), Mod);
                        Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/AncientDecalRSpirit1", Mod);
                        GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));

                        origin.X += 25;
                        origin.Y += 14;
                        for (int i = 0; i < roomNum - 2; i++)
                        {
                            origin.X += 25;
                            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/AncientDecalM", origin.ToPoint16(), Mod);
                        }
                        origin.X += 25;
                        StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/AncientDecalL", origin.ToPoint16(), Mod);

                        for (int x = 0; x < 25 + (25 * roomNum); x++)
                        {
                            for (int y = 0; y < 39; y++)
                            {
                                if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                {
                                    WorldGen.GrowTreeWithSettings(tilesX + x, tilesY + y, ElderTree.Tree_Elder);

                                    if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                    {
                                        if (WorldGen.genRand.NextBool(8))
                                            GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                    }
                                    if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<ElderWoodPlatformTile>())
                                        WorldGen.KillTile(tilesX + x, tilesY + y, true);
                                    if (WorldGen.genRand.NextBool(5) && Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<AncientGoldCoinPileTile>() && Framing.GetTileSafely(tilesX + x, tilesY + y - 1).TileType != TileType<AncientGoldCoinPileTile>())
                                        WorldGen.KillTile(tilesX + x, tilesY + y, noItem: true);
                                }
                            }
                        }
                        placed = true;
                    }
                    progress.Message = "Putting spirits to rest..Old Man's Tomb";
                    progress.Set(.2f);

                    bool placed3 = false;
                    attempts = 0;
                    while (!placed3 && attempts++ < 10000)
                    {
                        if (attempts > 500)
                            progress.Message = "Putting spirits to rest..Old Man's Tomb\n(Attempts to find valid spot: " + attempts + "/2000)";
                        if (attempts > 2000)
                            progress.Message = "Putting spirits to rest..Old Man's Tomb\n(Failsafe: Ignoring other biome tiles)";

                        int tilesX = WorldGen.genRand.Next((int)(Main.maxTilesX * .3f), (int)(Main.maxTilesX * .7f));
                        int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * .4f), (int)(Main.maxTilesY * .7f));
                        if (!WorldGen.InWorld(tilesX, tilesY))
                            continue;

                        int roomNum = Main.rand.Next(6, 9);
                        bool blacklist = false;
                        int stoneScore = 0;
                        int emptyScore = 0;
                        for (int x = 0; x < 25 + (25 * roomNum); x++)
                        {
                            for (int y = 0; y < 44; y++)
                            {
                                bool a = !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y));
                                if (Main.remixWorld || Main.zenithWorld)
                                    a = false;

                                int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type) || TileID.Sets.Conversion.Sandstone[type] || a)
                                {
                                    blacklist = true;
                                    break;
                                }
                                bool onTile = type is TileID.Stone or TileID.Dirt;
                                if (Main.remixWorld || Main.zenithWorld)
                                    onTile = type is TileID.Stone or TileID.Dirt or TileID.Ebonstone or TileID.Crimstone;
                                if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && onTile)
                                    stoneScore++;
                                else if (!TileID.Sets.Ore[type])
                                    emptyScore++;
                            }
                        }
                        if (blacklist)
                            continue;
                        if (stoneScore < (emptyScore * 1.5f) && attempts < 2000)
                            continue;

                        Vector2 origin = new(tilesX, tilesY);
                        StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/AncientDecalR", origin.ToPoint16(), Mod);
                        for (int i = 0; i < roomNum - 2; i++)
                        {
                            origin.X += 25;
                            StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/AncientDecalM", origin.ToPoint16(), Mod);
                        }
                        origin.X += 25;
                        origin.Y -= 19;
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/AncientDecalLSpirit1", origin.ToPoint16(), Mod);
                        Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/AncientDecalLSpirit1", Mod);
                        GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));

                        for (int x = 0; x < 25 + (25 * roomNum); x++)
                        {
                            for (int y = 0; y < 44; y++)
                            {
                                if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                {
                                    WorldGen.GrowTreeWithSettings(tilesX + x, tilesY + y, ElderTree.Tree_Elder);

                                    if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                    {
                                        if (WorldGen.genRand.NextBool(8))
                                            GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                    }
                                    if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<ElderWoodPlatformTile>())
                                        WorldGen.KillTile(tilesX + x, tilesY + y, true);
                                    if (WorldGen.genRand.NextBool(5) && Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<AncientGoldCoinPileTile>() && Framing.GetTileSafely(tilesX + x, tilesY + y - 1).TileType != TileType<AncientGoldCoinPileTile>())
                                        WorldGen.KillTile(tilesX + x, tilesY + y, noItem: true);
                                }
                            }
                        }
                        placed3 = true;
                    }
                    progress.Message = "Putting spirits to rest..Frozen Tomb";
                    progress.Set(.4f);

                    bool placed4 = false;
                    attempts = 0;
                    while (!placed4 && attempts++ < 10000)
                    {
                        if (attempts > 500)
                            progress.Message = "Putting spirits to rest..Frozen Tomb\n(Attempts to find valid spot: " + attempts + "/2000)";
                        if (attempts > 2000)
                            progress.Message = "Putting spirits to rest..Frozen Tomb\n(Failsafe: Ignoring other biome tiles)";

                        int tilesX = WorldGen.genRand.Next(60, Main.maxTilesX - 250);
                        int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * .3f), (int)(Main.maxTilesY * .8f));
                        if (!WorldGen.InWorld(tilesX, tilesY))
                            continue;

                        int roomNum = Main.rand.Next(2, 4);
                        int bigRoom = roomNum / 2;
                        bool blacklist = false;
                        int stoneScore = 0;
                        int emptyScore = 0;
                        for (int x = 0; x < 30 + (30 * roomNum); x++)
                        {
                            for (int y = 0; y < 50; y++)
                            {
                                bool a = !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y));
                                if (Main.remixWorld || Main.zenithWorld)
                                    a = false;

                                int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type) || a)
                                {
                                    blacklist = true;
                                    break;
                                }
                                if (type == TileID.IceBlock || type == TileID.SnowBlock)
                                    stoneScore++;
                                else if (!TileID.Sets.Ore[type])
                                    emptyScore++;
                            }
                        }
                        if (blacklist)
                            continue;
                        if (stoneScore < (emptyScore * 1.5f) && attempts < 2000)
                            continue;

                        Vector2 origin = new(tilesX, tilesY);
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/IceDecalR", origin.ToPoint16(), Mod);
                        for (int i = 0; i < roomNum; i++)
                        {
                            origin.X += 30;
                            if (i == bigRoom)
                            {
                                origin.Y -= 6;
                                StructureHelper.API.Generator.GenerateStructure("WorldGeneration/IceDecalMSpecial1", origin.ToPoint16(), Mod);
                                Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/IceDecalMSpecial1", Mod);
                                GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));
                                origin.X += 30;
                                origin.Y += 6;
                            }
                            else
                                StructureHelper.API.MultiStructureGenerator.GenerateMultistructureRandom("WorldGeneration/IceDecalM", origin.ToPoint16(), Mod);
                        }
                        origin.X += 30;
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/IceDecalL", origin.ToPoint16(), Mod);

                        for (int x = 0; x < 30 + (30 * roomNum); x++)
                        {
                            for (int y = 0; y < 50; y++)
                            {
                                if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                {
                                    List<int> GathicTileArray = new() { TileType<GathicStoneTile>(), TileType<GathicStoneBrickTile>() };
                                    for (int n = 1; n < 3; n++)
                                    {
                                        bool gathic = false;
                                        bool tileUp = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x, tilesY + y - n).TileType);
                                        bool tileDown = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x, tilesY + y + n).TileType);
                                        bool tileLeft = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x - n, tilesY + y).TileType);
                                        bool tileRight = GathicTileArray.Contains(Framing.GetTileSafely(tilesX + x + n, tilesY + y).TileType);
                                        if (tileUp)
                                            gathic = true;
                                        else if (tileDown)
                                            gathic = true;
                                        else if (tileLeft)
                                            gathic = true;
                                        else if (tileRight)
                                            gathic = true;

                                        if (gathic && Main.rand.NextBool(n))
                                        {
                                            if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneTile>())
                                                Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = (ushort)TileType<GathicColdstoneTile>();
                                            if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneBrickTile>())
                                                Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = (ushort)TileType<GathicColdstoneBrickTile>();
                                        }
                                    }
                                    if (WorldGen.genRand.NextBool(3))
                                    {
                                        if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneTile>())
                                            Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = TileID.IceBlock;
                                        if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType == TileType<GathicFroststoneBrickTile>())
                                            Framing.GetTileSafely(tilesX + x, tilesY + y).TileType = TileID.IceBrick;
                                        if (Framing.GetTileSafely(tilesX + x, tilesY + y).WallType == WallType<GathicFroststoneWallTile>())
                                            Framing.GetTileSafely(tilesX + x, tilesY + y).WallType = WallID.IceUnsafe;
                                        if (Framing.GetTileSafely(tilesX + x, tilesY + y).WallType == WallType<GathicFroststoneBrickWallTile>())
                                            Framing.GetTileSafely(tilesX + x, tilesY + y).WallType = WallID.IceBrick;
                                    }
                                    if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                    {
                                        if (WorldGen.genRand.NextBool(8))
                                            GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                    }
                                }
                            }
                        }
                        placed4 = true;
                    }
                    progress.Message = "Putting spirits to rest..Knight's Tomb";
                    progress.Set(.6f);

                    bool placed2 = false;
                    attempts = 0;
                    while (!placed2 && attempts++ < 10000)
                    {
                        if (attempts > 500)
                            progress.Message = "Putting spirits to rest..Knight's Tomb\n(Attempts to find valid spot: " + attempts + "/2000)";
                        if (attempts > 2000)
                            progress.Message = "Putting spirits to rest..Knight's Tomb\n(Failsafe: Ignoring other biome tiles)";

                        int tilesX = TemplarPoint.X + WorldGen.genRand.Next(-300, 300);
                        int tilesY = WorldGen.genRand.Next((int)(Main.worldSurface + 20), (int)(Main.maxTilesY * .38f));
                        if (!WorldGen.InWorld(tilesX, tilesY))
                            continue;

                        bool blacklist = false;
                        int stoneScore = 0;
                        int emptyScore = 0;
                        for (int x = 0; x < 53; x++)
                        {
                            for (int y = 0; y < 33; y++)
                            {
                                bool a = !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y));
                                if (Main.remixWorld || Main.zenithWorld)
                                    a = false;

                                int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type) || a)
                                {
                                    blacklist = true;
                                    break;
                                }
                                bool onTile = type is TileID.Stone or TileID.Dirt;
                                if (Main.remixWorld || Main.zenithWorld)
                                    onTile = type is TileID.Stone or TileID.Dirt or TileID.Ebonstone or TileID.Crimstone;
                                if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && onTile)
                                    stoneScore++;
                                else if (!TileID.Sets.Ore[type])
                                    emptyScore++;
                            }
                        }
                        if (blacklist)
                            continue;
                        if (stoneScore < (int)(emptyScore * 1.5) && attempts < 2000)
                            continue;

                        Vector2 origin = new(tilesX, tilesY);
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/CommonGuardTomb", origin.ToPoint16(), Mod);
                        Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/CommonGuardTomb", Mod);
                        GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));
                        for (int x = 0; x < 53; x++)
                        {
                            for (int y = 0; y < 33; y++)
                            {
                                if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                {
                                    if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                    {
                                        if (WorldGen.genRand.NextBool(8))
                                            GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                    }
                                    if (WorldGen.genRand.NextBool(3))
                                        WorldGen.PlacePot(tilesX + x, tilesY + y - 1, 28, 2);
                                    if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType is TileID.Stone or TileID.Dirt)
                                        BaseWorldGen.SmoothTiles(tilesX + x, tilesY + y, tilesY + x + 1, tilesY + y + 1);
                                }
                            }
                        }
                        placed2 = true;
                    }
                    progress.Message = "Putting spirits to rest..Jungle Tomb";
                    progress.Set(.8f);

                    bool placed5 = false;
                    attempts = 0;
                    while (!placed5 && attempts++ < 10000)
                    {
                        if (attempts > 500)
                            progress.Message = "Putting spirits to rest..Jungle Tomb\n(Attempts to find valid spot: " + attempts + "/2000)";
                        if (attempts > 2000)
                            progress.Message = "Putting spirits to rest..Jungle Tomb\n(Failsafe: Ignoring other biome tiles)";

                        int tilesX = WorldGen.genRand.Next((int)(Main.maxTilesX * .1f), (int)(Main.maxTilesX * .9f));
                        int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * .5f), (int)(Main.maxTilesY * .7f));
                        if (!WorldGen.InWorld(tilesX, tilesY))
                            continue;

                        Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/JungleDecalSpecial1", Mod);

                        bool blacklist = false;
                        int stoneScore = 0;
                        int emptyScore = 0;
                        for (int x = 0; x < dims.X; x++)
                        {
                            for (int y = 0; y < dims.Y; y++)
                            {
                                int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type) || !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y)))
                                {
                                    blacklist = true;
                                    break;
                                }
                                if (Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile && (type == TileID.Mud || type == TileID.JungleGrass))
                                    stoneScore++;
                                else if (!TileID.Sets.Ore[type])
                                    emptyScore++;
                            }
                        }
                        if (blacklist)
                            continue;
                        if (stoneScore < (int)(emptyScore * 1.5) && attempts < 2000)
                            continue;

                        Vector2 origin = new(tilesX, tilesY);
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/JungleDecalSpecial1", origin.ToPoint16(), Mod);
                        GenVars.structures.AddProtectedStructure(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y));
                        for (int x = 0; x < dims.X; x++)
                        {
                            for (int y = 0; y < dims.Y; y++)
                            {
                                if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                {
                                    if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                    {
                                        if (WorldGen.genRand.NextBool(8))
                                            GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                    }
                                    if (WorldGen.genRand.NextBool(3))
                                        WorldGen.PlacePot(tilesX + x, tilesY + y - 1, 28, Main.rand.Next(7, 10));
                                    if (Framing.GetTileSafely(tilesX + x, tilesY + y).TileType is TileID.Mud or TileID.JungleGrass)
                                        BaseWorldGen.SmoothTiles(tilesX + x, tilesY + y, tilesY + x + 1, tilesY + y + 1);
                                }
                            }
                        }
                        placed5 = true;
                    }
                    #endregion
                }));
                tasks.Add(new PassLegacy("Portals", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Surface Portal
                    progress.Message = "Thinking with portals...Surface Portal";
                    Mod mod = Redemption.Instance;
                    Dictionary<Color, int> colorToTile = new()
                    {
                        [new Color(255, 0, 0)] = TileID.Dirt,
                        [new Color(0, 255, 0)] = TileID.Grass,
                        [new Color(0, 0, 255)] = TileID.Emerald,
                        [new Color(0, 255, 255)] = TileType<ElderWoodTile>(),
                        [new Color(255, 0, 255)] = TileType<AncientHallBrickTileSafe>(),
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };

                    Dictionary<Color, int> colorToWall = new()
                    {
                        [new Color(0, 255, 0)] = WallID.DirtUnsafe3,
                        [new Color(0, 0, 255)] = WallID.DirtUnsafe1,
                        [new Color(0, 255, 255)] = WallID.GrassUnsafe,
                        [new Color(255, 0, 0)] = WallType<AncientHallPillarWallTile>(),
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };

                    bool placed = false;
                    int attempts2 = 0;
                    while (!placed)
                    {
                        attempts2++;
                        int placeX = WorldGen.genRand.Next(0, Main.maxTilesX);
                        int placeY = (int)Main.worldSurface - 160;
                        bool fail = true;
                        Vector2 origin = new(placeX - 34, placeY - 11);

                        if (attempts2 < Main.maxTilesX / 2)
                            progress.Message = "Thinking with portals...Finding Flat Ground (" + attempts2 + "/" + Main.maxTilesX / 2 + ")";
                        else
                            progress.Message = "Thinking with portals...Finding literally anywhere to place this darn portal";

                        for (int m = -1; m <= 1; m += 2)
                        {
                            placeY = (int)Main.worldSurface - 160;

                            if (attempts2 < Main.maxTilesX / 2)
                                placeX = Main.spawnTileX + (m * attempts2);

                            if (Main.remixWorld || Main.zenithWorld)
                                placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                            int spawnNear = 300;
                            if (!WorldGen.InWorld(placeX, placeY) || (placeX > Main.spawnTileX - spawnNear && placeX < Main.spawnTileX + spawnNear))
                                continue;

                            while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                                placeY--;

                            while (!WorldGen.SolidTile(placeX, placeY) && placeY <= Main.worldSurface)
                            {
                                placeY++;
                            }
                            // If we went under the world's surface, try again
                            if (placeY > Main.worldSurface)
                                continue;
                            Tile tile = Framing.GetTileSafely(placeX, placeY);
                            bool onTile = tile.TileType != TileID.Grass;
                            if (Main.remixWorld || Main.zenithWorld)
                                onTile = tile.TileType != TileID.CorruptGrass && tile.TileType != TileID.CrimsonGrass && tile.TileType != TileID.CrimsonJungleGrass && tile.TileType != TileID.CorruptJungleGrass;
                            if (onTile)
                                continue;
                            if (attempts2 < (Main.maxTilesX / 2) && !CheckFlat(placeX, placeY, 10, 2))
                                continue;

                            origin = new(placeX - 34, placeY - 11);
                            if (attempts2 < Main.maxTilesX && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, 60, 82)))
                                continue;

                            bool whitelist = false;
                            for (int i = 0; i <= 60; i++)
                            {
                                for (int j = 0; j <= 82; j++)
                                {
                                    int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                                    if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type) || type == TileID.SnowBlock || type == TileID.Sand || type == TileType<HeartOfThornsTile>())
                                    {
                                        whitelist = true;
                                        break;
                                    }
                                }
                            }
                            if (attempts2 < Main.maxTilesX / 2)
                            {
                                for (int i = 0; i <= 60; i++)
                                {
                                    for (int j = 0; j <= 20; j++)
                                    {
                                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                                        {
                                            whitelist = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (whitelist)
                                continue;

                            fail = false;
                            break;
                        }
                        if (fail)
                            continue;

                        progress.Message = "Thinking with portals...Surface Portal";

                        TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/NewbCave");
                        TexGenData texWall = TexGen.GetTextureForGen("Redemption/WorldGeneration/NewbCaveWalls");
                        TexGenData texClear = TexGen.GetTextureForGen("Redemption/WorldGeneration/NewbCaveClear");

                        GenUtils.ClearTrees(new Point16(60, 82), origin.ToPoint16());

                        TexGen genC = TexGen.GetTexGenerator(texClear, colorToTile);
                        genC.Generate((int)origin.X, (int)origin.Y, true, false);

                        TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWall, colorToWall);
                        gen.Generate((int)origin.X, (int)origin.Y, true, false, progress);


                        newbCavePoint = origin.ToPoint16();
                        placed = true;
                    }

                    Point originPoint = newbCavePoint.ToPoint();
                    GenUtils.ObjectPlace(originPoint.X + 34, originPoint.Y + 10, (ushort)TileType<AnglonPortalTile>());
                    GenUtils.ObjectPlace(originPoint.X + 22, originPoint.Y + 9, (ushort)TileType<ElderWoodWorkbenchTile>());
                    GenUtils.ObjectPlace(originPoint.X + 23, originPoint.Y + 8, (ushort)TileType<DemonScrollTile>());
                    GenUtils.ObjectPlace(originPoint.X + 34, originPoint.Y + 64, (ushort)TileType<NewbMound>());

                    BaseWorldGen.SmoothTiles(originPoint.X, originPoint.Y, originPoint.X + 60, originPoint.Y + 82);
                    for (int i = originPoint.X; i < originPoint.X + 60; i++)
                    {
                        for (int j = originPoint.Y; j < originPoint.Y + 82; j++)
                            WorldGen.KillTile(i, j, true);
                    }
                    for (int i = originPoint.X; i < originPoint.X + 60; i++)
                    {
                        for (int j = originPoint.Y; j < originPoint.Y + 30; j++)
                        {
                            WorldGen.SpreadGrass(i, j);
                        }
                    }
                    WorldUtils.Gen(originPoint, new Shapes.Rectangle(60, 82), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));
                    for (int i = originPoint.X + 13; i < originPoint.X + 53; i++)
                    {
                        for (int j = originPoint.Y + 66; j < originPoint.Y + 74; j++)
                        {
                            if (!Framing.GetTileSafely(i, j).HasTile)
                                WorldGen.PlaceLiquid(i, j, (byte)LiquidID.Water, 255);
                        }
                    }

                    for (int i = originPoint.X; i < originPoint.X + 60; i++)
                    {
                        for (int j = originPoint.Y; j < originPoint.Y + 82; j++)
                        {
                            WorldGen.GrowTree(i, j - 1);
                            if (Framing.GetTileSafely(i, j).TileType == TileID.Dirt && !Framing.GetTileSafely(i, j - 1).HasTile &&
                                Framing.GetTileSafely(i, j).HasTile)
                            {
                                if (WorldGen.genRand.NextBool(2))
                                {
                                    int rand = WorldGen.genRand.Next(47, 49);
                                    WorldGen.PlaceObject(i, j - 1, TileID.LargePiles2, true, rand);
                                }
                            }
                            if (WorldGen.genRand.NextBool(2))
                                WorldGen.PlacePot(i, j - 1);
                        }
                    }
                    GenVars.structures.AddProtectedStructure(new Rectangle(originPoint.X, originPoint.Y, 60, 82));
                    #endregion
                }));
                tasks.Add(new PassLegacy("Jo Shrine", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    if (GoldenGatewayPoint == Point16.Zero && JoShrinePoint == Point16.Zero)
                        JoShrineGen(ref progress);
                }));
                tasks.Add(new PassLegacy("Blazing Bastion", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    progress.Message = "Building Blazing Bastions";

                    if (CrossMod.CrossMod.Calamity.Enabled)
                        bastionLeftSide = Main.dungeonX < Main.maxTilesX / 2;
                    if (CrossMod.CrossMod.Spooky.Enabled)
                    {
                        Point16 valleyPos = (Point16)CrossMod.CrossMod.Spooky.Instance.Call("BiomePositions", "EyeValleyCenter");
                        bastionLeftSide = valleyPos.X > Main.maxTilesX / 2;
                    }
                    if (CrossMod.CrossMod.Infernum.Enabled || CrossMod.CrossMod.Synergia.Enabled || CrossMod.CrossMod.SecretsOfTheShadows.Enabled)
                        bastionLeftSide = true;

                    Point16 origin = new(Main.maxTilesX - 332, Main.maxTilesY - 192);
                    BlazingBastion biome = new();
                    biome.Place(origin.ToPoint(), GenVars.structures);
                }));
                tasks.Add(new PassLegacy("Portals 2", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    if (gathicPortalPoint == Point16.Zero)
                        UndergroundPortalGen(ref progress);
                }));
                tasks.Add(new PassLegacy("Ruined Demon Hold", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Ruined Demon Hold
                    progress.Message = "Placing demonic homes";

                    bool placed = false;
                    int attempts = 0;

                    Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/RuinedDemonFort", Mod);
                    while (!placed && attempts++ < 10000)
                    {
                        int tilesX = WorldGen.genRand.Next((int)(Main.maxTilesX * .4f), (int)(Main.maxTilesX * .6f));
                        int tilesY = WorldGen.genRand.Next((int)(Main.maxTilesY * .75f), (int)(Main.maxTilesY * .8f));
                        if (!WorldGen.InWorld(tilesX, tilesY))
                            continue;

                        bool blacklist = false;
                        for (int x = 0; x < dims.X; x++)
                        {
                            for (int y = 0; y < dims.Y; y++)
                            {
                                int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type) || type == TileID.Ash || !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y)))
                                {
                                    blacklist = true;
                                    break;
                                }
                            }
                        }
                        if (blacklist)
                            continue;

                        Vector2 origin = new(tilesX, tilesY);
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/RuinedDemonFort", origin.ToPoint16(), Mod);
                        WorldUtils.Gen(origin.ToPoint(), new Shapes.Rectangle(dims.X, dims.Y), Actions.Chain(new GenAction[]
                        {
                            new Actions.SetLiquid(0, 0)
                        }));
                        for (int x = 0; x < dims.X; x++)
                        {
                            for (int y = 0; y < dims.Y; y++)
                            {
                                if (WorldGen.InWorld(tilesX + x, tilesY + y))
                                {
                                    if (!Framing.GetTileSafely(tilesX + x, tilesY + y - 1).HasTile && Framing.GetTileSafely(tilesX + x, tilesY + y).HasTile)
                                    {
                                        if (WorldGen.genRand.NextBool(8))
                                            GenUtils.PlaceSkeletalRemains(tilesX + x, tilesY + y);
                                    }
                                    if (WorldGen.genRand.NextBool(3))
                                        WorldGen.PlacePot(tilesX + x, tilesY + y - 1, 28, Main.rand.Next(13, 16));
                                }
                            }
                        }
                        DemonFortPoint = origin.ToPoint16();
                        placed = true;

                        GenVars.structures.AddProtectedStructure(new Rectangle(DemonFortPoint.X, DemonFortPoint.Y, dims.X, dims.Y));
                    }
                    #endregion
                }));
                tasks.Add(new PassLegacy("Imp Hut", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Imp Hut
                    bool placed = false;
                    int attempts = 0;
                    Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/ImpHut", Mod);

                    while (!placed && attempts++ < Main.maxTilesX)
                    {
                        int tilesX = bastionLeftSide ? Main.maxTilesX - 200 - attempts : 200 + attempts;
                        int tilesY = Main.UnderworldLayer + 49;
                        if (!WorldGen.InWorld(tilesX, tilesY))
                            continue;

                        bool blacklist = false;
                        bool ashAround = false;
                        for (int x = 0; x < dims.X; x++)
                        {
                            for (int y = 0; y < dims.Y; y++)
                            {
                                int type = Framing.GetTileSafely(tilesX + x, tilesY + y).TileType;
                                if (type == TileID.AshGrass || type == TileID.ObsidianBrick || type == TileID.HellstoneBrick)
                                {
                                    blacklist = true;
                                    break;
                                }
                                if (!WorldGen.InWorld(tilesX + x, tilesY + y) || TileLists.BlacklistTiles.Contains(type) || !GenVars.structures.CanPlace(new Rectangle(tilesX, tilesY, x, y)))
                                {
                                    blacklist = true;
                                    break;
                                }
                                if (type == TileID.Ash)
                                    ashAround = true;
                            }
                            if (blacklist || !ashAround)
                                break;
                        }
                        if (blacklist || !ashAround)
                            continue;

                        Vector2 origin = new(tilesX - (dims.X / 2), tilesY);

                        GenUtils.ClearTrees(new Point16(dims.X, dims.Y), origin.ToPoint16());

                        for (int x = 0; x < dims.X; x++)
                        {
                            WorldUtils.Gen(origin.ToPoint() + new Point(x, dims.Y + 5), new Shapes.Circle(WorldGen.genRand.Next(3, 11), WorldGen.genRand.Next(3, 21)), Actions.Chain(new GenAction[]
                            {
                                new Actions.SetSlope((int)SlopeType.Solid),
                                new Actions.PlaceTile(TileID.Ash)
                            }));
                        }
                        WorldUtils.Gen(origin.ToPoint() - new Point(10, 10), new Shapes.Rectangle(dims.X + 20, dims.Y - 40), Actions.Chain(new GenAction[]
                        {
                            new Actions.SetLiquid(0, 0)
                        }));
                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/BlazingBastion/ImpHut", origin.ToPoint16(), Mod);
                        ImpHutPoint = origin.ToPoint16();
                        GenVars.structures.AddProtectedStructure(new Rectangle(ImpHutPoint.X, ImpHutPoint.Y + 40, dims.X, dims.Y - 40));
                        placed = true;
                    }
                    #endregion
                }));
                tasks.Add(new PassLegacy("Ancient Hut", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Ancient Hut
                    Mod mod = Redemption.Instance;
                    Dictionary<Color, int> colorToTile = new()
                    {
                        [new Color(255, 0, 0)] = TileType<GathicStoneBrickTile>(),
                        [new Color(200, 0, 0)] = TileType<GathicGladestoneBrickTile>(),
                        [new Color(0, 255, 0)] = TileType<GathicStoneTile>(),
                        [new Color(0, 200, 0)] = TileType<GathicGladestoneTile>(),
                        [new Color(100, 80, 80)] = TileType<ElderWoodTile>(),
                        [new Color(100, 90, 70)] = TileType<AncientDirtTile>(),
                        [new Color(0, 255, 255)] = TileID.AmethystGemspark,
                        [new Color(0, 0, 255)] = TileID.DiamondGemspark,
                        [new Color(180, 180, 150)] = TileID.AmberGemspark,
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };

                    Dictionary<Color, int> colorToWall = new()
                    {
                        [new Color(0, 0, 255)] = WallType<GathicStoneBrickWallTile>(),
                        [new Color(0, 0, 200)] = WallType<GathicGladestoneBrickWallTile>(),
                        [new Color(255, 0, 0)] = WallType<GathicStoneWallTile>(),
                        [new Color(200, 0, 0)] = WallType<GathicGladestoneWallTile>(),
                        [new Color(0, 255, 0)] = WallType<ElderWoodWallTile>(),
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };

                    bool placed = false;
                    Point origin = Point.Zero;

                    while (!placed)
                    {
                        int placeX = WorldGen.genRand.Next(100, Main.maxTilesX - 100);

                        int placeY = WorldGen.genRand.Next((int)(Main.maxTilesY * .4f), (int)(Main.maxTilesY * .7));

                        if (!WorldGen.InWorld(placeX, placeY))
                            continue;

                        Tile tile = Framing.GetTileSafely(placeX, placeY);
                        if (tile.TileType != TileID.Stone)
                            continue;

                        TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/AncientHutTiles");
                        TexGenData texWall = TexGen.GetTextureForGen("Redemption/WorldGeneration/AncientHutWalls");
                        TexGenData texSlope = TexGen.GetTextureForGen("Redemption/WorldGeneration/AncientHutSlopes");
                        TexGenData texClear = TexGen.GetTextureForGen("Redemption/WorldGeneration/AncientHutClear");

                        origin = new(placeX - 15, placeY - 11);

                        bool whitelist = false;
                        for (int i = 0; i <= 29; i++)
                        {
                            for (int j = 0; j <= 21; j++)
                            {
                                int type = Framing.GetTileSafely(origin.X + i, origin.Y + j).TileType;
                                if (!WorldGen.InWorld(origin.X + i, origin.Y + j) || type == TileID.SnowBlock || type == TileID.WoodBlock || type == TileID.Sandstone || TileLists.BlacklistTiles.Contains(type))
                                {
                                    whitelist = true;
                                    break;
                                }
                            }
                        }
                        if (whitelist)
                            continue;

                        WorldUtils.Gen(origin, new Shapes.Rectangle(29, 21), Actions.Chain(new GenAction[]
                        {
                            new Actions.SetLiquid(0, 0)
                        }));

                        TexGen genC = TexGen.GetTexGenerator(texClear, colorToTile);
                        genC.Generate(origin.X, origin.Y, true, false);

                        TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWall, colorToWall, null, texSlope);
                        gen.Generate(origin.X, origin.Y, true, false, progress);


                        placed = true;
                    }

                    GenUtils.ObjectPlace(origin.X + 17, origin.Y + 11, (ushort)TileType<ElderWoodDoorClosed>());
                    GenUtils.ObjectPlace(origin.X + 26, origin.Y + 12, (ushort)TileType<ElderWoodDoorClosed>());
                    GenUtils.ObjectPlace(origin.X + 10, origin.Y + 3, (ushort)TileType<ElderWoodBedTile>());
                    GenUtils.ObjectPlace(origin.X + 6, origin.Y + 13, (ushort)TileType<ElderWoodClockTile>());
                    GenUtils.ObjectPlace(origin.X + 22, origin.Y + 12, (ushort)TileType<ElderWoodTableTile>());
                    GenUtils.ObjectPlace(origin.X + 20, origin.Y + 12, (ushort)TileType<ElderWoodChairTile>(), 0, 1);
                    GenUtils.ObjectPlace(origin.X + 14, origin.Y + 17, (ushort)TileType<DoppelsSwordTile>());

                    ElderWoodChest(origin.X + 4, origin.Y + 13, 1);

                    for (int i = origin.X; i < origin.X + 88; i++)
                    {
                        for (int j = origin.Y; j < origin.Y + 47; j++)
                        {
                            switch (Framing.GetTileSafely(i, j).TileType)
                            {
                                case TileID.AmberGemspark:
                                    Framing.GetTileSafely(i, j).ClearTile();
                                    WorldGen.PlaceObject(i, j, (ushort)TileType<GraveSteelAlloyTile>(), true);
                                    break;
                                case TileID.DiamondGemspark:
                                    Framing.GetTileSafely(i, j).ClearTile();
                                    WorldGen.PlaceTile(i, j, TileType<ElderWoodPlatformTile>(), true, false, -1, 0);
                                    WorldGen.SlopeTile(i, j, 2);
                                    break;
                                case TileID.AmethystGemspark:
                                    Framing.GetTileSafely(i, j).ClearTile();
                                    WorldGen.PlaceTile(i, j, TileType<ElderWoodPlatformTile>(), true, false, -1, 0);
                                    break;
                            }
                            if (WorldGen.genRand.NextBool(3))
                                WorldGen.PlacePot(i, j - 1);
                        }
                    }
                    #endregion
                }));
                tasks.Add(new PassLegacy("Hall of Heroes", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Hall of Heroes
                    progress.Message = "Unearthing Halls";

                    Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/HallOfHeroes", Mod);

                    bool placed = false;
                    int attempts = 0;
                    while (!placed)
                    {
                        attempts++;

                        int placeX2 = WorldGen.genRand.Next((int)(Main.maxTilesX * .4f), (int)(Main.maxTilesX * .6f));
                        int placeY2 = WorldGen.genRand.Next((int)(Main.maxTilesY * .4f), (int)(Main.maxTilesY * .5f));
                        if (attempts >= 20000)
                            placeY2 = WorldGen.genRand.Next((int)(Main.maxTilesY * .4f), (int)(Main.maxTilesY * .7f));
                        if (attempts >= 30000)
                            placeX2 = WorldGen.genRand.Next((int)(Main.maxTilesX * .3f), (int)(Main.maxTilesX * .7f));

                        if (!WorldGen.InWorld(placeX2, placeY2))
                            continue;

                        Vector2 origin2 = new(placeX2 - (dims.X / 2), placeY2 - (dims.Y / 2));

                        Tile tile = Framing.GetTileSafely(placeX2, placeY2);
                        if ((attempts < 10000 && tile.TileType != TileID.Stone) || !GenVars.structures.CanPlace(new Rectangle((int)origin2.X, (int)origin2.Y, dims.X, dims.Y)))
                            continue;

                        bool blacklist = false;
                        for (int i = 0; i <= dims.X; i++)
                        {
                            for (int j = 0; j <= dims.Y; j++)
                            {
                                int type = Framing.GetTileSafely((int)origin2.X + i, (int)origin2.Y + j).TileType;
                                if (TileLists.BlacklistTiles.Contains(type) || type == TileID.WoodBlock || !WorldGen.InWorld(placeX2, placeY2))
                                {
                                    blacklist = true;
                                    break;
                                }
                            }
                        }
                        if (blacklist)
                            continue;

                        WorldUtils.Gen(origin2.ToPoint(), new Shapes.Rectangle(dims.X, dims.Y), Actions.Chain(new GenAction[]
                        {
                            new Actions.SetLiquid(0, 0)
                        }));

                        StructureHelper.API.Generator.GenerateStructure("WorldGeneration/HallOfHeroes", origin2.ToPoint16(), Mod);

                        HallOfHeroesPoint = origin2.ToPoint16();
                        placed = true;
                    }
                    Point16 HallPoint = HallOfHeroesPoint;

                    ElderWoodChest(HallPoint.X + 6, HallPoint.Y + 52, 4);

                    for (int i = HallPoint.X; i < HallPoint.X + dims.X; i++)
                    {
                        for (int j = HallPoint.Y; j < HallPoint.Y + dims.Y; j++)
                        {
                            if (!WorldGen.InWorld(i, j))
                            {
                                WorldGen.GrowTreeWithSettings(i, j, ElderTree.Tree_Elder);

                                if (!Framing.GetTileSafely(i, j - 1).HasTile && Framing.GetTileSafely(i, j).HasTile)
                                {
                                    if (WorldGen.genRand.NextBool(8))
                                        GenUtils.PlaceSkeletalRemains(i, j);
                                }
                                ModTile tile2 = TileLoader.GetTile(Main.tile[i, j].TileType);
                                if (tile2 != null && (Framing.GetTileSafely(i, j).TileType == TileType<AncientGrassTile>() || Framing.GetTileSafely(i, j).TileType == TileType<AncientGrassVines>()))
                                {
                                    for (int v = 0; v < 20; v++)
                                    {
                                        tile2.RandomUpdate(i, j);
                                        GetInstance<AncientGrassVineGlobalTile>().VineUpdate(i, j, false);
                                    }
                                }
                                if (WorldGen.genRand.NextBool(4))
                                    WorldGen.PlacePot(i, j - 1);
                            }
                        }
                    }
                    GenVars.structures.AddProtectedStructure(new Rectangle(HallPoint.X, HallPoint.Y, dims.X, dims.Y));
                    #endregion
                }));
                tasks.Add(new PassLegacy("Ancient Decal Chests and Shrooms", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    for (int i = 15; i < Main.maxTilesX - 15; i++)
                    {
                        for (int j = (int)(Main.maxTilesY * .3f); j < (int)(Main.maxTilesY * .9f); j++)
                        {
                            if (!WorldGen.InWorld(i, j))
                                continue;

                            if (Framing.GetTileSafely(i, j).TileType == TileType<PetrifiedWoodTile>())
                            {
                                bool frozen = BaseTile.GetTileCount(new Vector2(i, j), new int[] { TileType<GathicFroststoneBrickTile>(), TileType<GathicFroststoneTile>() }, 15) > 0;

                                if (!frozen && Main.rand.NextBool(2))
                                    WorldGen.KillTile(i, j, noItem: true);
                                else
                                {
                                    Framing.GetTileSafely(i, j).ClearTile();
                                    ElderWoodChest(i, j, frozen ? 3 : 0);
                                }
                            }
                        }
                    }
                    for (int k = 0; k < (int)(Main.maxTilesX * Main.maxTilesY * 4E-05); k++)
                    {
                        int xAxis = WorldGen.genRand.Next(15, Main.maxTilesX - 15);
                        int yAxis = WorldGen.genRand.Next((int)(Main.maxTilesY * .3f), (int)(Main.maxTilesY * .9f));
                        for (int DecoX = xAxis; DecoX < xAxis + 30; DecoX++)
                        {
                            for (int DecoY = yAxis; DecoY < yAxis + 30; DecoY++)
                            {
                                ushort type = Framing.GetTileSafely(DecoX, DecoY).TileType;
                                if ((type == TileType<GathicStoneTile>() || type == TileType<GathicGladestoneTile>() || type == TileType<GathicGladestoneBrickTile>() || type == TileType<GathicStoneBrickTile>()) && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                                {
                                    if (!WorldGen.genRand.NextBool(3))
                                    {
                                        switch (WorldGen.genRand.Next(3))
                                        {
                                            default:
                                                WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<GloomShroomFoliage>(), true, WorldGen.genRand.Next(5));
                                                break;
                                            case 1:
                                                WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<GloomShroomFoliage2>(), true, WorldGen.genRand.Next(3));
                                                break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }));
                tasks.Add(new PassLegacy("Tied Lair", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Tied Lair
                    Mod mod = Redemption.Instance;
                    Dictionary<Color, int> colorToTile = new()
                    {
                        [new Color(255, 0, 0)] = TileType<GathicStoneBrickTile>(),
                        [new Color(200, 0, 0)] = TileType<GathicGladestoneBrickTile>(),
                        [new Color(0, 255, 0)] = TileType<GathicStoneTile>(),
                        [new Color(0, 200, 0)] = TileType<GathicGladestoneTile>(),
                        [new Color(0, 0, 255)] = TileType<AncientGoldCoinPileTile>(),
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };

                    Dictionary<Color, int> colorToWall = new()
                    {
                        [new Color(0, 0, 255)] = WallType<GathicStoneBrickWallTile>(),
                        [new Color(0, 0, 200)] = WallType<GathicGladestoneBrickWallTile>(),
                        [new Color(255, 0, 0)] = WallType<GathicStoneWallTile>(),
                        [new Color(200, 0, 0)] = WallType<GathicGladestoneWallTile>(),
                        [new Color(150, 150, 150)] = -2,
                        [Color.Black] = -1
                    };

                    bool placed = false;
                    Point origin = Point.Zero;

                    while (!placed)
                    {
                        int placeX = WorldGen.genRand.Next(50, Main.maxTilesX - 50);

                        int placeY = WorldGen.genRand.Next((int)(Main.maxTilesY * .5f), (int)(Main.maxTilesY * .7));

                        if (!WorldGen.InWorld(placeX, placeY))
                            continue;

                        Tile tile = Framing.GetTileSafely(placeX, placeY);
                        if (tile.TileType != TileID.Stone)
                            continue;

                        TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/TiedLairTiles");
                        TexGenData texWall = TexGen.GetTextureForGen("Redemption/WorldGeneration/TiedLairWalls");
                        TexGenData texClear = TexGen.GetTextureForGen("Redemption/WorldGeneration/TiedLairClear");

                        origin = new(placeX - 10, placeY - 11);

                        bool whitelist = false;
                        for (int i = 0; i <= 19; i++)
                        {
                            for (int j = 0; j <= 16; j++)
                            {
                                int type = Framing.GetTileSafely(origin.X + i, origin.Y + j).TileType;
                                if (!WorldGen.InWorld(origin.X + i, origin.Y + j) || type == TileID.SnowBlock || type == TileID.WoodBlock || type == TileID.Sandstone || TileLists.BlacklistTiles.Contains(type))
                                {
                                    whitelist = true;
                                    break;
                                }
                            }
                        }
                        if (whitelist)
                            continue;

                        WorldUtils.Gen(origin, new Shapes.Rectangle(19, 16), Actions.Chain(new GenAction[]
                        {
                            new Actions.SetLiquid(0, 0)
                        }));

                        TexGen genC = TexGen.GetTexGenerator(texClear, colorToTile);
                        genC.Generate(origin.X, origin.Y, true, false);

                        TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWall, colorToWall);
                        gen.Generate(origin.X, origin.Y, true, false);


                        placed = true;
                    }

                    GenUtils.ObjectPlace(origin.X + 9, origin.Y + 10, TileID.Campfire, 7);
                    GenUtils.ObjectPlace(origin.X + 9, origin.Y + 5, (ushort)TileType<HangingTiedTile>());
                    #endregion
                }));
                tasks.Add(new PassLegacy("Slayer Ship", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    progress.Message = "Crashing Spaceships";
                    Vector2 origin = new((int)(Main.maxTilesX * 0.65f), (int)Main.worldSurface - 160);
                    if (Main.dungeonX < Main.maxTilesX / 2)
                        origin = new Vector2((int)(Main.maxTilesX * 0.35f), (int)Main.worldSurface - 160);

                    origin.Y = GetTileFloorIgnoreClouds((int)origin.X, (int)origin.Y, true);
                    origin.X -= 60;
                    int attempts = 0;
                    int checkType = 0;
                    bool inSpawn = false;
                    bool failed = false;
                    while ((attempts < 50000 && (!GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, 133, 58)) || Framing.GetTileSafely(origin).TileType == TileID.LivingWood || Framing.GetTileSafely(origin).TileType == TileID.LeafBlock)) || inSpawn)
                    {
                        switch (checkType)
                        {
                            case 0:
                                if (origin.X > Main.maxTilesX - 150)
                                {
                                    attempts = 0;
                                    checkType++;
                                }
                                origin.X++;
                                origin.Y = GetTileFloorIgnoreClouds((int)origin.X + 60, (int)Main.worldSurface - 160, true);
                                inSpawn = false;
                                if (origin.X > Main.spawnTileX - 300 && origin.X < Main.spawnTileX + 300)
                                    inSpawn = true;
                                else
                                    attempts++;
                                break;
                            case 1:
                                if (origin.X < 150)
                                {
                                    attempts = 0;
                                    checkType++;
                                }
                                origin.X--;
                                origin.Y = GetTileFloorIgnoreClouds((int)origin.X + 60, (int)Main.worldSurface - 160, true);
                                inSpawn = false;
                                if (origin.X > Main.spawnTileX - 300 && origin.X < Main.spawnTileX + 300)
                                    inSpawn = true;
                                else
                                    attempts++;
                                break;
                            case 2:
                                origin.X = WorldGen.genRand.Next(150, Main.maxTilesX - 150);
                                origin.Y = GetTileFloorIgnoreClouds((int)origin.X + 60, (int)Main.worldSurface - 160, true);
                                origin.X -= 60;
                                inSpawn = false;
                                if (origin.X > Main.spawnTileX - 300 && origin.X < Main.spawnTileX + 300)
                                    inSpawn = true;
                                else
                                    attempts++;

                                if (attempts >= 49999)
                                    failed = true;
                                break;
                        }
                    }
                    if (failed)
                    {
                        origin = new((int)(Main.maxTilesX * 0.65f), (int)Main.worldSurface - 160);
                        if (Main.dungeonX < Main.maxTilesX / 2)
                            origin = new Vector2((int)(Main.maxTilesX * 0.35f), (int)Main.worldSurface - 160);

                        origin.Y = GetTileFloorIgnoreClouds((int)origin.X, (int)origin.Y, true);
                        origin.X -= 60;
                    }
                    WorldUtils.Gen(origin.ToPoint(), new Shapes.Rectangle(80, 50), Actions.Chain(new GenAction[]
                    {
                        new Actions.SetLiquid(0, 0)
                    }));
                    slayerShipPoint = origin.ToPoint16();

                    SlayerShipClear delete = new();
                    SlayerShip biome = new();
                    delete.Place(origin.ToPoint(), GenVars.structures);
                    biome.Place(origin.ToPoint(), GenVars.structures);
                }));
                tasks.Add(new PassLegacy("Heart of Thorns", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    progress.Message = "Cursing the forest";
                    SpawnThornSummon();
                }));
                tasks.Add(new PassLegacy("Final Cleanup 2", delegate (GenerationProgress progress, GameConfiguration configuration)
                {
                    #region Final Cleanup 2
                    Main.tileSolid[484] = false;
                    progress.Message = Lang.gen[86].Value;
                    for (int j = 0; j < Main.maxTilesX; j++)
                    {
                        progress.Set((float)j / (float)Main.maxTilesX);
                        for (int k = 0; k < Main.maxTilesY; k++)
                        {
                            if (Main.tile[j, k].HasTile && !WorldGen.SolidTile(j, k + 1) && (Main.tile[j, k].TileType == TileID.Sand || Main.tile[j, k].TileType == TileID.Ebonsand || Main.tile[j, k].TileType == TileID.Crimsand || Main.tile[j, k].TileType == TileID.Slush || Main.tile[j, k].TileType == TileID.Silt))
                            {
                                if ((double)k < Main.worldSurface + 10.0 && !Main.tile[j, k + 1].HasTile && Main.tile[j, k + 1].WallType != WallID.CorruptionUnsafe4 && !WorldGen.oceanDepths(j, k))
                                {
                                    int num = 10;
                                    int num2 = k + 1;
                                    for (int l = num2; l < num2 + 10; l++)
                                    {
                                        if (Main.tile[j, l].HasTile && Main.tile[j, l].TileType == TileID.MinecartTrack)
                                        {
                                            num = 0;
                                            break;
                                        }
                                    }
                                    while (!Main.tile[j, num2].HasTile && num > 0 && num2 < Main.maxTilesY - 50)
                                    {
                                        Tile tile = Main.tile[j, num2 - 1];
                                        Tile tile2 = Main.tile[j, num2];
                                        tile.Slope = 0;
                                        tile.IsHalfBlock = false;
                                        tile2.HasTile = true;
                                        tile2.TileType = Main.tile[j, k].TileType;
                                        tile2.Slope = 0;
                                        tile2.IsHalfBlock = false;
                                        num2++;
                                        num--;
                                    }
                                    if (num == 0 && !Main.tile[j, num2].HasTile)
                                    {
                                        Tile tile = Main.tile[j, num2];
                                        switch (Main.tile[j, k].TileType)
                                        {
                                            case TileID.Sand:
                                                tile.TileType = TileID.HardenedSand;
                                                tile.HasTile = true;
                                                break;
                                            case TileID.Ebonsand:
                                                tile.TileType = TileID.CorruptHardenedSand;
                                                tile.HasTile = true;
                                                break;
                                            case TileID.Crimsand:
                                                tile.TileType = TileID.CrimsonHardenedSand;
                                                tile.HasTile = true;
                                                break;
                                            case TileID.Slush:
                                                tile.TileType = TileID.SnowBlock;
                                                tile.HasTile = true;
                                                break;
                                            case TileID.Silt:
                                                tile.TileType = TileID.Stone;
                                                tile.HasTile = true;
                                                break;
                                        }
                                    }
                                    else if (Main.tile[j, num2].HasTile && Main.tileSolid[Main.tile[j, num2].TileType] && !Main.tileSolidTop[Main.tile[j, num2].TileType])
                                    {
                                        Tile tile = Main.tile[j, num2];
                                        tile.Slope = 0;
                                        tile.IsHalfBlock = false;
                                    }
                                }
                                else if (Main.tileSolid[Main.tile[j, k + 1].TileType] && !Main.tileSolidTop[Main.tile[j, k + 1].TileType] && (Main.tile[j, k + 1].TopSlope || Main.tile[j, k + 1].IsHalfBlock))
                                {
                                    Tile tile = Main.tile[j, k + 1];
                                    tile.Slope = 0;
                                    tile.IsHalfBlock = false;
                                }
                                else
                                {
                                    switch (Main.tile[j, k].TileType)
                                    {
                                        case TileID.Sand:
                                            Main.tile[j, k].TileType = TileID.HardenedSand;
                                            break;
                                        case TileID.Ebonsand:
                                            Main.tile[j, k].TileType = TileID.CorruptHardenedSand;
                                            break;
                                        case TileID.Crimsand:
                                            Main.tile[j, k].TileType = TileID.CrimsonHardenedSand;
                                            break;
                                        case TileID.Slush:
                                            Main.tile[j, k].TileType = TileID.SnowBlock;
                                            break;
                                        case TileID.Silt:
                                            Main.tile[j, k].TileType = TileID.Stone;
                                            break;
                                    }
                                }
                                if (Main.tile[j, k - 1].TileType == TileID.PalmTree)
                                {
                                    WorldGen.TileFrame(j, k - 1);
                                }
                            }
                            if (Main.tile[j, k].TileType == TileID.AntlionLarva || Main.tile[j, k].TileType == TileID.LargePiles2 || Main.tile[j, k].TileType == TileID.Stalactite)
                            {
                                WorldGen.TileFrame(j, k);
                            }
                            if (Main.tile[j, k].TileType == TileID.Pots)
                            {
                                WorldGen.TileFrame(j, k);
                            }
                            if (Main.tile[j, k].TileType == TileID.DemonAltar)
                            {
                                WorldGen.TileFrame(j, k);
                            }
                            if (Main.tile[j, k].TileType == TileID.Traps)
                            {
                                Tile tile = Main.tile[j, k];
                                tile.Slope = 0;
                                tile.IsHalfBlock = false;
                            }
                            if (Main.tile[j, k].HasTile && TileID.Sets.Boulders[Main.tile[j, k].TileType])
                            {
                                int num3 = Main.tile[j, k].TileFrameX / 18;
                                int num4 = j;
                                num4 -= num3;
                                int num5 = Main.tile[j, k].TileFrameY / 18;
                                int num6 = k;
                                num6 -= num5;
                                bool flag = false;
                                for (int m = 0; m < 2; m++)
                                {
                                    Tile tile = Main.tile[num4 + m, num6 - 1];
                                    if (tile != null && tile.HasTile && tile.TileType == TileID.DemonAltar)
                                    {
                                        flag = true;
                                        break;
                                    }
                                    for (int n = 0; n < 2; n++)
                                    {
                                        int num7 = num4 + m;
                                        int num8 = num6 + n;
                                        Tile tile2 = Main.tile[num7, num8];
                                        tile2.HasTile = true;
                                        tile2.Slope = SlopeType.Solid;
                                        tile2.IsHalfBlock = false;
                                        tile2.TileType = Main.tile[j, k].TileType;
                                        tile2.TileFrameX = (short)(m * 18);
                                        tile2.TileFrameY = (short)(n * 18);
                                    }
                                }
                                if (flag)
                                {
                                    ushort type = 0;
                                    if (Main.tile[j, k].TileType == TileID.RollingCactus)
                                    {
                                        type = 397;
                                    }
                                    for (int num9 = 0; num9 < 2; num9++)
                                    {
                                        for (int num10 = 0; num10 < 2; num10++)
                                        {
                                            int num11 = num4 + num9;
                                            int num12 = num6 + num10;
                                            Tile tile = Main.tile[num11, num12];
                                            tile.HasTile = true;
                                            tile.Slope = SlopeType.Solid;
                                            tile.IsHalfBlock = false;
                                            tile.TileType = type;
                                            tile.TileFrameX = 0;
                                            tile.TileFrameY = 0;
                                        }
                                    }
                                }
                            }
                            if (Main.tile[j, k].TileType == TileID.PalmTree && Main.tile[j, k].LiquidAmount > 0)
                            {
                                WorldGen.KillTile(j, k);
                            }
                            if (Main.tile[j, k].HasTile && Main.tile[j, k].TileType == TileID.MinecartTrack)
                            {
                                int num13 = 15;
                                int num14 = 1;
                                int num15 = k;
                                while (k - num15 < num13)
                                {
                                    Main.tile[j, num15].LiquidAmount = 0;
                                    num15--;
                                }
                                for (num15 = k; num15 - k < num14; num15++)
                                {
                                    Main.tile[j, num15].LiquidAmount = 0;
                                }
                            }
                            if (Main.tile[j, k].HasTile && Main.tile[j, k].TileType == TileID.GoldCoinPile && !Main.tile[j, k + 1].HasTile)
                            {
                                Main.tile[j, k + 1].ClearEverything();
                                Tile tile = Main.tile[j, k + 1];
                                tile.HasTile = true;
                                Main.tile[j, k + 1].TileType = TileID.GoldCoinPile;
                            }
                            if (j > WorldGen.beachDistance && j < Main.maxTilesX - WorldGen.beachDistance && (double)k < Main.worldSurface && Main.tile[j, k].LiquidAmount > 0 && Main.tile[j, k].LiquidAmount < byte.MaxValue && Main.tile[j - 1, k].LiquidAmount < byte.MaxValue && Main.tile[j + 1, k].LiquidAmount < byte.MaxValue && Main.tile[j, k + 1].LiquidAmount < byte.MaxValue && !TileID.Sets.Clouds[Main.tile[j - 1, k].TileType] && !TileID.Sets.Clouds[Main.tile[j + 1, k].TileType] && !TileID.Sets.Clouds[Main.tile[j, k + 1].TileType])
                            {
                                Main.tile[j, k].LiquidAmount = 0;
                            }
                        }
                    }
                    WorldGen.noTileActions = false;
                    WorldGen.gen = false;
                    #endregion
                }));
            }
        }
        private static int GetTileFloorIgnoreTree(int x, int startY, bool solid = true)
        {
            if (!WorldGen.InWorld(x, startY)) return startY;
            for (int y = startY; y < Main.maxTilesY - 10; y++)
            {
                Tile tile = Framing.GetTileSafely(x, y);
                if (tile is { HasTile: true } && (!solid || Main.tileSolid[tile.TileType]) && tile.TileType != TileID.LivingWood && tile.TileType != TileID.LeafBlock) { return y; }
            }
            return Main.maxTilesY - 10;
        }
        private static int GetTileFloorIgnoreClouds(int x, int startY, bool solid = true)
        {
            if (!WorldGen.InWorld(x, startY)) return startY;
            for (int y = startY; y < Main.maxTilesY - 10; y++)
            {
                Tile tile = Framing.GetTileSafely(x, y);
                if (tile is { HasTile: true } && (!solid || Main.tileSolid[tile.TileType]) && tile.TileType != TileID.Cloud && tile.TileType != TileID.RainCloud) { return y; }
            }
            return Main.maxTilesY - 10;
        }
        public static void ElderWoodChest(int x, int y, int ID = 0)
        {
            int PlacementSuccess = WorldGen.PlaceChest(x, y, (ushort)TileType<ElderWoodChestTile>(), false);

            int tome = ItemType<Earthbind>();
            if (ID == 3)
                tome = ItemType<Mistfall>();

            int[] ChestLoot = new int[] {
                ItemType<ElderWoodCrossbow>(), ItemType<GraveSteelSecespita>(), ItemType<RopeHook>(), ItemType<BeardedHatchet>(), ItemType<WeddingRing>(), ItemType<TrappedSoulBauble>(), tome, ItemType<StitchedRags>() };
            int[] ChestLoot2 = new int[] {
                ItemType<ZweihanderFragment1>(), ItemType<ZweihanderFragment2>(), ItemType<WaraxeFragment1>(), ItemType<WaraxeFragment2>() };
            int[] ChestLoot3 = new int[] {
                ItemID.MiningPotion, ItemID.BattlePotion, ItemID.BuilderPotion, ItemID.InvisibilityPotion, };
            int[] ChestLoot4 = new int[] {
                ItemID.SpelunkerPotion, ItemID.StrangeBrew, ItemID.RecallPotion, ItemType<VendettaPotion>(), ItemType<SoulStealerPotion>() };

            if (PlacementSuccess >= 0)
            {
                int slot = 0;
                Chest chest = Main.chest[PlacementSuccess];

                if (ID == 1)
                {
                    chest.item[slot].SetDefaults(ItemType<BronzeWand>());
                    chest.item[slot].Prefix(-1);
                }
                else if (ID == 2)
                    chest.item[slot].SetDefaults(ItemType<DeadRinger>());
                else
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLoot));
                    chest.item[slot].Prefix(-1);
                }
                chest.item[slot++].stack = 1;

                if ((ID is 2 or 4) || RedeHelper.GenChance(.25f))
                {
                    chest.item[slot].SetDefaults(ItemType<EmptyCruxCard>());
                    chest.item[slot++].stack = 1;
                }
                if (RedeHelper.GenChance(.05f))
                {
                    chest.item[slot].SetDefaults(ItemType<Violin>());
                    chest.item[slot++].stack = 1;
                }
                if (RedeHelper.GenChance(.6f))
                {
                    chest.item[slot].SetDefaults(ItemType<GraveSteelAlloy>());
                    chest.item[slot++].stack = WorldGen.genRand.Next(4, 10);
                }
                if (RedeHelper.GenChance(.6f))
                {
                    chest.item[slot].SetDefaults(ItemType<ElderWood>());
                    chest.item[slot++].stack = WorldGen.genRand.Next(5, 15);
                }
                if (RedeHelper.GenChance(.6f))
                {
                    chest.item[slot].SetDefaults(ItemType<AncientGoldCoin>());
                    chest.item[slot++].stack = WorldGen.genRand.Next(3, 16);
                }
                if (RedeHelper.GenChance(.2f))
                {
                    chest.item[slot].SetDefaults(ItemType<Archcloth>());
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
                if (RedeHelper.GenChance(.2f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLoot2));
                    chest.item[slot++].stack = 1;
                }
                if (RedeHelper.GenChance(.02f))
                {
                    chest.item[slot].SetDefaults(ItemType<JollyHelm>());
                    chest.item[slot++].stack = 1;
                }
                if (RedeHelper.GenChance(.66f))
                {
                    chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLoot3));
                    chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                }
                if (RedeHelper.GenChance(.33f))
                {
                    if (RedeHelper.GenChance(.1f))
                    {
                        chest.item[slot++].SetDefaults(ItemType<AscensionPotion>());
                    }
                    else
                    {
                        chest.item[slot].SetDefaults(Utils.Next(WorldGen.genRand, ChestLoot4));
                        chest.item[slot++].stack = WorldGen.genRand.Next(1, 3);
                    }
                }
                chest.item[slot].SetDefaults(ItemID.SilverCoin);
                chest.item[slot++].stack = WorldGen.genRand.Next(5, 10);
            }
        }

        public static void UndergroundPortalGen(ref GenerationProgress progress)
        {
            #region Underground Portal
            progress.Message = "Thinking with portals...Underground Portal";
            Dictionary<Color, int> colorToTile = new()
            {
                [new Color(255, 0, 0)] = TileType<GathicStoneBrickTile>(),
                [new Color(200, 0, 0)] = TileType<GathicGladestoneBrickTile>(),
                [new Color(0, 255, 0)] = TileType<GathicStoneTile>(),
                [new Color(0, 200, 0)] = TileType<GathicGladestoneTile>(),
                [new Color(0, 0, 255)] = TileType<AncientHallBrickTile>(),
                [new Color(100, 90, 70)] = TileType<AncientDirtTile>(),
                [new Color(200, 200, 50)] = TileType<AncientGoldCoinPileTile>(),
                [new Color(180, 180, 150)] = TileID.AmberGemspark,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(0, 0, 255)] = WallType<GathicStoneBrickWallTile>(),
                [new Color(0, 0, 200)] = WallType<GathicGladestoneBrickWallTile>(),
                [new Color(255, 0, 0)] = WallType<GathicStoneWallTile>(),
                [new Color(200, 0, 0)] = WallType<GathicGladestoneWallTile>(),
                [new Color(0, 255, 0)] = WallType<AncientHallPillarWallTile>(),
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            bool placed = false;

            while (!placed)
            {
                int placeX = WorldGen.genRand.Next((int)(Main.maxTilesX * .45f), (int)(Main.maxTilesX * .55f));

                int placeY = WorldGen.genRand.Next((int)(Main.maxTilesY * .4f), (int)(Main.maxTilesY * .7));

                if (!WorldGen.InWorld(placeX, placeY))
                    continue;

                Tile tile = Framing.GetTileSafely(placeX, placeY);
                if (tile.TileType != TileID.Stone)
                    continue;

                TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/GathicPortal");
                TexGenData texWall = TexGen.GetTextureForGen("Redemption/WorldGeneration/GathicPortalWalls");
                TexGenData texSlope = TexGen.GetTextureForGen("Redemption/WorldGeneration/GathicPortalSlopes");
                TexGenData texClear = TexGen.GetTextureForGen("Redemption/WorldGeneration/GathicPortalClear");

                Vector2 origin = new(placeX - 57, placeY - 23);

                bool whitelist = false;
                for (int i = 0; i <= 110; i++)
                {
                    for (int j = 0; j <= 47; j++)
                    {
                        int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                        if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || type == TileID.SnowBlock || type == TileID.WoodBlock || type == TileID.Sandstone || TileLists.BlacklistTiles.Contains(type))
                        {
                            whitelist = true;
                            break;
                        }
                    }
                }
                if (whitelist)
                    continue;

                WorldUtils.Gen(origin.ToPoint() - new Point(40, 40), new Shapes.Rectangle(110 + 80, 47 + 40), Actions.Chain(new GenAction[]
                {
                    new Actions.SetLiquid(0, 0)
                }));

                TexGen genC = TexGen.GetTexGenerator(texClear, colorToTile);
                genC.Generate((int)origin.X, (int)origin.Y, true, false);

                TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWall, colorToWall, null, texSlope);
                gen.Generate((int)origin.X, (int)origin.Y, true, false, progress);


                gathicPortalPoint = origin.ToPoint16();
                placed = true;

                GenVars.structures.AddProtectedStructure(new Rectangle(gathicPortalPoint.X, gathicPortalPoint.Y, 110, 47));
            }

            Point originPoint = gathicPortalPoint.ToPoint();
            GenUtils.ObjectPlace(originPoint.X + 56, originPoint.Y + 21, (ushort)TileType<GathuramPortalTile>());
            GenUtils.ObjectPlace(originPoint.X + 16, originPoint.Y + 22, (ushort)TileType<ElderWoodTableTile>());
            GenUtils.ObjectPlace(originPoint.X + 18, originPoint.Y + 22, (ushort)TileType<ElderWoodChairTile>());
            GenUtils.ObjectPlace(originPoint.X + 12, originPoint.Y + 22, (ushort)TileType<ElderWoodDoorClosed>());
            GenUtils.ObjectPlace(originPoint.X + 21, originPoint.Y + 22, (ushort)TileType<ElderWoodDoorClosed>());
            GenUtils.ObjectPlace(originPoint.X + 91, originPoint.Y + 22, (ushort)TileType<ElderWoodDoorClosed>());
            GenUtils.ObjectPlace(originPoint.X + 100, originPoint.Y + 22, (ushort)TileType<ElderWoodDoorClosed>());
            GenUtils.ObjectPlace(originPoint.X + 93, originPoint.Y + 22, (ushort)TileType<ElderWoodClockTile>());
            GenUtils.ObjectPlace(originPoint.X + 67, originPoint.Y + 21, (ushort)TileType<SkeletonRemainsTile1_Special>());

            ElderWoodChest(originPoint.X + 95, originPoint.Y + 22, 2);
            ElderWoodChest(originPoint.X + 84, originPoint.Y + 36);

            for (int i = originPoint.X; i < originPoint.X + 110; i++)
            {
                for (int j = originPoint.Y; j < originPoint.Y + 47; j++)
                {
                    switch (Framing.GetTileSafely(i, j).TileType)
                    {
                        case TileID.AmberGemspark:
                            Framing.GetTileSafely(i, j).ClearTile();
                            WorldGen.PlaceObject(i, j, (ushort)TileType<GraveSteelAlloyTile>(), true);
                            break;
                    }
                    if (WorldGen.genRand.NextBool(3))
                        WorldGen.PlacePot(i, j - 1);
                }
            }
            #endregion
        }
        public static void JoShrineGen(ref GenerationProgress progress)
        {
            #region Jo Shrine
            progress.Message = "Thinking with portals...Golden Gateway";
            Mod mod = Redemption.Instance;

            Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/JShrine", mod);
            int totalAttempts = 0;
            bool placed = false;
            while (!placed)
            {
                totalAttempts++;
                if (totalAttempts >= 1000 && totalAttempts <= 5000)
                    progress.Message = "Thinking with portals...Golden Gateway (Attempts: " + totalAttempts + "/5000)";
                else if (totalAttempts > 5000)
                    progress.Message = "Thinking with portals...Finding literally anywhere to place this darn gateway";

                int placeX = WorldGen.genRand.Next(0, Main.maxTilesX);

                int placeY = (int)Main.worldSurface - 160;
                if (Main.remixWorld || Main.zenithWorld)
                    placeY = WorldGen.genRand.Next((int)Main.worldSurface - 160, (int)(Main.maxTilesY * .9f));

                if (!WorldGen.InWorld(placeX, placeY) || (placeX > Main.spawnTileX - 100 && placeX < Main.spawnTileX + 100))
                    continue;

                while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                    placeY--;

                while (!WorldGen.SolidTile(placeX, placeY) && placeY <= Main.worldSurface)
                {
                    placeY++;
                }
                // If we went under the world's surface, try again
                if (placeY > Main.worldSurface)
                    continue;
                Tile tile = Framing.GetTileSafely(placeX, placeY);
                bool onTile = tile.TileType != TileID.Grass;
                if (Main.remixWorld || Main.zenithWorld)
                    onTile = tile.TileType != TileID.CorruptGrass && tile.TileType != TileID.CrimsonGrass && tile.TileType != TileID.CrimsonJungleGrass && tile.TileType != TileID.CorruptJungleGrass;
                if (onTile && totalAttempts < 5000)
                    continue;
                if (!CheckFlat(placeX + 4, placeY, 10, totalAttempts < 2000 ? 2 : 4) && totalAttempts < 4000)
                    continue;

                Vector2 origin = new(placeX - (dims.X / 2), placeY - 13);
                int oldX = (int)origin.X;
                int attempts = 0;
                while (attempts++ < 50000 && !GenVars.structures.CanPlace(new Rectangle((int)origin.X, (int)origin.Y, dims.X, dims.Y)))
                {
                    origin.X = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
                }
                if (oldX != origin.X)
                {
                    placeY = (int)Main.worldSurface - 160;

                    while (WorldGen.SolidTile(placeX, placeY - 1) && placeY > 50)
                        placeY--;

                    while (!WorldGen.SolidTile(placeX, placeY) && placeY <= Main.worldSurface)
                    {
                        placeY++;
                    }
                    if (placeY > Main.worldSurface)
                        continue;
                    tile = Framing.GetTileSafely(placeX, placeY);
                    if (onTile && totalAttempts < 5000)
                        continue;
                    if (!CheckFlat(placeX + 4, placeY, 10, totalAttempts < 2000 ? 2 : 4) && totalAttempts < 4000)
                        continue;

                    origin = new(placeX - (dims.X / 2), placeY - 13);
                }
                bool whitelist = false;
                for (int i = 0; i <= dims.X; i++)
                {
                    for (int j = 0; j <= dims.Y; j++)
                    {
                        bool a = !GenVars.structures.CanPlace(new Rectangle((int)origin.X - 10, (int)origin.Y - 10, dims.X + 10, dims.Y + 10));
                        if (Main.remixWorld || Main.zenithWorld)
                            a = false;
                        int type = Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).TileType;
                        if (!WorldGen.InWorld((int)origin.X + i, (int)origin.Y + j) || TileLists.BlacklistTiles.Contains(type) || type == TileID.SnowBlock || type == TileID.Sand || type == TileType<HeartOfThornsTile>() || a)
                        {
                            whitelist = true;
                            break;
                        }
                        if (Framing.GetTileSafely((int)origin.X + i, (int)origin.Y + j).LiquidAmount >= 255)
                        {
                            whitelist = true;
                            break;
                        }
                    }
                }
                if (whitelist && totalAttempts < 5000)
                    continue;

                int attempts2 = 0;
                bool placed2 = false;
                while (!placed2 && attempts2++ < 1000)
                {
                    int placeX2 = (int)origin.X - 55;
                    if (attempts2 >= 200)
                    {
                        int offset = attempts2 - 199;
                        placeX2 += WorldGen.genRand.Next(-offset, offset + 1);
                    }

                    int placeY2 = WorldGen.genRand.Next(50, 80);
                    if (!WorldGen.InWorld(placeX2, placeY2) || !GenVars.structures.CanPlace(new Rectangle(placeX2, placeY2, 144, 80)))
                        continue;

                    bool whitelist2 = false;
                    for (int i = 0; i <= 144; i++)
                    {
                        for (int j = 0; j <= 80; j++)
                        {
                            Tile whitelistTile = Framing.GetTileSafely(placeX2 + i, placeY2 + j);
                            if (whitelistTile.HasTile && whitelistTile.TileType != TileID.Cloud && whitelistTile.TileType != TileID.RainCloud && !TileID.Sets.Ore[whitelistTile.TileType])
                            {
                                whitelist2 = true;
                                break;
                            }
                        }
                    }
                    if (whitelist2 && totalAttempts < 1000)
                        continue;

                    if (attempts2 >= 1000)
                        break;
                    Point16 origin2 = new(placeX2, placeY2);

                    GatewayIsland biome = new();
                    GatewayIslandClear delete = new();
                    delete.Place(origin2.ToPoint(), GenVars.structures);
                    biome.Place(origin2.ToPoint(), GenVars.structures);

                    GoldenGatewayPoint = origin2;
                    placed2 = true;
                }
                if (!placed2)
                    continue;

                GenUtils.PlaceStructure("WorldGeneration/JShrine", origin.ToPoint16());

                JoShrinePoint = origin.ToPoint16();
                placed = true;
            }

            Point originPoint = JoShrinePoint.ToPoint();

            for (int i = originPoint.X; i < originPoint.X + dims.X; i++)
            {
                for (int j = originPoint.Y; j < originPoint.Y + dims.Y; j++)
                    WorldGen.KillTile(i, j, true);
            }
            for (int i = originPoint.X; i < originPoint.X + dims.X; i++)
            {
                for (int j = originPoint.Y; j < originPoint.Y + dims.Y; j++)
                    WorldGen.SpreadGrass(i, j);
            }
            for (int i = originPoint.X; i < originPoint.X + dims.X; i++)
                WorldGen.KillTile(i, originPoint.Y - 1, noItem: true);

            BaseWorldGen.SmoothTiles(originPoint.X - 1, originPoint.Y - 1, originPoint.X + dims.X + 1, originPoint.Y + dims.Y + 1);
            WorldUtils.Gen(originPoint, new Shapes.Rectangle(dims.X, dims.Y), Actions.Chain(new GenAction[]
            {
                        new Actions.SetLiquid(0, 0)
            }));
            GenVars.structures.AddProtectedStructure(new Rectangle(originPoint.X, originPoint.Y, dims.X, dims.Y));
            #endregion
        }

        public static int updateCounter;
        public override void PreUpdateWorld()
        {
            if (!(updateCounter++ % 60 == 0) || SubworldSystem.Current != null)
                return;

            if (newbCavePoint.X != 0 && !NPC.AnyNPCs(NPCType<AnglonPortal>()))
            {
                Vector2 anglonPortalPos = new(((newbCavePoint.X + 35) * 16) - 8, ((newbCavePoint.Y + 12) * 16) - 4);
                LabArea.SpawnNPCInWorld(anglonPortalPos, NPCType<AnglonPortal>());
            }
            if (TemplarPoint.X != 0 && !RedeBossDowned.downedBuck && !RedeBossDowned.GoldenGateway && !NPC.AnyNPCs(NPCType<Buck>()) && !NPC.AnyNPCs(NPCType<Buck_DHN>()))
            {
                Vector2 pos = new(((TemplarPoint.X + 22) * 16) + 9, ((TemplarPoint.Y + 38) * 16) + 0);
                LabArea.SpawnNPCInWorld(pos, NPCType<Buck>());
            }
            if (ImpHutPoint.X != 0 && !RedeQuest.TemplarsLeft && !NPC.AnyNPCs(NPCType<Skivix>()))
            {
                Vector2 pos = new(((ImpHutPoint.X + 37) * 16) + 9, ((ImpHutPoint.Y + 74) * 16) + 0);
                if (RedeBossDowned.GoldenGateway)
                    pos = new(((ImpHutPoint.X + 69) * 16) + 9, ((ImpHutPoint.Y + 33) * 16) + 16);
                LabArea.SpawnNPCInWorld(pos, NPCType<Skivix>(), RedeBossDowned.GoldenGateway ? 3 : 0);
            }
            if (gathicPortalPoint.X != 0)
            {
                if (!NPC.AnyNPCs(NPCType<GathuramPortal>()))
                {
                    Vector2 gathicPortalPos = new(((gathicPortalPoint.X + 57) * 16) - 8, ((gathicPortalPoint.Y + 23) * 16) - 4);
                    LabArea.SpawnNPCInWorld(gathicPortalPos, NPCType<GathuramPortal>());
                }
                if ((RedeQuest.calaviaVar is 1 or 2) && RedeQuest.shadesoulVar is 0 && !RedeBossDowned.downedCalavia && !NPC.AnyNPCs(NPCType<Calavia_Intro>()) && !NPC.AnyNPCs(NPCType<Calavia>()))
                {
                    Vector2 gathicPortalPos = new((gathicPortalPoint.X + 53) * 16, (gathicPortalPoint.Y + 22) * 16);
                    LabArea.SpawnNPCInWorld(gathicPortalPos, NPCType<Calavia_Intro>());
                }
            }
            if (GoldenGatewayPoint.X != 0 && RedeBossDowned.GoldenGateway && !NPC.AnyNPCs(NPCType<GoldenPortal>()))
            {
                Vector2 portalPos = new(((GoldenGatewayPoint.X + 76) * 16) - 12, ((GoldenGatewayPoint.Y + 25) * 16) - 4);
                LabArea.SpawnNPCInWorld(portalPos, NPCType<GoldenPortal>());
            }
            if (JoShrinePoint.X != 0 && !RedeBossDowned.downedTreebark && RedeWorld.DayNightCount < 6 && !NPC.AnyNPCs(NPCType<TreebarkDryad>()))
            {
                Vector2 shrinePos = new((JoShrinePoint.X + 9) * 16, (JoShrinePoint.Y + 13) * 16);
                LabArea.SpawnNPCInWorld(shrinePos, NPCType<TreebarkDryad>(), 0, 1, 0, 2);
            }

            if (slayerShipPoint.X != 0 && Main.dayTime && (RedeBossDowned.downedKeeper || Main.hardMode) && !RedeWorld.slayerFirstSpoken && !RedeBossDowned.downedSlayer && RedeBossDowned.slayerDeath == 0 && !RedeBossDowned.downedOmega3 && !RedeBossDowned.GoldenGateway && !RedeBossDowned.downedNebuleus && !NPC.AnyNPCs(NPCType<KS3_Standing>()) && !NPC.AnyNPCs(NPCType<KS3Sitting>()) && !NPC.AnyNPCs(NPCType<KS3>()) && !NPC.AnyNPCs(NPCType<KS3_Friendly>()))
            {
                for (int i = 0; i < 140; i++)
                {
                    int placeX = slayerShipPoint.X + 140 - i;
                    int placeY = (int)Main.worldSurface - 200;

                    while (WorldGen.SolidTile(placeX, placeY - 1) && !TileLists.NotCeiling.Contains(Framing.GetTileSafely(placeX, placeY).TileType) && placeY > 50)
                        placeY--;

                    while ((!WorldGen.SolidTile(placeX, placeY) || TileLists.NotCeiling.Contains(Framing.GetTileSafely(placeX, placeY).TileType)) && placeY <= Main.worldSurface)
                        placeY++;

                    if (placeY > Main.worldSurface)
                        continue;

                    Tile tile = Framing.GetTileSafely(placeX, placeY);
                    if (Framing.GetTileSafely(placeX, placeY - 1).LiquidAmount >= 200 || tile.type == TileID.LeafBlock || tile.type == TileID.LivingWood)
                        continue;

                    Vector2 pos = new Point(placeX, placeY).ToWorldCoordinates();

                    bool landed = false;
                    int attempts2 = 0;
                    while (!landed && attempts2++ < 25)
                    {
                        pos = NPCHelper.FindGroundVector(pos, 1 + attempts2);
                        tile = Framing.GetTileSafely(new Vector2(pos.X, pos.Y - 1).ToTileCoordinates());

                        if (tile.LiquidAmount >= 200)
                            continue;

                        landed = true;
                    }

                    LabArea.SpawnNPCInWorld(pos - new Vector2(0, 20), NPCType<KS3_Standing>());
                    break;
                }
            }
            if (slayerShipPoint.X != 0 && RedeBossDowned.downedSlayer && !RedeBossDowned.downedOmega3 && !RedeBossDowned.GoldenGateway && !RedeBossDowned.downedNebuleus && !NPC.AnyNPCs(NPCType<KS3Sitting>()) && !NPC.AnyNPCs(NPCType<KS3>()) && !NPC.AnyNPCs(NPCType<KS3_Friendly>()))
            {
                Vector2 slayerSittingPos = new((slayerShipPoint.X + 92) * 16, (slayerShipPoint.Y + 28) * 16);
                LabArea.SpawnNPCInWorld(slayerSittingPos, NPCType<KS3Sitting>());
            }
            if (HallOfHeroesPoint.X != -1 && RedeBossDowned.downedNebuleus && RedeBossDowned.nebDeath < 7 && !NPC.AnyNPCs(NPCType<NebStanding>()) && !NPC.AnyNPCs(NPCType<Nebuleus>()) && !NPC.AnyNPCs(NPCType<Nebuleus2>()))
            {
                Vector2 pos = new((HallOfHeroesPoint.X + 60.5f) * 16, (HallOfHeroesPoint.Y + 37) * 16);
                LabArea.SpawnNPCInWorld(pos, NPCType<NebStanding>());
                for (int m = 0; m < 8; m++)
                {
                    int dustID = Dust.NewDust(pos - Vector2.One, 2, 2, DustID.Enchanted_Pink, 0f, 0f, 100, Color.White, 3f);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(8f, 0f), m / (float)8 * 6.28f);
                    Main.dust[dustID].noLight = false;
                    Main.dust[dustID].noGravity = true;
                }
            }
            if (!corpseCheck)
                CorpseChecks();
            SpawnSpiritAssassin();
            SpawnSpiritCommonGuard();
            SpawnSpiritOldMan();
            //SpawnSpiritOldLady();
            SpawnSpiritDruid();
        }
        public static void CorpseChecks()
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                if (SpiritAssassinPoint.X == 0)
                {
                    for (int x = (int)(Main.maxTilesX * .3f); x < (int)(Main.maxTilesX * .8f); x++)
                    {
                        for (int y = (int)(Main.maxTilesY * .4f); y < (int)(Main.maxTilesY * .9f); y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<SkeletalRemainsTile_Assassin>())
                                continue;

                            SpiritAssassinPoint = new Point16(x, y);
                            break;
                        }
                    }
                }
                if (SpiritOldManPoint.X == 0)
                {
                    for (int x = (int)(Main.maxTilesX * .3f); x < (int)(Main.maxTilesX * .9f); x++)
                    {
                        for (int y = (int)(Main.maxTilesY * .4f); y < (int)(Main.maxTilesY * .9f); y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<SkeletalRemainsTile_OldMan>())
                                continue;

                            SpiritOldManPoint = new Point16(x, y);
                            break;
                        }
                    }
                }
                if (SpiritOldLadyPoint.X == 0)
                {
                    for (int x = 250; x < Main.maxTilesX - 250; x++)
                    {
                        for (int y = (int)(Main.maxTilesY * .3f); y < (int)(Main.maxTilesY * .9f); y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<NiricAutomatonRemainsTile>())
                                continue;

                            SpiritOldLadyPoint = new Point16(x, y - 18);
                            break;
                        }
                    }
                }
                if (SpiritCommonGuardPoint.X == 0)
                {
                    for (int x = (int)(Main.maxTilesX * .1f); x < Main.maxTilesX; x++)
                    {
                        for (int y = (int)(Main.worldSurface + 20); y < (int)(Main.maxTilesY * .4f); y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<SkeletalRemainsTile_CommonGuard>())
                                continue;

                            SpiritCommonGuardPoint = new Point16(x, y);
                            break;
                        }
                    }
                }
                if (SpiritDruidPoint.X == 0)
                {
                    for (int x = (int)(Main.maxTilesX * .1f); x < Main.maxTilesX; x++)
                    {
                        for (int y = (int)(Main.maxTilesY * .5f); y < (int)(Main.maxTilesY * .9f); y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<SkeletalRemainsTile_Druid>())
                                continue;

                            SpiritDruidPoint = new Point16(x, y);
                            break;
                        }
                    }
                }
                if (HangingTiedPoint.X == 0)
                {
                    for (int x = 50; x < Main.maxTilesX - 50; x++)
                    {
                        for (int y = (int)(Main.maxTilesY * .5f); y < (int)(Main.maxTilesY * .7f); y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<HangingTiedTile>())
                                continue;

                            HangingTiedPoint = new Point16(x, y);
                            break;
                        }
                    }
                }
                if (RuinedCampPoint.X == 0)
                {
                    for (int x = 400; x < Main.maxTilesX - 400; x++)
                    {
                        for (int y = Main.UnderworldLayer + 48; y < Main.maxTilesY - 30; y++)
                        {
                            Tile tile = Framing.GetTileSafely(x, y);
                            if (!tile.HasTile || tile.TileType != TileType<TemplarRemainsTile_Soulful>())
                                continue;

                            RuinedCampPoint = new Point16(x, y);
                            break;
                        }
                    }
                }
            });
            corpseCheck = true;
        }
        public static void SpawnSpiritAssassin()
        {
            if (RedeWorld.spawnCleared[0] || SpiritAssassinPoint.X == 0 || !Main.LocalPlayer.ZoneRockLayerHeight || Main.LocalPlayer.DistanceSQ(SpiritAssassinPoint.ToVector2() * 16) >= 500 * 500 || NPC.AnyNPCs(NPCType<GathicTomb_Spawner>()))
                return;

            Vector2 pos = new((SpiritAssassinPoint.X + 14) * 16, SpiritAssassinPoint.Y * 16);
            LabArea.SpawnNPCInWorld(pos, NPCType<GathicTomb_Spawner>());
        }
        public static void SpawnSpiritOldMan()
        {
            if (RedeWorld.spawnCleared[2] || SpiritOldManPoint.X == 0 || !Main.LocalPlayer.ZoneRockLayerHeight || Main.LocalPlayer.DistanceSQ(SpiritOldManPoint.ToVector2() * 16) >= 500 * 500 || NPC.AnyNPCs(NPCType<GathicTomb_Spawner>()))
                return;

            Vector2 pos = new((SpiritOldManPoint.X + 1) * 16, (SpiritOldManPoint.Y + 10) * 16);
            LabArea.SpawnNPCInWorld(pos, NPCType<GathicTomb_Spawner>(), 2);
        }
        public static void SpawnSpiritCommonGuard()
        {
            if (RedeWorld.spawnCleared[1] || SpiritCommonGuardPoint.X == 0 || Main.LocalPlayer.DistanceSQ(SpiritCommonGuardPoint.ToVector2() * 16) >= 500 * 500 || NPC.AnyNPCs(NPCType<GathicTomb_Spawner>()))
                return;

            Vector2 pos = new(SpiritCommonGuardPoint.X * 16, SpiritCommonGuardPoint.Y * 16);
            LabArea.SpawnNPCInWorld(pos, NPCType<GathicTomb_Spawner>(), 1);
        }
        public static void SpawnSpiritDruid()
        {
            if (RedeWorld.spawnCleared[4] || SpiritDruidPoint.X == 0 || Main.LocalPlayer.DistanceSQ(SpiritDruidPoint.ToVector2() * 16) >= 500 * 500 || NPC.AnyNPCs(NPCType<GathicTomb_Spawner>()))
                return;

            Vector2 pos = new(SpiritDruidPoint.X * 16, SpiritDruidPoint.Y * 16);
            LabArea.SpawnNPCInWorld(pos, NPCType<GathicTomb_Spawner>(), 4);
        }
        private void FargosIndestructibleCalls()
        {
            if (!ModLoader.TryGetMod("Fargowiltas", out var fargo))
                return;
            fargo.Call("AddIndestructibleRectangle", new Rectangle(BastionPoint.X * 16, BastionPoint.Y * 16, 295 * 16, 155 * 16));
            Point16 dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/RuinedDemonFort", Mod);
            fargo.Call("AddIndestructibleRectangle", new Rectangle(DemonFortPoint.X * 16, DemonFortPoint.Y * 16, dims.X * 16, dims.Y * 16));
            dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/ImpHut", Mod);
            fargo.Call("AddIndestructibleRectangle", new Rectangle(ImpHutPoint.X * 16, (ImpHutPoint.Y + 40) * 16, dims.X * 16, (dims.Y - 40) * 16));
            dims = StructureHelper.API.MultiStructureGenerator.GetStructureDimensions("WorldGeneration/RuinChapels", Mod, 0);
            fargo.Call("AddIndestructibleRectangle", new Rectangle(TemplarPoint.X * 16, (TemplarPoint.Y + 40) * 16, dims.X * 16, (dims.Y - 40) * 16));
            fargo.Call("AddIndestructibleRectangle", new Rectangle(gathicPortalPoint.X * 16, gathicPortalPoint.Y * 16, 110 * 16, 47 * 16));
            fargo.Call("AddIndestructibleRectangle", new Rectangle(GoldenGatewayPoint.X * 16, GoldenGatewayPoint.Y * 16, 144 * 16, 67 * 16));
            dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/HallOfHeroes", Mod);
            fargo.Call("AddIndestructibleRectangle", new Rectangle(HallOfHeroesPoint.X * 16, HallOfHeroesPoint.Y * 16, dims.X * 16, dims.Y * 16));
            fargo.Call("AddIndestructibleRectangle", new Rectangle(LabPoint.X * 16, LabPoint.Y * 16, 289 * 16, 217 * 16));
            fargo.Call("AddIndestructibleRectangle", new Rectangle(newbCavePoint.X * 16, newbCavePoint.Y * 16, 60 * 16, 82 * 16));
            fargo.Call("AddIndestructibleRectangle", new Rectangle(slayerShipPoint.X * 16, slayerShipPoint.Y * 16, 133 * 16, 58 * 16));
            dims = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/JShrine", Mod);
            fargo.Call("AddIndestructibleRectangle", new Rectangle(JoShrinePoint.X * 16, JoShrinePoint.Y * 16, dims.X * 16, dims.Y * 16));
            fargo.Call("AddIndestructibleTileType", TileType<AncientHallBrickTile>());
            fargo.Call("AddIndestructibleTileType", TileType<NiricAutomatonRemainsTile>());
            fargo.Call("AddIndestructibleTileType", TileType<SkeletonRemainsTile1_Special>());
            fargo.Call("AddIndestructibleTileType", TileType<SkeletalRemainsTile_Assassin>());
            fargo.Call("AddIndestructibleTileType", TileType<SkeletalRemainsTile_CommonGuard>());
            fargo.Call("AddIndestructibleTileType", TileType<SkeletalRemainsTile_OldMan>());
            fargo.Call("AddIndestructibleTileType", TileType<SkeletalRemainsTile_Druid>());
        }
        public override void SaveWorldData(TagCompound tag)
        {
            var lists = new List<string>();

            if (dragonLeadSpawn)
                lists.Add("DLeadSpawn");
            if (cryoCrystalSpawn)
                lists.Add("CCrystalSpawn");
            if (shinkiteSpawn)
                lists.Add("shinkiteSpawn");
            if (templarSpawn)
                lists.Add("templarSpawn");
            if (bastionLeftSide)
                lists.Add("bastionLeftSide");
            if (lidenAtHomeWorld)
                lists.Add("lidenAtHomeWorld");

            tag["lists"] = lists;
            tag["nCaveX"] = newbCavePoint.X;
            tag["nCaveY"] = newbCavePoint.Y;
            tag["gPortalX"] = gathicPortalPoint.X;
            tag["gPortalY"] = gathicPortalPoint.Y;
            tag["sShipX"] = slayerShipPoint.X;
            tag["sShipY"] = slayerShipPoint.Y;
            tag["HallHeroX"] = HallOfHeroesPoint.X;
            tag["HallHeroY"] = HallOfHeroesPoint.Y;
            tag["LabX"] = LabPoint.X;
            tag["LabY"] = LabPoint.Y;
            tag["BastionX"] = BastionPoint.X;
            tag["BastionY"] = BastionPoint.Y;
            tag["GGateX"] = GoldenGatewayPoint.X;
            tag["GGateY"] = GoldenGatewayPoint.Y;
            tag["JShrineX"] = JoShrinePoint.X;
            tag["JShrineY"] = JoShrinePoint.Y;
            tag["DemonFortX"] = DemonFortPoint.X;
            tag["DemonFortY"] = DemonFortPoint.Y;
            tag["ImpHutX"] = ImpHutPoint.X;
            tag["ImpHutY"] = ImpHutPoint.Y;
            tag["TemplarX"] = TemplarPoint.X;
            tag["TemplarY"] = TemplarPoint.Y;
            tag["BWatchtowerX"] = BastionWatchtowerPoint.X;
            tag["BWatchtowerY"] = BastionWatchtowerPoint.Y;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            var lists = tag.GetList<string>("lists");
            dragonLeadSpawn = lists.Contains("DLeadSpawn");
            cryoCrystalSpawn = lists.Contains("CCrystalSpawn");
            shinkiteSpawn = lists.Contains("shinkiteSpawn");
            templarSpawn = lists.Contains("templarSpawn");
            bastionLeftSide = lists.Contains("bastionLeftSide");
            lidenAtHomeWorld = lists.Contains("lidenAtHomeWorld");

            newbCavePoint = new Point16(tag.Get<ushort>("nCaveX"), tag.Get<ushort>("nCaveY"));
            gathicPortalPoint = new Point16(tag.Get<ushort>("gPortalX"), tag.Get<ushort>("gPortalY"));
            slayerShipPoint = new Point16(tag.Get<ushort>("sShipX"), tag.Get<ushort>("sShipY"));
            HallOfHeroesPoint = new Point16(tag.Get<ushort>("HallHeroX"), tag.Get<ushort>("HallHeroY"));
            LabPoint = new Point16(tag.Get<ushort>("LabX"), tag.Get<ushort>("LabY"));
            BastionPoint = new Point16(tag.Get<ushort>("BastionX"), tag.Get<ushort>("BastionY"));
            GoldenGatewayPoint = new Point16(tag.Get<ushort>("GGateX"), tag.Get<ushort>("GGateY"));
            JoShrinePoint = new Point16(tag.Get<ushort>("JShrineX"), tag.Get<ushort>("JShrineY"));
            DemonFortPoint = new Point16(tag.Get<ushort>("DemonFortX"), tag.Get<ushort>("DemonFortY"));
            ImpHutPoint = new Point16(tag.Get<ushort>("ImpHutX"), tag.Get<ushort>("ImpHutY"));
            TemplarPoint = new Point16(tag.Get<ushort>("TemplarX"), tag.Get<ushort>("TemplarY"));
            BastionWatchtowerPoint = new Point16(tag.Get<ushort>("BWatchtowerX"), tag.Get<ushort>("BWatchtowerY"));

            FargosIndestructibleCalls();
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = dragonLeadSpawn;
            flags[1] = cryoCrystalSpawn;
            flags[2] = shinkiteSpawn;
            flags[3] = templarSpawn;
            flags[4] = bastionLeftSide;
            flags[5] = lidenAtHomeWorld;
            writer.Write(flags);

            writer.Write(newbCavePoint.X);
            writer.Write(newbCavePoint.Y);
            writer.Write(gathicPortalPoint.X);
            writer.Write(gathicPortalPoint.Y);
            writer.Write(slayerShipPoint.X);
            writer.Write(slayerShipPoint.Y);
            writer.Write(HallOfHeroesPoint.X);
            writer.Write(HallOfHeroesPoint.Y);
            writer.Write(LabPoint.X);
            writer.Write(LabPoint.Y);
            writer.Write(BastionPoint.X);
            writer.Write(BastionPoint.Y);
            writer.Write(GoldenGatewayPoint.X);
            writer.Write(GoldenGatewayPoint.Y);
            writer.Write(JoShrinePoint.X);
            writer.Write(JoShrinePoint.Y);
            writer.Write(DemonFortPoint.X);
            writer.Write(DemonFortPoint.Y);
            writer.Write(ImpHutPoint.X);
            writer.Write(ImpHutPoint.Y);
            writer.Write(TemplarPoint.X);
            writer.Write(TemplarPoint.Y);
            writer.Write(BastionWatchtowerPoint.X);
            writer.Write(BastionWatchtowerPoint.Y);
        }
        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            dragonLeadSpawn = flags[0];
            cryoCrystalSpawn = flags[1];
            shinkiteSpawn = flags[2];
            templarSpawn = flags[3];
            bastionLeftSide = flags[4];
            lidenAtHomeWorld = flags[5];

            newbCavePoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            gathicPortalPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            slayerShipPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            HallOfHeroesPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            LabPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            BastionPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            GoldenGatewayPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            JoShrinePoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            DemonFortPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            ImpHutPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            TemplarPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            BastionWatchtowerPoint = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
        }
    }
    public class GenUtils
    {
        public static Dictionary<Color, int> colorToLiquid;
        public static Dictionary<Color, int> colorToSlope;

        public static void ObjectPlace(Point Origin, int x, int y, int TileType, int style = 0, int direction = -1)
        {
            WorldGen.PlaceObject(Origin.X + x, Origin.Y + y, TileType, true, style, 0, -1, direction);
        }
        public static void ObjectPlace(int x, int y, int TileType, int style = 0, int direction = -1)
        {
            WorldGen.PlaceObject(x, y, TileType, true, style, 0, -1, direction);
        }
        public static void ClearTrees(Point16 size, Point16 origin)
        {
            ClearTrees(size, origin.ToPoint());
        }
        public static void ClearTrees(Point16 size, Point origin)
        {
            for (int i = origin.X - 1; i < origin.X + size.X + 1; i++)
            {
                for (int j = origin.Y - 1; j < origin.Y + size.Y; j++)
                {
                    Tile tile = Framing.GetTileSafely(i, j);
                    if (tile.HasTile && tile.TileType is TileID.Trees or TileID.VanityTreeSakura or TileID.VanityTreeYellowWillow or TileID.TreeAsh or TileID.PalmTree)
                        WorldGen.KillTile(i, j, noItem: true);
                }
            }
        }
        public static void PlaceStructure(string path, Point16 origin, bool resetTileVisual = false)
        {
            Mod mod = Redemption.Instance;
            Point16 point = StructureHelper.API.Generator.GetStructureDimensions(path, mod);

            ClearTrees(point, origin);

            StructureHelper.API.Generator.GenerateStructure(path, origin, mod);

            if (!resetTileVisual)
                return;
            for (int i = origin.X; i < origin.X + point.X; i++)
            {
                for (int j = origin.Y; j < origin.Y + point.Y; j++)
                    WorldGen.KillTile(i, j, true);
            }
        }
        public static void PlaceSkeletalRemains(int i, int j)
        {
            switch (WorldGen.genRand.Next(7))
            {
                default:
                    ObjectPlace(i, j - 1, TileType<SkeletonRemainsTile1>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                    break;
                case 1:
                    ObjectPlace(i, j - 1, TileType<SkeletonRemainsTile2>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                    break;
                case 2:
                    ObjectPlace(i, j - 1, TileType<SkeletonRemainsTile3>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                    break;
                case 3:
                    ObjectPlace(i, j - 1, TileType<SkeletonRemainsTile4>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                    break;
                case 4:
                    ObjectPlace(i, j - 1, TileType<SkeletonRemainsTile5>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                    break;
                case 5:
                    ObjectPlace(i, j - 1, TileType<SkeletonRemainsTile6>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                    break;
                case 6:
                    ObjectPlace(i, j - 1, TileType<SkeletonRemainsTile7>(), 0, WorldGen.genRand.NextBool() ? -1 : 1);
                    break;
            }
        }
        public static void ConvertEvilToPurityExceptHallow(int i, int j)
        {
            if (!WorldGen.InWorld(i, j, 1))
                return;

            Tile tile = Main.tile[i, j];
            int type = tile.TileType;
            int wall = tile.WallType;

            if (tile.WallType == WallID.CorruptGrassUnsafe || tile.WallType == WallID.CrimsonGrassUnsafe)
            {
                if (j < Main.worldSurface)
                {
                    if (WorldGen.genRand.NextBool(10))
                        tile.WallType = WallID.FlowerUnsafe;
                    else
                        tile.WallType = WallID.GrassUnsafe;
                }
                else
                {
                    tile.WallType = WallID.JungleUnsafe;
                }

                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.Stone[wall] && wall != 1 && wall != 262 && wall != 274 && wall != 61 && wall != 185 && wall != 28 && wall != 248)
            {
                tile.WallType = WallID.Stone;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.Stone[wall] && wall == 262)
            {
                tile.WallType = WallID.Cave7Unsafe;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.Stone[wall] && wall == 274)
            {
                tile.WallType = WallID.Cave8Unsafe;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }

            if (WallID.Sets.Conversion.NewWall1[wall] && wall != 212 && wall != 200 && wall != 288)
            {
                tile.WallType = WallID.RocksUnsafe1;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.NewWall2[wall] && wall != 213 && wall != 201 && wall != 289)
            {
                tile.WallType = WallID.RocksUnsafe2;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.NewWall3[wall] && wall != 214 && wall != 202 && wall != 290)
            {
                tile.WallType = WallID.RocksUnsafe3;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.NewWall4[wall] && wall != 215 && wall != 291 && wall != 203)
            {
                tile.WallType = WallID.RocksUnsafe4;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.HardenedSand[wall] && wall != 216 && wall != 219 && wall != 307)
            {
                tile.WallType = WallID.HardenedSand;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (WallID.Sets.Conversion.Sandstone[wall] && wall != 187 && wall != 222 && wall != 310)
            {
                tile.WallType = WallID.Sandstone;
                WorldGen.SquareWallFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }

            if (TileID.Sets.Conversion.JungleGrass[type] && type != 60)
            {
                WorldGen.TryKillingTreesAboveIfTheyWouldBecomeInvalid(i, j, 60);
                tile.TileType = TileID.JungleGrass;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (TileID.Sets.Conversion.Grass[type] && type != 2 && type != 477 && type != 109 && type != 492)
            {
                WorldGen.TryKillingTreesAboveIfTheyWouldBecomeInvalid(i, j, 2);
                tile.TileType = TileID.Grass;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (TileID.Sets.Conversion.Stone[type] && type != 1 && type != 117)
            {
                WorldGen.TryKillingTreesAboveIfTheyWouldBecomeInvalid(i, j, 1);
                tile.TileType = TileID.Stone;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (TileID.Sets.Conversion.Sand[type] && type != 53 && type != 116)
            {
                WorldGen.TryKillingTreesAboveIfTheyWouldBecomeInvalid(i, j, 53);
                tile.TileType = TileID.Sand;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (TileID.Sets.Conversion.HardenedSand[type] && type != 397 && type != 402)
            {
                tile.TileType = TileID.HardenedSand;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (TileID.Sets.Conversion.Sandstone[type] && type != 396 && type != 403)
            {
                tile.TileType = TileID.Sandstone;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (TileID.Sets.Conversion.Ice[type] && type != 161 && type != 164)
            {
                WorldGen.TryKillingTreesAboveIfTheyWouldBecomeInvalid(i, j, 161);
                tile.TileType = TileID.IceBlock;
                WorldGen.SquareTileFrame(i, j);
                NetMessage.SendTileSquare(-1, i, j);
            }
            else if (tile.TileType == TileID.CorruptThorns || Main.tile[i, j].TileType == TileID.CrimsonThorns)
            {
                WorldGen.KillTile(i, j);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, i, j);
            }
        }
    }
}