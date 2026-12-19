using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class OnyxwoodHamaxe : ModItem
    {
        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 78;
            Item.DamageType = DamageClass.Melee;
            Item.width = 48;
            Item.height = 48;
            Item.useTime = 7;
            Item.hammer = 100;
            Item.axe = 30;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.value = 1000;
            Item.rare = RarityType<SoullessRarity>();
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<Onyxwood>(), 8)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}