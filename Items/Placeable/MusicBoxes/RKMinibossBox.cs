using Redemption.Items.Materials.PostML;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class RKMinibossBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossRK"), ItemType<RKMinibossBox>(), TileType<RKMinibossBoxTile>());
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<RKMinibossBoxTile>(), 0);
            Item.createTile = TileType<RKMinibossBoxTile>();
            Item.width = 32;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient<AncientAlloy>(5)
                .AddIngredient<EvergoldOre>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}