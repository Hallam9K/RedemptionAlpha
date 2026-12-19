using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Xenium
{
    [AutoloadEquip(EquipType.Body)]
    public class XeniumBreastplate : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Body_Glow");
        }

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 28;
            Item.value = Item.sellPrice(0, 7, 50, 0);
            Item.rare = ItemRarityID.Purple;
            Item.defense = 32;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += .10f;
        }


        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemType<XeniumAlloy>(), 16)
            .AddIngredient(ItemType<Capacitor>(), 1)
            .AddIngredient(ItemType<CarbonMyofibre>(), 8)
            .AddTile(TileType<XeniumRefineryTile>())
            .Register();
        }
    }
}