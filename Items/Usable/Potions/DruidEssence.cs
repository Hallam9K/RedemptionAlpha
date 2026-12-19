using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Items.Placeable.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Potions
{
    public class DruidEssence : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.NatureS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrinkParticleColors[Type] = new Color[3] {
                new Color(207, 247, 166),
                new Color(116, 247, 123),
                new Color(66, 121, 50)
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
            Item.width = 32;
            Item.height = 36;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 5, 0);
            Item.rare = ItemRarityID.Blue;
            Item.buffType = BuffType<DruidEssenceBuff>();
            Item.buffTime = 10800;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddRecipeGroup(RedeRecipe.PlantRecipeGroup, 3)
            .AddIngredient<PlantMatter>()
            .AddIngredient(ItemID.BottledWater)
            .AddTile(TileID.Bottles)
            .Register();
        }
    }
}