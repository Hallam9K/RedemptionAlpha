using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Tools.PostML;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Redemption.Items.Placeable.Furniture.Kingdom;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class KeepThroneTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileID.Sets.CanBeSatOnForPlayers[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 18 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Origin = new Point16(1, 4);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            MinPick = 350;
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(72, 70, 71));
            HitSound = SoundID.Tink;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
            => RedeBossDowned.downedFool && settings.player.IsWithinSnappngRangeToTile(i, j, PlayerSittingHelper.ChairSittingMaxDistance);

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;

            if (RedeBossDowned.downedFool && player.IsWithinSnappngRangeToTile(i, j, PlayerSittingHelper.ChairSittingMaxDistance))
            {
                player.GamepadEnableGrappleCooldown();
                player.sitting.SitDown(player, i, j);
                return true;
            }
            return false;
        }

        public override void MouseOver(int i, int j)
        {
            if (!RedeBossDowned.downedFool)
                return;
            Player player = Main.LocalPlayer;
            player.cursorItemIconID = ItemType<KeepThrone>();
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
        }
        public override void ModifySittingTargetInfo(int i, int j, ref TileRestingInfo info)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            int left = i - tile.TileFrameX / 16 % 4;
            int top = j - tile.TileFrameY / 16 % 5;

            info.TargetDirection = -1;
            info.AnchorTilePosition.X = left + 2;
            info.AnchorTilePosition.Y = top + 4;
            info.VisualOffset.X += 6;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
    public class KeepThroneTile2 : KeepThroneTile
    {
        public override void MouseOver(int i, int j)
        {
            if (!RedeBossDowned.downedFool)
                return;
            Player player = Main.LocalPlayer;
            player.cursorItemIconID = ItemType<KeepThrone2>();
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
        }
    }
}