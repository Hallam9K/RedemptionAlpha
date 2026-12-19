using Redemption.DamageClasses;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Shade
{
    [AutoloadEquip(EquipType.Body)]
    public class ShadeBody : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 22;
            Item.value = Item.sellPrice(0, 7, 50, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.defense = 35;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .10f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Shadesoul>(4)
            .AddIngredient<VesselFragment>(30)
            .AddTile(TileID.LunarCraftingStation)
            .Register();
        }
    }
}