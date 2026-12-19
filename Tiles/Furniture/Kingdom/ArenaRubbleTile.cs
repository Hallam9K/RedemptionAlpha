using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Tools.PostML;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    [LegacyName("ArenaRubble")]
    public class ArenaRubbleTile : ModTile
    {
        private bool _activated = false;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 9;
            TileObjectData.newTile.Height = 7;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 22 };
            TileObjectData.newTile.CoordinateWidth = 22;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.Origin = new Point16(5, 6);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(72, 70, 71));
            MinPick = 5000;
            MineResist = 10f;
            DustType = DustType<SlateDust>();
            AnimationFrameHeight = 118;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (_activated)
                frame = 1;
            else
                frame = 0;
        }
        public override bool KillSound(int i, int j, bool fail)
        {
            if (_activated)
                return true;
            return false;
        }
        public override bool CreateDust(int i, int j, ref int type)
        {
            if (_activated)
                return true;
            return false;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return false;
        }
        public override bool CanExplode(int i, int j) => false;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!NPC.AnyNPCs(NPCType<AncientAutomaton>()))
            {
                Main.tileBlockLight[Type] = false;
                Main.tileSolid[Type] = false;
                _activated = false;
            }
            else
            {
                Main.tileBlockLight[Type] = true;
                Main.tileSolid[Type] = true;
                _activated = true;
            }
        }
    }
    public class ArenaRubble : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/ArenaRubble";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<ArenaRubbleTile>();
        }
    }
}