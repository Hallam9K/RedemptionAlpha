using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class SilverwoodHamaxe : ModItem
    {
        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 230;
            Item.DamageType = DamageClass.Melee;
            Item.width = 48;
            Item.height = 48;
            Item.useTime = 6;
            Item.hammer = 100;
            Item.axe = 30;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.value = 1000;
            Item.rare = RarityType<KingdomRarity>();
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Silverwood>(), 8)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}