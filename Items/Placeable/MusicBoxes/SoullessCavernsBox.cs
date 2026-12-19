using Redemption.Items.Materials.PostML;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class SoullessCavernsBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Music Box (Soulless Caverns)");
            // Tooltip.SetDefault("Universe - Soulless Caverns");
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/SoullessCaverns"), ItemType<SoullessCavernsBox>(), TileType<SoullessCavernsBoxTile>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SoullessCavernsBoxTile>(), 0);
            Item.width = 32;
            Item.height = 28;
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
