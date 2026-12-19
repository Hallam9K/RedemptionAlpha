using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using System;
using System.Net;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    public class EmeraldKnight_MagicChain : ModNPC
    {
        public enum ActionState
        {
            Start,
            Idle
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 120000;
            NPC.damage = 0;
            NPC.defense = 78;
            NPC.knockBackResist = 0;
            NPC.width = 40;
            NPC.height = 40;
            NPC.SpawnWithHigherTime(30);
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.netAlways = true;
            NPC.HitSound = CustomSounds.ChainHit;
            NPC.DeathSound = CustomSounds.ChainHit;
            NPC.behindTiles = true;
            NPC.ShowNameOnHover = true;
        }
        public override bool PreKill()
        {
            // If both chains on a side are broken, break the other side's chains
            bool foundOtherChain = false;
            foreach (NPC chain in Main.ActiveNPCs)
            {
                if (chain.type != Type || chain.whoAmI == NPC.whoAmI)
                    continue;

                if (TimerRand is 0 or 1)
                {
                    if (chain.ai[2] is 1 or 0)
                    {
                        foundOtherChain = true;
                        break;
                    }
                }
                else if (TimerRand is 2 or 3)
                {
                    if (chain.ai[2] is 3 or 2)
                    {
                        foundOtherChain = true;
                        break;
                    }
                }
            }
            if (!foundOtherChain)
            {
                foreach (NPC chain in Main.ActiveNPCs)
                {
                    if (chain.type != Type || chain.whoAmI == NPC.whoAmI)
                        continue;

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        chain.StrikeInstantKill();
                }
            }
            return base.PreKill();
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        private static float X(float t, float x0, float x1, float x2, float x3)
        {
            return (float)(
                x0 * Math.Pow(1 - t, 3) +
                x1 * 3 * t * Math.Pow(1 - t, 2) +
                x2 * 3 * Math.Pow(t, 2) * (1 - t) +
                x3 * Math.Pow(t, 3)
            );
        }

        private static float Y(float t, float y0, float y1, float y2, float y3)
        {
            return (float)(
                y0 * Math.Pow(1 - t, 3) +
                y1 * 3 * t * Math.Pow(1 - t, 2) +
                y2 * 3 * Math.Pow(t, 2) * (1 - t) +
                y3 * Math.Pow(t, 3)
            );
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SightDust>());

            // All this for a drop of dust...
            if (NPC.ai[3] < 0)
                return;
            NPC head = Main.npc[(int)NPC.ai[3]];

            Vector2 startingPos = head.Center;
            Vector2 endPoints = NPC.Center;
            Vector2 c1 = (head.Center + NPC.Center + new Vector2(TimerRand is 0 or 1 ? -20 : 20, 0)) / 2 + new Vector2(0, 40 + (int)(Math.Sin(NPC.localAI[0] / 20) * (10 + NPC.localAI[1])));
            Vector2 c2 = (head.Center + NPC.Center + new Vector2(TimerRand is 0 or 1 ? -50 : 50, 0)) / 2 + new Vector2(0, 10 + (int)(Math.Sin(NPC.localAI[0] / 20) * (10 + NPC.localAI[1])));
            float chainsPerUse = 0.038f;
            float rotDis = 0;
            for (float i = 0; i <= 1; i += chainsPerUse)
            {
                if (i == 0)
                    continue;
                Vector2 distBetween = new(X(i, startingPos.X, c1.X, c2.X, endPoints.X) - X(i - chainsPerUse, startingPos.X, c1.X, c2.X, endPoints.X),
                Y(i, startingPos.Y, c1.Y, c2.Y, endPoints.Y) - Y(i - chainsPerUse, startingPos.Y, c1.Y, c2.Y, endPoints.Y));
                float projTrueRotation = distBetween.ToRotation() - (float)Math.PI / 2 + rotDis;
                Vector2 position = new(X(i, startingPos.X, c1.X, c2.X, endPoints.X), Y(i, startingPos.Y, c1.Y, c2.Y, endPoints.Y));

                Dust.NewDust(position + NPC.velocity, 12, 12, DustType<SightDust>());
            }
        }
        public Vector2 vector;
        public override void AI()
        {
            NPC head = Main.npc[(int)NPC.ai[3]];
            if (!head.active || head.type != NPCType<EmeraldKnight_Head>())
            {
                NPC.active = false;
                return;
            }
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();

            if (NPC.DespawnHandler(1))
                return;

            switch (AIState)
            {
                case ActionState.Start:
                    var vector = TimerRand switch
                    {
                        1 => new Vector2(1552.5f + SoullessArea.Offset.X, 852.5f + SoullessArea.Offset.Y) * 16,
                        2 => new Vector2(1573.5f + SoullessArea.Offset.X, 852.5f + SoullessArea.Offset.Y) * 16,
                        3 => new Vector2(1579.5f + SoullessArea.Offset.X, 854.5f + SoullessArea.Offset.Y) * 16,
                        _ => new Vector2(1546.5f + SoullessArea.Offset.X, 854.5f + SoullessArea.Offset.Y) * 16,
                    };
                    if (NPC.DistanceSQ(vector) < 4 * 4)
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            int d = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SightDust>(), Scale: Main.rand.NextFloat(.8f, 1.4f));
                            Main.dust[d].velocity *= 2;
                            Main.dust[d].noGravity = true;
                        }
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.ChainHit with { Volume = 2, Pitch = -.2f }, NPC.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 15;
                        NPC.Center = vector;
                        NPC.localAI[0] += 40;
                        NPC.localAI[1] = 20;
                        NPC.velocity *= 0;
                        AIState = ActionState.Idle;
                        NPC.dontTakeDamage = false;
                        NPC.netUpdate = true;
                        if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                            NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                    }
                    else
                        NPC.Move(vector, 30, 1);
                    break;
                case ActionState.Idle:
                    break;
            }
            NPC.localAI[0] += NPC.localAI[1] + 1;
            if (NPC.localAI[1] > 0)
                NPC.localAI[1]--;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            NPC head = Main.npc[(int)NPC.ai[3]];
            RedeHelper.DrawBezier(spriteBatch, texture, "", NPC.GetAlpha(Color.White with { A = 0 }), head.Center, NPC.Center, (head.Center + NPC.Center + new Vector2(TimerRand is 0 or 1 ? -20 : 20, 0)) / 2 + new Vector2(0, 40 + (int)(Math.Sin(NPC.localAI[0] / 20) * (10 + NPC.localAI[1]))), (head.Center + NPC.Center + new Vector2(TimerRand is 0 or 1 ? -50 : 50, 0)) / 2 + new Vector2(0, 10 + (int)(Math.Sin(NPC.localAI[0] / 20) * (10 + NPC.localAI[1]))), 0.038f, 0);
            return false;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
}