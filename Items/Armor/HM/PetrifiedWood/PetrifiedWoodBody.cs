using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.PetrifiedWood
{
    [AutoloadEquip(EquipType.Body)]
    public class PetrifiedWoodBody : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 18;
            Item.defense = 4;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Placeable.Tiles.PetrifiedWood>(), 30)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}