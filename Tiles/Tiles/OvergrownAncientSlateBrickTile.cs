using Redemption.Base;
using Redemption.Dusts.Tiles;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Tools.PostML;
using Redemption.Tiles.Plants;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class OvergrownAncientSlateBrickTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            DustType = DustID.GrassBlades;
            MinPick = 350;
            MineResist = 18f;
            HitSound = CustomSounds.BrickHit;
            AddMapEntry(new Color(50, 87, 28));
            RegisterItemDrop(ItemType<AncientSlateBrickSafe>());
        }
        public override bool HasWalkDust()
        {
            return Main.rand.NextBool(3);
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }
        public override bool CanExplode(int i, int j)
        {
            WorldGen.KillTile(i, j, false, false, true);
            return true;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!effectOnly) //Change self into dirt
            {
                fail = true;
                WorldGen.KillTile_MakeTileDust(i, j, Main.tile[i, j]);
                Framing.GetTileSafely(i, j).TileType = (ushort)TileType<AncientSlateBrickTileSafe>();
            }
        }
        public override void FlowerBootsPlaceFlowers(int i, int j)
        {
            Tile above = Main.tile[i, j - 1];
            above.HasTile = true;
            above.TileType = (ushort)TileType<AncientFlowers>();
            above.TileFrameX = (short)(Main.rand.Next(5) * 18);
            above.CopyPaintAndCoating(Main.tile[i, j]);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendTileSquare(-1, i, j - 1);
            }
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);

            AncientLushGrassTile.GrowAncientFoliage(Type, i, j);

            if (Main.rand.NextBool(40))
                WorldGen.SpreadGrass(i + Main.rand.Next(-1, 1), j + Main.rand.Next(-1, 1), TileType<AncientSlateBrickTile>(), Type, false, tile.BlockColorAndCoating());
        }
    }
    public class OvergrownAncientSlateBrickTile2 : OvergrownAncientSlateBrickTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            DustType = DustType<AncientGoldGrassDust>();
            MinPick = 350;
            MineResist = 18f;
            HitSound = CustomSounds.BrickHit;
            AddMapEntry(new Color(195, 179, 7));
            RegisterItemDrop(ItemType<AncientSlateBrickSafe>());
        }
        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Framing.GetTileSafely(i, j);

            AncientGoldGrassTile.GrowAncientGoldFoliage(Type, i, j);

            if (Main.rand.NextBool(40))
                WorldGen.SpreadGrass(i + Main.rand.Next(-1, 1), j + Main.rand.Next(-1, 1), TileType<AncientSlateBrickTile>(), Type, false, tile.BlockColorAndCoating());
        }
        public override void FlowerBootsPlaceFlowers(int i, int j)
        {
            Tile above = Main.tile[i, j - 1];
            above.HasTile = true;
            above.TileType = (ushort)TileType<AncientFlowers_Gold>();
            above.TileFrameX = (short)(Main.rand.Next(5) * 18);
            above.CopyPaintAndCoating(Main.tile[i, j]);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendTileSquare(-1, i, j - 1);
            }
        }
    }
    public class OvergrownAncientSlateBrickTile3 : OvergrownAncientSlateBrickTile2
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileBrick[Type] = true;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            DustType = DustType<AncientGoldGrassDust>();
            MinPick = 350;
            MineResist = 18f;
            HitSound = CustomSounds.BrickHit;
            AddMapEntry(new Color(133, 149, 22));
            RegisterItemDrop(ItemType<AncientSlateBrickSafe>());
        }
    }
}