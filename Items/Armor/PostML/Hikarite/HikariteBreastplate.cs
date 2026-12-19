using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Hikarite
{
    [AutoloadEquip(EquipType.Body)]
    public class HikariteBreastplate : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 7, 95, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 40;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeDamageClass>() += .20f;
            player.GetAttackSpeed<MeleeDamageClass>() += .20f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(24)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.HikariteBreastplate.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line);
            }
            else
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line);
            }
        }
    }
}