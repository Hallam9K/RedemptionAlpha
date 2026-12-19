using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity.Creation;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Blackhole
{
    [AutoloadEquip(EquipType.Body)]
    public class BlackholeBreastplate : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.IncludedCapeBack[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.blackholeBackCapeID;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.blackholeBackCapeID;
            ArmorIDs.Body.Sets.IncludedCapeFront[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.blackholeFrontCapeID;

            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<CreatorBody>();
            RedeGlowmask.AddGlowMask(Type, Texture + "_Body_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 24;
            Item.value = Item.sellPrice(0, 14);
            Item.rare = ItemRarityID.Red;
            Item.defense = 32;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .28f;
            player.thorns = 4;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 16)
                .AddIngredient<BlackholeFragment>(20)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}