using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.PetrifiedWood
{
    [AutoloadEquip(EquipType.Legs)]
    public class PetrifiedWoodLegs : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.defense = 3;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Placeable.Tiles.PetrifiedWood>(), 25)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}