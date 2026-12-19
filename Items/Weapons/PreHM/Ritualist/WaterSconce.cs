using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class WaterSconce : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 50;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(0, 1, 30);
            Item.holdStyle = ItemHoldStyleID.HoldLamp;

            Item.useStyle = ItemUseStyleID.RaiseLamp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 20;
            Item.knockBack = 5;
            Item.noMelee = true;

            Item.shootSpeed = 0;
            Item.shoot = ProjectileType<WaterSconce_Proj>();
        }
        public override bool WeaponPrefix() => true;
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ProjectileType<WaterSconce_Proj>()] < 1;
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            player.itemLocation = player.MountedCenter + new Vector2(heldItemFrame.Width * player.direction * .4f, heldItemFrame.Height * .2f);
        }
        public override void HoldStyle(Player player, Rectangle heldItemFrame)
        {
            player.itemLocation = player.MountedCenter + new Vector2(heldItemFrame.Width * player.direction * .4f, heldItemFrame.Height * .2f);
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
                for (int i = 2; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "WaterSconce")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
    }
}
