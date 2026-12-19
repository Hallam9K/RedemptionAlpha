using BetterDialogue.UI;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.Projectiles.Misc;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class AncientStatueTile_TimeMother : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolidTop[Type] = false;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileObjectData.newTile.Width = 23;
            TileObjectData.newTile.Height = 22;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.Origin = new Point16(11, 21);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, 11, 6);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(85, 81, 84));
            MinPick = 5000;
            MineResist = 20f;
            HitSound = CustomSounds.StoneHit;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer)
                return;

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX != 0 || tile.TileFrameY != 0)
                return;

            SpawnDummy(i, j);

            if (RedeWorld.timeArtifactObtained || (RedeBossDowned.foolDeath >= 6 && !RedeBossDowned.downedFool))
                return;
            if (!Main.projectile.Any(projectile => projectile.active && projectile.ModProjectile is TimeArtifact modProjectile && modProjectile.Parent == new Point16(i, j) && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int proj = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2(i * 16 + 228, j * 16 + 100), Vector2.Zero, ProjectileType<TimeArtifact>(), 0, 0, Main.myPlayer);
                    (Main.projectile[proj].ModProjectile as TimeArtifact).Parent = new(i, j);
                }
            }

        }
        internal static void SpawnDummy(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX != 0 || tile.TileFrameY != 0)
                return;

            int dummyID = NPCType<AncientStatueTile_TimeMother_NPC>();
            bool canSpawn = true;

            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type != dummyID || npc.ModNPC == null)
                    continue;
                if (npc.ModNPC is AncientStatueTile_TimeMother_NPC dummy && dummy.Parent.X == i && dummy.Parent.Y == j)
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
                Vector2 spawnPos = new(i * 16 + 184, j * 16 + 344);
                int dummyNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<AncientStatueTile_TimeMother_NPC>());
                if (Main.npc[dummyNPC].ModNPC is AncientStatueTile_TimeMother_NPC dummy)
                {
                    dummy.Parent = new Point16(i, j);
                }
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var netMessage = Redemption.Instance.GetPacket(5);
                netMessage.Write((byte)RedeNet.ModMessageType.SpawnTimeMotherStatueDummyNPC);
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

            Vector2 spawnPos = new(i * 16 + 184, j * 16 + 344);
            int dummyNPC = NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)spawnPos.X, (int)spawnPos.Y, NPCType<AncientStatueTile_TimeMother_NPC>(), Target: whoAmI);
            if (Main.npc[dummyNPC].ModNPC is AncientStatueTile_TimeMother_NPC dummy)
            {
                dummy.Parent = new Point16(i, j);
                dummy.NPC.netUpdate = true;
            }
        }
    }
    public class AncientStatueTile_TimeMother_NPC : ModRedeNPC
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
            NPC.width = 60;
            NPC.height = 34;
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.alpha = 0;
            NPC.chaseable = false;
            NPC.noGravity = true;
            NPC.ShowNameOnHover = true;

            DialogueBoxStyle = BLACK;
        }
        public override bool UsesPartyHat() => false;
        public override bool CanChat() => RedeBossDowned.downedFool;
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
                SoundEngine.PlaySound(CustomSounds.TemporalGears.WithPitchOffset(-0.5f));

                Point pos = new(336 + SoullessArea.Offset.X, 278 + SoullessArea.Offset.Y);
                Main.LocalPlayer.GetModPlayer<PlayerTransition>().ActivatePosTransition(pos.ToVector2() * 16, 60);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    KingdomArea.foolRematchReady = true;
                    KingdomArea.SyncData();
                }

                NPC.ai[0] = 0;
                NPC.netUpdate = true;
            }
            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<AncientStatueTile_TimeMother>())
                NPC.active = false;
        }
        public override string GetChat()
        {
            return Language.GetTextValue("Mods.Redemption.Dialogue.TimeMotherStatue");
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
    public class FightButton_TimeMotherStatue : ChatButton
    {
        public override double Priority => 110.0;
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.TimeMotherStatue");
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<AncientStatueTile_TimeMother_NPC>() && npc.ai[0] < 1 && RedeWorld.timeArtifactObtained && RedeWorld.GetAlignment() < 0 && !NPC.AnyNPCs(NPCType<FoolBoss>()) && !NPC.AnyNPCs(NPCType<FoolBoss_P2>());
        public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextCaution;

        public override void OnClick(NPC npc, Player player)
        {
            Main.CloseNPCChatOrSign();
            npc.ai[0] = 1;
            npc.netUpdate = true;
        }
    }
    public class AncientStatue_TimeMother : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/AncientStatue_TimeMother";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<AncientStatueTile_TimeMother>();
        }
    }
}