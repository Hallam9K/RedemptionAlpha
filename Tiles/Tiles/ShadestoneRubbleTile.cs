using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class ShadestoneRubbleTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            TileID.Sets.Suffocate[Type] = true;
            TileID.Sets.Falling[Type] = true;
            TileID.Sets.FallingBlockProjectile[Type] = new TileID.Sets.FallingBlockProjectileInfo(ProjectileType<ShadestoneRubbleBall>(), 10);
            DustType = DustType<ShadestoneDust>();
            MinPick = 225;
            MineResist = 4f;
            AddMapEntry(new Color(65, 68, 83));
        }
        public bool breakCheck;
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail && !WorldGen.gen)
            {
                if (breakCheck)
                    return;
                breakCheck = true;
                for (int k = i - 2; k <= i + 2; k++)
                {
                    for (int l = j - 2; l <= j + 2; l++)
                    {
                        if ((k != i || l != j) && Main.tile[k, l].HasTile && Main.tile[k, l].TileType == Type && !Main.rand.NextBool(2))
                        {
                            WorldGen.KillTile(k, l, noItem: true);
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, k, l);
                        }
                    }
                }
                breakCheck = false;
            }
        }
        public override void ReplaceTile(int i, int j, int targetType, int targetStyle)
        {
            if (breakCheck)
                return;
            breakCheck = true;
            for (int k = i - 2; k <= i + 2; k++)
            {
                for (int l = j - 2; l <= j + 2; l++)
                {
                    if ((k != i || l != j) && Main.tile[k, l].HasTile && Main.tile[k, l].TileType == Type && !Main.rand.NextBool(2))
                    {
                        WorldGen.KillTile(k, l, noItem: true);
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, k, l);
                    }
                }
            }
            breakCheck = false;
        }
        public override bool CanDrop(int i, int j) => false;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class ShadestoneRubbleBall : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Type] = true;
            ProjectileID.Sets.ForcePlateDetection[Type] = true;
            ProjectileID.Sets.FallingBlockTileItem[Type] = new(TileType<ShadestoneRubbleTile>());
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.AshBallFalling);
        }
    }
}