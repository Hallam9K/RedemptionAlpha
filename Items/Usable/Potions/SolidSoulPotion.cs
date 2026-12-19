using Redemption.Buffs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Potions
{
    public class SolidSoulPotion : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrinkParticleColors[Type] = new Color[3] {
                new Color(255, 255, 255),
                new Color(203, 255, 255),
                new Color(120, 216, 216)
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
            Item.width = 22;
            Item.height = 38;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 3, 0);
            Item.rare = ItemRarityID.Blue;
            Item.buffType = BuffType<SolidSoulBuff>();
            Item.buffTime = 28800;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ArmoredCavefish)
                .AddIngredient<Nightshade>()
                .AddIngredient<LostSoul>(3)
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