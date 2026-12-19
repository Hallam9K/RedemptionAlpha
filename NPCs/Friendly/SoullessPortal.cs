using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly
{
    [AutoloadHead]
    public class SoullessPortal : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Shadesoul Gateway");
            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.townNPC = true;
            TownNPCStayingHomeless = true;
            NPC.width = 188;
            NPC.height = 188;
            NPC.dontTakeDamage = true;
            NPC.immortal = true;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 250;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.alpha = 255;
            NPC.npcSlots = 0;

            DialogueBoxStyle = BLACK;
        }
        public override bool NeedSaving() => false;
        public override bool UsesPartyHat() => false;
        public override bool CheckActive() => false;
        public override bool CanChat() => true;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest(true);
            switch (NPC.ai[0])
            {
                case 0:
                    NPC.scale = 0.1f;
                    NPC.ai[0] = 1;
                    break;
                case 1:
                    if (NPC.scale < 1)
                        NPC.scale += 0.02f;
                    NPC.alpha -= 3;
                    NPC.velocity.Y = -0.3f;
                    if (NPC.alpha <= 0)
                    {
                        NPC.ai[0] = 2;
                        NPC.scale = 1;
                        NPC.alpha = 0;
                    }
                    break;
                case 2:
                    NPC.scale = 1;
                    NPC.alpha = 0;
                    NPC.ai[1]++;
                    if (NPC.ai[1] > 18000)
                    {
                        NPC.ai[0] = 3;
                        NPC.ai[1] = 0;
                        Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.SoullessPortalDisappear"), Color.LightSlateGray);
                    }
                    break;
                case 3:
                    if (NPC.scale > 0)
                        NPC.scale -= 0.02f;
                    NPC.alpha += 5;
                    NPC.velocity.Y = 0.1f;
                    if (NPC.alpha >= 255 || NPC.scale <= 0)
                        NPC.active = false;
                    break;
            }
            NPC.velocity *= 0;
            NPC.wet = false;
            NPC.lavaWet = false;
            NPC.honeyWet = false;
            NPC.dontTakeDamage = true;
            NPC.rotation += .02f;
        }
        public override string GetChat()
        {
            if (SubworldSystem.IsActive<SoullessSub>())
            {
                string s = Language.GetTextValue("Mods.Redemption.Dialogue.SoullessPortal.0");
                return s;
            }
            else
            {
                string s = Language.GetTextValue("Mods.Redemption.Dialogue.SoullessPortal.1");
                return s;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, drawColor * NPC.Opacity, -NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 1.2f, effects, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, drawColor * NPC.Opacity, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
    }
    public class EnterGatewayButton : ChatButton
    {
        public override double Priority => 1.0;
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.EnterGateway");
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SoullessPortal>();
        public override void OnClick(NPC npc, Player player)
        {
            Main.CloseNPCChatOrSign();
            SoundEngine.PlaySound(SoundID.NPCDeath52, npc.position);
            player.GetModPlayer<PlayerTransition>().ActivateTransition("SoullessSub");
        }
    }
}