using Redemption.Globals;
using Redemption.Items.Usable;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class Shinkite : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 110;
        }

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 26;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 1);
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe(10)
                .AddIngredient(ItemType<UnrefinedShinkite>(), 30)
                .AddIngredient(ItemType<RuneChip>(), 100)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
    }
}
