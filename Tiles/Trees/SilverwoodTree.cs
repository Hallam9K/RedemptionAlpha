using Redemption.Gores.Misc;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Usable.Potions;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.Tiles.Trees
{
    public class SilverwoodTree : CustomTree
    {
        public override int[] GrowsOnTileId { get; set; } = [TileID.Grass, TileID.CorruptGrass, TileID.CrimsonGrass, TileID.GolfGrass, TileID.GolfGrassHallowed, TileID.HallowedGrass, TileType<AncientGrassTile>(), TileType<AncientLushGrassTile>(), TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<OvergrownAncientSlateBeamTile>(), TileType<OvergrownAncientSlateBrickTile>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile3>(), TileType<OvergrownAncientSlateBrickTile3>()];
        public override int TreeHeightMin => 7;
        public override int TreeHeightMax => 24;
        public override int TreeTopPaddingNeeded => 4;

        public override TreeCategory FramingMode => TreeCategory.Tree;
        public override TreeCategory DrawingMode => TreeCategory.Tree;

        public override int WoodType => ItemType<Silverwood>();
        public override int AcornType => ItemType<SilverwoodAcorn>();
        public override TileTypeStylePair Sapling => new(TileType<SilverwoodSapling>(), 0);

        public override bool CreateDust(int i, int j, ref int type)
        {
            type = DustID.t_PearlWood;
            return base.CreateDust(i, j, ref type);
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            AddMapEntry(new Color(228, 213, 173), Language.GetText("MapObject.Tree"));
        }

        public override TreeTypes CountsAsTreeType => TreeTypes.None;

        public override bool Shake(int x, int y, IEntitySource source, ref bool createLeaves)
        {
            WeightedRandom<int> drop = new(Main.rand);
            drop.Add(0, 2);
            drop.Add(1, 5.4);
            drop.Add(2, 14.17);
            drop.Add(3, 7.08);
            drop.Add(4, .099);

            if (drop > 0)
                createLeaves = true;
            else
                createLeaves = false;
            switch (drop)
            {
                case 1:
                    if (Main.rand.NextBool(2))
                        Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ItemType<ClockworkOrange>());
                    else
                        Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ItemType<Groundcherry>());
                    break;
                case 2:
                    Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ItemType<SilverwoodAcorn>(), Main.rand.Next(1, 3));
                    break;
                case 3:
                    Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ItemType<Silverwood>(), Main.rand.Next(1, 4));
                    break;
                case 4:
                    Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ItemID.EucaluptusSap);
                    break;
            }
            return false;
        }

        public override int TreeLeaf => GoreType<SilverwoodLeafFX>();

        public override void GetFoliageData(int i, int j, ref int treeFrame, out int topTextureFrameWidth, out int topTextureFrameHeight)
        {
            topTextureFrameWidth = 114;
            topTextureFrameHeight = 96;
        }

        public override bool CanEmitLeaves(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible, int leafFrequency, UnifiedRandom rand, out Vector2 offset, out Vector2? velocityOverride, out float? scaleOverride)
        {
            velocityOverride = null;
            scaleOverride = null;
            offset = default;

            if (IsTileALeafyTreeTop(i, j) && rand.NextBool(leafFrequency) && visible)
            {
                offset = new Vector2(rand.NextFloat(-32f, 32f), -rand.NextFloat(32f, 32f * 3f));
                return true;
            }

            return false;
        }

        public override bool WallTest(int wallType)
        {
            if (wallType >= 0)
                return true;

            return false;
        }
    }
    public class SilverwoodTree2 : SilverwoodTree
    {
        public override int TreeLeaf => GoreType<SilverwoodLeafFX2>();
    }
}