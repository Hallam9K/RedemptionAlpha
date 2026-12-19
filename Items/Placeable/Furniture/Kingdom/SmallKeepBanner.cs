using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class SmallKeepBanner : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SmallKeepBannerTile>(), 0);
            Item.width = 12;
            Item.height = 18;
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
            Item.ChangeItemType(ItemType<SmallKeepBanner2>());
            Item.stack = stack;
            Item.stack++;
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ItemID.Silk, 6)
                .AddIngredient<EvergoldBar>()
                .AddTile(TileID.Loom)
                .Register();
        }
    }
    public class SmallKeepBanner2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SmallKeepBannerTile>(), 1);
            Item.width = 12;
            Item.height = 18;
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
            Item.ChangeItemType(ItemType<SmallKeepBanner3>());
            Item.stack = stack;
            Item.stack++;
        }
    }
    public class SmallKeepBanner3 : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<SmallKeepBannerTile>(), 2);
            Item.width = 12;
            Item.height = 18;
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
            Item.ChangeItemType(ItemType<SmallKeepBanner>());
            Item.stack = stack;
            Item.stack++;
        }
    }
}