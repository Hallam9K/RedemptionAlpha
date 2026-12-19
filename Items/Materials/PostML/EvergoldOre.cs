using Redemption.Items.Placeable.Furniture.Kingdom;
using Redemption.Rarities;
using Redemption.Tiles.Ores;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class EvergoldOre : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<LucernaItem>();
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientSlateGemTile>(), 0);
            Item.width = 24;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 25, 0);
            Item.rare = RarityType<KingdomRarity>();
        }
    }
}