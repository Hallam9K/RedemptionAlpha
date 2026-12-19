using Redemption.Items.Materials.PostML;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class SoullessCavernsBox2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Music Box (Soulless Caverns)");
            // Tooltip.SetDefault("Universe - Soulless Caverns");
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/SoullessCaverns2"), ItemType<SoullessCavernsBox2>(), TileType<SoullessCavernsBox2Tile>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SoullessCavernsBox2Tile>(), 0);
            Item.width = 32;
            Item.height = 24;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemType<Shadesoul>(), 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
