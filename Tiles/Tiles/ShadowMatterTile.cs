using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.Tiles.Tiles
{
    public class ShadowMatterTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBouncy[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            DustType = DustType<ShadowMatterDust>();
            MinPick = 100;
            MineResist = 5f;
            HitSound = SoundID.Item177;
            AddMapEntry(new Color(0, 0, 0));
        }
        public override bool HasWalkDust()
        {
            return true;
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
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
                if (Main.rand.NextBool(100))
                {
                    Tile tile2 = Main.tile[i, j + 1];
                    if (!WorldGen.SolidTile(tile2) && tile2.LiquidAmount <= 0)
                    {
                        int d = Dust.NewDust(new Vector2(i * 16, j * 16 + 16), 16, 2, DustType<ShadowMatterDust>(), Scale: Main.rand.NextFloat(.5f, 1));
                        Main.dust[d].velocity *= 0f;
                    }
                }
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 3 : 6;
    }
}