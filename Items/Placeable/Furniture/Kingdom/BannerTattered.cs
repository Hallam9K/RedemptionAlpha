using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class BannerTattered : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BannerTatteredTile>(), 0);
            Item.width = 18;
            Item.height = 12;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 10, 0);
        }
        public override bool CanRightClick() => Main.keyState.PressingShift();
        public override void RightClick(Player player)
        {
            if (!Main.keyState.PressingShift())
                return;

            SoundEngine.PlaySound(SoundID.Mech);
            int stack = Item.stack;
            Item.ChangeItemType(ItemType<BannerTattered2>());
            Item.stack = stack;
            Item.stack++;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Silk, 5)
                .AddIngredient<EvergoldBar>(2)
                .AddTile(TileID.Loom)
                .Register();
        }
    }
    public class BannerTattered2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BannerTatteredTile>(), 1);
            Item.width = 18;
            Item.height = 12;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 10, 0);
        }
        public override bool CanRightClick() => Main.keyState.PressingShift();
        public override void RightClick(Player player)
        {
            if (!Main.keyState.PressingShift())
                return;

            SoundEngine.PlaySound(SoundID.Mech);
            int stack = Item.stack;
            Item.ChangeItemType(ItemType<BannerTattered3>());
            Item.stack = stack;
            Item.stack++;
        }
    }
    public class BannerTattered3 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<BannerTatteredTile>(), 2);
            Item.width = 18;
            Item.height = 12;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 0, 10, 0);
        }
        public override bool CanRightClick() => Main.keyState.PressingShift();
        public override void RightClick(Player player)
        {
            if (!Main.keyState.PressingShift())
                return;

            SoundEngine.PlaySound(SoundID.Mech);
            int stack = Item.stack;
            Item.ChangeItemType(ItemType<BannerTattered>());
            Item.stack = stack;
            Item.stack++;
        }
    }
}