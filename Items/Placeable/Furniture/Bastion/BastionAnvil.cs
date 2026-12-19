using Redemption.Tiles.Furniture.Bastion;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Bastion
{
    public class BastionAnvil : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BastionAnvilTile>(), 0);
            Item.width = 48;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(0, 0, 50, 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.IronAnvil)
                .AddIngredient(ItemID.Obsidian, 4)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.LeadAnvil)
                .AddIngredient(ItemID.Obsidian, 4)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}
