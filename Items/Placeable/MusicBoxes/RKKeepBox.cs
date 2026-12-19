using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class RKKeepBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedKingdomKeep2"), ItemType<RKKeepBox>(), TileType<RKKeepBoxTile>());
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<RKKeepBoxTile>(), 0);
            Item.createTile = TileType<RKKeepBoxTile>();
            Item.width = 32;
            Item.height = 18;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient<AncientAlloy>(5)
                .AddIngredient<Silverwood>(10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}