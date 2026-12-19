using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class OmegaBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Music Box (Omega Prototypes)");
            // Tooltip.SetDefault("musicman - Armageddon Interface");
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmega1"), ItemType<OmegaBox>(), TileType<OmegaBoxTile>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OmegaBoxTile>(), 0);
            Item.createTile = TileType<OmegaBoxTile>();
            Item.width = 32;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemType<CorruptedXenomite>(), 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }

    public class OmegaBox2 : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/MusicBoxes/OmegaBox";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Music Box (Omega Obliterator)");
            // Tooltip.SetDefault("Universe - Hailfire");
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmega2"), ItemType<OmegaBox2>(), TileType<OmegaBoxTile2>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OmegaBoxTile2>(), 0);
            Item.createTile = TileType<OmegaBoxTile2>();
            Item.width = 32;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemType<RoboBrain>())
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
