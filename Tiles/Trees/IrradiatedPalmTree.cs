using Microsoft.Xna.Framework.Graphics;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Tiles;
using ReLogic.Content;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Trees
{
    public class IrradiatedPalmTree : ModPalmTree
    {
        public override TreePaintingSettings TreeShaderSettings => new TreePaintingSettings
        {
            UseSpecialGroups = true,
            SpecialGroupMinimalHueValue = 11f / 72f,
            SpecialGroupMaximumHueValue = 0.25f,
            SpecialGroupMinimumSaturationValue = 0.88f,
            SpecialGroupMaximumSaturationValue = 1f
        };
        public override void SetStaticDefaults()
        {
            GrowsOnTileId = new int[1] { TileType<IrradiatedSandTile>() };
        }
        // This is the primary texture for the trunk. Branches and foliage use different settings.
        public override Asset<Texture2D> GetTexture()
        {
            return Request<Texture2D>("Redemption/Tiles/Trees/IrradiatedPalmTree");
        }
        public override bool Shake(int x, int y, ref bool createLeaves) => false;
        public override int SaplingGrowthType(ref int style)
        {
            style = 0;
            return TileType<IrradiatedPalmSapling>();
        }
        public override Asset<Texture2D> GetOasisTopTextures()
        {
            return Request<Texture2D>("Redemption/Tiles/Trees/IrradiatedPalmTree_OasisTop");
        }
        public override Asset<Texture2D> GetTopTextures()
        {
            return Request<Texture2D>("Redemption/Tiles/Trees/IrradiatedPalmTree_Top");
        }
        public override int DropWood()
        {
            return ItemType<PetrifiedWood>();
        }
        public override int CreateDust()
        {
            return DustID.Ash;
        }
        public override int TreeLeaf() => Find<ModGore>("Redemption/DeadTreeFX").Type;
    }
}
