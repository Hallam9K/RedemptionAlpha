using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class ShadesteelChain : ModItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("Can be climbed on");
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadesteelChainTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.buyPrice(0, 0, 0, 40);
            Item.rare = RarityType<SoullessRarity>();
            Item.tileBoost += 3;
        }
    }
}
