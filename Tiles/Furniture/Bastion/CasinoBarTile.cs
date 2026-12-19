using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.NPCs.Bastion;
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

namespace Redemption.Tiles.Furniture.Bastion
{
    public class CasinoBarTile : ModTile
    {
        private Asset<Texture2D> BGTexture;
        public override void Load()
        {
            if (!Main.dedServ)
                BGTexture = Request<Texture2D>(Texture + "_Background");
        }

        public override void SetStaticDefaults()
        {
            // Properties
            Main.tileNoAttach[Type] = true;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            DustType = DustID.DynastyWood;
            AdjTiles = new int[] { TileID.Tables };

            // Placement
            TileObjectData.newTile.Width = 16;
            TileObjectData.newTile.Height = 9;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.Origin = new Point16(7, 8);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTable);

            MinPick = 200;
            MineResist = 15f;

            AddMapEntry(new Color(129, 55, 26), Language.GetText("MapObject.Table"));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;

        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.type != NPCType<DemonBartender>())
                    continue;

                Rectangle hitbox = npc.Hitbox;
                hitbox.Inflate(16 * 16, 9 * 16);
                return !hitbox.Contains(i * 16, j * 16);
            }
            return base.CanKillTile(i, j, ref blockDamaged);
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer || ((RedeQuest.AfterSewers || RedeQuest.nozaVar == 9 || RedeBossDowned.downedEymen) && !RedeQuest.TemplarsLeft))
                return;

            if (new Rectangle(i * 16, j * 16, 4, 4).Intersects(BastionArea.GetBastionRect()))
                SpawnBartender(i, j, false);
        }
        internal static void SpawnBartender(int i, int j, bool manmade)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX != 0 || tile.TileFrameY != 0)
            {
                return;
            }

            int demonID = NPCType<DemonBartender>();
            bool canSpawn = true;

            if (NPC.AnyNPCs(demonID))
                return;

            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type != demonID || npc.ModNPC == null)
                {
                    continue;
                }
                if (npc.ModNPC is DemonBartender demon && demon.Parent.X == i && demon.Parent.Y == j)
                {
                    canSpawn = false;
                    break;
                }
            }

            if (canSpawn)
            {
                SendSpawnBartender(i, j);
            }
        }

        public static void SendSpawnBartender(int i, int j)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Vector2 spawnPos = new((i * 16) + 128, (j * 16) + 104);
                int demonNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<DemonBartender>());
                if (Main.npc[demonNPC].ModNPC is DemonBartender demon)
                {
                    demon.Parent = new Point16(i, j);
                }
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var netMessage = Redemption.Instance.GetPacket(5);
                netMessage.Write((byte)RedeNet.ModMessageType.SpawnBartenderNPC);
                netMessage.Write((short)i);
                netMessage.Write((short)j);
                netMessage.Send();
            }
        }

        public static void HandlerSpawnBartender(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            short i = reader.ReadInt16();
            short j = reader.ReadInt16();

            Vector2 spawnPos = new((i * 16) + 128, (j * 16) + 104);
            int demonNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<DemonBartender>(), Target: whoAmI);
            if (Main.npc[demonNPC].ModNPC is DemonBartender demon)
            {
                demon.Parent = new Point16(i, j);
                demon.NPC.netUpdate = true;
            }
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return true;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Color color = Lighting.GetColor(i, j, Color.White);
            Main.spriteBatch.Draw(BGTexture.Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), color, 0f, Vector2.Zero, 1f, 0, 0f);

            return true;
        }
    }
}