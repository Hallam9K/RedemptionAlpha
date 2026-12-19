using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Onyxwood;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Onyxwood
{
    public class OnyxwoodChandelier : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OnyxwoodChandelierTile>());
            Item.width = 34;
            Item.height = 30;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 600;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Tiles.Onyxwood>(4)
                .AddIngredient(ItemID.Torch, 4)
                .AddIngredient<AncientChain>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}