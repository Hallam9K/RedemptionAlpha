using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.WanderingSoul
{
    [AutoloadEquip(EquipType.Body)]
    public class WanderingSoulTabard : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 42;
            Item.value = Item.sellPrice(0, 0, 75);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 16;
        }
        public override void UpdateEquip(Player player)
        {
            Lighting.AddLight(player.Center, .7f, .65f, .5f);
            player.RedemptionPlayerBuff().statSpiritScale += .03f;
            player.GetDamage<RitualistClass>() += .08f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LostSoul>(12)
                .AddIngredient(ItemID.SoulofLight, 4)
                .AddIngredient(ItemID.SoulofNight, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}