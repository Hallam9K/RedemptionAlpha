using Redemption.Projectiles.Magic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Magic
{
    public class Dusksong : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 77;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 14;
            Item.width = 32;
            Item.height = 34;
            Item.useTime = 44;
            Item.useAnimation = 44;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = ItemRarityID.Lime;
            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<Dusksong_Proj>();
            Item.UseSound = SoundID.NPCDeath6;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 70f;

            if (Collision.CanHit(position, 16, 16, position + Offset, 16, 16))
                position += Offset;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Dusksong2>()
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.Ectoplasm, 5)
                .AddTile(TileID.Bookcases)
                .Register();
        }
    }
}