using Redemption.Globals;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.HM
{
    public class Cyberscrap : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Cyberscrap");
            // Tooltip.SetDefault("'Versatile, and can be used to make anything'");
            Item.ResearchUnlockCount = 50;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<JunkMetalTile>(), 0);
            Item.width = 48;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 5, 0);
            Item.rare = ItemRarityID.LightPurple;
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ItemType<CyberPlating>())
                .AddCondition(Condition.NearLava)
                .AddDecraftCondition(RedeConditions.DownedSlayer)
                .Register();
            CreateRecipe()
                .AddIngredient<CyberscrapWall>(4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}