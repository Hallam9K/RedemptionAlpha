using Redemption.DamageClasses;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.Wisp
{
    [AutoloadEquip(EquipType.Legs)]
    public class WispLeggings : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
            ArmorIDs.Legs.Sets.HidesBottomSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 24;
            Item.value = Item.sellPrice(0, 4, 50);
            Item.rare = ItemRarityID.Yellow;
            Item.defense = 15;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .05f;
            player.GetCritChance<RitualistClass>() += 5;
            if (player.controlUp)
                player.slowFall = true;
            player.moveSpeed += 0.1f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 12)
                .AddIngredient<LostSoul>(10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}