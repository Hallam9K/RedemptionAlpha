using Redemption.Items.Materials.PostML;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class RegalCarpet : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<RegalCarpetTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.value = 80;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override bool CanRightClick() => Main.keyState.PressingShift();
        public override void RightClick(Player player)
        {
            if (!Main.keyState.PressingShift())
                return;

            SoundEngine.PlaySound(SoundID.Mech);
            int stack = Item.stack;
            Item.ChangeItemType(ItemType<RegalCarpetGreen>());
            Item.stack = stack;
            Item.stack++;
        }
        public override void AddRecipes()
        {
            CreateRecipe(50)
                .AddIngredient(ItemID.Silk, 5)
                .AddIngredient(ItemID.GoldOre)
                .AddTile(TileID.Loom)
                .Register();
            CreateRecipe(50)
                .AddIngredient(ItemID.Silk, 5)
                .AddIngredient(ItemID.PlatinumOre)
                .AddTile(TileID.Loom)
                .Register();
            CreateRecipe(100)
                .AddIngredient(ItemID.Silk, 10)
                .AddIngredient(ItemType<EvergoldOre>())
                .AddTile(TileID.Loom)
                .DisableDecraft()
                .Register();
        }
    }
    public class RegalCarpetGreen : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<RegalCarpetGreenTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.value = 80;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override bool CanRightClick() => Main.keyState.PressingShift();
        public override void RightClick(Player player)
        {
            if (!Main.keyState.PressingShift())
                return;

            SoundEngine.PlaySound(SoundID.Mech);
            int stack = Item.stack;
            Item.ChangeItemType(ItemType<RegalCarpetBlue>());
            Item.stack = stack;
            Item.stack++;
        }
    }
    public class RegalCarpetBlue : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<RegalCarpetBlueTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.value = 80;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override bool CanRightClick() => Main.keyState.PressingShift();
        public override void RightClick(Player player)
        {
            if (!Main.keyState.PressingShift())
                return;

            SoundEngine.PlaySound(SoundID.Mech);
            int stack = Item.stack;
            Item.ChangeItemType(ItemType<RegalCarpet>());
            Item.stack = stack;
            Item.stack++;
        }
    }
}