using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.Xenomite
{
    [AutoloadEquip(EquipType.Body)]
    public class XenomitePlate : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Body_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 24;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = ItemRarityID.Pink;
            Item.defense = 16;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += .05f;
            player.GetCritChance(DamageClass.Generic) += 7;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Materials.HM.Xenomite>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}