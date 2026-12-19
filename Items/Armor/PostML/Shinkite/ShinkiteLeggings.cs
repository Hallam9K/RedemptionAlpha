using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Shinkite
{
    [AutoloadEquip(EquipType.Legs)]
    public class ShinkiteLeggings : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 23;
        }
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += .20f;
            player.GetAttackSpeed<MeleeDamageClass>() += .20f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.PostML.Shinkite>(18)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
    }
}
