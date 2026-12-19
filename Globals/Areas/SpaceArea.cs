using Redemption.Biomes;
using Redemption.NPCs.Space;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Redemption.Globals
{
    public class SpaceArea : ModSystem
    {
        public static Point16 base3Point;
        public static Point16 base6Point;
        public static void Update()
        {
            bool active = Main.LocalPlayer.InModBiome<SpaceBiome>();
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Terraria.Player player = Main.player[i];
                    if (!player.active)
                        continue;

                    if (player.InModBiome<SpaceBiome>())
                        active = true;
                }
            }
            if (!active || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (!Terraria.NPC.AnyNPCs(NPCType<SlayerBaseLift>()))
            {
                Vector2 LiftPos = new(((2400 / 2) + 76) * 16, 583 * 16);
                Terraria.NPC.NewNPC(new EntitySource_SpawnNPC(), (int)LiftPos.X, (int)LiftPos.Y, NPCType<SlayerBaseLift>(), 0, 0, 0, 581, 543);
            }
            if (!Terraria.NPC.AnyNPCs(NPCType<SpaceMech>()))
            {
                Vector2 Pos = new(((2400 / 2) + 46) * 16, 543 * 16);
                Terraria.NPC.NewNPC(new EntitySource_SpawnNPC(), (int)Pos.X, (int)Pos.Y, NPCType<SpaceMech>());
            }
            if (base3Point.X != -1 && !Terraria.NPC.AnyNPCs(NPCType<SlayerBaseLift2>()))
            {
                Vector2 LiftPos2 = new((base3Point.X + 42) * 16, (base3Point.Y + 73) * 16);
                Terraria.NPC.NewNPC(new EntitySource_SpawnNPC(), (int)LiftPos2.X, (int)LiftPos2.Y, NPCType<SlayerBaseLift2>(), 0, 0, 0, base3Point.Y + 71, base3Point.Y + 26);
            }
            if (base3Point.X != -1 && base6Point.X != -1 && !Terraria.NPC.AnyNPCs(NPCType<AndroidSitting>()))
            {
                Vector2 AndroidPos1 = new((base3Point.X + 79) * 16 + 4, (base3Point.Y + 42) * 16 + 14);
                Vector2 AndroidPos2 = new((base3Point.X + 85) * 16 + 12, (base3Point.Y + 42) * 16 + 14);
                Terraria.NPC.NewNPC(new EntitySource_WorldGen(), (int)AndroidPos1.X, (int)AndroidPos1.Y, NPCType<AndroidSitting>(), 0, 1);
                Terraria.NPC.NewNPC(new EntitySource_WorldGen(), (int)AndroidPos2.X, (int)AndroidPos2.Y, NPCType<AndroidSitting>(), 0, -1);
                Vector2 AndroidPos3 = new((base6Point.X + 65) * 16 + 4, (base6Point.Y + 90) * 16 + 14);
                Vector2 AndroidPos4 = new((base6Point.X + 71) * 16 + 12, (base6Point.Y + 90) * 16 + 14);
                Terraria.NPC.NewNPC(new EntitySource_WorldGen(), (int)AndroidPos3.X, (int)AndroidPos3.Y, NPCType<AndroidSitting>(), 0, 1);
                Terraria.NPC.NewNPC(new EntitySource_WorldGen(), (int)AndroidPos4.X, (int)AndroidPos4.Y, NPCType<AndroidSitting>(), 0, -1);
            }
            Vector2 LiftPos3 = new((base6Point.X + 87) * 16, (base6Point.Y + 61) * 16);
            if (base6Point.X != -1 && !Terraria.NPC.AnyNPCs(NPCType<SlayerBaseLift3>()))
                Terraria.NPC.NewNPC(new EntitySource_SpawnNPC(), (int)LiftPos3.X, (int)LiftPos3.Y, NPCType<SlayerBaseLift3>(), 0, 0, 0, base6Point.Y + 97, base6Point.Y + 59);
        }
        public override void SaveWorldData(TagCompound tag)
        {
            tag["base3PointX"] = base3Point.X;
            tag["base3PointY"] = base3Point.Y;
            tag["base6PointX"] = base6Point.X;
            tag["base6PointY"] = base6Point.Y;
        }
        public override void LoadWorldData(TagCompound tag)
        {
            base3Point = new Point16(tag.Get<ushort>("base3PointX"), tag.Get<ushort>("base3PointY"));
            base6Point = new Point16(tag.Get<ushort>("base6PointX"), tag.Get<ushort>("base6PointY"));
        }
        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(base3Point.X);
            writer.Write(base3Point.Y);
            writer.Write(base6Point.X);
            writer.Write(base6Point.Y);
        }
        public override void NetReceive(BinaryReader reader)
        {
            base3Point = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
            base6Point = new Point16(reader.ReadUInt16(), reader.ReadUInt16());
        }
    }
}