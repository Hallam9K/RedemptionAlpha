using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class RKMinesBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedKingdomMines"), ItemType<RKMinesBox>(), TileType<RKMinesBoxTile>());
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<RKMinesBoxTile>(), 0);
            Item.createTile = TileType<RKMinesBoxTile>();
            Item.width = 32;
            Item.height = 18;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient<MagmaSlate>(20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}