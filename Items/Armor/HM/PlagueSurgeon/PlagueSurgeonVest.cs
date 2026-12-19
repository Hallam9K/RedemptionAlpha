using Redemption.DamageClasses;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.PlagueSurgeon
{
    [AutoloadEquip(EquipType.Body)]
    public class PlagueSurgeonVest : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 16;
            Item.value = Item.sellPrice(0, 0, 75);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 18;
        }
        public override void UpdateEquip(Player player)
        {
            Lighting.AddLight(player.Center, .2f, .4f, .2f);
            player.GetAttackSpeed<RitualistClass>() += .1f;
            player.GetCritChance<RitualistClass>() += 4;

        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.HM.Xenomite>(12)
                .AddIngredient<ToxicBile>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}