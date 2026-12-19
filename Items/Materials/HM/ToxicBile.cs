using Redemption.Items.Critters;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.HM
{
    public class ToxicBile : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }
        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 24;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 9, 0);
            Item.rare = ItemRarityID.LightRed;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<OozeBlobItem>(), 2)
                .AddTile(TileID.AdamantiteForge)
                .DisableDecraft()
                .Register();
        }
    }
}