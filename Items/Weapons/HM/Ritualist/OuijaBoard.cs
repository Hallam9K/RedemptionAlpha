using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    //base : 3 souls rise at bottom of cursor, randomly follow it before they disappear(5s)
    //          when level goes down, every active souls chases down nearby enemies violently
    //3: souls move a bit faster
    //4: rises an extra soul that lingers nearby player, stays longer(10s)
    //5: souls explode into pulse on death
    //6: souls enrages automatically before they expire
    public class OuijaBoard : ModItem
    {
        private int num;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 38;
            Item.height = 32;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(0, 7);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Guitar;
            Item.useAnimation = 48;
            Item.useTime = 12;
            Item.useLimitPerAnimation = 3;
            Item.UseSound = CustomSounds.Magic1.WithVolumeScale(.1f).WithPitchVariance(.25f);
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 60;
            Item.knockBack = 3;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 10f;
            Item.shoot = ProjectileType<OuijaBoard_Proj>();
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
                for (int i = 4; i >= 1; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "OuijaBoard")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            num++;
            int sp = player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.005f);
            player.GetModPlayer<RitualistPlayer>().OuijaBoardSpecial = false;

            position = new Vector2(Main.MouseWorld.X, player.RotatedRelativePoint(player.MountedCenter).Y) + Vector2.UnitY * 800;
            velocity = Vector2.UnitY * -20;
            Projectile.NewProjectile(source, position, velocity.RotateRandom(2), type, damage, knockback, player.whoAmI, 0, 0, sp);
            if (sp >= 3 && num % 3 == 0)
            {
                Projectile.NewProjectile(source, position, velocity.RotateRandom(2), type, damage, knockback, player.whoAmI, 0, 1, sp);
            }
            if(sp >= 5)
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.005f);

            return false;
        }
    }
}
