using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class CagedSoul : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 48;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.lifeMax = 10000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.lavaImmune = true;
            NPC.knockBackResist = 0.0f;
            NPC.aiStyle = -1;
            NPC.alpha = 0;
            NPC.noGravity = true;
        }
        public override bool CheckActive() => !NPC.AnyNPCs(NPCType<Warden>()) && !NPC.AnyNPCs(NPCType<Warden_Echo>());
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, NPC.Opacity, NPC.Opacity, NPC.Opacity);
            if (!NPC.AnyNPCs(NPCType<Warden>()) && !NPC.AnyNPCs(NPCType<Warden_Echo>()))
            {
                NPC.active = false;
                return;
            }

            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
            {
                NPC.TargetClosest(true);
            }
            NPC.frameCounter++;
            if (NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += 50;
                if (NPC.frame.Y >= 400)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y = 0;
                }
            }
            ballFlare += Main.rand.NextFloat(-.1f, .1f);
            ballFlare = MathHelper.Clamp(ballFlare, .5f, .7f);
        }
        public float drawTimer;
        private float ballFlare;
        private Asset<Texture2D> glow;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            Texture2D bigFlareAni = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
            Vector2 flareOrigin = new(bigFlareAni.Width / 2f, bigFlareAni.Height / 2f);
            Main.EntitySpriteDraw(bigFlareAni, NPC.Center - screenPos, null, NPC.GetAlpha(Color.GhostWhite) * ballFlare, 0, flareOrigin, NPC.scale * ballFlare, 0, 0);

            RedeDraw.DrawTreasureBagEffect(spriteBatch, texture.Value, ref drawTimer, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(RedeColor.COLOR_GLOWPULSE), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects);
            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            spriteBatch.Draw(glow.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 20; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurificationPowder, 0f, 0f, 100, default, 4f);
                    Main.dust[dustIndex].velocity *= 15f;
                }
                if (NPC.ai[0] < 0)
                    return;
                Player player = Main.player[(int)NPC.ai[0]];
                player.Heal((int)(player.statLifeMax2 * .1f));
                SoundEngine.PlaySound(SoundID.Item4, player.position);
                for (int k = 0; k < 20; k++)
                {
                    Vector2 dustVector;
                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                    dustVector.X = (float)(Math.Sin(angle) * 50);
                    dustVector.Y = (float)(Math.Cos(angle) * 50);
                    RedeParticleManager.CreateSpiritParticle(player.Center + dustVector, Vector2.Zero, 2f, Main.rand.Next(20, 30));

                    Vector2 dustVector2;
                    double angle2 = Main.rand.NextDouble() * 2d * Math.PI;
                    dustVector2.X = (float)(Math.Sin(angle2) * 50);
                    dustVector2.Y = (float)(Math.Cos(angle2) * 50);
                    RedeParticleManager.CreateSpiritParticle(NPC.Center + dustVector2, Vector2.Zero, 2f, Main.rand.Next(20, 30));
                }
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
    }
}