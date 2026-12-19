using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class EvergoldCogSmall : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/Furniture/Kingdom/EvergoldCog";
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldCogSmallTile>(), 0);
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 15, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(3)
                .AddIngredient<AncientAlloy>()
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
    public class EvergoldCogMedium : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/Furniture/Kingdom/EvergoldCog";
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldCogMediumTile>(), 0);
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 30, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(4)
                .AddIngredient<AncientAlloy>(2)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
    public class EvergoldCogBig : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldCogBigTile>(), 0);
            Item.width = 48;
            Item.height = 48;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 60, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(6)
                .AddIngredient<AncientAlloy>(3)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
    public class EvergoldCogGiant : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldCogGiantTile>(), 0);
            Item.width = 80;
            Item.height = 80;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 1, 20, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EvergoldBar>(8)
                .AddIngredient<AncientAlloy>(4)
                .AddTile<KeepAnvilTile>()
                .Register();
        }
    }
}