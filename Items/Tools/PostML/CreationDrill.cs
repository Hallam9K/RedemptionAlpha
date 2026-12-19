using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class CreationDrill : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsDrill[Type] = true;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);
        public override void SetDefaults()
        {
            Item.damage = 50;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.width = 54;
            Item.height = 26;
            Item.useTime = 2;
            Item.useAnimation = 15;
            Item.channel = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.pick = 225;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = .5f;
            Item.value = Item.sellPrice(0, 7, 0, 0);
            Item.tileBoost += 3;
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item23;
            Item.autoReuse = true;
            Item.shoot = ProjectileType<CreationDrill_Proj>();
            Item.shootSpeed = 42f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BlackholeFragment>(12)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .AddCondition(RedeConditions.NeverTrue)
                .AddDecraftCondition(RedeConditions.AlwaysTrue)
                .Register();
        }
    }
    public class CreationDrill_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjNature[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.aiStyle = ProjAIStyleID.Drill;
            Projectile.hide = true;
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Vector2 drawOrigin = new(glow.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Color.White * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
        }
    }
}
