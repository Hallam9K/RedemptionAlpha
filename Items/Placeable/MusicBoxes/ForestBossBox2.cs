using Redemption.Globals;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class ForestBossBox2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Music Box (Ancient Deity Duo)");
            // Tooltip.SetDefault("Yuri O - Nature's Wrath");
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossUkkoAkka"), ItemType<ForestBossBox2>(), TileType<ForestBossBoxTile2>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ForestBossBoxTile2>(), 0);
            Item.createTile = TileType<ForestBossBoxTile2>();
            Item.width = 32;
            Item.height = 24;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemID.LunarBar, 5)
                .AddIngredient(ItemType<ElderWood>(), 40)
                .AddRecipeGroup(RedeRecipe.GathicStoneRecipeGroup, 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
