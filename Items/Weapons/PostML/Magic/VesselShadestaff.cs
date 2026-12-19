using Redemption.Buffs.Debuffs;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PostML;
using Redemption.Projectiles.Magic;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class VesselShadestaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            /* Tooltip.SetDefault("Hold left-click to summon Shadesouls that float around the player" +
                "\nRelease left-click to make them fly towards cursor point at high speeds"); */
            Item.staff[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 500;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.width = 60;
            Item.height = 60;
            Item.useTime = 9;
            Item.useAnimation = 9;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;
            Item.value = Item.buyPrice(0, 15, 0, 0);
            Item.UseSound = SoundID.Item20;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<VesselStaff_Proj>();
            Item.shootSpeed = 2f;
            Item.channel = true;
            Item.rare = RarityType<SoullessRarity>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 20;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<VesselFragment>(), 30)
                .AddIngredient(ItemType<Shadesoul>(), 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}