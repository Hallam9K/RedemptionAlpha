using Redemption.Buffs.Tooltips;
using Redemption.Globals.Items;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.Projectiles.Magic;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Magic
{
    public class CantripStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 11;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 5;
            Item.width = 36;
            Item.height = 36;
            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3;
            Item.value = 2500;
            Item.channel = true;
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<CantripEmber>();
            Item.shootSpeed = 16f;
            if (Item.type == ItemType<CantripStaff>())
                Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<AttunementBuff_Cantrip>());
        }
        private int CastCount;
        public override void HoldItem(Player player)
        {
            if (!player.channel)
                CastCount = 0;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 25f;

            if (Collision.CanHit(position, 16, 16, position + Offset, 16, 16))
            {
                position += Offset;
            }

            CastCount++;
            if (CastCount >= 4)
            {
                type = ProjectileType<CantripEmberS>();
                damage *= 2;
                knockback += 5;
                CastCount = 0;
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.Items.CantripStaff.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line);
            }
            else
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line);
            }
        }
    }
    public class CantripStaff_Blank : CantripStaff
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 13;
            Item.shoot = ProjectileType<CantripStaff_Blank_Proj>();
        }
        private int CastCount;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, CastCount);
            return false;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 25f;
            if (Collision.CanHit(position, 16, 16, position + Offset, 16, 16))
            {
                position += Offset;
            }
            if (++CastCount >= 3)
                CastCount = 0;
        }
    }
    public class CantripStaff_Life : CantripStaff_Blank
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.shootSpeed = 4;
            Item.shoot = ProjectileType<CantripStaff_Life_Proj>();
        }
    }
    public class CantripStaff_Cold : CantripStaff_Blank
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.shootSpeed = 16f;
            Item.shoot = ProjectileType<CantripStaff_Cold_Proj>();
        }
    }
}
