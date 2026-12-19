using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Armor.PostML.Blackhole;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity.Creation
{
    [AutoloadEquip(EquipType.Body)]
    class CreatorBody : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.HidesHands[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = false;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Body_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 30;
            Item.rare = ItemRarityID.Red;
            Item.vanity = true;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 16)
                .AddIngredient<BlackholeFragment>(20)
                .AddTile(TileID.LunarCraftingStation)
                .AddCondition(RedeConditions.NeverTrue)
                .AddDecraftCondition(RedeConditions.AlwaysTrue)
                .Register();
        }
    }
}