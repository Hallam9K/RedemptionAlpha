using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Items.Armor.Vanity.Creation;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Blackhole
{
    [AutoloadEquip(EquipType.Head)]
    public class BlackholeHead : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<CreatorHead>();
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 22;
            Item.value = Item.sellPrice(0, 7);
            Item.rare = ItemRarityID.Red;
            Item.defense = 24;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<BlackholeBreastplate>() && legs.type == ItemType<BlackholeLeggings>();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<RitualistClass>() += 26;
        }
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
        }
        public override void UpdateArmorSet(Player player)
        {
            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.Blackhole", keybind);
            }
            player.GetModPlayer<RitualistPlayer>().blackholeBonus = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 8)
                .AddIngredient<BlackholeFragment>(10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
