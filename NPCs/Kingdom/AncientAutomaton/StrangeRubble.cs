using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts.Tiles;
using Redemption.Effects;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.AncientAutomaton
{
    public class StrangeRubble : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0f;
            NPC.width = 92;
            NPC.height = 66;
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.behindTiles = true;
            NPC.ShowNameOnHover = false;
        }
        public override void AI()
        {
            int closestPlayer = RedeHelper.GetNearestAlivePlayer(NPC);
            Player player;
            if (closestPlayer != -1)
                player = Main.player[closestPlayer];
            else
                player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();

            switch (NPC.ai[0])
            {
                default:
                    if (NPC.DistanceSQ(player.Center) < 600 * 600)
                    {
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    RedeSystem.Silence = true;
                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                    if (NPC.localAI[0] < 100)
                        NPC.localAI[0] += .5f;

                    NPC.localAI[1] = Utils.GetLerpValue(15f, 100f, NPC.localAI[0], true);

                    player.RedemptionScreen().customZoom = MathHelper.Lerp(1f, 2.5f, EaseFunction.EaseCubicInOut.Ease(NPC.localAI[1]));
                    if (player.RedemptionScreen().customZoom >= 2.5f)
                    {
                        NPC.localAI[0] = 0;
                        NPC.ai[0] = 2;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    RedeSystem.Silence = true;
                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);

                    NPC.rotation += .1f;
                    if (NPC.ai[1]++ == 60)
                        SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 1.2f, Volume = 0.8f }, NPC.position);
                    if (NPC.ai[1] >= 60 && NPC.ai[1] < 65)
                    {
                        NPC.localAI[0] += .02f;
                        GlowActive = true;
                        GlowTimer = 0;
                    }
                    if (NPC.ai[1] == 140 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = -1f }, NPC.Center);
                    if (NPC.ai[1] > 140)
                    {
                        NPC.ai[2] += .01f;
                        player.RedemptionScreen().ScreenShakeIntensity += NPC.ai[2] / 2;

                        for (int i = 0; i < 1 + (int)(NPC.ai[2] * 6); i++)
                        {
                            if (Main.rand.NextBool(5))
                            {
                                int d = Dust.NewDust(NPC.position + new Vector2(16, 10), 60, 54, DustType<SlateRubbleDust>());
                                Main.dust[d].velocity *= 1 + NPC.ai[2];
                            }
                        }
                    }
                    if (NPC.ai[1] >= 180)
                    {
                        player.RedemptionScreen().customZoom = 2.5f + NPC.localAI[0] - (NPC.ai[2] - .4f);
                        player.RedemptionScreen().customZoom = MathHelper.Max(player.RedemptionScreen().customZoom, 1);
                    }
                    else
                        player.RedemptionScreen().customZoom = 2.5f + NPC.localAI[0];
                    if (NPC.ai[1] >= 330)
                    {
                        player.RedemptionScreen().ScreenShakeIntensity += 50;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom, NPC.Center);
                        for (int i = 0; i < 80; i++)
                        {
                            int d = Dust.NewDust(NPC.position + new Vector2(16, 10), 60, 54, DustType<SlateRubbleDust>(), Scale: 2);
                            Main.dust[d].velocity *= 6;
                        }

                        NPC.ai[0] = 3;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.automatonStart = true;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }

                    NPC.Transform(NPCType<AncientAutomaton>());
                    NPC.netUpdate = true;
                    break;
            }
            if (GlowActive)
            {
                GlowTimer += 2;
                if (GlowTimer > 60)
                {
                    GlowActive = false;
                    GlowTimer = 0;
                }
            }
            if (RedeConfigClient.Instance.CameraLockDisable)
                return;
            float zoomAmt = player.RedemptionScreen().customZoom;
            if (zoomAmt <= 1 || Main.netMode == NetmodeID.Server)
                return;

            VignettePlayer vignettePlayer = player.GetModPlayer<VignettePlayer>();
            vignettePlayer.SetVignette(0f, 400, zoomAmt - 1, Color.Black, NPC.Center);
        }
        public override bool CheckActive()
        {
            return !Main.LocalPlayer.InModBiome<RuinedKingdomBiome>();
        }
        private bool GlowActive;
        private float GlowTimer;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D parts = Request<Texture2D>(Texture + "_Parts").Value;
            spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(drawColor), 0, NPC.frame.Size() / 2, NPC.scale, 0, 0);
            for (int i = 0; i < 3; i++)
            {
                spriteBatch.Draw(parts, NPC.Center + RedeHelper.Spread(NPC.ai[2] * 2) - screenPos, parts.Frame(1, 3, 0, i), NPC.GetAlpha(drawColor), 0, NPC.frame.Size() / 2, NPC.scale, 0, 0);
            }
            return false;
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (GlowActive)
            {
                Vector2 position = NPC.Center - screenPos - new Vector2(19, 15);
                RedeDraw.DrawEyeFlare(spriteBatch, ref GlowTimer, position, Color.LightGoldenrodYellow * .7f, NPC.rotation, .4f, 0);
                RedeDraw.DrawEyeFlare(spriteBatch, ref GlowTimer, position, Color.Yellow, -NPC.rotation, .3f, 0);
                RedeDraw.DrawEyeFlare(spriteBatch, ref GlowTimer, position, Color.LightGoldenrodYellow * .4f, NPC.rotation, .4f + (GlowTimer / 50), 0);
                RedeDraw.DrawEyeFlare(spriteBatch, ref GlowTimer, position, Color.Yellow, -NPC.rotation, .2f + (GlowTimer / 50), 0);
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
}