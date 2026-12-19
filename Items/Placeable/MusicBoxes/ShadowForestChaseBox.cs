using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class ShadowForestChaseBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Music Box (Soulless Caverns)");
            // Tooltip.SetDefault("Universe - Soulless Caverns");
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/ShadowForestChase"), ItemType<ShadowForestChaseBox>(), TileType<ShadowForestChaseBoxTile>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadowForestChaseBoxTile>(), 0);
            Item.width = 28;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemType<Onyxwood>(), 4)
                .AddIngredient(ItemType<Shadesoul>(), 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
