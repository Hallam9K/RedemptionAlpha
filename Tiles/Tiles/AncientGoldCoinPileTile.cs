using Redemption.Items.Usable;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class AncientGoldCoinPileTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileShine[Type] = 1100;

            TileID.Sets.Falling[Type] = true;
            TileID.Sets.FallingBlockProjectile[Type] = new TileID.Sets.FallingBlockProjectileInfo(ProjectileType<AncientGoldCoinPileBall>(), 0);
            TileID.Sets.CanPlaceNextToNonSolidTile[Type] = true;
            DustType = DustID.GoldCoin;
            HitSound = SoundID.Coins;
            AddMapEntry(new Color(208, 200, 48));
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
    public class AncientGoldCoinPileBall : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Type] = true;
            ProjectileID.Sets.ForcePlateDetection[Type] = true;
            ProjectileID.Sets.FallingBlockTileItem[Type] = new(TileType<AncientGoldCoinPileTile>(), ItemType<AncientGoldCoin>());
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.GoldCoinsFalling);
        }
    }
}