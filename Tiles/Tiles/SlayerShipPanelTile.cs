using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Tools.PostML;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Tiles
{
    public class SlayerShipPanelTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustType<LabPlatingDust>();
            TileID.Sets.DisableSmartCursor[Type] = true;
            MinPick = 5000;
            MineResist = 7f;
            HitSound = CustomSounds.MetalHit;
            AddMapEntry(new Color(72, 70, 79));
        }
        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return WorldGen.gen || RedeBossDowned.downedOmega3 || RedeBossDowned.GoldenGateway || RedeBossDowned.downedNebuleus;
        }
        public override bool Slope(int i, int j) => true;
        public override bool CanExplode(int i, int j) => false;
    }
    public class SlayerShipPanelTile2 : SlayerShipPanelTile
    {
        public override string Texture => "Redemption/Tiles/Tiles/SlayerShipPanelTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.DisableSmartCursor[Type] = false;
            Main.tileMerge[Type][TileType<SlayerShipPanelTile>()] = true;
            Main.tileMerge[TileType<SlayerShipPanelTile>()][Type] = true;
            MinPick = 100;
            MineResist = 3f;
        }
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => true;
    }
}