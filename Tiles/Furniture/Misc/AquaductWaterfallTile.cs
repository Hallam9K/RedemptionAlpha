using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Misc
{
    public class AquaductWaterfallTile : ModTile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileFrameImportant[Type] = true;
            MinPick = 5000;
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
                return;

            Player player = Main.LocalPlayer;
            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<AquaductWaterfall>() && (projectile.ModProjectile as AquaductWaterfall).Parent == Main.tile[i, j] && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 9), Vector2.Zero, ProjectileType<AquaductWaterfall>(), 0, 0, Main.myPlayer);
                    (Main.projectile[axe].ModProjectile as AquaductWaterfall).Parent = Main.tile[i, j];
                }
            }
        }
        public override void HitWire(int i, int j)
        {
            if (Main.tile[i, j].TileFrameX >= 18)
                Main.tile[i, j].TileFrameX -= 18;
            else
                Main.tile[i, j].TileFrameX += 18;
        }
    }
    public class AquaductWaterfallItem : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/AquaductWaterfallItem";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<AquaductWaterfallTile>();
        }
    }
}
