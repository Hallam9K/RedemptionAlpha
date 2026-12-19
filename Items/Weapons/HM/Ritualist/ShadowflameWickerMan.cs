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
    public class ShadowflameWickerMan : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
            ElementID.ItemShadow[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 52;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 4);

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 64;
            Item.knockBack = 4;
            Item.noMelee = true;

            Item.shootSpeed = 30;
            Item.shoot = ProjectileType<Shadowflame_WickerMan_Proj>();
        }
        public override bool WeaponPrefix() => true;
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
                for (int i = 3; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "ShadowflameWickerMan", ElementID.ExplosiveS)) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(player.GetSource_FromAI(), player.Center, -velocity.RotatedBy(Main.rand.NextFloat(-1f, 1f)), ProjectileType<Shadowflame_WickerMan_Proj>(), damage, knockback, player.whoAmI, player.GetModPlayer<RitualistPlayer>().SpiritLevel);
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.015f);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<WickerMan>())
                .AddIngredient(ItemID.ShadowFlameBow)
                .AddTile(TileID.DemonAltar)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<WickerMan>())
                .AddIngredient(ItemID.ShadowFlameHexDoll)
                .AddTile(TileID.DemonAltar)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemType<WickerMan>())
                .AddIngredient(ItemID.ShadowFlameKnife)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }

}