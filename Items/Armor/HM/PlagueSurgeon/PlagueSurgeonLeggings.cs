using Redemption.DamageClasses;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.PlagueSurgeon
{
    [AutoloadEquip(EquipType.Legs)]
    public class PlagueSurgeonLeggings : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 16;
            Item.value = Item.sellPrice(silver: 75);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 14;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .07f;
            player.GetCritChance<RitualistClass>() += 4;
            player.moveSpeed += 0.1f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.HM.Xenomite>(8)
                .AddIngredient<ToxicBile>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}