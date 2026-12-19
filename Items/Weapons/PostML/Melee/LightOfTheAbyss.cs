using Redemption.Buffs.NPCBuffs;
using Redemption.Globals.Items;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Particles;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class LightOfTheAbyss : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<Lament>();
            ItemID.Sets.Spears[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.width = 68;
            Item.height = 66;
            Item.value = Item.sellPrice(0, 35, 0, 0);
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.UseSound = null;
            Item.knockBack = 6;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.channel = true;
            Item.shoot = ProjectileType<LightOfTheAbyss_Proj>();
            Item.shootSpeed = 4;
            Item.rare = RarityType<SoullessRarity>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<CandleIgnition>());
        }
        public int debuffStack;
        public float timer;
        public override void HoldItem(Player player)
        {
            if (player.ownedProjectileCounts[ProjectileType<LightOfTheAbyssCandle>()] < 1)
                Projectile.NewProjectile(Item.GetSource_FromAI(), player.Center, Vector2.Zero, ProjectileType<LightOfTheAbyssCandle>(), 0, 0, player.whoAmI);
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float adjustedItemScale2 = player.GetAdjustedItemScale(Item);
            Projectile.NewProjectile(source, player.MountedCenter, velocity, type, damage, knockback, player.whoAmI, 0, 0, adjustedItemScale2);
            return false;
        }
    }
}
