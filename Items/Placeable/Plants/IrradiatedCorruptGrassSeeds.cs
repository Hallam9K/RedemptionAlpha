using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants
{
    public class IrradiatedCorruptGrassSeeds : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GrassSeeds[Type] = true;
            ItemID.Sets.GrassSeedDirtTiles[Type] = [TileType<IrradiatedDirtTile>()];

            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<IrradiatedCorruptGrassTile>());
            Item.value = Item.buyPrice(copper: 5);
        }
    }
}