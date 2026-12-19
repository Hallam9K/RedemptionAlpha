using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class GravitationalLens : ModItem
    {
        public int level;
        public int possibleNum;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 44;
            Item.height = 38;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 10);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 120;
            Item.knockBack = 3;
            Item.DamageType = GetInstance<RitualistClass>();
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 10f;
            Item.shoot = ProjectileType<GravitationalLens_Proj>();
        }
        public override bool WeaponPrefix() => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
            position = Main.MouseWorld;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, 0, level);
            return false;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip1"));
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
                for (int i = 4; i >= 1; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "GravitationalLens")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ProjectileType<GravitationalLens_Proj>()] <= possibleNum;
        public override void HoldItem(Player player)
        {
            level = player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            switch (level)
            {
                case 0 or 1 or 2:
                    possibleNum = 0;
                    break;
                case 3 or 4:
                    possibleNum = 1;
                    break;
                case 5 or 6:
                    possibleNum = 2;
                    break;
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeFragment>(), 18)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
