using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class EaglecrestEffigy : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS, ElementID.FireS, ElementID.ThunderS);
        public override void SetDefaults()
        {            
            // Common Properties
            Item.width = 34;
            Item.height = 42;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 40);

            // Use Properties
            Item.useStyle = ItemUseStyleID.RaiseLamp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 33;
            Item.knockBack = 7;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5;
            Item.shoot = ProjectileType<EaglecrestEffigy_Proj>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ElectrifiedDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 6;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, position);

            int level = player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            Projectile.NewProjectile(source, position + new Vector2(0, -6), Vector2.Zero, type, damage, knockback, player.whoAmI, 0, level);

            float cost = 0.015f;
            if (level >= 2)
                cost = 0.04f * (level - 1);
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-cost);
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
                for (int i = 2; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "EaglecrestEffigy", ElementID.ArcaneS, ElementID.FireS, ElementID.ThunderS)) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
    }
}