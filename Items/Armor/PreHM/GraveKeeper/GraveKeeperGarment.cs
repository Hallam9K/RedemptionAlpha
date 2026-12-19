using Redemption.DamageClasses;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PreHM.GraveKeeper
{
    [AutoloadEquip(EquipType.Body)]
    public class GraveKeeperGarment : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 22;
            Item.value = Item.sellPrice(0, 0, 80);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 6;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>().Flat += 2;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DemoniteBar, 14)
                .AddIngredient<GrimShard>(2)
                .AddTile(TileID.WorkBenches)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.CrimtaneBar, 14)
                .AddIngredient<GrimShard>(2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}