using Redemption.DamageClasses;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PreHM.Devilish
{
    [AutoloadEquip(EquipType.Body)]
    public class DevilishRobes : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.value = Item.sellPrice(0, 0, 60);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 8;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .1f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 16)
                .AddIngredient(ItemID.Bone, 4)
                .AddIngredient<LostSoul>(6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}