using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.NPCs.Templar;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class AnglonTemplar_SS : AnglonTemplar_DHN
    {
        public override string Texture => "Redemption/NPCs/Templar/AnglonTemplar_DHN";
        public enum ActionState2
        {
            Idle,
            Wander,
            Alert,
            SoulMove = 10
        }
        public ActionState2 AIState2
        {
            get => (ActionState2)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 200;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.width = 26;
            NPC.height = 46;
            NPC.damage = 600;
            NPC.defense = 80;
            NPC.lifeMax = 8000;
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.PlayerKilled with { Pitch = .1f };
            NPC.lavaImmune = true;

            NPC.Redemption().visionRange = 1400;
            NPC.Redemption().spiritSummon = true;
            NPC.Redemption().EvEDamageScale = 1;

            SetFrameCounts(14, 3, 3, 3);
            SetOrigins(new(0, 7), new(2, 6), new(-1, -6), new(2, -15));

            ChooseHair();
            ChooseHelm();
            if (NPC.IsABestiaryIconDummy)
                ChooseWeapon();
        }
        public override bool NeedSaving() => false;
        public override bool CanChat() => false;
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) { }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) { }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[(int)NPC.ai[3]];
            if (player.RedemptionPlayerBuff().cruxSummonClass)
                ApplyWhipEffect(NPC, target, ref modifiers);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 50; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 2);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);

            if (AIState2 is ActionState2.Idle or ActionState2.Wander)
            {
                AITimer = 0;
                AIState2 = ActionState2.Alert;
            }
        }

        public override bool SpecialNPCTargets(NPC target) => !target.friendly;
        public override bool BlacklistNPCTargets(NPC target) => false;

        private int runCooldown;
        public override void SafeAI()
        {
            if (Weapon[0] == null || Weapon[1] == null)
                ChooseWeapon();

            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();

            SSBase.SpiritBasicAI(NPC, player);

            NPC.LookByVelocity();
            NPC.spriteDirection = NPC.direction;
            switch (AIState2)
            {
                case ActionState2.Idle:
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
                        AIState2 = ActionState2.Wander;
                        NPC.netUpdate = true;
                    }

                    SightCheck();
                    break;

                case ActionState2.Wander:
                    SightCheck();

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 280);
                        AIState2 = ActionState2.Idle;
                        NPC.netUpdate = true;
                    }
                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, .9f * GetMoveSpeed(), 12, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState2.Alert:
                    SightCheck(true);
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 4, 1800) || NPC.HasPlayerTarget)
                    {
                        runCooldown = 0;
                        TimerRand = Main.rand.Next(120, 240);
                        AIState2 = ActionState2.Idle;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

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
                    NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + Weapon[0].AttackDistance) * NPC.RightOfDir(attacker), 0), 0.2f, 5f * GetMoveSpeed(), 16, 16, NPC.Center.Y > attacker.Center.Y, attacker);

                    break;
                case ActionState2.SoulMove:
                    SSBase.SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, ref moveTo, 1, 1.5f, 20);
                    break;
            }

            if (AIState2 is not ActionState2.SoulMove)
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

        private new void SightCheck(bool focused = false)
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
                AIState2 = ActionState2.Alert;
                NPC.netUpdate = true;
            }
        }

        public override bool CheckDead() => true;
        public override bool PreKill()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            SSBase.AddCruxCooldown(player, 25 * 60);
            return base.PreKill();
        }
        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(1.4f, 2.2f));
        }

        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool noSpiritEffect = SSBase.NoSpiritEffect(NPC);
            Color color = noSpiritEffect ? drawColor : Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            int skinX = SkinType switch
            {
                1 => 114,
                2 => 150,
                _ => 0,
            };

            int bobOffset = LegsFrame switch
            {
                3 or 4 or 5 or 10 or 11 or 12 => -2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldOffset();
            SetHeldRotationOffset();

            SetBodyParams(new Vector2(0, 9 + bobOffset), new Rectangle(0, (BodyFrame * 16) + 80, 38, 16));
            SetHeadParams(new Vector2(-2, -11), new Rectangle(skinX, HeadFrame * 20, 38, 20));
            SetLegsParams(new Rectangle(38, LegsFrame * 20, 38, 20));
            SetArmsParams(
                new Vector2(3, -11), new Rectangle(18 + skinX, (ArmsFrame[0] * 22) + 128, 18, 22),
                new Vector2(-11, -11), new Rectangle(skinX, (ArmsFrame[1] * 22) + 128, 18, 22));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.GetAlpha(color) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i]);
                }
            }
            DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.ColorTintedAndOpacity(color), pos, NPC.rotation);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
    }
}