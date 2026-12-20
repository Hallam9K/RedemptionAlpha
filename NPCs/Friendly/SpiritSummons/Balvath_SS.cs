using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Helpers;
using Redemption.NPCs.Bastion.Balvath;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class Balvath_SS : Balvath_DHN
    {
        public override string Texture => "Redemption/NPCs/Bastion/Balvath/Balvath_DHN";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 7;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 500;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);
            ElementID.NPCFire[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 74;
            NPC.damage = 960;
            NPC.defense = 140;
            NPC.lifeMax = 16500;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.lavaImmune = true;

            NPC.Redemption().visionRange = 1400;

            NPC.friendly = true;
            NPC.Redemption().spiritSummon = true;
            NPC.Redemption().infernalSpiritSummon = true;
            NPC.Redemption().EvEDamageScale = 1;

            HornType = ChooseHorn();
            BeardType = ChooseBeard();
            ClothType = ChooseClothing();

            SetFrameCounts(10, 0, 3, 3);
            SetOrigins(new(-3, 2), new(1, 13), new(-5, -12), new(-3, -19));
            ChooseWeapon();

            tailChain = new BalvathTailPhys();
        }
        public override bool CanChat() => false;
        public override bool CheckActive() => false;
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) { }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) { }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[(int)NPC.ai[3]];
            if (player.RedemptionPlayerBuff().cruxSummonClass)
                ApplyWhipEffect(NPC, target, ref modifiers);
        }

        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }
        private static IPhysChain tailChain;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.InfernoFork, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.InfernoFork);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        public override bool SpecialNPCTargets(NPC target) => !target.friendly;

        private int runCooldown;
        public override void SafeAI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();

            SSBase.SpiritBasicAI(NPC, player, true);

            NPC.LookByVelocity();
            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.7f;
                    if (NPC.velocity.X > -0.1f && NPC.velocity.X < 0.1f)
                        NPC.velocity.X = 0f;
                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(20);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    SightCheck();
                    break;

                case ActionState.Wander:
                    SightCheck();

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 280);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, .9f * GetMoveSpeed(), 12, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    SightCheck(true);
                    if (NPC.ThreatenedCheck(ref runCooldown, 300) || NPC.HasPlayerTarget)
                    {
                        runCooldown = 0;
                        TimerRand = Main.rand.Next(120, 240);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    if (MiscHelper.CheckCircularCollision(NPC.Center, NPCID.Sets.DangerDetectRange[Type], attacker.Hitbox))
                    {
                        NPC.LookAtEntity(attacker);
                        ChooseMoveForBackWeapon(attacker);
                        ChooseMoveForFrontWeapon(attacker);
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);

                    float dist = 0;
                    if (Weapon[0] != null)
                        dist = Weapon[0].AttackDistance;
                    NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + dist) * NPC.RightOfDir(attacker), 0), 0.2f, 3f * GetMoveSpeed(), 16, 30, NPC.Center.Y > attacker.Center.Y, attacker);

                    break;
                case ActionState.SoulMove:
                    SSBase.SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, ref moveTo, 1, 1.5f, 20, true);
                    break;
            }

            if (AIState is not ActionState.SoulMove)
            {
                if (SSBase.NoSpiritEffect(NPC))
                    NPC.alpha = 0;
                else
                {
                    NPC.alpha += Main.rand.Next(-10, 11);
                    NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 0, 30);
                }
            }

            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldPos[0] = NPC.Center;

            FindFrame();
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = tailChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainOffset[0] = new Vector2(-3f * NPC.spriteDirection, 4f);
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;
        }
        private void SightCheck(bool focused = false)
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = SSBase.GetNearestNPC(NPC);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), false, true))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public override bool PreKill()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            SSBase.AddCruxCooldown(player, 30 * 60);
            return base.PreKill();
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => 0;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool noSpiritEffect = SSBase.NoSpiritEffect(NPC);
            Color color = noSpiritEffect ? drawColor : Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.InfernalWispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            int bobOffset = LegsFrame switch
            {
                1 or 3 or 4 or 8 or 9 => -2,
                _ => 0,
            };
            int bobOffset2 = LegsFrame switch
            {
                5 or 10 => -2,
                3 or 8 => 2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldRotationOffset();
            SetHeldOffset();
            SetBodyParams(new Vector2(4, 5 + bobOffset), new Rectangle(0, (BodyFrame * 42) + 112, 42, 42));
            SetHeadParams(new Vector2(-4, -28 + bobOffset2), new Rectangle(0, HeadFrame * 28, 42, 28));
            SetLegsParams(new Rectangle(68, LegsFrame * 40, 42, 40));
            SetArmsParams(
                new Vector2(4, -16 + bobOffset2), new Rectangle(0, (ArmsFrame[0] * 40) + 238, 34, 40),
                new Vector2(-16, -16 + bobOffset2), new Rectangle(34, (ArmsFrame[1] * 40) + 238, 34, 40));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, screenPos, NPC.GetAlpha(color) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i]);
                }
            }

            DrawDynamicNPC(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(color), pos, NPC.rotation);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
    }
}