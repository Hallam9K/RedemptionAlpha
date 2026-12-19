using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    //3: velocity up
    //4: weak homing
    //5: inflict shadowflame or frostburn or hellfire depend on candy, add fire element
    //6: exploding fireball
    public class TrickOTreater : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 42;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ItemRarityID.Yellow;

            Item.useStyle = ItemUseStyleID.RaiseLamp;
            Item.useTime = 6;
            Item.useAnimation = 6;
            Item.UseSound = SoundID.Item101;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 100;
            Item.knockBack = 5;
            Item.noMelee = true;

            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<TrickOTreater_Candy>();
        }
        public override bool WeaponPrefix() => true;
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            player.itemLocation.Y += 10;
        }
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
                for (int i = 4; i >= 1; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "TrickOTreater", ElementID.FireS)) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
            int level = player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            if (level >= 5)
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
            Projectile.NewProjectile(source, position, Vector2.UnitY.RotateRandom(0.5f) * -20, type, damage, knockback, player.whoAmI, level);
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position += Vector2.UnitX * 20 * player.direction;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Pumpkin, 20)
                .AddIngredient(ItemID.SpookyWood, 200)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}