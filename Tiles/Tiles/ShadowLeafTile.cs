using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.Tiles.Tiles
{
    public class ShadowLeafTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileBlendAll[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            TileID.Sets.Leaves[Type] = true;
            TileID.Sets.IsSkippedForNPCSpawningGroundTypeCheck[Type] = true;
            AddMapEntry(new Color(33, 33, 33));
            MineResist = 1f;
            DustType = DustType<VoidFlame>();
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
            r = 0.2f;
            g = 0.1f;
            b = 0.35f;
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
                    Main.instance.TilesRenderer.EmitLivingTreeLeaf(i, j, Find<ModGore>("Redemption/ShadowLeafFX").Type);
            }
        }
        public override void RandomUpdate(int i, int j)
        {
            if (Main.netMode != NetmodeID.Server && Framing.GetTileSafely(i, j).HasTile && Framing.GetTileSafely(i, j + 1).LiquidAmount == 0)
                Gore.NewGore(new EntitySource_TileUpdate(i, j), new Vector2((i + .5f) * 16, (j + 1) * 16), Vector2.Zero, Find<ModGore>("Redemption/ShadowLeafFX").Type);
        }
    }
}

