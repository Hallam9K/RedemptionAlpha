using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.NPCs;
using Redemption.NPCs.Templar.Eymen;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Templar
{
    public class EymenGraveTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.AvoidedByMeteorLanding[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 6;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 26 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = -8;
            TileObjectData.newTile.Origin = new Point16(2, 3);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            MineResist = 15f;
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(177, 183, 208), name);
        }
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.DrawSpiritFlare(spriteBatch, i, j, 0, 3f, 2f);
            return true;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!closer)
                SpawnDummy(i, j);
        }
        internal static void SpawnDummy(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX != 0 || tile.TileFrameY != 0)
                return;

            int dummyID = NPCType<EymenGrave_NPC>();
            bool canSpawn = true;

            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type != dummyID || npc.ModNPC == null)
                    continue;
                if (npc.ModNPC is EymenGrave_NPC dummy && dummy.Parent.X == i && dummy.Parent.Y == j)
                {
                    canSpawn = false;
                    break;
                }
            }

            if (canSpawn)
            {
                SendSpawnDummy(i, j);
            }
        }

        public static void SendSpawnDummy(int i, int j)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Vector2 spawnPos = new(i * 16 + 40, j * 16 + 62);
                int dummyNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<EymenGrave_NPC>());
                if (Main.npc[dummyNPC].ModNPC is EymenGrave_NPC dummy)
                {
                    dummy.Parent = new Point16(i, j);
                }
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var netMessage = Redemption.Instance.GetPacket(5);
                netMessage.Write((byte)RedeNet.ModMessageType.SpawnEymenGraveDummyNPC);
                netMessage.Write((short)i);
                netMessage.Write((short)j);
                netMessage.Send();
            }
        }

        public static void HandlerSpawnDummy(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            int i = reader.ReadInt16();
            int j = reader.ReadInt16();

            Vector2 spawnPos = new(i * 16 + 20, j * 16 + 26);
            int dummyNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<EymenGrave_NPC>(), Target: whoAmI);
            if (Main.npc[dummyNPC].ModNPC is EymenGrave_NPC dummy)
            {
                dummy.Parent = new Point16(i, j);
                dummy.NPC.netUpdate = true;
            }
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class EymenGrave_NPC : ModRedeNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 5;
            NPC.knockBackResist = 0f;
            NPC.width = 48;
            NPC.height = 48;
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.alpha = 0;
            NPC.chaseable = false;
            NPC.noGravity = true;
            NPC.ShowNameOnHover = true;

            DialogueBoxStyle = BLACK;
        }
        public override bool UsesPartyHat() => false;
        public override bool CanChat() => true;
        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = NPC.Hitbox;
        }
        public Point16 Parent
        {
            get => new((int)NPC.ai[1], (int)NPC.ai[2]);
            set
            {
                NPC.ai[1] = value.X;
                NPC.ai[2] = value.Y;
            }
        }
        public override void AI()
        {
            if (NPC.ai[0] == 1)
            {
                if (!NPC.AnyNPCs(NPCType<Eymen_Spirit>()))
                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Eymen_Spirit>());
                NPC.ai[0] = 0;
                NPC.netUpdate = true;
            }
            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<EymenGraveTile>())
                NPC.active = false;
        }
        public override string GetChat()
        {
            return Language.GetTextValue("Mods.Redemption.Dialogue.EymenGrave");
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
    public class FightButton_EymenGrave : ChatButton
    {
        public override double Priority => 110.0;
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.EymenGrave");
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<EymenGrave_NPC>() && npc.ai[0] < 1 && RedeWorld.GetAlignment() < 0 && !NPC.AnyNPCs(NPCType<Eymen_Spirit>());
        public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextCaution;

        public override void OnClick(NPC npc, Player player)
        {
            Main.CloseNPCChatOrSign();
            npc.ai[0] = 1;
            npc.netUpdate = true;
        }
    }
}