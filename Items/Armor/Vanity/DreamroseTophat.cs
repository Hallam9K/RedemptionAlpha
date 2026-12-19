using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Plants;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity
{
    [AutoloadEquip(EquipType.Head)]
    public class DreamroseTophat : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            ArmorIDs.Head.Sets.DrawHatHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.vanity = true;
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<VesselFragment>(6)
            .AddIngredient<Shadesoul>(3)
            .AddIngredient<DreamRose>()
            .AddTile(TileID.LunarCraftingStation)
            .Register();
        }
    }
}