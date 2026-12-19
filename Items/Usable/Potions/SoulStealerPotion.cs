using Redemption.Buffs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Potions
{
    public class SoulStealerPotion : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrinkParticleColors[Type] = new Color[3] {
                new Color(181, 111, 200),
                new Color(164, 77, 187),
                new Color(91, 53, 151)
            };
            Item.ResearchUnlockCount = 20;
        }
        public override void SetDefaults()
        {
            Item.UseSound = SoundID.Item3;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useTurn = true;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.consumable = true;
            Item.width = 28;
            Item.height = 38;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 3, 0);
            Item.rare = ItemRarityID.Blue;
            Item.buffType = BuffType<SoulStealerBuff>();
            Item.buffTime = 10800;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Nightshade>()
                .AddIngredient(ItemID.Moonglow)
                .AddIngredient(ItemID.BottledWater)
                .AddTile(TileID.Bottles)
                .Register();
            CreateRecipe(3)
                .AddIngredient<GhostCrab>()
                .AddIngredient(ItemID.BottledWater, 3)
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}