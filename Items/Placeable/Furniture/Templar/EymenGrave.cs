using Redemption.Rarities;
using Redemption.Tiles.Furniture.Templar;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Templar
{
    public class EymenGrave : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EymenGraveTile>());
            Item.width = 42;
            Item.height = 60;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}