using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Lab;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class SuperZap : ModItem
    {
        public override void SetStaticDefaults()
        {
        }

        public override void SetDefaults()
        {
            Item.damage = 456;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 18;
            Item.width = 64;
            Item.height = 32;
            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 20, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.UseSound = SoundID.Item158;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<SuperZapLaser_Proj>();
            Item.shootSpeed = 12f;
        }
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-6, 0);
        }
        int cycleTimer;
        public override void UpdateInventory(Player player)
        {
            cycleTimer++;
            if (cycleTimer % 10 == 0)
            {
                for (int i = ElementID.Arcane; i < ElementID.Explosive; i++)
                    Item.GetGlobalItem<ElementalItem>().OverrideElement[i + 1] = 0;

                int element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive) + 1;
                Item.GetGlobalItem<ElementalItem>().OverrideElement[element] = 1;
            }
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (Main.rand.NextBool(4))
                velocity *= Main.rand.NextFloat(0.5f, 1.5f);
            if (Main.rand.NextBool(4))
                velocity *= Main.rand.NextFloat(0.25f, 2f);
            if (Main.rand.NextBool(8))
                velocity = velocity.RotatedByRandom(0.4f);

            if (Main.rand.NextBool(20))
                knockback *= 10;
            if (Main.rand.NextBool(50))
                damage *= 10;
            if (Main.rand.NextBool(50))
                damage = 1;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int element = 0;
            if (Main.rand.NextBool(2))
                element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, element);
            if (Main.rand.NextBool(5))
            {
                ItemLoader.ModifyShootStats(Item, player, ref position, ref velocity, ref type, ref damage, ref knockback);
                element = 0;
                if (Main.rand.NextBool(2))
                    element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.1f), type, damage, knockback, player.whoAmI, 0, element);
            }
            if (Main.rand.NextBool(5))
            {
                ItemLoader.ModifyShootStats(Item, player, ref position, ref velocity, ref type, ref damage, ref knockback);
                element = 0;
                if (Main.rand.NextBool(2))
                    element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.1f), type, damage, knockback, player.whoAmI, 0, element);
            }
            if (Main.rand.NextBool(5))
            {
                ItemLoader.ModifyShootStats(Item, player, ref position, ref velocity, ref type, ref damage, ref knockback);
                element = 0;
                if (Main.rand.NextBool(2))
                    element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.1f), type, damage, knockback, player.whoAmI, 0, element);
            }
            return false;
        }
    }
}