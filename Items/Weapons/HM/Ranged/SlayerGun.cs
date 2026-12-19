using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Redemption.NPCs.Bosses.KSIII;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ranged
{
    public class SlayerGun : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemThunder[Type] = true;

            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.damage = 120;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 62;
            Item.height = 26;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3;
            Item.value = Item.sellPrice(0, 15, 0, 0);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = CustomSounds.Gun1KS;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 8;
            Item.useAmmo = AmmoID.Bullet;
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 3;
            return true;
        }
        public int AttackMode;
        public override bool AltFunctionUse(Player player) => true;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.UseSound = CustomSounds.ShootChange;
            }
            else
            {
                switch (AttackMode)
                {
                    case 0:
                        Item.UseSound = CustomSounds.Gun1KS;
                        break;
                    case 1:
                        Item.UseSound = CustomSounds.Gun3KS;
                        break;
                    case 2:
                        Item.UseSound = CustomSounds.Gun2KS;
                        break;
                }
            }
            return EnergyPlayer.HasEnergy(player, 2);
        }

        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            return player.altFunctionUse != 2;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                player.itemAnimationMax = 5;
                player.itemTime = 5;
                player.itemAnimation = 5;

                AttackMode++;
                if (AttackMode >= 3)
                    AttackMode = 0;

                switch (AttackMode)
                {
                    case 0:
                        CombatText.NewText(player.getRect(), Color.LightCyan, Language.GetTextValue("Mods.Redemption.Items.SlayerGun.Mode1"), true, false);
                        break;
                    case 1:
                        CombatText.NewText(player.getRect(), Color.LightCyan, Language.GetTextValue("Mods.Redemption.Items.SlayerGun.Mode2"), true, false);
                        break;
                    case 2:
                        CombatText.NewText(player.getRect(), Color.LightCyan, Language.GetTextValue("Mods.Redemption.Items.SlayerGun.Mode3"), true, false);
                        break;
                }
            }
            else
            {
                switch (AttackMode)
                {
                    case 0:
                        EnergyPlayer.ConsumeEnergy(player, 2);
                        int proj = Projectile.NewProjectile(source, position, velocity, ProjectileType<KS3_EnergyBolt>(), damage, knockback, player.whoAmI);
                        Main.projectile[proj].DamageType = DamageClass.Ranged;
                        Main.projectile[proj].hostile = false;
                        Main.projectile[proj].friendly = true;
                        Main.projectile[proj].Redemption().friendlyHostile = false;
                        Main.projectile[proj].tileCollide = true;
                        Main.projectile[proj].netUpdate = true;
                        Main.projectile[proj].extraUpdates = 3;
                        Main.projectile[proj].velocity *= 0.25f;
                        break;
                    case 1:
                        float numberProjectiles = 5;
                        float rotation = MathHelper.ToRadians(15);
                        for (int i = 0; i < numberProjectiles; i++)
                        {
                            Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1)));
                            int proj3 = Projectile.NewProjectile(source, position, perturbedSpeed, ProjectileID.MartianTurretBolt, damage / 2, knockback, player.whoAmI);
                            Main.projectile[proj3].Redemption().EnergyBased = true;
                            Main.projectile[proj3].DamageType = DamageClass.Ranged;
                            Main.projectile[proj3].hostile = false;
                            Main.projectile[proj3].friendly = true;
                            Main.projectile[proj3].tileCollide = true;
                            Main.projectile[proj3].netUpdate = true;
                        }
                        EnergyPlayer.ConsumeEnergy(player, 6);
                        int proj2 = Projectile.NewProjectile(source, position, velocity, ProjectileType<KS3_EnergyBolt>(), damage, knockback, player.whoAmI);
                        Main.projectile[proj2].DamageType = DamageClass.Ranged;
                        Main.projectile[proj2].hostile = false;
                        Main.projectile[proj2].friendly = true;
                        Main.projectile[proj2].Redemption().friendlyHostile = false;
                        Main.projectile[proj2].tileCollide = true;
                        Main.projectile[proj2].netUpdate = true;
                        Main.projectile[proj2].extraUpdates = 3;
                        Main.projectile[proj2].velocity *= 0.25f;
                        break;
                    case 2:
                        EnergyPlayer.ConsumeEnergy(player, 2);
                        int proj4 = Projectile.NewProjectile(source, position, velocity, ProjectileType<ReboundShot>(), damage, knockback, player.whoAmI);
                        Main.projectile[proj4].DamageType = DamageClass.Ranged;
                        Main.projectile[proj4].hostile = false;
                        Main.projectile[proj4].friendly = true;
                        Main.projectile[proj4].Redemption().friendlyHostile = false;
                        Main.projectile[proj4].penetrate = -1;
                        Main.projectile[proj4].netUpdate = true;
                        break;

                }
            }
            return false;
        }
        public override float UseSpeedMultiplier(Player player)
        {
            if (AttackMode == 1)
                return 0.33f;
            if (AttackMode == 2)
                return 0.5f;
            return 1;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<CyberPlating>(), 6)
                .AddIngredient(ItemType<Capacitor>(), 2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 40f;
            if (Collision.CanHit(position, 16, 16, position + Offset, 16, 16))
                position += Offset;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-4, 0);
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            string shotType = "";
            switch (AttackMode)
            {
                case 0:
                    shotType = Language.GetTextValue("Mods.Redemption.Items.SlayerGun.Mode1");
                    break;
                case 1:
                    shotType = Language.GetTextValue("Mods.Redemption.Items.SlayerGun.Mode2");
                    break;
                case 2:
                    shotType = Language.GetTextValue("Mods.Redemption.Items.SlayerGun.Mode3");
                    break;
            }
            TooltipLine line = new(Mod, "ShotName", shotType)
            {
                OverrideColor = Color.LightCyan,
            };
            tooltips.Add(line);
        }
    }
}
