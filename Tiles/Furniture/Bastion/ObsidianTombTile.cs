using Humanizer;
using Redemption.Globals;
using Redemption.NPCs.Bastion.ObsidianWatcher;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class ObsidianTombTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;

            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            MinPick = 200;
            MineResist = 7f;
            DustType = DustID.Obsidian;

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(101, 90, 90), name);
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool IsTileDangerous(int i, int j, Player player) => Main.tile[i, j].TileFrameX < 72;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer || Main.gamePaused)
                return;

            if (RedeBossDowned.downedObsidianWatcher)
                return;

            float dist = Vector2.Distance(Main.LocalPlayer.Center / 16f, new Vector2(i + 2f, j + 1.5f));
            if (dist >= 10f && !BastionArea.obsidianTombOpened)
                return;

            static int GetNPCIndex() => NPCType<ObsidianWatcher>();
            if (NPC.AnyNPCs(GetNPCIndex()))
                return;

            var left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            var top = j - Main.tile[i, j].TileFrameY / 18 % 3;

            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                var pos = new Vector2(left + 1f, top + 1f).ToWorldCoordinates();

                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                else
                    SpawnNPCFromClient(GetNPCIndex(), pos);

                if (Main.netMode != NetmodeID.Server)
                {
                    Vector2 v = new(Main.rand.Next(-2, 5), -Main.rand.Next(0, 3));
                    for (int k = 0; k < 5; k++)
                        Gore.NewGore(new EntitySource_TileBreak(i, j), new Vector2(i * 16 + 8, j * 16 + 8), v, Find<ModGore>("Redemption/ObsidianTombGore" + (k + 1)).Type, 1);
                }
            }
            else
            {
	            var pos = new Vector2(left + 1f, top + 1f).ToWorldCoordinates();

	            if (Main.netMode == NetmodeID.SinglePlayer)
		            NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
	            else
		            SpawnNPCFromClient(GetNPCIndex(), pos);
            }

            if (NPC.AnyNPCs(GetNPCIndex()) && !BastionArea.obsidianTombOpened)
            {
                for (int x = left; x < left + 4; x++)
                {
                    for (int y = top; y < top + 3; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 72)
                            Main.tile[x, y].TileFrameX += 72;
                    }
                }

                for (var k = 0; k < 30; k++)
	                Dust.NewDustDirect(new Vector2(left, top) * 16, 4 * 16, 16, DustID.Obsidian, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-10f, -1f), Scale: Main.rand.NextFloat(0.8f, 1.2f));

                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendTileSquare(-1, left, top, 4, 3);
            }
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (!BastionArea.obsidianTombOpened || RedeBossDowned.downedObsidianWatcher || WorldGen.gen)
                return;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                static int GetNPCIndex() => NPCType<ObsidianWatcher>();
                if (NPC.AnyNPCs(GetNPCIndex()))
                    return;

                var pos = new Vector2(i + 1f, j + 1f).ToWorldCoordinates();
                int npc = NPC.NewNPC(new EntitySource_TileBreak(i, j), (int)pos.X, (int)pos.Y, NPCType<ObsidianWatcher>());
                Main.npc[npc].netUpdate = true;
            }
            if (Main.netMode == NetmodeID.Server)
                return;

            Vector2 v = new(Main.rand.Next(-2, 5), -Main.rand.Next(0, 3));
            for (int k = 0; k < 5; k++)
                Gore.NewGore(new EntitySource_TileBreak(i, j), new Vector2(i * 16 + 8, j * 16 + 8), v, Find<ModGore>("Redemption/ObsidianTombGore" + (k + 1)).Type, 1);
        }
    }
    public class ObsidianTomb : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/ObsidianTomb";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<ObsidianTombTile>();
        }
    }
}