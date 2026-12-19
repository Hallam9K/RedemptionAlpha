using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Items.Critters;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Plants;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Potions
{
    public class MantlePotion : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.EarthS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrinkParticleColors[Type] = new Color[3] {
                new Color(119, 102, 70),
                new Color(90, 77, 53),
                new Color(70, 58, 48)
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
            Item.width = 20;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 15, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.buffType = BuffType<MantleBuff>();
            Item.buffTime = 14400;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Boulderslate>()
                .AddIngredient<SlateBugItem>()
                .AddIngredient<PaleBrittlecap>(2)
                .AddIngredient(ItemID.BottledWater)
                .AddTile(TileID.Bottles)
                .Register();
        }
	}
}
