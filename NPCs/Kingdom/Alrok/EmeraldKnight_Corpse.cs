using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Usable;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using static Redemption.Globals.RedeNet;

namespace Redemption.NPCs.Kingdom.Alrok
{
    public class EmeraldKnight_Corpse : ModRedeNPC
    {
        public static Asset<Texture2D> highlight;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            highlight = Request<Texture2D>(Texture + "_Highlight");
        }
        public override void Unload()
        {
            highlight = null;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 2;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0f;
            NPC.width = 48;
            NPC.height = 48;
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.behindTiles = true;

            DialogueBoxStyle = BLACK;
        }
        public override bool UsesPartyHat() => false;
        public override bool CanChat() => (!RedeBossDowned.downedAlrok && NPC.ai[0] < 1) || RedeTileHelper.CanDeadRing(Main.LocalPlayer);

        bool showHighlight;
        public override bool PreHoverInteract(bool mouseIntersects)
        {
            if (!RedeTileHelper.CanDeadRing(Main.LocalPlayer))
                return true;

            Player player = Main.LocalPlayer;
            Rectangle interactionRange = new((int)(player.Center.X - Player.tileRangeX * 16), (int)(player.Center.Y - Player.tileRangeY * 16), Player.tileRangeX * 16 * 2, Player.tileRangeY * 16 * 2);
            if (!interactionRange.Intersects(NPC.getRect()))
            {
                return false;
            }

            int plansItem = ItemType<DeadRinger>();
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = plansItem;
            player.cursorItemIconText = "";
            player.noThrow = 2;

            if (Main.SmartCursorIsUsed)
                showHighlight = true;

            if (!player.dead)
            {
                PlayerInput.SetZoom_MouseInWorld();
                if (Main.mouseRight && Main.npcChatRelease)
                {
                    Main.npcChatRelease = false;
                    if (PlayerInput.UsingGamepad)
                    {
                        player.releaseInventory = false;
                    }

                    if (player.talkNPC != NPC.whoAmI && !player.tileInteractionHappened)
                    {
                        static int GetNPCIndex() => NPCType<AlrokSpirit>();
                        static int GetNPCIndex2() => NPCType<EmeraldKnight>();
                        static int GetNPCIndex3() => NPCType<EmeraldKnight_Spirit>();

                        if (NPC.AnyNPCs(GetNPCIndex()) || NPC.AnyNPCs(GetNPCIndex2()) || NPC.AnyNPCs(GetNPCIndex3()))
                            return false;

                        Vector2 pos = NPC.Center;

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Bell, pos);

                        if (Main.netMode == NetmodeID.SinglePlayer)
                            NPC.NewNPC(NPC.GetSource_FromThis(), (int)pos.X, (int)pos.Y, GetNPCIndex());
                        else
                            SpawnNPCFromClient(GetNPCIndex(), pos);

                        SoundEngine.PlaySound(SoundID.Item74, pos);
                    }
                }
            }
            return false;
        }

        public override void AI()
        {
            if (NPC.ai[0] == 1)
            {
                NPC.Transform(NPCType<EmeraldKnight>());
                NPC.netUpdate = true;
            }
            if (Main.rand.NextBool(20))
            {
                int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.DungeonSpirit);
                Main.dust[d].velocity.Y -= 3f;
                Main.dust[d].noGravity = true;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (RedeBossDowned.downedAlrok)
                NPC.frame.Y = frameHeight;
        }
        public override string GetChat()
        {
            return Language.GetTextValue("Mods.Redemption.Dialogue.Alrok.Take");
        }
        public override bool CheckActive() => !Main.LocalPlayer.InModBiome<RuinedKingdomBiome>();
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
            {
                Asset<Texture2D> flare = CommonTextures.WhiteFlare;
                spriteBatch.End();
                spriteBatch.BeginAdditive();

                spriteBatch.Draw(flare.Value, NPC.Center - screenPos, null, RedeColor.COLOR_GLOWPULSE, Main.GlobalTimeWrappedHourly, flare.Size() / 2, 1.5f, 0, 1f);
                spriteBatch.Draw(flare.Value, NPC.Center - screenPos, null, RedeColor.COLOR_GLOWPULSE, -Main.GlobalTimeWrappedHourly, flare.Size() / 2, 1.5f, 0, 1f);

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }

            spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center + new Vector2(0, 3) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), 0, NPC.frame.Size() / 2, NPC.scale, 0, 0);

            if (showHighlight)
            {
                Vector2 origin = NPC.frame.Size() / 2;
                Color color = Lighting.GetColor(NPC.Center.ToTileCoordinates(), new Color(255, 255, 85));
                spriteBatch.Draw(highlight.Value, NPC.Center + new Vector2(0, 3) - screenPos, NPC.frame, color, 0, origin, 1, 0, 0);

                showHighlight = false;
            }

            return false;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
    public class TakeButton_Alrok : ChatButton
    {
        public override double Priority => 10.0;
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.Alrok.Take");
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<EmeraldKnight_Corpse>() && !RedeBossDowned.downedAlrok && npc.ai[0] < 1;
        public override void OnClick(NPC npc, Player player)
        {
            npc.ai[0] = 1;
            npc.netUpdate = true;
            Main.CloseNPCChatOrSign();
        }
    }
}