using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.Bastion.Skivix;
using Redemption.UI.Dialect;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion
{
    public class Whiskey : ModRedeNPC
    {
        public ref float AITimer => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 22),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 40;
            NPC.height = 74;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };

            DialogueBoxStyle = DEMON;
        }

        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(1);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, .9f, .7f, 1);

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            NPC host = Main.npc[(int)NPC.ai[3]];
            if ((host == null || !host.active || host.type != NPCType<Skivix_Sitting>()))
            {
                NPC.active = false;
            }
        }

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            if (RedeBossDowned.downedNoza)
                return Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.PostChat0G").Value;
            else
                return Mod.GetLocalization("Dialogue.DemonBartender.Whiskey.PostChat0B").Value;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.Whiskey").Value)
            });
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= Main.npcFrameCount[Type] * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
    }
}