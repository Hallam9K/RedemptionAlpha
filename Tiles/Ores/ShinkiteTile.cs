using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Ores
{
    public class ShinkiteTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            Main.tileMerge[TileID.Ash][Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileOreFinderPriority[Type] = 780;
            TileID.Sets.Ore[Type] = true;
            DustType = DustID.RedTorch;
            MinPick = 300;
            MineResist = 5f;
            HitSound = CustomSounds.StoneHit;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(72, 45, 59), name);
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
        {
            WorldGen.TileMergeAttempt(-2, TileID.Ash, ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
        }
    }
    public class ShinkiteTile2 : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            TileID.Sets.Ash[Type] = true;
            TileID.Sets.CanBeDugByShovel[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            Main.tileMerge[TileID.Ash][Type] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustID.Ash;
            RegisterItemDrop(ItemID.AshBlock);
            MinPick = 10;
            MineResist = 1f;
            AddMapEntry(new Color(68, 68, 76));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
        {
            WorldGen.TileMergeAttempt(-2, TileID.Ash, ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
        }
    }
}