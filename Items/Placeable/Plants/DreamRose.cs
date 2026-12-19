using Redemption.Rarities;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants
{
    public class DreamRose : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<DreamRoseTile>());
            Item.maxStack = Item.CommonMaxStack;
            Item.width = 16;
            Item.height = 20;
            Item.value = 150;
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}