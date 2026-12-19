using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class Demon_SS : SSBase
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.Demon;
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
            Main.npcFrameCount[NPC.type] = 5;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Demon);
            ElementID.NPCFire[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.width = 52;
            NPC.height = 52;
            NPC.damage = 32;
            NPC.defense = 8;
            NPC.lifeMax = 240;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit21;
            NPC.DeathSound = SoundID.NPCDeath24;
            NPC.knockBackResist = 0.8f;
            NPC.Redemption().visionRange = 1200;
            Infernal = true;
            CooldownTime = 15 * 60;
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(NPCID.Demon);
        }
        private int runCooldown;
        public override void OnSpawn(IEntitySource source)
        {
            TimerRand = Main.rand.Next(80, 120);
        }
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            if (Main.rand.NextBool(3500) && !Main.dedServ)
                SoundEngine.PlaySound(new SoundStyle("Terraria/Sounds/Zombie_" + Main.rand.Next(26, 30)), NPC.position);

            switch (AIState)
            {
                case ActionState.Idle:
                    BaseAI.AIFlier(NPC, player, ref NPC.ai[1], true, .05f, .02f, canBeBored: false);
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

                    NPC.DamageAnyAttackers(0, 5);

                    if (AITimer++ >= 110 && AITimer % 40 == 0 && NPC.Sight(attacker, -1, false, true) && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        SoundEngine.PlaySound(SoundID.Item8, NPC.position);
                        int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(attacker.Center + (attacker.velocity * 30)) * 2, ProjectileID.DemonScythe, (int)(42 * player.GetTotalDamage(DamageClass.Summon).Additive), 5, Main.myPlayer);
                        Main.projectile[p].DamageType = DamageClass.Summon;
                        Main.projectile[p].usesIDStaticNPCImmunity = true;
                        Main.projectile[p].idStaticNPCHitCooldown = 10;
                        Main.projectile[p].Redemption().FromMinion = true;
                    }
                    if (AITimer >= 300)
                    {
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }

                    BaseAI.AIFlier(NPC, attacker, ref NPC.ai[2], true, .1f * GetMoveSpeed(), .04f * GetMoveSpeed());
                    break;
                case ActionState.SoulMove:
                    SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, yOffset: 4, infernal: true, noTileCollide: true, flying: true);
                    break;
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
            float overlapVelocity = 0.1f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC other = Main.npc[i];

                if (i != NPC.whoAmI && other.active && other.type == NPC.type && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width)
                {
                    if (NPC.position.X < other.position.X)
                        NPC.velocity.X -= overlapVelocity;
                    else
                        NPC.velocity.X += overlapVelocity;

                    if (NPC.position.Y < other.position.Y)
                        NPC.velocity.Y -= overlapVelocity;
                    else
                        NPC.velocity.Y += overlapVelocity;
                }
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 4 * frameHeight)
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
            if (gotNPC != -1 && (NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true) || gotNPC == player.MinionAttackTargetNPC))
            {
                SoundEngine.PlaySound(SoundID.Zombie26, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                AITimer = Main.rand.Next(0, 61);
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
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.InfernalWispDye);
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
                    int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.InfernoFork,
                        NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 2);
                    Main.dust[dust].velocity *= 5f;
                    Main.dust[dust].noGravity = true;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.InfernoFork, 0, 0, Scale: 2);

            if (AIState is ActionState.Idle)
            {
                SoundEngine.PlaySound(SoundID.Zombie27, NPC.position);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
    }
}