using Redemption.Tiles.Furniture.Shade;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Shade
{
    public class ShadestonePillar1 : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/Furniture/Shade/ShadestonePillar";
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadestonePillar1Tile>(), 0);
            Item.width = 30;
            Item.height = 48;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
        }
    }
    public class ShadestonePillar2 : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/Furniture/Shade/ShadestonePillar";
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrawUnsafeIndicator[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadestonePillar2Tile>(), 0);
            Item.width = 30;
            Item.height = 48;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
        }
    }
}