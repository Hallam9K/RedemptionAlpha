using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Usable;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class GiantKeepGateClosed : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 16;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, 1, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Keep Gate");
            AddMapEntry(new Color(105, 97, 102), name);
            MinPick = 5000;
            MineResist = 20f;
            DustType = DustType<SlateDust>();
            AdjTiles = new int[] { TileID.ClosedDoor };
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => Main.LocalPlayer.HasItem(ItemType<KeepGateKeys>());
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<KeepGateKeys>();
        }
        public override bool RightClick(int i, int j)
        {
            if (Main.LocalPlayer.HasItemInInventoryOrOpenVoidBag(ItemType<KeepGateKeys>()))
            {
                Main.LocalPlayer.ConsumeItem(ItemType<KeepGateKeys>());
                SoundEngine.PlaySound(SoundID.Unlock);
                int left = i - Main.tile[i, j].TileFrameX / 16 % 1;
                int top = j - Main.tile[i, j].TileFrameY / 16 % 16;
                for (int x = 0; x < 9; x++)
                    for (int y = 0; y < 16; y++)
                        WorldGen.KillTile(left + x, top + y, noItem: true);
                WorldGen.PlaceObject(left, top, TileType<GiantKeepGateOpen>(), true);
                NetMessage.SendObjectPlacement(-1, left, top, TileType<GiantKeepGateOpen>(), 0, 0, -1, -1);
                NetMessage.SendTileSquare(-1, left, top + 1, 2);
            }
            return true;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            Player player = Main.LocalPlayer;
            float dist = Vector2.Distance(player.Center / 16f, new Vector2(i + 0.5f, j + 0.5f));
            if (dist <= 1)
            {
                player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.KeepGate", player.name)), 999999, 1);
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanExplode(int i, int j) => false;
    }
    public class GiantKeepGateOpen : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            //TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            TileObjectData.newTile.Width = 9;
            TileObjectData.newTile.Height = 16;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide, 1, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Keep Gate");
            AddMapEntry(new Color(105, 97, 102), name);
            MinPick = 5000;
            MineResist = 20f;
            DustType = DustType<SlateDust>();
            AdjTiles = new int[] { TileID.OpenDoor };
        }
        //public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => Main.LocalPlayer.HasItem(ItemType<KeepGateKeys>());
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        /*public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<KeepGateKeys>();
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (Main.LocalPlayer.HasItem(ItemType<KeepGateKeys>()))
            {
                SoundEngine.PlaySound(SoundID.Unlock);
                int left = i - Main.tile[i, j].TileFrameX / 16 % 9;
                int top = j - Main.tile[i, j].TileFrameY / 16 % 16;
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceObject(left, top, TileType<GiantKeepGateClosed>(), true);
                NetMessage.SendObjectPlacement(-1, left, top, TileType<GiantKeepGateClosed>(), 0, 0, -1, -1);
                NetMessage.SendTileSquare(-1, left, top + 1, 2);
            }
            return true;
        }*/
        public override bool CanExplode(int i, int j) => false;
    }
    public class GiantKeepGate : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/GiantKeepGate";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<GiantKeepGateClosed>();
        }
    }
}