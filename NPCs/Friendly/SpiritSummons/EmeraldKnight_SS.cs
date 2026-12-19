using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.Kingdom.Alrok;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class EmeraldKnight_SS : SSBase
    {
        public override string Texture => "Redemption/NPCs/Kingdom/Alrok/EmeraldKnight";
        public enum ActionState
        {
            Idle,
            Alert,
            Slash,
            SpinnySlash,
            FakeDeath,
            SoulMove = 10
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float TimerRand2 => ref NPC.localAI[0];

        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 45000;
            NPC.damage = 1700;
            NPC.defense = 78;
            NPC.knockBackResist = 0f;
            NPC.width = 28;
            NPC.height = 40;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.behindTiles = true;
            NPC.Redemption().visionRange = 1800;
            NPC.Redemption().spiritSummonBoss = true;
            CooldownTime = 180 * 60;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .95f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Blood] *= 1.2f;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 40; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 2);
                    Main.dust[dustIndex].velocity *= .5f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);
            if (AIState is ActionState.Idle)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(3f, 4f));
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(TimerRand2);
            writer.Write(FirstDeath);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            TimerRand2 = reader.ReadSingle();
            FirstDeath = reader.ReadBoolean();
        }

        private int runCooldown;
        private bool FirstDeath;

        public Vector2 vector;
        public int aniType;
        private bool parried;
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();

            Rectangle SlashHitbox = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 110 : NPC.Center.X), (int)(NPC.Center.Y - 36), 110, 70);

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    NPC.LookAtEntity(player);

                    if (aniType != 1)
                        SwapAnimation(1);

                    SightCheck();
                    break;
                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 380) || NPC.HasPlayerTarget || !NPC.HasValidTarget)
                    {
                        runCooldown = 0;
                        AIState = ActionState.Idle;
                        break;
                    }
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true, headOffset: 20))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 10;

                    if (aniType != 1)
                        SwapAnimation(1);

                    NPC.LookAtEntity(attacker);

                    if (AITimer++ > 10 && NPC.velocity.Y == 0)
                    {
                        NPC.noTileCollide = false;
                        NPC.noGravity = false;
                        NPC.velocity.X = 0;
                        AIState = Main.rand.NextBool(7) ? ActionState.SpinnySlash : ActionState.Slash;
                        AITimer = 0;
                        TimerRand = 0;
                        TimerRand2 = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Slash:
                    if ((NPC.ThreatenedCheck(ref runCooldown, 380) && AITimer < 185) || attacker == null || NPC.HasPlayerTarget)
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        break;
                    }
                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 12, attacker.Center.Y);

                    #region Slash
                    if (NPC.DistanceSQ(attacker.Center) >= 200 * 200)
                    {
                        if (AITimer == 0)
                        {
                            NPC.velocity = RedeHelper.GetArcVel(NPC, attacker.Center, .3f, 40, maxXvel: 10);
                        }
                        if (AITimer < 10)
                        {
                            NPC.velocity.X = RedeHelper.GetArcVel(NPC, attacker.Center, .3f, 40, maxXvel: 10).X;
                        }
                        if (AITimer > 30 && NPC.velocity.Y == 0)
                        {
                            SwapAnimation(1);
                            AITimer = -1;
                        }
                    }
                    AITimer++;
                    if (AITimer < 180)
                    {
                        NPC.LookAtEntity(attacker);
                    }
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (AITimer == 180 || (AITimer < 180 && NPC.DistanceSQ(attacker.Center) < 200 * 200 && NPC.Center.Y < attacker.Bottom.Y + 20 && NPC.Center.Y > attacker.Top.Y - 20))
                    {
                        AITimer = 181;
                        SwapAnimation(2);
                    }

                    int damage = NPC.RedemptionNPCBuff().disarmed ? (int)(NPC.damage * .75f) : NPC.damage;
                    if (AITimer == 185)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slice5, NPC.position);
                        NPC.velocity.X += 8 * NPC.spriteDirection;
                        Shoot(NPC.Center - new Vector2(-43 * NPC.spriteDirection, 15), ProjectileType<EmeraldKnight_SlashWave_SS>(), damage, new Vector2((20 + Math.Abs(NPC.velocity.X)) * NPC.spriteDirection, 0), SoundID.DD2_PhantomPhoenixShot);
                    }

                    if (AITimer > 200)
                    {
                        NPC.velocity.X *= .7f;
                    }

                    if (NPC.frame.Y is 1 && aniType is 2)
                    {
                        if (NPC.frameCounter == 0)
                            parried = false;
                        ProjHelper.SwordClashFriendly(SlashHitbox, NPC, ref parried);
                    }
                    if (aniType is 2 && AITimer >= 200)
                        SwapAnimation(1);

                    if (AITimer >= 210 && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        SwapAnimation(1);
                        AIState = ActionState.Alert;
                    }
                    #endregion
                    break;
                case ActionState.SpinnySlash:
                    if (NPC.ThreatenedCheck(ref runCooldown, 380) || NPC.HasPlayerTarget)
                    {
                        NPC.noGravity = false;
                        runCooldown = 0;
                        AIState = ActionState.Idle;
                        break;
                    }
                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 12, attacker.Center.Y);

                    #region Spinny Slash
                    switch (TimerRand2)
                    {
                        default:
                            if (NPC.velocity.Y == 0)
                                NPC.velocity.X = 0;

                            if (AITimer++ == 0)
                            {
                                NPC.velocity = RedeHelper.GetArcVel(NPC, attacker.Center, .3f, 8, maxXvel: 10);
                            }

                            if ((AITimer >= 60 || NPC.DistanceSQ(attacker.Center) < 400 * 400) && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                AITimer = 0;
                                TimerRand2 = 1;
                            }
                            break;
                        case 1:
                            damage = NPC.RedemptionNPCBuff().disarmed ? (int)(NPC.damage * .75f) : NPC.damage;

                            if (AITimer++ == 0)
                            {
                                SwapAnimation(2);
                                SoundEngine.PlaySound(CustomSounds.NebSound2 with { Pitch = -.5f }, NPC.position);
                            }
                            if (AITimer < 125)
                                NPC.velocity.X = 0;
                            if (AITimer < 120)
                            {
                                NPC.frameCounter = 0;
                                NPC.LookAtEntity(attacker);
                            }

                            if (AITimer == 125)
                            {
                                NPC.velocity.Y -= 4;
                                NPC.noGravity = true;
                                SwapAnimation(5);
                            }

                            if (AITimer >= 125)
                            {
                                TimerRand += .1f;
                                if (AITimer < 240)
                                    NPC.Move(attacker.Center + new Vector2((float)Math.Sin(TimerRand) * 2, 0), 10, 30);

                                if (AITimer % 3 == 0 && AITimer < 240)
                                {
                                    float dir = (float)Math.Sin(TimerRand) * 40;

                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.Slice5, NPC.position);
                                    Shoot(NPC.Center - new Vector2(0, 15), ProjectileType<EmeraldKnight_SlashWave_SS>(), damage, new Vector2(dir, 0), SoundID.DD2_PhantomPhoenixShot, 1, Math.Abs(dir));
                                    Shoot(NPC.Center - new Vector2(0, 15), ProjectileType<EmeraldKnight_SlashWave_SS>(), damage, new Vector2(-dir, 0), SoundID.DD2_PhantomPhoenixShot, 2, Math.Abs(dir));
                                }
                                if (aniType is 5)
                                {
                                    if (NPC.frameCounter == 0)
                                        parried = false;
                                    ProjHelper.SwordClashFriendly(SlashHitbox, NPC, ref parried);
                                }
                                if (AITimer == 240)
                                {
                                    NPC.noGravity = false;
                                    NPC.LookByVelocity();
                                    NPC.velocity.X *= .9f;
                                    SwapAnimation(1);
                                }
                            }

                            if (AITimer >= 240 && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                SwapAnimation(1);
                                AIState = ActionState.Alert;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.FakeDeath:
                    NPC.frameCounter = 0;
                    CannotBeSoulTugged = true;

                    if (FirstDeath)
                    {
                        NPC.dontTakeDamage = false;
                        NPC.immortal = false;
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.StrikeInstantKill();
                        break;
                    }
                    if (BaseAI.HitTileOnSide(NPC, 3))
                    {
                        NPC.velocity.X = 0;
                        SwapAnimation(0);
                        if (AITimer-- <= 0)
                        {
                            NPC.life += NPC.lifeMax / 600;
                            if (NPC.life > NPC.lifeMax)
                                NPC.life = NPC.lifeMax;

                            if (NPC.life > NPC.lifeMax / 2)
                                shake = new Vector2(Main.rand.Next(-1, 2), 0);
                            if (NPC.life > (int)(NPC.lifeMax * .75f))
                                shake = new Vector2(Main.rand.Next(-2, 3), 0);
                            if (NPC.life > (int)(NPC.lifeMax * .9f))
                                shake = new Vector2(Main.rand.Next(-3, 4), 0);

                            if (NPC.life >= NPC.lifeMax)
                            {
                                CannotBeSoulTugged = false;
                                NPC.dontTakeDamage = false;
                                NPC.immortal = false;
                                NPC.velocity.Y -= 3;

                                FirstDeath = true;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    break;
                case ActionState.SoulMove:
                    if (CannotBeSoulTugged)
                    {
                        AIState = ActionState.FakeDeath;
                        break;
                    }
                    SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown);
                    break;
            }
            bool parryActive = false;
            if ((aniType is 2 or 4 && NPC.frame.Y is 1) || aniType is 5)
                parryActive = true;

            Main.LocalPlayer.Redemption().CreateParryWindow(SlashHitbox, ref parryActive);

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
        public override bool CheckDead()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            if (FirstDeath || !player.active || player.dead || !CheckActive(player))
            {
                NPC.dontTakeDamage = false;
                NPC.immortal = false;
                return true;
            }

            if (AIState is ActionState.FakeDeath)
            {
                NPC.life = 1;
                return false;
            }
            else
            {
                NPC.noGravity = false;
                NPC.velocity.X = 0;
                NPC.dontTakeDamage = true;
                NPC.life = 1;
                AITimer = 0;
                TimerRand = 0;
                TimerRand2 = 0;
                AIState = ActionState.FakeDeath;

                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                return false;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            headFrame = 2;
            switch (aniType)
            {
                case 0: // Kneel
                    NPC.spriteDirection = 1;
                    headFrame = 0;
                    NPC.rotation = 0;
                    NPC.frameCounter = 0;
                    NPC.frame.Y = 0;
                    break;
                case 1: // Idle
                    if (NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (++NPC.frameCounter >= 8)
                        {
                            NPC.frameCounter = 0;
                            if (++NPC.frame.Y >= 4)
                                NPC.frame.Y = 0;
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.05f;
                        NPC.frame.Y = 0;
                        HeadOffset = new Vector2(NPC.spriteDirection == -1 ? -13 : 3, 28);
                    }
                    break;
                case 2: // Slash
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 4)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 3: // Bounce
                    NPC.rotation = NPC.velocity.X * 0.05f;
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 6)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 4: // Wall Slash
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 4)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 5: // Speen
                    headFrame = 1;
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 2)
                            NPC.frame.Y = 0;
                    }
                    break;
            }
            if (!(aniType is 1 && NPC.velocity.Y != 0))
                HeadOffset = EmeraldKnight.SetHeadOffset(NPC, aniType);
        }
        private void SwapAnimation(int type = 0)
        {
            NPC.frameCounter = 0;
            NPC.frame.Y = 0;
            aniType = type;
        }
        private Vector2 shake;
        private Asset<Texture2D> head;
        private byte headFrame;
        private Vector2 HeadOffset;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawCenter = NPC.Center - new Vector2(0, 2);

            bool noSpiritEffect = NoSpiritEffect(NPC);
            Color color = noSpiritEffect ? drawColor : Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            int height;
            int y;

            switch (aniType)
            {
                default:
                    spriteBatch.Draw(texture.Value, drawCenter + new Vector2(9, 9) + shake - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, SpriteEffects.FlipHorizontally, 0f);
                    break;
                case 1:
                    if (NPC.velocity.Y == 0)
                    {
                        height = EmeraldKnight.idleAni.Value.Height / 4;
                        y = height * NPC.frame.Y;
                        spriteBatch.Draw(EmeraldKnight.idleAni.Value, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.idleAni.Value.Width, height)), NPC.ColorTintedAndOpacity(color), NPC.rotation, new Vector2(EmeraldKnight.idleAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    }
                    else
                    {
                        height = EmeraldKnight.bounceAni.Value.Height / 6;
                        y = height * NPC.frame.Y;
                        spriteBatch.Draw(EmeraldKnight.bounceAni.Value, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.bounceAni.Value.Width, height)), NPC.ColorTintedAndOpacity(color), NPC.rotation, new Vector2(EmeraldKnight.bounceAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    }
                    break;
                case 2:
                    height = EmeraldKnight.slashAni.Value.Height / 4;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(EmeraldKnight.slashAni.Value, drawCenter - new Vector2(0, 12) - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.slashAni.Value.Width, height)), NPC.ColorTintedAndOpacity(color), NPC.rotation, new Vector2(EmeraldKnight.slashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    if (NPC.frame.Y is 1 or 2)
                    {
                        height = EmeraldKnight.slashSlashAni.Value.Height / 2;
                        y = height * (NPC.frame.Y - 1);
                        spriteBatch.Draw(EmeraldKnight.slashSlashAni.Value, drawCenter + new Vector2(57 * NPC.spriteDirection, -12) - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.slashSlashAni.Value.Width, height)), NPC.GetAlpha(Color.White), NPC.rotation, new Vector2(EmeraldKnight.slashSlashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    }
                    break;
                case 3:
                    height = EmeraldKnight.bounceAni.Value.Height / 6;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(EmeraldKnight.bounceAni.Value, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.bounceAni.Value.Width, height)), NPC.ColorTintedAndOpacity(color), NPC.rotation, new Vector2(EmeraldKnight.bounceAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    if (NPC.frame.Y is 2 or 3)
                    {
                        height = EmeraldKnight.bounceSlashAni.Value.Height / 2;
                        y = height * (NPC.frame.Y - 2);
                        spriteBatch.Draw(EmeraldKnight.bounceSlashAni.Value, drawCenter + new Vector2(2 * NPC.spriteDirection, 22) - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.bounceSlashAni.Value.Width, height)), NPC.GetAlpha(Color.White), NPC.rotation, new Vector2(EmeraldKnight.bounceSlashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    }
                    break;
                case 4:
                    height = EmeraldKnight.wallSlashAni.Value.Height / 4;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(EmeraldKnight.wallSlashAni.Value, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.wallSlashAni.Value.Width, height)), NPC.ColorTintedAndOpacity(color), NPC.rotation, new Vector2(EmeraldKnight.wallSlashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    break;
                case 5:
                    height = EmeraldKnight.speenAni.Value.Height / 2;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(EmeraldKnight.speenAni.Value, drawCenter + new Vector2(0, 4) - screenPos, new Rectangle?(new Rectangle(0, y, EmeraldKnight.speenAni.Value.Width, height)), NPC.ColorTintedAndOpacity(color), NPC.rotation, new Vector2(EmeraldKnight.speenAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    break;
            }

            head ??= Request<Texture2D>(Texture + "_Head");
            Vector2 origin = NPC.frame.Size() / 2;
            float rot = 0;
            if (headFrame is 1)
            {
                effects = 0;
                drawCenter.Y += 0;
                drawCenter.X -= 23;
                origin = head.Size() / 2;
                rot = MathHelper.PiOver4;
            }

            height = head.Height() / 3;
            y = height * headFrame;
            spriteBatch.Draw(head.Value, drawCenter + shake - screenPos, new Rectangle?(new Rectangle(0, y, head.Width(), height)), NPC.ColorTintedAndOpacity(color), NPC.rotation + rot, origin + HeadOffset, NPC.scale, effects, 0f);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public void SightCheck()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = GetNearestNPC(NPC);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && (NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true, headOffset: 20) || gotNPC == player.MinionAttackTargetNPC))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
    }
    public class EmeraldKnight_SlashWave_SS : EmeraldKnight_SlashWave_Alt
    {
        public override string Texture => "Redemption/NPCs/Kingdom/Alrok/EmeraldKnight_SlashWave";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.Redemption().FromMinion = true;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) { }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
    }
}