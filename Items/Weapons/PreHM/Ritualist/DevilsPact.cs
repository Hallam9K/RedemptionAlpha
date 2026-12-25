using Redemption.Buffs.Tooltips;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class DevilsPact : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 34;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 2, 50);

            Item.useStyle = ItemUseStyleID.RaiseLamp;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = SoundID.Item23;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 15;
            Item.knockBack = 5;
            Item.noMelee = true;

            Item.shootSpeed = 5;
            Item.shoot = ProjectileType<DevilsPact_Proj>();
            if (Item.type == ItemType<DevilsPact>())
                Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<AttunementBuff_DevilsPact>());
        }
        public override bool WeaponPrefix() => true;
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-10, 0);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int level = player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            float dir = 90 - player.direction * 45;
            velocity = RedeHelper.PolarVector(5, MathHelper.ToRadians(dir));

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1, level);
            if (level >= 3)
            {
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.015f);
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.PiOver2 * 1 * -player.direction), type, damage, knockback, player.whoAmI, -1, level);
            }

            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.015f);
            return false;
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
                for (int i = 3; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "DevilsPact")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
    }
    public class DevilsPact_Blaze : DevilsPact
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 34;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 2, 50);

            Item.useStyle = ItemUseStyleID.RaiseLamp;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 20;
            Item.knockBack = 5;
            Item.noMelee = true;

            Item.shootSpeed = 5;
            Item.shoot = ProjectileType<DevilsPact_Blaze_Proj>();
        }
        public override bool WeaponPrefix() => true;
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-10, 0);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int level = player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            float dir = 90 - player.direction * 45;
            velocity = RedeHelper.PolarVector(5, MathHelper.ToRadians(dir));

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1, level);
            if (level >= 3)
            {
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.015f);
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.PiOver2 * 1 * -player.direction), type, damage, knockback, player.whoAmI, -1, level);
            }

            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.015f);
            return false;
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
                for (int i = 3; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "DevilsPact")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
    }
}