using Redemption.BaseExtension;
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

namespace Redemption.Tiles.Furniture.Shade
{
    public class ShadesteelPortcullisClose : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleLineSkip = 3;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(0, 1);
            TileObjectData.addAlternate(0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(0, 2);
            TileObjectData.addAlternate(0);
            TileObjectData.addTile(Type);
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Shadesteel Portcullis");
            AddMapEntry(new Color(83, 87, 123), name);
            MinPick = 5000;
            MineResist = 12f;
            DustType = DustType<ShadesteelDust>();
            AdjTiles = new int[] { TileID.ClosedDoor };
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<PrisonGateKey>();
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (player.HasItemInInventoryOrOpenVoidBag(ItemType<PrisonKeyring>()) && player.RedemptionSubworld().prisonKeyCount > 0)
            {
                player.RedemptionSubworld().prisonKeyCount--;

                SoundEngine.PlaySound(SoundID.Unlock);
                SoundEngine.PlaySound(SoundID.DoorOpen);
                int left = i - Main.tile[i, j].TileFrameX / 18 % 1;
                int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceObject(i, j, TileType<ShadesteelPortcullisOpen>());
                NetMessage.SendObjectPlacement(-1, i, j, TileType<ShadesteelPortcullisOpen>(), 0, 0, -1, -1);
                NetMessage.SendTileSquare(-1, left, top + 1, 2);
            }
            return true;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanExplode(int i, int j) => false;
    }
    public class ShadesteelPortcullisClose_Unlocked : ShadesteelPortcullisClose
    {
        public override string Texture => "Redemption/Tiles/Furniture/Shade/ShadesteelPortcullisClose";
        public override void SetStaticDefaults() => base.SetStaticDefaults();
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.cursorItemIconEnabled = false;
        }
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.DoorOpen);
            int left = i - Main.tile[i, j].TileFrameX / 18 % 1;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            WorldGen.KillTile(i, j, noItem: true);
            WorldGen.PlaceObject(i, j, TileType<ShadesteelPortcullisOpen>());
            NetMessage.SendObjectPlacement(-1, i, j, TileType<ShadesteelPortcullisOpen>(), 0, 0, -1, -1);
            NetMessage.SendTileSquare(-1, left, top + 1, 2);
            return true;
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanExplode(int i, int j) => false;
    }
    public class ShadesteelPortcullisOpen : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleLineSkip = 3;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(0, 1);
            TileObjectData.addAlternate(0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(0, 2);
            TileObjectData.addAlternate(0);
            TileObjectData.addTile(Type);
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
            TileID.Sets.HousingWalls[Type] = true;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Shadesteel Portcullis");
            AddMapEntry(new Color(83, 87, 123), name);
            MinPick = 5000;
            MineResist = 12f;
            DustType = DustType<ShadesteelDust>();
            AdjTiles = new int[] { TileID.OpenDoor };
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.DoorClosed);
            int left = i - Main.tile[i, j].TileFrameX / 18 % 1;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            WorldGen.KillTile(i, j, noItem: true);
            WorldGen.PlaceObject(i, j, TileType<ShadesteelPortcullisClose_Unlocked>());
            NetMessage.SendObjectPlacement(-1, i, j, TileType<ShadesteelPortcullisClose_Unlocked>(), 0, 0, -1, -1);
            NetMessage.SendTileSquare(-1, left, top + 1, 2);
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class ShadePortcullis : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/ShadePortcullis";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<ShadesteelPortcullisClose>();
        }
    }
    public class ShadesteelPortcullis2Close : ShadesteelPortcullisClose
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Reinforced Shadesteel Portcullis");
            AddMapEntry(new Color(83, 87, 123), name);
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<PrisonGateKey2>();
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (player.HasItemInInventoryOrOpenVoidBag(ItemType<PrisonKeyring>()) && player.RedemptionSubworld().prisonKeyCount2 > 0)
            {
                if (!SoullessArea.figurineReadyToCollect[2] && i == 935 + SoullessArea.Offset.X && j >= 1436 + SoullessArea.Offset.Y && j <= 1438 + SoullessArea.Offset.Y)
                {
                    SoullessArea.soullessBools[8] = true;
                    SoullessArea.figurineReadyToCollect[2] = true;
                    SoullessArea.SyncData();
                }

                player.RedemptionSubworld().prisonKeyCount2--;

                SoundEngine.PlaySound(SoundID.Unlock);
                SoundEngine.PlaySound(SoundID.DoorOpen);
                int left = i - Main.tile[i, j].TileFrameX / 18 % 1;
                int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceObject(i, j, TileType<ShadesteelPortcullis2Open>());
                NetMessage.SendObjectPlacement(-1, i, j, TileType<ShadesteelPortcullis2Open>(), 0, 0, -1, -1);
                NetMessage.SendTileSquare(-1, left, top + 1, 2);
            }
            return true;
        }
    }
    public class ShadesteelPortcullis2Close_Unlocked : ShadesteelPortcullis2Close
    {
        public override string Texture => "Redemption/Tiles/Furniture/Shade/ShadesteelPortcullis2Close";
        public override void SetStaticDefaults() => base.SetStaticDefaults();
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.cursorItemIconEnabled = false;
        }
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.DoorOpen);
            int left = i - Main.tile[i, j].TileFrameX / 18 % 1;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            WorldGen.KillTile(i, j, noItem: true);
            WorldGen.PlaceObject(i, j, TileType<ShadesteelPortcullis2Open>());
            NetMessage.SendObjectPlacement(-1, i, j, TileType<ShadesteelPortcullis2Open>(), 0, 0, -1, -1);
            NetMessage.SendTileSquare(-1, left, top + 1, 2);
            return true;
        }
    }
    public class ShadesteelPortcullis2Open : ShadesteelPortcullisOpen
    {
        public override string Texture => "Redemption/Tiles/Furniture/Shade/ShadesteelPortcullisOpen";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Shadesteel Portcullis");
            AddMapEntry(new Color(83, 87, 123), name);
        }
        public override bool RightClick(int i, int j)
        {
            SoundEngine.PlaySound(SoundID.DoorClosed);
            int left = i - Main.tile[i, j].TileFrameX / 18 % 1;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            WorldGen.KillTile(i, j, noItem: true);
            WorldGen.PlaceObject(i, j, TileType<ShadesteelPortcullis2Close_Unlocked>());
            NetMessage.SendObjectPlacement(-1, i, j, TileType<ShadesteelPortcullis2Close_Unlocked>(), 0, 0, -1, -1);
            NetMessage.SendTileSquare(-1, left, top + 1, 2);
            return true;
        }
    }
    public class ShadePortcullis2 : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/ShadePortcullis2";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<ShadesteelPortcullis2Close>();
        }
    }
}
