using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class SoullessPortal2 : ModRedeNPC
    {
        public override string Texture => "Redemption/NPCs/Friendly/SoullessPortal";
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
            NPC.npcSlots = 0;

            DialogueBoxStyle = BLACK;
        }
        public override bool NeedSaving() => false;
        public override bool UsesPartyHat() => false;
        public override bool CheckActive() => false;
        public override bool CanChat() => true;
        public override void AI()
        {
            if (NPC.ai[0] is 2)
                Lighting.AddLight(NPC.Center, 2, 2, 2);
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest(true);

            NPC.velocity *= 0;
            NPC.rotation += .02f;
        }
        public override string GetChat()
        {
            return NPC.ai[0] switch
            {
                1 => Language.GetTextValue("Mods.Redemption.Dialogue.SoullessPortal.3"),
                2 => Language.GetTextValue("Mods.Redemption.Dialogue.SoullessPortal.4"),
                _ => Language.GetTextValue("Mods.Redemption.Dialogue.SoullessPortal.2"),
            };
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color color = drawColor;
            spriteBatch.End();
            if (NPC.ai[0] is 2)
            {
                color = Color.White;
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.NegativeDye);
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            else
                spriteBatch.BeginAdditive();

            spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, color * NPC.Opacity, -NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 1.2f, effects, 0f);

            if (NPC.ai[0] != 2)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }

            spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, color * NPC.Opacity, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            if (NPC.ai[0] is 2)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
    }
    public class EnterGatewayButton2 : ChatButton
    {
        public override double Priority => 1.0;
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.EnterGateway");
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<SoullessPortal2>();
        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath52);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            FadeEffect.ResetFade();
            FadeEffect.StartFadeIn(0.01, selfDraw: true);

            switch (npc.ai[0])
            {
                default:
                    SoullessArea.angelUnlock[3] = true;
                    player.RedemptionSubworld().SoullessEvents[1] = 1;
                    Point pos = new(217 + SoullessArea.Offset.X, 1527 + SoullessArea.Offset.Y);
                    player.position.X = pos.X * 16;
                    player.position.Y = pos.Y * 16;
                    Main.spawnTileX = pos.X;
                    Main.spawnTileY = pos.Y;

                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                    break;
                case 1:
                    SoullessArea.angelUnlock[1] = true;
                    player.RedemptionSubworld().SoullessEvents[1] = 2;
                    pos = new(725 + SoullessArea.Offset.X, 799 + SoullessArea.Offset.Y);
                    player.position.X = pos.X * 16;
                    player.position.Y = pos.Y * 16;
                    Main.spawnTileX = pos.X;
                    Main.spawnTileY = pos.Y;

                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                    break;
                case 2:
                    player.position.X = (1084 + SoullessArea.Offset.X) * 16;
                    player.position.Y = (740 + SoullessArea.Offset.Y) * 16;
                    break;
            }
        }
    }
}