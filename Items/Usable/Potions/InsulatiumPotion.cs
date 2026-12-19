using Redemption.Buffs;
using Redemption.Items.Critters;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Plants;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Potions
{
    public class InsulatiumPotion : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DrinkParticleColors[Type] = new Color[3] {
                new Color(250, 250, 250),
                new Color(59, 61, 87),
                new Color(210, 200, 191)
            };
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 4));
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
            Item.noUseGraphic = true;
            Item.width = 20;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 85, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.buffType = BuffType<InsulatiumPotionBuff>();
            Item.buffTime = 36000;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<AbyssStinger>())
                .AddIngredient(ItemType<Nooseroot>(), 2)
                .AddIngredient(ItemID.BottledWater)
                .AddTile(TileID.Bottles)
                .Register();
            CreateRecipe()
                .AddIngredient<InkEelItem>(2)
                .AddIngredient(ItemType<Nooseroot>(), 4)
                .AddIngredient(ItemID.BottledWater)
                .AddTile(TileID.Bottles)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<StormShrimp>())
                .AddIngredient(ItemType<PaleBrittlecap>())
                .AddIngredient(ItemID.BottledWater)
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}
