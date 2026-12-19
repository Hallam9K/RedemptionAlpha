using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Shinkite
{
    [AutoloadEquip(EquipType.Body)]
    public class ShinkiteChestplate : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.IncludedCapeBack[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.shinkiteCapeID;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.shinkiteCapeID;
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 7, 95, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 37;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeDamageClass>() += .20f;
            player.GetAttackSpeed<MeleeDamageClass>() += .25f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.PostML.Shinkite>(24)
                .AddCondition(RedeConditions.ForgedByHollowfire)
                .Register();
        }
    }
}
