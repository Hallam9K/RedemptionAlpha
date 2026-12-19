using Humanizer;
using Redemption.Globals;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Templar;
using Redemption.WorldGeneration;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Templar
{
    public class HikariteGemSpawnerTile : ModTile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 1;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.addTile(Type);
            MinPick = 10;
            MineResist = 7f;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!RedeWorld.HikariteSkyActive)
            {
                WorldGen.KillTile(i, j);
                return;
            }

            static int GetNPCIndex() => NPCType<HikariteGem>();

            if (NPC.AnyNPCs(GetNPCIndex()))
                return;

            Vector2 pos = new Vector2(i, j).ToWorldCoordinates() + new Vector2(-8, 193);

            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
            else
                RedeNet.SpawnNPCFromClient(GetNPCIndex(), pos);
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool KillSound(int i, int j, bool fail) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => !RedeWorld.HikariteSkyActive;
        public override bool CanExplode(int i, int j) => false;
    }
}