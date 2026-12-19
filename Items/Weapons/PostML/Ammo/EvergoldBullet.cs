using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ammo
{
    public class EvergoldBullet : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 10;
            Item.height = 18;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.knockBack = 2f;
            Item.value = 10;
            Item.rare = RarityType<KingdomRarity>();
            Item.shoot = ProjectileType<EvergoldBullet_Proj>();
            Item.shootSpeed = 1;
            Item.ammo = AmmoID.Bullet;
        }
        public override void AddRecipes()
        {
            CreateRecipe(66)
            .AddIngredient(ItemID.MusketBall, 66)
            .AddIngredient<EvergoldBar>()
            .AddTile(TileID.MythrilAnvil)
            .Register();
        }
    }
}
