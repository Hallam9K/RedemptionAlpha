using Redemption.BaseExtension;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity.Creation;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Blackhole
{
    [AutoloadEquip(EquipType.Legs)]
    public class BlackholeLeggings : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<CreatorLegs>();
            RedeGlowmask.AddGlowMask(Type, Texture + "_Legs_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 14;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ItemRarityID.Red;
            Item.defense = 22;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void UpdateEquip(Player player)
        {
            player.RedemptionPlayerBuff().statSpiritScale += .15f;
            player.moveSpeed += .15f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient<BlackholeFragment>(15)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}