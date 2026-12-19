using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items.Usable;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Kingdom;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Natural.SpiritCorpses
{
    public class KingsRemainsTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 8;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide | AnchorType.Table, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.Web;
            MinPick = 5000;
            MineResist = 8f;
            AddMapEntry(new Color(255, 112, 112));
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;

            if (Main.tile[left, top].TileFrameX is 144 && RedeTileHelper.CanDeadRing(player))
                player.cursorItemIconID = ItemType<DeadRinger>();
            else
                player.cursorItemIconID = -1;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            if (RedeBossDowned.foolDeath > 1 && RedeWorld.GetAlignment() < 0)
            {
                for (int x = left; x < left + 8; x++)
                {
                    for (int y = top; y < top + 5; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 288)
                            Main.tile[x, y].TileFrameX += 144;
                    }
                }
            }
            else if (RedeBossDowned.foolDeath >= 1 && RedeWorld.GetAlignment() >= 0)
            {
                for (int x = left; x < left + 8; x++)
                {
                    for (int y = top; y < top + 5; y++)
                    {
                        if (Main.tile[x, y].TileFrameX < 144)
                            Main.tile[x, y].TileFrameX += 144;
                    }
                }
            }
            else
            {
                for (int x = left; x < left + 8; x++)
                {
                    for (int y = top; y < top + 5; y++)
                    {
                        if (Main.tile[x, y].TileFrameX >= 144)
                            Main.tile[x, y].TileFrameX -= 144;
                    }
                }
            }
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            return Main.tile[left, top].TileFrameX is 144 && RedeTileHelper.CanDeadRing(Main.LocalPlayer);
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 8;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            if (Main.tile[left, top].TileFrameX is 144 && RedeTileHelper.CanDeadRing(player))
            {
                static int GetNPCIndex() => NPCType<GarethGhost>();
                static int GetNPCIndex2() => NPCType<FoolBoss>();

                if (NPC.AnyNPCs(GetNPCIndex()) || NPC.AnyNPCs(GetNPCIndex2()))
                    return false;

                int offsetX = i + 12 - (Main.tile[i, j].TileFrameX / 18);
                int offsetY = j + 4 - (Main.tile[i, j].TileFrameY / 18);

                Vector2 pos = new Vector2(offsetX, offsetY).ToWorldCoordinates();

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Bell, pos);

                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                else
                    SpawnNPCFromClient(GetNPCIndex(), pos);

                SoundEngine.PlaySound(SoundID.Item74, pos);
                return true;
            }
            return false;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.DrawSpiritFlare(spriteBatch, i, j, 144, 4f, 3f, 2.5f);
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class KingsRemains : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/KingsRemains";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<KingsRemainsTile>();
        }
    }
}