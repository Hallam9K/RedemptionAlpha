using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Templar;
using Redemption.Textures;
using ReLogic.Content;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class BigCasinoTable1Tile : ModTile
    {
        private Asset<Texture2D> ChairTexture;
        private Asset<Texture2D> BellTexture;
        public override void Load()
        {
            if (!Main.dedServ)
            {
                ChairTexture = Request<Texture2D>(Texture + "_Chair");
                BellTexture = Request<Texture2D>(Texture + "_Bell");
            }
        }

        public override void SetStaticDefaults()
        {
            // Properties
            Main.tileTable[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.IgnoredByNpcStepUp[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;

            DustType = DustID.Lead;
            AdjTiles = new int[] { TileID.Tables };

            // Placement
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 18 };
            TileObjectData.newTile.Origin = new Point16(1, 1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTable);

            AddMapEntry(new Color(129, 55, 26), Language.GetText("MapObject.Table"));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;

        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.type != NPCType<DemonDealer>())
                    continue;

                Rectangle hitbox = npc.Hitbox;
                hitbox.Inflate(4 * 16, 2 * 16);
                return !hitbox.Contains(i * 16, j * 16);
            }
            return base.CanKillTile(i, j, ref blockDamaged);
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer || ((RedeQuest.AfterSewers || RedeQuest.nozaVar == 9 || RedeBossDowned.downedEymen) && !RedeQuest.TemplarsLeft))
                return;

            if (new Rectangle(i * 16, j * 16, 4, 4).Intersects(BastionArea.GetBastionRect()))
                SpawnDealer(i, j, false);
        }
        internal static void SpawnDealer(int i, int j, bool manmade)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX != 0 || tile.TileFrameY != 0)
            {
                return;
            }

            int demonID = NPCType<DemonDealer>();
            bool canSpawn = true;

            if (RedeQuest.TemplarsLeft ? NPC.AnyNPCs(demonID) : NPC.CountNPCS(demonID) > 6)
                return;

            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type != demonID || npc.ModNPC == null)
                {
                    continue;
                }
                if (npc.ModNPC is DemonDealer demon && demon.Parent.X == i && demon.Parent.Y == j)
                {
                    canSpawn = false;
                    break;
                }
            }

            if (canSpawn)
            {
                SendSpawnDealer(i, j);
            }
        }

        public static void SendSpawnDealer(int i, int j)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Vector2 spawnPos = new((i * 16) + 32, j * 16);
                int style = NPC.CountNPCS(NPCType<DemonDealer>()) % 6;
                int demonNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<DemonDealer>(), 0, style);
                if (Main.npc[demonNPC].ModNPC is DemonDealer demon)
                {
                    demon.Parent = new Point16(i, j);
                }
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var netMessage = Redemption.Instance.GetPacket(6);
                netMessage.Write((byte)RedeNet.ModMessageType.SpawnDealerNPC);
                netMessage.Write((short)i);
                netMessage.Write((short)j);
                netMessage.Write((byte)Main.rand.Next(2));
                netMessage.Send();
            }
        }

        public static void HandlerSpawnDealer(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            short i = reader.ReadInt16();
            short j = reader.ReadInt16();
            byte frame = reader.ReadByte();

            Vector2 spawnPos = new((i * 16) + 32, j * 16);
            int demonNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<DemonDealer>(), 0, frame, Target: whoAmI);
            if (Main.npc[demonNPC].ModNPC is DemonDealer demon)
            {
                demon.Parent = new Point16(i, j);
                demon.NPC.netUpdate = true;
            }
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (Main.tile[i, j].TileFrameX != 0 || Main.tile[i, j].TileFrameY != 0)
                return true;

            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            Vector2 chairPos = new((i * 16) - 14, (j * 16) + 14);
            Color chairColor = Lighting.GetColor(chairPos.ToTileCoordinates(), Color.White);
            spriteBatch.Draw(ChairTexture.Value, chairPos - Main.screenPosition + zero, null, chairColor, 0, Vector2.Zero, 1f, 0, 1f);

            chairPos.X = (i * 16) + 66;
            chairColor = Lighting.GetColor(chairPos.ToTileCoordinates(), Color.White);
            spriteBatch.Draw(ChairTexture.Value, chairPos - Main.screenPosition + zero, null, chairColor, 0, Vector2.Zero, 1f, 0, 1f);

            Vector2 bellPos = new((i * 16) + 4, (j * 16) - 8);
            Color bellColor = Lighting.GetColor(bellPos.ToTileCoordinates(), Color.White);
            spriteBatch.Draw(BellTexture.Value, bellPos - Main.screenPosition + zero, null, bellColor, 0, Vector2.Zero, 1f, 0, 1f);
            return true;
        }
    }
}