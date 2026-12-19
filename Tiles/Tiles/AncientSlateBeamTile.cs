using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    [LegacyName("AncientSlateHSlabTile")]
    public class AncientSlateBeamTile : ModTile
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
            AddMapEntry(new Color(85, 81, 84));
            //TileID.Sets.DrawTileInSolidLayer[Type] = false;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class AncientSlateBeamTileSafe : AncientSlateBeamTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/AncientSlateBeamTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            MinPick = 350;
        }
    }
    public class AncientSlateBeamTile_Fool : AncientSlateBeamTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/AncientSlateBeamTile";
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