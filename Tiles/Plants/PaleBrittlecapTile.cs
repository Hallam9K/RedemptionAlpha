using Redemption.Dusts.Tiles;
using Redemption.Globals.Tiles;
using Redemption.Items.Placeable.Plants;
using Redemption.Tiles.Tiles;
using Redemption.Tiles.Trees;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Plants
{
    public class PaleBrittlecapTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileWaterDeath[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileSpelunker[Type] = true;

            TileID.Sets.TreeSapling[Type] = false;
            TileID.Sets.CommonSapling[Type] = true;
            TileSets.SaplingTreeGrowthType[Type] = TileType<PaleBrittlecapTree>();

            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileID.Sets.ReplaceTileBreakUp[Type] = true;
            TileID.Sets.IgnoredInHouseScore[Type] = true;
            TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
            TileID.Sets.BreakableWhenPlacing[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.StyleAlch);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.RandomStyleRange = 5;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileType<AncientGrassTile>(), TileType<AncientDirtTile>(), TileType<AncientSlateTile>(), TileType<AncientLushGrassTile>(), TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>() };
            TileObjectData.newTile.AnchorAlternateTiles = new int[] {
                TileID.ClayPot,
                TileID.PlanterBox,
                TileID.RockGolemHead
            };
            TileObjectData.addTile(Type);
            HitSound = SoundID.Grass;
            DustType = DustType<SlateDust>();
            RegisterItemDrop(ItemType<PaleBrittlecap>());
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Pale Brittlecap");
            AddMapEntry(new Color(170, 150, 110), name);
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 10;
        public override void RandomUpdate(int i, int j)
        {
            bool onSurface = j < Main.worldSurface;
            if (!WorldGen.genRand.NextBool(onSurface ? 1000 : 500))
                return;

            WorldGen.AttemptToGrowTreeFromSapling(i, j, j > (int)Main.worldSurface - 1);
        }
    }
}