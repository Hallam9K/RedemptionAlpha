using Redemption.Dusts.Tiles;
using Redemption.Gores.Misc;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Usable.Potions;
using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.Tiles.Trees
{
    public class PaleBrittlecapTree : CustomTree
    {
        public override int[] GrowsOnTileId { get; set; } = [ TileType<AncientLushDirtTile>(), TileType<AncientSlateTile>() ];
        public override int TreeHeightMin => 2;
        public override int TreeHeightMax => 6;
        public override int TreeTopPaddingNeeded => 4;

        public override TreeCategory FramingMode => TreeCategory.Tree;
        public override TreeCategory DrawingMode => TreeCategory.Tree;

        public override int WoodType => ItemType<PaleBrittlecap>();
        public override int AcornType => ItemType<PaleBrittlecap>();
        public override TileTypeStylePair Sapling => new(TileType<PaleBrittlecapTile>(), 0);

        public override bool CreateDust(int i, int j, ref int type)
        {
            type = DustType<SlateDust>();
            return base.CreateDust(i, j, ref type);
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            AddMapEntry(new Color(203, 185, 151), Language.GetText("MapObject.Tree"));
        }

        public override TreeTypes CountsAsTreeType => TreeTypes.None;

        public override bool Shake(int x, int y, IEntitySource source, ref bool createLeaves)
        {
            return false;
        }

        public override int TreeLeaf => -1;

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