using Redemption.DamageClasses;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Shade
{
    [AutoloadEquip(EquipType.Legs)]
    public class ShadeLeggings : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 16;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<SoullessRarity>();
            Item.defense = 22;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed *= 1.4f;
            player.GetDamage<RitualistClass>() += .08f;
            player.GetCritChance<RitualistClass>() += 15;
        }


        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Shadesoul>(3)
            .AddIngredient<VesselFragment>(25)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
        }
    }
}