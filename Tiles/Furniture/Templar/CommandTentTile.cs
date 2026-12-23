using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.NPCs.Templar.Eymen;
using ReLogic.Content;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Templar
{
    public class CommandTentTile : ModTile
    {
        public Asset<Texture2D> OuterTexture;
        public override void Load()
        {
            if (!Main.dedServ)
                OuterTexture = Request<Texture2D>(Texture + "_Overlay");
        }
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.AvoidedByMeteorLanding[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;

            TileObjectData.newTile.Width = 17;
            TileObjectData.newTile.Height = 9;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 38 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.DrawYOffset = -20;
            TileObjectData.newTile.Origin = new Point16(8, 8);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(235, 229, 199), name);
        }

        static bool CanDestroy() => (RedeBossDowned.downedEymen || RedeQuest.TemplarsLeft) && !NPC.AnyNPCs(NPCType<Eymen_NPC>());

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => CanDestroy();
        public override bool CanExplode(int i, int j) => CanDestroy();
        public override bool KillSound(int i, int j, bool fail) => CanDestroy();
        public override bool CreateDust(int i, int j, ref int type) => false;

        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Color color = Lighting.GetColor(i, j);
            spriteBatch.Draw(OuterTexture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, ((j - 1) * 16) - 4 - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, 36), color * (1 - TentPlayer.fadeAmount), 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!closer && RedeBossDowned.GoldenGateway && !RedeBossDowned.downedEymen && !RedeQuest.TemplarsLeft)
                SpawnEymen(i, j, false);
        }
        internal static void SpawnEymen(int i, int j, bool manmade)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX != 0 || tile.TileFrameY != 0)
            {
                return;
            }

            int eymenID = NPCType<Eymen_NPC>();
            bool canSpawn = true;

            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type == NPCType<Eymen>())
                {
                    canSpawn = false;
                    break;
                }
                if (npc.type != eymenID || npc.ModNPC == null)
                {
                    continue;
                }
                if (npc.ModNPC is Eymen_NPC eymen && eymen.Parent.X == i && eymen.Parent.Y == j)
                {
                    canSpawn = false;
                    break;
                }
            }

            if (canSpawn)
            {
                SendSpawnEymen(i, j);
            }
        }

        public static void SendSpawnEymen(int i, int j)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Vector2 spawnPos = new(i * 16 + 60, j * 16 + 144);
                int eymenNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<Eymen_NPC>());
                if (Main.npc[eymenNPC].ModNPC is Eymen_NPC eymen)
                {
                    eymen.Parent = new Point16(i, j);
                }
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var netMessage = Redemption.Instance.GetPacket(5);
                netMessage.Write((byte)RedeNet.ModMessageType.SpawnEymenNPC);
                netMessage.Write((short)i);
                netMessage.Write((short)j);
                netMessage.Send();
            }
        }

        public static void HandlerSpawnEymen(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            int i = reader.ReadInt16();
            int j = reader.ReadInt16();

            Vector2 spawnPos = new(i * 16 + 60, j * 16 + 144);
            int eymenNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<Eymen_NPC>(), Target: whoAmI);
            if (Main.npc[eymenNPC].ModNPC is Eymen_NPC eymen)
            {
                eymen.Parent = new Point16(i, j);
                eymen.NPC.netUpdate = true;
            }
        }
    }
}