using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Globals;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.UI;
using static Redemption.Globals.Players.DialoguePlayer;

namespace Redemption.NPCs.Soulless.VV
{
    public class Puppetina_NPC : ModRedeNPC
    {
        public override string Texture => "Redemption/NPCs/Soulless/SoullessMarionette_Free";
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.width = 36;
            NPC.height = 92;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };

            DialogueBoxStyle = BLACK;
        }

        public override bool CheckActive() => false;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            int associatedNPCType = NPCType<VoidVentriloquist>();
            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], quickUnlock: true);

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.Puppetina").Value),
                new PuppetinaBestiaryInfoElement(Mod.GetLocalization("Bestiary.Puppetina2").Value)
            });
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, NPC.Opacity, NPC.Opacity, NPC.Opacity);
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            NPC.velocity *= 0.94f;
            NPC.LookAtEntity(player);

            if (!SoullessArea.VVPuppetinaReunited)
                return;

            if (Main.rand.NextBool(1200))
                SoundEngine.PlaySound(SoundID.AbigailCry.WithPitchOffset(1), NPC.position);

            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 5) * 2;
            NPC.position.X += (float)Math.Sin(NPC.localAI[0] / 70) * 2;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 4 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }

        public static int TalkID;
        public override bool CanChat() => true;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            if (SoullessArea.VVPuppetinaReunited)
            {
                SoundEngine.PlaySound(SoundID.AbigailCry.WithPitchOffset(1), NPC.position);
                return Mod.GetLocalization("Dialogue.Puppetina.Chat0").Value;
            }

            return "...";
        }
        Asset<Texture2D> puppetDress;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            puppetDress ??= Request<Texture2D>("Redemption/NPCs/Soulless/VV/SoullessMarionette_Doll_Princess");

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int offsetY = (NPC.frame.Y / NPC.frame.Height) switch
            {
                1 => 2,
                2 => 4,
                3 => 2,
                _ => 0,
            };
            spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center + new Vector2(0, offsetY) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);

            Rectangle rect = puppetDress.Frame(1, 4, 0, NPC.frame.Y / NPC.frame.Height);
            Vector2 origin = rect.Size() / 2;
            spriteBatch.Draw(puppetDress.Value, NPC.Center - new Vector2(0, 17) - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

            return false;
        }

        public sealed class Button0_Puppetina : ChatButton
        {
            static bool ActiveRequirements(NPC npc) => !GetTalkStateLocal(TalkType.Puppetina0);

            public override double Priority => 10.0;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<Puppetina_NPC>() && ActiveRequirements(npc);

            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Puppetina.A" + TalkID).Value;
            public override Color? OverrideColor(NPC npc, Player player) => GetTalkStateLocal(TalkType.Puppetina0) ? Color.Gray : null;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                SoundEngine.PlaySound(SoundID.AbigailCry.WithPitchOffset(1), npc.position);
                int maxLines = 4;
                Main.npcChatText = Mod.GetLocalization("Dialogue.Puppetina.A" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    SetTalkStateLocal(TalkType.Puppetina0);
                    TalkID = 0;
                }
            }
        }
    }
    public class PuppetinaBestiaryInfoElement : FlavorTextBestiaryInfoElement, IBestiaryInfoElement
    {
        public PuppetinaBestiaryInfoElement(string languageKey) : base(languageKey)
        {
        }

        public new UIElement ProvideUIElement(BestiaryUICollectionInfo info)
        {
            if (SoullessArea.VVPuppetinaReunited)
                return base.ProvideUIElement(info);
            return null;
        }
    }
}