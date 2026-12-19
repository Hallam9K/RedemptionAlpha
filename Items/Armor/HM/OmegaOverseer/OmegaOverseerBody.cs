using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.OmegaOverseer
{
    [AutoloadEquip(EquipType.Body)]
    public class OmegaOverseerBody : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Body_Glow");
        }

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 26;
            Item.value = Item.sellPrice(0, 6);
            Item.rare = ItemRarityID.Yellow;
            Item.defense = 25;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .05f;
            player.GetDamage<RitualistDaggerClass>() += .2f;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = RedeColor.RedPulse;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<OmegaPowerCell>()
                .AddIngredient(ItemType<CorruptedXenomite>(), 6)
                .AddIngredient(ItemType<CarbonMyofibre>(), 8)
                .AddIngredient(ItemType<Plating>(), 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}