using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Xenium
{
    [AutoloadEquip(EquipType.Legs)]
    public class XeniumLeggings : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Legs_Glow");
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Purple;
            Item.defense = 22;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed *= 1.3f;
            player.GetDamage<GenericDamageClass>() += .1f;
            player.GetCritChance<GenericDamageClass>() += 13;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemType<XeniumAlloy>(), 12)
            .AddIngredient(ItemType<CarbonMyofibre>(), 4)
            .AddTile(TileType<XeniumRefineryTile>())
            .Register();
        }
    }
}