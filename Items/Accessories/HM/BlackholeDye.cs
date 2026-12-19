using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Materials.HM;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    public class BlackholeDye : ModItem
    {
        public override void SetStaticDefaults()
        {
            if (!Main.dedServ)
            {
                Asset<Effect> dyeShader = Request<Effect>("Redemption/Effects/BlackholeDye");
                GameShaders.Armor.BindShader(Item.type, new ArmorShaderData(dyeShader, "DyePass"))
                    .UseColor(new Color(255, 147, 91))
                    .UseSecondaryColor(new Color(45, 30, 56));
            }
            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults()
        {
            int dye = Item.dye;

            Item.CloneDefaults(ItemID.SolarDye);

            Item.dye = dye;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient<BlackholeFragment>(10)
                .AddTile(TileID.DyeVat)
                .Register();
        }
    }
}