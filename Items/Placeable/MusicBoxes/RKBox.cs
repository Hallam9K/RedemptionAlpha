using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class RKBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/RuinedKingdom"), ItemType<RKBox>(), TileType<RKBoxTile>());
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<RKBoxTile>(), 0);
            Item.createTile = TileType<RKBoxTile>();
            Item.width = 32;
            Item.height = 18;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient<AncientSlate>(20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}