using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.DamageClasses;
using Redemption.Globals.Players;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class GlassPrism : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 5);
            Item.rare = ItemRarityID.Yellow;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = null;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 48;
            Item.knockBack = 5;
            Item.noMelee = true;

            Item.shootSpeed = 7;
            Item.shoot = ProjectileType<GlassPrism_Lightmass>();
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
                for (int i = 4; i >= 1; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "GlassPrism")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int level = player.GetModPlayer<RitualistPlayer>().SpiritLevel;
            player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.001f);

            position += velocity * 5.5f;
            RedeParticleManager.CreateSimpleStarParticle(position, Vector2.Zero, Main.rand.NextFloat(0.4f, 0.6f), Color.White.WithAlpha(0), 0.75f, 0, 20);
            if (level < 5)
            {
                Projectile.NewProjectile(source, position, velocity.RotatedBy(Main.rand.NextFloat(-3.14f, 0)), ProjectileType<GlassPrism_Lightmass>(), damage, knockback, player.whoAmI, 1);
                if (level >= 2)
                {
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(Main.rand.NextFloat(-3.14f, 0)), ProjectileType<GlassPrism_Lightmass>(), damage, knockback, player.whoAmI);
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(Main.rand.NextFloat(-3.14f, 0)), ProjectileType<GlassPrism_Lightmass>(), damage, knockback, player.whoAmI);
                }
                if (level >= 3)
                {
                    player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.001f);
                    Projectile.NewProjectile(source, player.Center, velocity.RotatedByRandom(3.14f), ProjectileType<GlassPrism_Lance>(), damage * 4, knockback, player.whoAmI);
                }
            }
            else
            {
                player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.02f);
                Projectile.NewProjectile(source, player.Center, velocity, ProjectileType<GlassPrism_Slash>(), damage * 6, knockback, player.whoAmI);
            }
            return false;
        }
    }
}
