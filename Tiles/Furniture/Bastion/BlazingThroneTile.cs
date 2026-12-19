using Redemption.Globals;
using Redemption.NPCs.Bastion.Noza;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Redemption.Items.Placeable.Furniture.Bastion;
using Redemption.NPCs.Bastion.Skivix;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class BlazingThroneTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.CanBeSatOnForPlayers[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 5;
            TileObjectData.newTile.Height = 7;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.Origin = new Point16(2, 6);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            DustType = DustID.RedTorch;
            MinPick = 5000;
            MineResist = 10f;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(84, 65, 63), name);
        }

        static bool AnySitting() => NPC.AnyNPCs(NPCType<Noza_Sitting>()) || NPC.AnyNPCs(NPCType<Skivix_Sitting>());

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
            => !AnySitting() && settings.player.IsWithinSnappngRangeToTile(i, j, PlayerSittingHelper.ChairSittingMaxDistance);

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;

            if (!AnySitting() && player.IsWithinSnappngRangeToTile(i, j, PlayerSittingHelper.ChairSittingMaxDistance))
            {
                player.GamepadEnableGrappleCooldown();
                player.sitting.SitDown(player, i, j);
                return true;
            }
            return false;
        }

        public override void MouseOver(int i, int j)
        {
            if (AnySitting())
                return;
            Player player = Main.LocalPlayer;
            player.cursorItemIconID = ItemType<BlazingThroneSafe>();
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
        }
        public override void ModifySittingTargetInfo(int i, int j, ref TileRestingInfo info)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            int left = i - tile.TileFrameX / 18 % 5;
            int top = j - tile.TileFrameY / 18 % 7;

            info.TargetDirection = -1;
            if (tile.TileFrameX >= 90)
            {
                info.TargetDirection = 1;
            }
            info.AnchorTilePosition.X = left + 2;
            info.AnchorTilePosition.Y = top + 6;
            info.VisualOffset.X += 4;
            info.VisualOffset.Y -= 7;
        }

        public override bool CanExplode(int i, int j) => false;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer || !RedeBossDowned.GoldenGateway || (RedeQuest.BastionDefendEvent && !RedeBossDowned.downedEymen))
                return;

            if (RedeQuest.TemplarsLeft && new Rectangle(i * 16, j * 16, 4, 4).Intersects(BastionArea.GetBastionRect()))
            {
                SpawnSkivix(i, j, false);
                return;
            }
        }
        internal static void SpawnSkivix(int i, int j, bool manmade)
        {
            Tile tile = Main.tile[i, j];
            if (!(tile.TileFrameX % 90 == 0) || tile.TileFrameY != 0)
            {
                return;
            }

            int demonID = NPCType<Skivix_Sitting>();
            bool canSpawn = true;

            if (NPC.AnyNPCs(demonID))
                return;

            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type != demonID || npc.ModNPC == null)
                {
                    continue;
                }
                if (npc.ModNPC is Skivix_Sitting demon && demon.Parent.X == i && demon.Parent.Y == j)
                {
                    canSpawn = false;
                    break;
                }
            }

            if (canSpawn)
            {
                SendSpawnSkivix(i, j);
            }
        }

        public static void SendSpawnSkivix(int i, int j)
        {
            int type = NPCType<Skivix_Sitting>();

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Vector2 spawnPos = new((i * 16) + 48, (j * 16) + 108);
                int demonNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, type);
                if (Main.npc[demonNPC].ModNPC is Skivix_Sitting demon2)
                    demon2.Parent = new Point16(i, j);
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var netMessage = Redemption.Instance.GetPacket(5);
                netMessage.Write((byte)RedeNet.ModMessageType.SpawnSkivixSittingNPC);
                netMessage.Write((short)i);
                netMessage.Write((short)j);
                netMessage.Send();
            }
        }

        public static void HandlerSpawnSkivix(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            short i = reader.ReadInt16();
            short j = reader.ReadInt16();

            int type = NPCType<Skivix_Sitting>();

            Vector2 spawnPos = new((i * 16) + 48, (j * 16) + 108);
            int demonNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, type, Target: whoAmI);
            if (Main.npc[demonNPC].ModNPC is Skivix_Sitting demon2)
            {
                demon2.Parent = new Point16(i, j);
                demon2.NPC.netUpdate = true;
            }
        }
    }
    public class BlazingThroneTileSafe : BlazingThroneTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Bastion/BlazingThroneTile";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = false;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = false;
            MinPick = 10;
            MineResist = 2f;
        }
        public override void NearbyEffects(int i, int j, bool closer) { }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => settings.player.IsWithinSnappngRangeToTile(i, j, PlayerSittingHelper.ChairSittingMaxDistance);
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;

            if (player.IsWithinSnappngRangeToTile(i, j, PlayerSittingHelper.ChairSittingMaxDistance))
            {
                player.GamepadEnableGrappleCooldown();
                player.sitting.SitDown(player, i, j);
                return true;
            }
            return false;
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.cursorItemIconID = ItemType<BlazingThroneSafe>();
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
        }
    }
}