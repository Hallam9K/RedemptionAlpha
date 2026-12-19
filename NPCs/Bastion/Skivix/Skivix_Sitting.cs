using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.HM;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Redemption.NPCs.Bastion.DemonBartender;

namespace Redemption.NPCs.Bastion.Skivix
{
    public class Skivix_Sitting : ModRedeNPC
    {
        public ref float AIState => ref NPC.ai[0];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 52;
            NPC.height = 54;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;

            DialogueBoxStyle = DEMON;
        }

        public override string HasPortrait(Player player) => "Skivix";

        public override bool HasRightHangingButton(Player player) => !RedeGlobalButton.talkActive;
        public override HangingButtonParams RightHangingButton(Player player) => new(1);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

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
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            if (AIState == 0)
            {
                Point position = new(-40 * 16, 41 * 16);
                if (RedeGen.bastionLeftSide)
                    position.X *= -1;

                bool spokenToWhiskey = false;
                bool bartenderWhiskey = false;
                foreach (Player player2 in Main.ActivePlayers)
                {
                    if (player2.RedemptionDialogue().GetTalkState(DialoguePlayer.TalkType.WhiskeySpoken))
                    {
                        spokenToWhiskey = true;
                        break;
                    }
                }
                if (Main.moonPhase % 2 == 0 || !spokenToWhiskey)
                    bartenderWhiskey = true;

                if (bartenderWhiskey && !NPC.AnyNPCs(NPCType<Viv>()))
                {
                    int viv = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<Viv>(), 0, 0, 0, NPC.whoAmI);
                    Main.npc[viv].direction = RedeGen.bastionLeftSide ? -1 : 1;
                    Main.npc[viv].spriteDirection = RedeGen.bastionLeftSide ? -1 : 1;
                }
                if (!bartenderWhiskey && !NPC.AnyNPCs(NPCType<Whiskey>()))
                {
                    position = new(20 * 16, 43 * 16);
                    if (RedeGen.bastionLeftSide)
                        position.X *= -1;

                    int whiskey = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<Whiskey>(), 0, 0, 0, NPC.whoAmI);
                    Main.npc[whiskey].direction = RedeGen.bastionLeftSide ? 1 : -1;
                    Main.npc[whiskey].spriteDirection = RedeGen.bastionLeftSide ? 1 : -1;
                }
                if (RedeQuest.demonSpiritQuest && RedeQuest.skivixVar is 14 or 15 && !NPC.AnyNPCs(NPCType<DemonSpirit>()))
                {
                    position = new(-60 * 16, 55 * 16);
                    if (RedeGen.bastionLeftSide)
                        position.X *= -1;

                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), BastionArea.GetBastionCenter() + position.X, (RedeGen.BastionPoint.Y * 16) + position.Y, NPCType<DemonSpirit>(), 0, 0, 0, NPC.whoAmI);
                }

                AIState = 1;
                NPC.netUpdate = true;
            }

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            if (!Framing.GetTileSafely(Parent).HasTile || Framing.GetTileSafely(Parent).TileType != TileType<BlazingThroneTile>())
            {
                NPC.active = false;
            }

            if (Framing.GetTileSafely(Parent).TileFrameX != 0)
                NPC.spriteDirection = -1;
            else
                NPC.spriteDirection = 1;
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y >= Main.npcFrameCount[NPC.type])
                    NPC.frame.Y = 0;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];

            Rectangle frame = texture.Frame(1, Main.npcFrameCount[NPC.type], 0, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(NPC.spriteDirection == -1 ? -6 : -10, -15) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            return Mod.GetLocalization("Dialogue.Skivix.Throne.Chat0").Value;
        }
    }
}