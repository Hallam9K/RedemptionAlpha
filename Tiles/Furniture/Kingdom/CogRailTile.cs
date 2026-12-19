using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Kingdom;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class CogRailTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileMerge[Type][TileType<CogOriginRailTile>()] = true;
            TileID.Sets.CanPlaceNextToNonSolidTile[Type] = true;
            TileID.Sets.CanBeSloped[Type] = true;
            RegisterItemDrop(ItemType<CogRail>());
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 7f;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(32, 27, 38));
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);
            WorldGen.KillTile(i, j, true, true);

            Tile tile = Main.tile[i, j];
            tile.TileType = (ushort)TileType<CogOriginRailTile>();
            tile.TileFrameX = 0;
            tile.TileFrameY = 0;
            WorldGen.SquareTileFrame(i, j);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j);
            return false;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class CogOriginRailTile : CogRailTile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
        }
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);
            WorldGen.KillTile(i, j, true);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX >= 54)
            {
                tile.TileType = (ushort)TileType<CogRailTile>();
                WorldGen.SquareTileFrame(i, j);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, i, j);
            }
            else
            {
                tile.TileFrameX += 18;
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
            }
            return false;
        }
        public override void HitWire(int i, int j)
        {
            if (Main.tile[i, j].TileFrameX < 36)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type == ProjectileType<CogRailSmall_Proj>() && (proj.ModProjectile as CogRailSmall_Proj).Parent == Framing.GetTileSafely(i, j) && proj.active)
                    {
                        proj.Kill();
                    }
                }
                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<CogRailSmall_Proj>() && (projectile.ModProjectile as CogRailSmall_Proj).Parent == Framing.GetTileSafely(i, j) && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 8), Vector2.Zero, ProjectileType<CogRailSmall_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[axe].ModProjectile as CogRailSmall_Proj).Parent = Framing.GetTileSafely(i, j);
                    }
                }
            }
            else
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type == ProjectileType<CogRailBig_Proj>() && (proj.ModProjectile as CogRailBig_Proj).Parent == Framing.GetTileSafely(i, j) && proj.active)
                    {
                        proj.Kill();
                    }
                }
                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<CogRailBig_Proj>() && (projectile.ModProjectile as CogRailBig_Proj).Parent == Framing.GetTileSafely(i, j) && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 8), Vector2.Zero, ProjectileType<CogRailBig_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[axe].ModProjectile as CogRailBig_Proj).Parent = Framing.GetTileSafely(i, j);
                    }
                }
            }
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
                return;

            if (RedeHelper.CountProjectiles(ProjectileType<CogRailSmall_Proj>()) + RedeHelper.CountProjectiles(ProjectileType<CogRailBig_Proj>()) > 400)
                return;

            Player player = Main.LocalPlayer;
            if (Main.tile[i, j].TileFrameX < 36)
            {
                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<CogRailSmall_Proj>() && (projectile.ModProjectile as CogRailSmall_Proj).Parent == Framing.GetTileSafely(i, j) && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 8), Vector2.Zero, ProjectileType<CogRailSmall_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[axe].ModProjectile as CogRailSmall_Proj).Parent = Framing.GetTileSafely(i, j);
                    }
                }
            }
            else
            {
                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<CogRailBig_Proj>() && (projectile.ModProjectile as CogRailBig_Proj).Parent == Framing.GetTileSafely(i, j) && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 8), Vector2.Zero, ProjectileType<CogRailBig_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[axe].ModProjectile as CogRailBig_Proj).Parent = Framing.GetTileSafely(i, j);
                    }
                }
            }
        }
    }
}