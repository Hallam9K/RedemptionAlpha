using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Plants;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class ShadestoneBrickMossyTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            DustType = DustType<ShadestoneDust>();
            MinPick = 5000;
            MineResist = 11f;
            HitSound = CustomSounds.BrickHit;
            AddMapEntry(new Color(22, 26, 35));
            RegisterItemDrop(ItemType<ShadestoneMoss>());
        }
        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ItemType<ShadestoneBrick>());
        }

        public override bool CanDrop(int i, int j) => false;
        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(3);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail && !noItem)
            {
                fail = true;
                Framing.GetTileSafely(i, j).TileType = (ushort)TileType<ShadestoneBrickTile>();
            }
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (WorldGen.genRand.NextBool(8))
                WorldGen.SpreadGrass(i + Main.rand.Next(-1, 1), j + Main.rand.Next(-1, 1), TileType<ShadestoneBrickTile>(), Type, false, tile.BlockColorAndCoating());
        }
    }
    public class ShadestoneBrickMossyTileSafe : ShadestoneBrickMossyTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/ShadestoneBrickMossyTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.DisableSmartCursor[Type] = false;
            MinPick = 350;
        }
    }
}