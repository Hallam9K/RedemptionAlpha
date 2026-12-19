using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class TransitionerTile3x3 : ModTile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new(1, 2);
            TileObjectData.newTile.AnchorWall = true;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
        }
        private readonly Point[] points = { new(1335 + SoullessArea.Offset.X, 269 + SoullessArea.Offset.Y), new(1335 + SoullessArea.Offset.X, 279 + SoullessArea.Offset.Y) };
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;

            Player player = Main.LocalPlayer;
            Point pos = new(left + 1, top + 2);
            int index = -1;
            for (int p = 0; p < points.Length; p++)
            {
                if (pos == points[p])
                {
                    index = p;
                    break;
                }
            }
            if (index == -1)
                return false;
            Vector2 playerPos = player.position;
            switch (index)
            {
                case 0:
                    playerPos = new Vector2(1335 + SoullessArea.Offset.X, 277.5f + SoullessArea.Offset.Y) * 16;
                    break;
                case 1:
                    playerPos = new Vector2(1335 + SoullessArea.Offset.X, 267.5f + SoullessArea.Offset.Y) * 16;
                    break;
            }
            if (Main.netMode != NetmodeID.MultiplayerClient)
                player.GetModPlayer<PlayerTransition>().ActivatePosTransition(playerPos);
            return true;
        }

        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
    }
    public class Transitioner3x3 : PlaceholderTile
    {
        public override string Texture => "Redemption/Placeholder";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<TransitionerTile3x3>();
        }
    }
}