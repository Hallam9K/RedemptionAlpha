using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class SunkenCaptain_SS : SSBase
    {
        public enum ActionState
        {
            Idle,
            Alert,
            SoulMove = 10
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            ElementID.NPCArcane[Type] = true;
            ElementID.NPCWater[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.width = 44;
            NPC.height = 56;
            NPC.damage = 66;
            NPC.defense = 0;
            NPC.lifeMax = 1500;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath52;
            NPC.knockBackResist = 0.2f;
            NPC.Redemption().visionRange = 1800;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Water] *= .5f;
            CooldownTime = 40 * 30;
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }
        private int runCooldown;
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];

            Entity attacker = Attacker();
            NPC.LookByVelocity();

            switch (AIState)
            {
                case ActionState.Idle:
                    BaseAI.AIFloater(NPC, player, ref NPC.localAI, true, .2f * GetMoveSpeed(), 2);
                    SightCheck();
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 380))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Idle;
                        break;
                    }

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPC.DamageAnyAttackers(0, 4);

                    int npcCount = 0;
                    foreach (NPC _ in Main.ActiveNPCs)
                        npcCount++;

                    if (npcCount < 100)
                    {
                        if (AITimer++ >= 60 * (NPC.CountNPCS(NPCType<SunkenDeckhand_SS>()) + NPC.CountNPCS(NPCType<SunkenParrot_SS>())))
                        {
                            int type = NPCType<SunkenDeckhand_SS>();
                            if (Main.rand.NextBool())
                                type = NPCType<SunkenParrot_SS>();
                            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type, ai2: NPC.whoAmI, ai3: NPC.ai[3]);
                            AITimer = 0;
                        }
                    }

                    BaseAI.AIFloater(NPC, player, ref NPC.localAI, true, .2f * GetMoveSpeed(), 2);
                    break;
                case ActionState.SoulMove:
                    SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, yOffset: 4, noTileCollide: true, flying: true);
                    break;
            }
            if (Main.netMode != NetmodeID.Server)
            {
                Vector2 val = RedeHelper.RandAreaInEntity(NPC) + RedeHelper.Spread(60);
                int goreType = Main.rand.Next(1202, 1205);
                float s = 1f;
                if (goreType is 1202)
                    s = 2f;
                float scale = s + Main.rand.NextFloat() * 1.6f;
                Vector2 position5 = val + new Vector2(0f, -18f);
                Vector2 velocity = Main.rand.NextVector2Circular(0.7f, 0.25f) * 0.4f + Main.rand.NextVector2CircularEdge(1f, 0.4f) * 0.1f;
                velocity *= 2;
                velocity.Y = 0;
                Gore.NewGorePerfect(NPC.GetSource_FromAI(), position5, velocity, goreType, scale);
            }
            if (AIState is not ActionState.SoulMove)
            {
                if (NoSpiritEffect(NPC))
                    NPC.alpha = 0;
                else
                {
                    NPC.alpha += Main.rand.Next(-10, 11);
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 0, 30);
                }
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 3 * frameHeight)
                    NPC.frame.Y = 0;
            }
            NPC.rotation = NPC.velocity.X * 0.05f;
        }

        public void SightCheck()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = GetNearestNPC(NPC);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && (NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, false) || gotNPC == player.MinionAttackTargetNPC))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool noSpiritEffect = NoSpiritEffect(NPC);
            Color color = noSpiritEffect ? drawColor : Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(0.8f, 1.8f));
        }
        public override bool CanHitNPC(NPC target) => !NPC.friendly && AIState == ActionState.Alert;
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit,
                        NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 2);
                    Main.dust[dust].velocity *= 5f;
                    Main.dust[dust].noGravity = true;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, 0, 0, Scale: 2);

            if (AIState is ActionState.Idle)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
    }
}