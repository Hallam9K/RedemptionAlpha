using Redemption.Dusts.Tiles;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Tiles;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Natural
{
    public abstract class ShadeDeco5Base : ModTile
    {
        public override string Texture => "Redemption/Tiles/Natural/ShadeDeco5";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileObsidianKill[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;

            DustType = DustType<MaskDust>();

            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(151, 147, 161));
        }
    }
    public class ShadeDeco5Fake : ShadeDeco5Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<VesselFragment>(), Type, 0, 1, 2);
            RegisterItemDrop(ItemType<VesselFragment>());
        }
    }
    public class ShadeDeco5 : ShadeDeco5Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.BreakableWhenPlacing[Type] = true;
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
    }
}