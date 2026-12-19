using Redemption.Items.Materials.HM;
using Redemption.Items.Usable;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class MoltenScrap : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 4));
        }
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 28;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 50, 0);
            Item.rare = ItemRarityID.Purple;
        }

        public override void PostUpdate()
        {
            if (!Main.rand.NextBool(5))
                return;

            int sparkle = Dust.NewDust(new Vector2(Item.position.X, Item.position.Y), Item.width, Item.height,
                DustID.Torch, 0, 0, 20);
            Main.dust[sparkle].velocity *= 1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<AIChip>())
                .AddTile(TileType<XeniumSmelterTile>())
                .Register();
            CreateRecipe(2)
                .AddIngredient(ItemType<CyberPlating>())
                .AddTile(TileType<XeniumSmelterTile>())
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<Capacitor>())
                .AddTile(TileType<XeniumSmelterTile>())
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<Plating>())
                .AddTile(TileType<XeniumSmelterTile>())
                .Register();
            CreateRecipe(6)
                .AddIngredient(ItemType<ScrapMetal>())
                .AddTile(TileType<XeniumSmelterTile>())
                .Register();
        }
    }
}
