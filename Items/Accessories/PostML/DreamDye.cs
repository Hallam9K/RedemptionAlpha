using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Placeable.Plants;
using Redemption.Rarities;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class DreamDye : ModItem
    {
        public override void SetStaticDefaults()
        {
            if (!Main.dedServ)
            {
                Asset<Effect> dyeShader = Request<Effect>("Redemption/Effects/DreamDye");
                GameShaders.Armor.BindShader(Item.type, new ArmorShaderData(dyeShader, "DyePass"))
                    .UseImage(Request<Texture2D>("Redemption/Textures/Noise/waterNoise"))
                    .UseColor(new Color(150, 200, 255));
            }
            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults()
        {
            int dye = Item.dye;

            Item.CloneDefaults(ItemID.BlueAcidDye);

            Item.rare = RarityType<TurquoiseRarity>();
            Item.dye = dye;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<DreamRose>()
                .AddTile(TileID.DyeVat)
                .Register();
        }
    }
}