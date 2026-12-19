using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Items.Placeable.Plants;
using Redemption.Tiles.Tiles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Plants
{
    public class AncientShrub : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileID.Sets.SlowlyDiesInWater[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGrassTile>(), TileType<AncientLushGrassTile>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 11;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            DustType = DustID.GrassBlades;
            HitSound = SoundID.Grass;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = 10;
        }
        public override void SickleDropHay(int i, int j, ref int hayStack)
        {
            hayStack = Main.rand.Next(1, 3);
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            if (Main.rand.NextBool(100))
                yield return new Item(ItemType<AncientGrassSeeds>());

			// Drop a Seed (50% chance) if the Blowpipe or Blowgun (ItemID.Sets.DropSeedsIfInInventory) is in the player's inventory.
			if (WorldGen.KillTile_ShouldDropSeeds(i, j)) {
				yield return new Item(ItemID.Seed);
			}
        }

        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Tile tile = Main.tile[i, j];
            Tile below = Main.tile[i, j + 1];

            int belowTileType = -1;
            if (below.HasUnactuatedTile && !below.IsHalfBlock && below.Slope == SlopeType.Solid)
                belowTileType = below.TileType;

            int[] validGrassTypes = [TileType<AncientGrassTile>(), TileType<AncientLushGrassTile>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>(), TileID.ClayPot, TileID.PlanterBox, TileID.RockGolemHead];
            if (validGrassTypes.Contains(belowTileType))
                return true;

            int plantTileType = -1;
            switch (belowTileType)
            {
                case TileID.CorruptGrass:
                case TileID.CorruptJungleGrass:
                    plantTileType = TileID.CorruptPlants;
                    if (tile.TileFrameX >= 162)
                        tile.TileFrameX = 126;
                    break;
                case TileID.Grass:
                case TileID.GolfGrass:
                    plantTileType = TileID.Plants;
                    break;
                case TileID.HallowedGrass:
                case TileID.GolfGrassHallowed:
                    plantTileType = TileID.HallowedPlants;
                    break;
                case TileID.CrimsonGrass:
                case TileID.CrimsonJungleGrass:
                    plantTileType = TileID.CrimsonPlants;
                    break;
                case TileID.JungleGrass:
                    plantTileType = TileID.JunglePlants;
                    while (tile.TileFrameX > 126)
                    {
                        tile.TileFrameX -= 126;
                    }
                    break;
                case TileID.MushroomGrass:
                    plantTileType = TileID.MushroomPlants;
                    while (tile.TileFrameX > 72)
                    {
                        tile.TileFrameX -= 72;
                    }
                    break;
            }

            if (plantTileType != -1)
            {
                tile.TileType = (ushort)plantTileType;
            }
            else
            {
                WorldGen.KillTile(i, j);
            }

            return true;
        }

        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            offsetY = 2;
        }

        public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
        {
            if (i % 2 == 0)
            {
                spriteEffects = SpriteEffects.FlipHorizontally;
            }
        }
    }
    public class AncientShrub_NoFlowers : AncientShrub
    {
        public override string Texture => "Redemption/Tiles/Plants/AncientShrub";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileID.Sets.SlowlyDiesInWater[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGrassTile>(), TileType<AncientLushGrassTile>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 6;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            DustType = DustID.GrassBlades;
            HitSound = SoundID.Grass;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
        }
    }
    public class AncientFlowers : AncientShrub
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileID.Sets.SlowlyDiesInWater[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGrassTile>(), TileType<AncientLushGrassTile>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 5;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            DustType = DustID.GrassBlades;
            HitSound = SoundID.Grass;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
        }
    }
    public class AncientShrub_Gold : AncientShrub
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileID.Sets.SlowlyDiesInWater[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 11;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            DustType = DustType<AncientGoldGrassDust>();
            HitSound = SoundID.Grass;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            if (Main.rand.NextBool(100))
                yield return new Item(ItemType<AncientGoldGrassSeeds>());

            // Drop a Seed (50% chance) if the Blowpipe or Blowgun (ItemID.Sets.DropSeedsIfInInventory) is in the player's inventory.
            if (WorldGen.KillTile_ShouldDropSeeds(i, j))
            {
                yield return new Item(ItemID.Seed);
            }
        }

        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            Tile tile = Main.tile[i, j];
            Tile below = Main.tile[i, j + 1];

            int belowTileType = -1;
            if (below.HasUnactuatedTile && !below.IsHalfBlock && below.Slope == SlopeType.Solid)
                belowTileType = below.TileType;

            int[] validGrassTypes = [TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>(), TileID.ClayPot, TileID.PlanterBox, TileID.RockGolemHead];
            if (validGrassTypes.Contains(belowTileType))
                return true;

            int plantTileType = -1;
            switch (belowTileType)
            {
                case TileID.CorruptGrass:
                case TileID.CorruptJungleGrass:
                    plantTileType = TileID.CorruptPlants;
                    if (tile.TileFrameX >= 162)
                        tile.TileFrameX = 126;
                    break;
                case TileID.Grass:
                case TileID.GolfGrass:
                    plantTileType = TileID.Plants;
                    break;
                case TileID.HallowedGrass:
                case TileID.GolfGrassHallowed:
                    plantTileType = TileID.HallowedPlants;
                    break;
                case TileID.CrimsonGrass:
                case TileID.CrimsonJungleGrass:
                    plantTileType = TileID.CrimsonPlants;
                    break;
                case TileID.JungleGrass:
                    plantTileType = TileID.JunglePlants;
                    while (tile.TileFrameX > 126)
                    {
                        tile.TileFrameX -= 126;
                    }
                    break;
                case TileID.MushroomGrass:
                    plantTileType = TileID.MushroomPlants;
                    while (tile.TileFrameX > 72)
                    {
                        tile.TileFrameX -= 72;
                    }
                    break;
            }

            if (plantTileType != -1)
            {
                tile.TileType = (ushort)plantTileType;
            }
            else
            {
                WorldGen.KillTile(i, j);
            }

            return true;
        }
    }
    public class AncientShrub_Gold_NoFlowers : AncientShrub_Gold
    {
        public override string Texture => "Redemption/Tiles/Plants/AncientShrub_Gold";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileID.Sets.SlowlyDiesInWater[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 6;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            DustType = DustType<AncientGoldGrassDust>();
            HitSound = SoundID.Grass;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
        }
    }
    public class AncientFlowers_Gold : AncientShrub_Gold
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoFail[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
            TileID.Sets.SlowlyDiesInWater[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.AlternateTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 5;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.addTile(Type);
            DustType = DustType<AncientGoldGrassDust>();
            HitSound = SoundID.Grass;
            TileMaterials.SetForTileId(Type, TileMaterials._materialsByName["Plant"]);
        }
    }
}