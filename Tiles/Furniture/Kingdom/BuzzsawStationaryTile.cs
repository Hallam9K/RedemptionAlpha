using Redemption.Dusts.Tiles;
using Redemption.Globals;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    #region Small Buzzsaw (Stationary)
    public class BuzzsawSmallStationaryTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileFrameImportant[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Ancient Buzzsaw");
            AddMapEntry(new Color(105, 97, 102), name);
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == -1)
                tile.TileFrameX += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        static readonly int[] frameXCycle = { 0, 1 };
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX >= 18 * 2)
                tile.TileFrameX -= 18 * 2;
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

            if (RedeHelper.CountProjectiles(ProjectileType<BuzzsawSmall_Proj>()) + RedeHelper.CountProjectiles(ProjectileType<BuzzsawBig_Proj>()) > 400)
                return;

            Player player = Main.LocalPlayer;
            if (!Main.projectile.Any(projectile => projectile.active && projectile.ModProjectile is BuzzsawSmall_Proj modProjectile && modProjectile.Parent == new Point16(i, j)))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 8), Vector2.Zero, ProjectileType<BuzzsawSmall_Proj>(), NPCHelper.HostileProjDamage(180), 8, Main.myPlayer);
                    (Main.projectile[axe].ModProjectile as BuzzsawSmall_Proj).Parent = new(i, j);
                }
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
    #endregion Small Buzzsaw (Stationary)

    #region Big Buzzsaw (Stationary)
    public class BuzzsawBigStationaryTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileFrameImportant[Type] = true;
            DustType = DustType<SlateDust>();
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Ancient Buzzsaw");
            AddMapEntry(new Color(105, 97, 102), name);
        }
        public override void PlaceInWorld(int i, int j, Item item)
        {
            Tile tile = Main.tile[i, j];
            if (Main.LocalPlayer.direction == -1)
                tile.TileFrameX += 18;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, Player.tileTargetX, Player.tileTargetY, 1, TileChangeType.None);
        }
        static readonly int[] frameXCycle = { 0, 1 };
        public override bool Slope(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.Item37, new Vector2(i, j) * 16);

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX >= 18 * 2)
                tile.TileFrameX -= 18 * 2;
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

            if (RedeHelper.CountProjectiles(ProjectileType<BuzzsawSmall_Proj>()) + RedeHelper.CountProjectiles(ProjectileType<BuzzsawBig_Proj>()) > 400)
                return;

            if (!Main.projectile.Any(projectile => projectile.active && projectile.ModProjectile is BuzzsawBig_Proj modProjectile && modProjectile.Parent == new Point16(i, j)))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int axe = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 8, j * 16 + 8), Vector2.Zero, ProjectileType<BuzzsawBig_Proj>(), NPCHelper.HostileProjDamage(200), 8, Main.myPlayer);
                    (Main.projectile[axe].ModProjectile as BuzzsawBig_Proj).Parent = new(i, j);
                }
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
    #endregion Big Buzzsaw (Stationary)
}