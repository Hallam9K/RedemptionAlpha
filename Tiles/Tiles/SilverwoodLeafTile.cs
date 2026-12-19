using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.Tiles.Tiles
{
    public class SilverwoodLeafTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            TileID.Sets.Leaves[Type] = true;
            TileID.Sets.IsSkippedForNPCSpawningGroundTypeCheck[Type] = true;
            Main.tileBlockLight[Type] = true;
            AddMapEntry(new Color(207, 193, 27));
            MineResist = 1f;
            DustType = DustID.GoldCoin;
            HitSound = SoundID.Grass;
        }
        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(3);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = .4f;
            g = .3f;
            b = .3f;
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            if (Main.gamePaused || !Main.instance.IsActive)
                return;
            Tile tile = Main.tile[i, j];
            if (!TileDrawing.IsVisible(tile))
                return;

            if (Main.netMode != NetmodeID.Server && (!Lighting.UpdateEveryFrame || new FastRandom(Main.TileFrameSeed).WithModifier(i, j).Next(4) == 0))
            {
                if (Main.rand.NextBool(RedeTileHelper.leafFreq))
                    Main.instance.TilesRenderer.EmitLivingTreeLeaf(i, j, Find<ModGore>("Redemption/SilverwoodLeafFX").Type);
            }
        }
    }
}

