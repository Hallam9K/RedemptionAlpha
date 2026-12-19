using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class BleedingSun : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.damage = 600;
            Item.height = 32;
            Item.width = 40;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.reuseDelay = 30;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 8;
            Item.channel = true;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.noUseGraphic = true;
            Item.value = Item.sellPrice(0, 30);
            Item.UseSound = CustomSounds.BloodWard;
            Item.shootSpeed = 2f;
            Item.shoot = ProjectileType<BleedingSun_Sun>();
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] == 0;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Divinity>())
                .AddIngredient(ItemType<Shinkite>(), 20)
                .AddTile(TileID.Bookcases)
                .Register();
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ProjectileType<BleedingSun_Proj>();
        }
    }
}