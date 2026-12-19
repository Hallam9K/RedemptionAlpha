using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class KeepStardashTabletTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(58, 57, 59));
            MinPick = 5000;
            MineResist = 10f;
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 16 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 4;

            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 2) * 16, (top + 2) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                    (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.KeepStardashTabletTile.Inspect");
                }
            }
            return true;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class KeepStardashTablet : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/KeepStardashTabletTile";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<KeepStardashTabletTile>();
        }
    }
}