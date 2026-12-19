using Redemption.Dusts.Tiles;
using Redemption.Globals;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class AncientAxeTrapTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.DrawsWalls[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileFrameImportant[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(81, 71, 79));
        }
        public override bool IsTileDangerous(int i, int j, Player player) => true;

        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX >= 54)
                tile.TileFrameX -= 54;
            else
                tile.TileFrameX += 18;
            WorldGen.KillTile(i, j, true);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
            return false;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
                return;

            Player player = Main.LocalPlayer;
            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<AncientAxeTrap>() && (projectile.ModProjectile as AncientAxeTrap).Parent == Main.tile[i, j] && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 8), Vector2.Zero, ProjectileType<AncientAxeTrap>(), NPCHelper.HostileProjDamage(200), 8, Main.myPlayer, 100, 0.04f);
                    (Main.projectile[axe].ModProjectile as AncientAxeTrap).Parent = Main.tile[i, j];
                }
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
}