using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Projectiles.Ritualist;
using Redemption.Rarities;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class HikariteSpiritWeapon : ModItem
    {

        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 94;
            Item.height = 94;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 15);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 32;
            Item.useTime = 32;
            Item.UseSound = CustomSounds.PlungingJavelin;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 450;
            Item.crit = 20;
            Item.knockBack = 6;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 16;
            Item.shoot = ProjectileType<HikariteSpiritWeapon_Spear>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<HolyFireDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                bool shift = Main.keyState.PressingShift();
                if (!shift)
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelViewer"))
                    {
                        OverrideColor = new Color(150, 170, 200),
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
                for (int i = 5; i >= 2; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "HikariteSpiritWeapon", ElementID.ArcaneS)) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.1f);
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, 0, player.GetModPlayer<RitualistPlayer>().SpiritLevel);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(14)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
    }
}
