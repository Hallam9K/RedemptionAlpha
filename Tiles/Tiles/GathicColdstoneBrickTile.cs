using Redemption.Globals;
using Redemption.Items.Placeable.Tiles;
using Redemption.Tiles.Natural;
using Redemption.WorldGeneration;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class GathicColdstoneBrickTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileMerge[Type][TileType<AncientHallBrickTile>()] = true;
            Main.tileMerge[TileType<AncientHallBrickTile>()][Type] = true;
            Main.tileMerge[Type][TileType<GathicGladestoneTile>()] = true;
            Main.tileMerge[TileType<GathicGladestoneTile>()][Type] = true;
            Main.tileMerge[Type][TileType<GathicGladestoneBrickTile>()] = true;
            Main.tileMerge[TileType<GathicGladestoneBrickTile>()][Type] = true;
            Main.tileMerge[Type][TileType<AncientDirtTile>()] = true;
            Main.tileMerge[TileType<AncientDirtTile>()][Type] = true;
            Main.tileMerge[Type][TileType<GathicStoneBrickTile>()] = true;
            Main.tileMerge[TileType<GathicStoneBrickTile>()][Type] = true;
            Main.tileMerge[Type][TileType<GathicStoneTile>()] = true;
            Main.tileMerge[TileType<GathicStoneTile>()][Type] = true;
            Main.tileMerge[Type][TileType<GathicFroststoneTile>()] = true;
            Main.tileMerge[TileType<GathicFroststoneBrickTile>()][Type] = true;
            Main.tileMerge[TileType<GathicFroststoneTile>()][Type] = true;
            Main.tileMerge[Type][TileType<GathicFroststoneBrickTile>()] = true;
            Main.tileMerge[Type][TileType<GathicColdstoneTile>()] = true;
            Main.tileMerge[TileType<IrradiatedSnowTile>()][Type] = true;
            Main.tileMerge[Type][TileType<IrradiatedSnowTile>()] = true;
            Main.tileMerge[TileID.SnowBlock][Type] = true;
            Main.tileMerge[Type][TileID.SnowBlock] = true;
            Main.tileMerge[TileID.IceBlock][Type] = true;
            Main.tileMerge[Type][TileID.IceBlock] = true;
            Main.tileMerge[TileID.IceBrick][Type] = true;
            Main.tileMerge[Type][TileID.IceBrick] = true;
            Main.tileMerge[TileID.CorruptIce][Type] = true;
            Main.tileMerge[Type][TileID.CorruptIce] = true;
            Main.tileMerge[TileID.FleshIce][Type] = true;
            Main.tileMerge[Type][TileID.FleshIce] = true;
            Main.tileMerge[TileID.HallowedIce][Type] = true;
            Main.tileMerge[Type][TileID.HallowedIce] = true;
            RegisterItemDrop(ItemType<GathicFroststoneBrick>(), 0);
            DustType = DustID.Ice;
            HitSound = CustomSounds.StoneHit;
            MinPick = 0;
            MineResist = 1f;
            AddMapEntry(new Color(125, 135, 186));
        }
        public override void RandomUpdate(int i, int j)
        {
            bool tileUp = !Framing.GetTileSafely(i, j - 1).HasTile;
            bool tileDown = !Framing.GetTileSafely(i, j + 1).HasTile;
            bool tileLeft = !Framing.GetTileSafely(i - 1, j).HasTile;
            bool tileRight = !Framing.GetTileSafely(i + 1, j).HasTile;
            if (Main.rand.NextBool(1000) && j > (int)(Main.maxTilesY * .25f) && RedeGen.cryoCrystalSpawn)
            {
                if (tileUp)
                {
                    WorldGen.PlaceObject(i, j - 1, TileType<CryoCrystalTile>(), true);
                    NetMessage.SendObjectPlacement(-1, i, j - 1, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                }
                else if (tileDown)
                {
                    WorldGen.PlaceObject(i, j + 1, TileType<CryoCrystalTile>(), true);
                    NetMessage.SendObjectPlacement(-1, i, j + 1, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                }
                else if (tileLeft)
                {
                    WorldGen.PlaceObject(i - 1, j, TileType<CryoCrystalTile>(), true);
                    NetMessage.SendObjectPlacement(-1, i - 1, j, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                }
                else if (tileRight)
                {
                    WorldGen.PlaceObject(i + 1, j, TileType<CryoCrystalTile>(), true);
                    NetMessage.SendObjectPlacement(-1, i + 1, j, TileType<CryoCrystalTile>(), 0, 0, -1, -1);
                }
            }
        }
    }
}