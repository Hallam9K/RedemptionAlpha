using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class SunkenParrot_SS : SSBase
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
            NPC.height = 40;
            NPC.damage = 60;
            NPC.defense = 0;
            NPC.lifeMax = 100;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit46;
            NPC.DeathSound = SoundID.NPCDeath48;
            NPC.knockBackResist = 0.8f;
            NPC.alpha = 255;
            NPC.Redemption().visionRange = 1800;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Water] *= .5f;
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
            NPC host = Main.npc[(int)NPC.ai[2]];
            if (!host.active || host.ModNPC is not SunkenCaptain_SS)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.StrikeInstantKill();
                return;
            }

            Entity attacker = Attacker();
            NPC.LookByVelocity();

            switch (AIState)
            {
                case ActionState.Idle:
                    BaseAI.AIFlier(NPC, player, ref NPC.ai[1], true, .1f * GetMoveSpeed(), .04f * GetMoveSpeed(), canBeBored: false);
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

                    NPC.DamageAnyAttackers(0, 3);

                    BaseAI.AIFlier(NPC, attacker, ref NPC.ai[1], true, 0.1f * GetMoveSpeed(), 0.04f * GetMoveSpeed(), maxSpeedX: 6);
                    break;
                case ActionState.SoulMove:
                    SoulMoveState(NPC, ref NPC.ai[0], player, ref NPC.ai[1], ref runCooldown, yOffset: 4, noTileCollide: true, flying: true);
                    break;
            }
            if (AIState is not ActionState.SoulMove)
            {
                if (NPC.alpha > 30)
                    NPC.alpha -= 2;
                else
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