using Microsoft.Xna.Framework.Graphics;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class HikaritePickaxe : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemHoly[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 100;
            Item.DamageType = GetInstance<HikaritePickaxeClass>();
            Item.width = 54;
            Item.height = 62;
            Item.useTime = 4;
            Item.useAnimation = 11;
            Item.pick = 330;
            Item.axe = 35;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4;
            Item.value = Item.buyPrice(0, 20, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HikariteAlloy>(18)
                .AddCondition(RedeConditions.ForgedByTemplar)
                .Register();
        }
    }
}