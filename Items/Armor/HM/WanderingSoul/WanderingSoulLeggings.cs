using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.WanderingSoul
{
    [AutoloadEquip(EquipType.Legs)]
    public class WanderingSoulLeggings : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 14;
            Item.value = Item.sellPrice(silver: 75);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 14;
        }
        public override void UpdateEquip(Player player)
        {
            player.RedemptionPlayerBuff().statSpiritScale += .03f;
            player.GetCritChance<RitualistClass>() += 8;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LostSoul>(10)
                .AddIngredient(ItemID.SoulofLight, 3)
                .AddIngredient(ItemID.SoulofNight, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}