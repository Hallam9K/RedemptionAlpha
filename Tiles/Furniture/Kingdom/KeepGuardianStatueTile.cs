using Redemption.Dusts.Tiles;
using Redemption.NPCs.Kingdom.KeepGuardian;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class KeepGuardianStatueTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileObjectData.newTile.Width = 9;
            TileObjectData.newTile.Height = 7;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 18 };
            TileObjectData.newTile.Origin = new Point16(5, 6);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, 4, 4);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Origin = new Point16(3, 6);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.newAlternate.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, 4, 1);
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            MinPick = 350;
            MineResist = 15f;
            HitSound = CustomSounds.StoneHit;
            AddMapEntry(new Color(85, 81, 84));
            DustType = DustType<SlateDust>();
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool IsTileDangerous(int i, int j, Player player) => Main.tile[i, j].TileFrameY < 128;
        public override void HitWire(int i, int j)
        {
            if (Main.tile[i, j].TileFrameY >= 128)
                return;

            (int x, int y) = TileObjectData.TopLeft(i, j);

            const int TileWidth = 9;
            const int TileHeight = 7;

            for (int yy = y; yy < y + TileHeight; yy++)
            {
                for (int xx = x; xx < x + TileWidth; xx++)
                {
                    Wiring.SkipWire(xx, yy);
                    if (Main.tile[xx, yy].TileFrameY < 128)
                        Main.tile[xx, yy].TileFrameY += 128;
                }
            }
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendTileSquare(-1, x, y, TileWidth, TileHeight);

            float spawnX = (x + TileWidth * 0.5f) * 16;
            float spawnY = (y + TileHeight * 0.65f) * 16;

            var entitySource = new EntitySource_TileUpdate(x, y);

            int npcIndex = -1;

            int spawnedNpcId = NPCType<KeepGuardian>();

            if (Wiring.CheckMech(x, y, 30) && NPC.MechSpawn(spawnX, spawnY, spawnedNpcId))
            {
                int dir = Main.tile[x, y].TileFrameX < 162 ? -1 : 1;
                int offsetX = 19;
                if (dir == 1)
                    offsetX = -19;

                npcIndex = NPC.NewNPC(entitySource, (int)spawnX + offsetX, (int)spawnY + 40, spawnedNpcId, 0, -1, 0, dir);
            }

            if (npcIndex >= 0)
            {
                var npc = Main.npc[npcIndex];

                npc.CanBeReplacedByOtherNPCs = true; // Ensures this NPC won't prevent real NPC spawns if Main.npc somehow becomes full.
            }
        }
    }
    public class KeepGuardianStatue : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/KeepGuardianStatue";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<KeepGuardianStatueTile>();
        }
    }
}