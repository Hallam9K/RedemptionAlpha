using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class AncientSlateBrickTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 5000;
            MineResist = 18f;
            HitSound = CustomSounds.BrickHit;
            AddMapEntry(new Color(72, 70, 71));
        }
        public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
        {
            if (RedeTileHelper.CanUseRareTileFills(i, j, 20))
            {
                RedeTileHelper.SetRareTileFills(i, j);
                return false;
            }
            else return base.TileFrame(i, j, ref resetFrame, ref noBreak);
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class AncientSlateBrickTileSafe : AncientSlateBrickTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/AncientSlateBrickTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            MinPick = 350;
        }
    }
    public class AncientSlateBrickTile_Fool : AncientSlateBrickTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/AncientSlateBrickTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.tileSolid[Type] = false;
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
        }
    }
}