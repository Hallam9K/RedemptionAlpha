using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Walls
{
    public class FlowingLavafallWallTile : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;
            DustType = DustID.Lava;
            AddMapEntry(new Color(253, 91, 3));
        }
        public override bool KillSound(int i, int j, bool fail) => false;
        public override void KillWall(int i, int j, ref bool fail)
        {
            fail = true;
        }
        public override void AnimateWall(ref byte frame, ref byte frameCounter)
        {
            if (++frameCounter >= 4)
            {
                frameCounter = 0;
                frame++;
                if (frame > 7)
                    frame = 0;
            }
        }
        public override bool CanExplode(int i, int j) => false;
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1f;
            g = .4f;
            b = 0f;
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}