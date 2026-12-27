using Redemption.Globals;
using Redemption.Items.Tools.PostML;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bastion.ObsidianWatcher;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class NozaGateTile : ModTile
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
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileObjectData.newTile.Width = 3;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(1, 0);
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(116, 121, 144));
            MinPick = 5000;
            MineResist = 30f;
            HitSound = SoundID.Tink;
            DustType = DustID.Lead;
            AnimationFrameHeight = 80;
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
            bool bossActive = false;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.type == NPCType<ObsidianWatcher>())
                {
                    bossActive = true;
                    break;
                }
                else if (npc.type == NPCType<Noza>() && npc.ai[0] > (float)Noza.ActionState.Start)
                {
                    bossActive = true;
                    break;
                }
            }
            if (!bossActive)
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
    public class NozaGate : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/BastionGate";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<NozaGateTile>();
        }
    }
}