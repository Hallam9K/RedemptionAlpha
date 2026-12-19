using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.Wisp
{
    [AutoloadEquip(EquipType.Body)]
    public class WispChestplate : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.HidesTopSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 38;
            Item.value = Item.sellPrice(0, 6);
            Item.rare = ItemRarityID.Yellow;
            Item.defense = 25;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .05f;
            player.GetCritChance<RitualistClass>() += 10;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 16)
                .AddIngredient<LostSoul>(12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}