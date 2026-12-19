using Redemption.Gores.Misc;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.Tiles.Trees
{
    public class ShadowTree : CustomTree
    {
        public override int[] GrowsOnTileId { get; set; } = [TileType<ShadestoneGrassTile>(), TileType<ShadestoneMossyTile>(), TileType<ShadestoneBrickMossyTile>()];
        public override int TreeHeightMin => 7;
        public override int TreeHeightMax => 30;
        public override int TreeTopPaddingNeeded => 4;

        public override TreeCategory FramingMode => TreeCategory.Tree;
        public override TreeCategory DrawingMode => TreeCategory.Tree;

        public override int WoodType => ItemType<Onyxwood>();
        public override int AcornType => ItemType<ShadowAcorn>();
        public override TileTypeStylePair Sapling => new(TileType<ShadowSapling>(), 0);

        public override bool CreateDust(int i, int j, ref int type)
        {
            type = DustID.Wraith;
            return base.CreateDust(i, j, ref type);
        }

        public override bool IsTileALeafyTreeTop(int i, int j)
        {
            return false;
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            AddMapEntry(new Color(75, 76, 84), Language.GetText("MapObject.Tree"));
        }

        public override TreeTypes CountsAsTreeType => TreeTypes.None;

        public override bool Shake(int x, int y, IEntitySource source, ref bool createLeaves)
        {
            WeightedRandom<int> drop = new(Main.rand);
            drop.Add(0, 2);
            drop.Add(1, 14.17);
            drop.Add(2, 7.08);

            createLeaves = false;

            switch (drop)
            {
                case 1:
                    Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ItemType<ShadowAcorn>(), Main.rand.Next(1, 3));
                    break;
                case 2:
                    Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ItemType<Onyxwood>(), Main.rand.Next(1, 4));
                    break;
            }
            return false;
        }

        public override int TreeLeaf => GoreType<ShadowLeafFX>();

        public override void GetFoliageData(int i, int j, ref int treeFrame, out int topTextureFrameWidth, out int topTextureFrameHeight)
        {
            topTextureFrameWidth = 48;
            topTextureFrameHeight = 48;
        }

        public override bool CanEmitLeaves(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible, int leafFrequency, UnifiedRandom rand, out Vector2 offset, out Vector2? velocityOverride, out float? scaleOverride)
        {
            velocityOverride = null;
            scaleOverride = null;
            offset = default;
            return false;
        }

        public override bool WallTest(int wallType)
        {
            if (wallType >= 0)
                return true;

            return false;
        }
    }
}