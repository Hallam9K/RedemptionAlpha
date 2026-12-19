using Redemption.Biomes;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.WorldGeneration;
using SubworldLibrary;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Redemption.Globals
{
    public class BastionArea : ModSystem
    {
        public static bool frontGateOpened;
        public static bool obsidianTombOpened;
        public static int updateCounter;
        public static int jukeboxCounter;

        public static Rectangle GetRuinedCampRect()
        {
            return new((RedeGen.RuinedCampPoint.X - 50) * 16, (RedeGen.RuinedCampPoint.Y - 20) * 16, 100 * 16, 24 * 16);
        }
        public static Rectangle GetColosseumRect()
        {
            Point16 size = StructureHelper.API.Generator.GetStructureDimensions("WorldGeneration/BlazingBastion/BastionColosseum", Redemption.Instance);
            return new((RedeGen.ImpHutPoint.X - 42) * 16, (RedeGen.ImpHutPoint.Y + 32) * 16, size.X * 16, size.Y * 16);
        }
        public static Rectangle GetExtendedColosseumRect()
        {
            Rectangle area = GetColosseumRect();
            area.Inflate(0, 40 * 16);
            return area;
        }

        public static Rectangle GetBastionRect() => new(RedeGen.BastionPoint.X * 16, RedeGen.BastionPoint.Y * 16, 205 * 16, 160 * 16);
        public static Rectangle GetExtendedBastionRect()
        {
            Rectangle area = GetBastionRect();
            area.Inflate(80 * 16, 0);
            return area;
        }
        public static int GetBastionCenter() => (RedeGen.BastionPoint.X * 16) + (205 * 16 / 2);
        public static Vector2 GetFrontGatePos() => new Point((GetBastionCenter() / 16) + (195 * (RedeGen.bastionLeftSide ? 1 : -1)), RedeGen.BastionPoint.Y + 60).ToWorldCoordinates();

        public override void PreUpdateWorld()
        {
            if (SubworldSystem.Current != null)
                return;
            if (RedeGen.BastionPoint.X == 0)
                return;

            bool active = Main.LocalPlayer.InModBiome<BlazingBastionBiome>();
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player = Main.player[i];
                    if (!player.active)
                        continue;

                    if (player.InModBiome<BlazingBastionBiome>())
                        active = true;
                }
            }

            if (jukeboxCounter > 0)
                jukeboxCounter--;

            // After Noza departs and no one in bastion, Skivix takeover time!!
            if (RedeQuest.nozaVar == 10 && !active && Main.time <= 120)
            {
                if (RedeQuest.nozaVar < 11)
                {
                    RedeQuest.nozaVar = 11;
                    RedeQuest.SyncData();
                }
            }

            if (!(updateCounter++ % 10 == 0))
                return;

            if (RedeQuest.DemonHireable && HireDemonButton.CountHiredDemons >= HireDemonButton.HIRED_CAP && !NPC.AnyNPCs(NPCType<DemonPortal2>()))
            {
                string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.DemonPortalOpen");
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.OrangeRed);
                else if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(Language.GetTextValue(status), Color.OrangeRed);

                Point pos = new(GetBastionCenter() + (-71 * (RedeGen.bastionLeftSide ? -1 : 1) * 16), (RedeGen.BastionPoint.Y + 57) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<DemonPortal2>());
            }

            if (!(!RedeBossDowned.GoldenGateway || (RedeQuest.BastionDefendEvent && !RedeBossDowned.downedEymen)) && RedeQuest.eymenVar < 12 && RedeQuest.nozaVar < 10 && !NPC.AnyNPCs(NPCType<Noza_Sitting>()))
            {
                Point throneTopLeft = Point.Zero;
                for (int i = 0; i < GetBastionRect().Width / 16; i++)
                {
                    for (int j = 0; j < GetBastionRect().Height / 16; j++)
                    {
                        if (throneTopLeft != Point.Zero)
                            break;
                        Tile throne = Framing.GetTileSafely((RedeGen.BastionPoint.X) + i, (RedeGen.BastionPoint.Y) + j);
                        if (throne.TileType == TileType<BlazingThroneTile>())
                        {
                            throneTopLeft = new Point(RedeGen.BastionPoint.X + i, RedeGen.BastionPoint.Y + j);
                            break;
                        }
                    }
                    if (throneTopLeft != Point.Zero)
                        break;
                }
                if (throneTopLeft != Point.Zero)
                {
                    Point pos = new(throneTopLeft.X * 16 + 48, throneTopLeft.Y * 16 + 108);
                    int demonNPC = NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<Noza_Sitting>());
                    if (Main.npc[demonNPC].ModNPC is Noza_Sitting demon)
                    {
                        demon.Parent = new Point16(throneTopLeft.X, throneTopLeft.Y);
                        demon.NPC.netUpdate = true;
                    }
                }
            }

            if (RedeQuest.eymenVar is 10 or 11 && !NPC.AnyNPCs(NPCType<Eymen_NPC_Watchtower>()))
            {
                int Xoffset = 2;
                if (RedeGen.bastionLeftSide)
                    Xoffset *= -1;
                Point pos = new((RedeGen.BastionWatchtowerPoint.X + 51 + Xoffset) * 16, (RedeGen.BastionWatchtowerPoint.Y + 15) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<Eymen_NPC_Watchtower>());
            }
            if (RedeQuest.AfterSewers && !RedeQuest.TemplarsLeft && !NPC.AnyNPCs(NPCType<Eymen_NPC_Watchtower>()))
            {
                Point pos = new(GetBastionCenter() + (-1 * (RedeGen.bastionLeftSide ? -1 : 1) * 16), (RedeGen.BastionPoint.Y + 113) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<Eymen_NPC_Watchtower>());
            }
            if (RedeQuest.eymenVar == 12 && !RedeBossDowned.downedNoza && !NPC.AnyNPCs(NPCType<Noza>()))
            {
                Point pos = new(GetBastionCenter() + (-1 * (RedeGen.bastionLeftSide ? -1 : 1) * 16), (RedeGen.BastionPoint.Y + 113) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<Noza>());
            }
            if (RedeBossDowned.downedNoza && !NPC.AnyNPCs(NPCType<NozasCage>()))
            {
                Point pos = new(GetBastionCenter() + (-12 * (RedeGen.bastionLeftSide ? -1 : 1) * 16) - 9, (RedeGen.BastionPoint.Y + 113) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<NozasCage>());
            }
            if (RedeBossDowned.GoldenGateway && !RedeBossDowned.downedEymen && !RedeQuest.AfterSewers && !NPC.AnyNPCs(NPCType<DemonYapper>()))
            {
                Point pos = new(GetBastionCenter() + (-107 * (RedeGen.bastionLeftSide ? -1 : 1) * 16), (RedeGen.BastionPoint.Y + 58) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<DemonYapper>());
            }
            if (active && RedeBossDowned.GoldenGateway && RedeQuest.nozaVar != 9 && (!RedeQuest.AfterSewers || RedeQuest.TemplarsLeft) && !NPC.AnyNPCs(NPCType<SmokerDemon>()))
            {
                List<int> chairX = new();
                Point pos = new((GetBastionCenter() / 16) + (58 * (RedeGen.bastionLeftSide ? -1 : 1)), RedeGen.BastionPoint.Y + 75);
                for (int x = 0; x < 27; x++)
                {
                    if (RedeGen.bastionLeftSide)
                        pos.X -= 1;
                    else
                        pos.X += 1;

                    if (Framing.GetTileSafely(pos.X, pos.Y).TileType == TileType<CasinoChairTile>())
                    {
                        chairX.Add(pos.X);
                        continue;
                    }
                }
                if (chairX.Count > 0)
                {
                    int chosenChair = Utils.Next(Main.rand, chairX);
                    NPC.NewNPC(new EntitySource_WorldGen(), chosenChair * 16, (pos.Y * 16) + 16, NPCType<SmokerDemon>(), 0, 0, chosenChair, pos.Y);
                }
            }
            if (RedeBossDowned.GoldenGateway && !RedeBossDowned.downedEymen && RedeQuest.BastionDefendEvent && RedeQuest.nozaVar != 9 && !NPC.AnyNPCs(NPCType<AnglonTemplar_DHN>()) && !NPC.AnyNPCs(NPCType<TemplarPriest>()) && !NPC.AnyNPCs(NPCType<Eymen>()))
            {
                Point pos = new(GetBastionCenter() + (-90 * (RedeGen.bastionLeftSide ? -1 : 1) * 16), (RedeGen.BastionPoint.Y + 58) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<Eymen>());
            }
            if (RedeBossDowned.GoldenGateway && !RedeBossDowned.downedEymen && RedeQuest.nozaVar == 9 && !NPC.AnyNPCs(NPCType<Eymen>()))
            {
                Point pos = new(GetBastionCenter() + (-120 * (RedeGen.bastionLeftSide ? -1 : 1) * 16), (RedeGen.BastionPoint.Y + 58) * 16);
                NPC.NewNPC(new EntitySource_WorldGen(), pos.X, pos.Y, NPCType<Eymen>());
            }
        }
        public override void ClearWorld()
        {
            frontGateOpened = false;
            obsidianTombOpened = false;
        }
        public override void SaveWorldData(TagCompound tag)
        {
            var lists = new List<string>();

            if (frontGateOpened)
                lists.Add("frontGateOpened");
            if (obsidianTombOpened)
                lists.Add("obsidianTombOpened");

            tag["lists"] = lists;
        }
        public override void LoadWorldData(TagCompound tag)
        {
            var lists = tag.GetList<string>("lists");
            frontGateOpened = lists.Contains("frontGateOpened");
            obsidianTombOpened = lists.Contains("obsidianTombOpened");
        }
        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = frontGateOpened;
            flags[1] = obsidianTombOpened;
            writer.Write(flags);
        }
        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            frontGateOpened = flags[0];
            obsidianTombOpened = flags[1];
        }
    }
}
