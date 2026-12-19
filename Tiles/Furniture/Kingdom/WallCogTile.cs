using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Kingdom;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class WallCogTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(2, 1);
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Evergold Cogs");
            AddMapEntry(new Color(232, 177, 18), name);
            DustType = DustType<SlateDust>();
            HitSound = SoundID.Tink;
            MinPick = 350;
            MineResist = 20f;
            AnimationFrameHeight = 54;
        }
        public override bool IsTileDangerous(int i, int j, Player player) => true;
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 4)
            {
                frameCounter = 0;
                frame++;
                if (frame > 2)
                    frame = 0;
            }
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
                return;

            Player player = Main.LocalPlayer;
            var dist = (int)Vector2.Distance(player.Center / 16, new Vector2(i, j));
            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<WallCogHazard>() && (projectile.ModProjectile as WallCogHazard).Parent == Framing.GetTileSafely(i, j) && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int cog = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 40, j * 16 + 24), Vector2.Zero, ProjectileType<WallCogHazard>(), NPCHelper.HostileProjDamage(200), 8, Main.myPlayer);
                        (Main.projectile[cog].ModProjectile as WallCogHazard).Parent = Framing.GetTileSafely(i, j);
                    }
                }
            }
            if (dist < 7)
            {
                if (Main.tile[i, j].TileFrameX == 36 && Main.tile[i, j].TileFrameY == 18)
                {
                    WorldGen.KillTile(i, j, noItem: true);
                    WorldGen.PlaceObject(i, j, TileType<WallCogTile2>());
                    NetMessage.SendObjectPlacement(-1, i, j, TileType<WallCogTile2>(), 0, 0, -1, -1);
                }
            }
        }
        public override void HitWire(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (Main.tile[i, j].TileFrameX == 36 && Main.tile[i, j].TileFrameY == 18)
            {
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceObject(i, j, TileType<WallCogTile2>());
                NetMessage.SendObjectPlacement(-1, i, j, TileType<WallCogTile2>(), 0, 0, -1, -1);
            }
            NetMessage.SendTileSquare(-1, left, top + 1, 2);

        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class WallCogTile2 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Origin = new Point16(2, 1);
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            RegisterItemDrop(ItemType<EvergoldCogTrap>());
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Evergold Cogs");
            AddMapEntry(new Color(232, 177, 18), name);
            DustType = DustType<SlateDust>();
            HitSound = SoundID.Tink;
            MinPick = 350;
            MineResist = 20f;
            AnimationFrameHeight = 54;
        }
        public override bool IsTileDangerous(int i, int j, Player player) => true;
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 4)
            {
                frameCounter = 0;
                frame++;
                if (frame > 2)
                    frame = 0;
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
}
