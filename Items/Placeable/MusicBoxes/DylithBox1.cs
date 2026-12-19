using Redemption.Items.Materials.PostML;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class DylithBox1 : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossFool1"), ItemType<DylithBox1>(), TileType<DylithBoxTile1>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<DylithBoxTile1>(), 0);
            Item.createTile = TileType<DylithBoxTile1>();
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        /*public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient<EvergoldBar>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }*/
    }
}