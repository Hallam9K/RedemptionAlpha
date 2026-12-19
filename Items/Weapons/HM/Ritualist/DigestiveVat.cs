using Redemption.Buffs.Debuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PreHM;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class DigestiveVat : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 34;
            Item.value = Item.sellPrice(0, 1, 20);
            Item.rare = ItemRarityID.Pink;

            Item.useTime = 6;
            Item.useAnimation = 6;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 50;
            Item.knockBack = .1f;
            Item.noMelee = true;

            Item.shootSpeed = 4;
            Item.shoot = ProjectileType<DigestiveVat_Smoke>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BileDebuff>());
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
                for (int i = 3; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "DigestiveVat")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, player.GetModPlayer<RitualistPlayer>().SpiritLevel);
            if (player.ownedProjectileCounts[ProjectileType<DigestiveVat_Sound>()] <= 0)
                Projectile.NewProjectile(source, position, velocity, ProjectileType<DigestiveVat_Sound>(), damage, knockback, player.whoAmI);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<ToxicBile>(), 10)
                .AddIngredient(ItemType<LostSoul>(), 2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class DigestiveVat_Sound : TrueMeleeProjectile
    {
        public Player Player => Main.player[Projectile.owner];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 28;
            Projectile.height = 34;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(CustomSounds.Gas1, Projectile.position);
        }
        public override void AI()
        {
            Projectile.timeLeft = 2;

            if (!Player.channel || Player.noItems || Player.CCed || Player.dead || !Player.active || Player.HeldItem.ModItem is not DigestiveVat)
                Projectile.Kill();

            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            Projectile.Center = playerCenter;
        }
    }
}
