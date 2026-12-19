using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Keeper
{
    [AutoloadBossHead]
    public class KeeperSpirit : Keeper
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 100; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 3);
                    Main.dust[dustIndex].velocity *= 4f;
                }
            }
        }
        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedKeeper, -1);
        }
        public override bool PreAI()
        {
            switch (AIState)
            {
                case ActionState.Soulless:
                    TargetPlayerByDefault();
                    SetPlayerTarget();
                    Player player = GetPlayerTarget();

                    if (NPC.DespawnHandler(1))
                        return false;
                    NPC.LookAtEntity(player);

                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 1200, 2400, 0);
                    player.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(player.RedemptionScreen().ScreenShakeIntensity, 5);

                    NPC.velocity *= 0f;
                    if (AITimer++ == 1)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Shriek, NPC.position);

                        NPC.dontTakeDamage = true;
                        NPC.netUpdate = true;
                    }
                    if (AITimer < 120)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            Vector2 vector;
                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                            vector.X = (float)(Math.Sin(angle) * 100);
                            vector.Y = (float)(Math.Cos(angle) * 100);
                            Dust dust2 = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustID.AncientLight, Scale: 2f)];
                            dust2.noGravity = true;
                            dust2.velocity = -NPC.DirectionTo(dust2.position) * 5f;
                        }
                    }
                    if (AITimer > 120)
                    {
                        for (int k = 0; k < 6; k++)
                        {
                            Vector2 vector;
                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                            vector.X = (float)(Math.Sin(angle) * 100);
                            vector.Y = (float)(Math.Cos(angle) * 100);
                            Dust dust2 = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustType<VoidFlame>(), Scale: 3f)];
                            dust2.noGravity = true;
                            dust2.velocity = -NPC.DirectionTo(dust2.position) * 10f;
                        }
                    }
                    if (AITimer > 200)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise, NPC.position);
                        for (int i = 0; i < 30; i++)
                            RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(10), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));
                        for (int i = 0; i < 50; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 3f);
                            Main.dust[dustIndex].velocity *= 6f;
                        }
                        if (RedeQuest.shadesoulVar < 3 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeQuest.shadesoulVar = 3;
                            RedeQuest.SyncData();
                        }
                        NPC.SetDefaults(NPCType<Keeper_Soulless>());
                        NPC.netUpdate = true;
                    }
                    return false;
            }
            return true;
        }
        public override bool CheckDead() => true;
        public override void FindFrame(int frameHeight)
        {
            if (Main.netMode != NetmodeID.Server)
                NPC.frame.Width = TextureAssets.Npc[NPC.type].Width() / 2;
            if (AIState is ActionState.Attacks && ID == 0 && AITimer >= 200)
                return;
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 5 * frameHeight)
                    NPC.frame.Y = 0 * frameHeight;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;

            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(Color.LightSkyBlue) * 0.5f, oldrot[i], NPC.frame.Size() / 2, (NPC.scale * 2) + 0.1f, effects, 0);
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White) * 0.5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 2, effects, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }
    }
}
