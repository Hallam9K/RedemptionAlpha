using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items;
using Redemption.Items.Tools.PostML;
using Redemption.NPCs.Bastion.Noza;
using Redemption.WorldGeneration;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class InnerSewerGateTile : ModTile
    {
        private bool _activated = false;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 8;
            TileObjectData.newTile.Height = 8;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.Origin = new Point16(4, 7);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            DustType = DustType<ShinkiteDust>();
            AddMapEntry(new Color(30, 5, 5));
            AnimationFrameHeight = 144;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (_activated)
                frame = 1;
            else
                frame = 0;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override void MouseOver(int i, int j)
        {
            if (!_activated)
                return;
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (SubworldSystem.IsActive<InnerSewerSubworld>() || RedeQuest.eymenVar >= 13)
                _activated = true;
            else
                _activated = false;
        }
        public override bool RightClick(int i, int j)
        {
            if (!_activated)
                return false;

            Player player = Main.LocalPlayer;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                player.GetModPlayer<PlayerTransition>().ActivateTransition("InnerSewerSubworld");

            if (SubworldSystem.IsActive<InnerSewerSubworld>())
                return true;

            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 8;

            player.RedemptionSubworld().returnSpawnPoint = new Point(left + 4, top + 6);
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return false;
        }
    }
    public class InnerSewerGate : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/InnerSewerGate";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<InnerSewerGateTile>();
        }
    }
}