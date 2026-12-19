using Redemption.Dusts;
using Redemption.NPCs.Lab;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class BlackHardenedSludgeTile : BlackHardenedSludgeTileSafe
    {
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (Main.rand.NextBool(4) && !fail && Main.netMode != NetmodeID.MultiplayerClient)
                NPC.NewNPC(new EntitySource_TileBreak(i, j), i * 16 + 8, j * 16 + 8, NPCType<OozeBlob>());
        }
    }
    public class BlackHardenedSludgeTileSafe : ModTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/BlackHardenedSludgeTile";
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBouncy[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMerge[Type][TileType<LabPlatingTileUnsafe>()] = true;
            Main.tileMerge[Type][TileType<LabPlatingTileUnsafe2>()] = true;
            Main.tileMerge[Type][TileType<OvergrownLabPlatingTile>()] = true;
            Main.tileMerge[Type][TileType<LabPlatingTile>()] = true;
            Main.tileMerge[Type][TileType<OvergrownLabPlatingTile2>()] = true;
            DustType = DustType<SludgeDust>();
            MinPick = 300;
            MineResist = 8f;
            HitSound = SoundID.NPCHit13;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Black Hardened Sludge");
            AddMapEntry(new Color(31, 30, 46));
        }

        public override bool HasWalkDust()
        {
            return true;
        }
        public override void WalkDust(ref int dustType, ref bool makeDust, ref Color color)
        {
            dustType = DustType;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
}