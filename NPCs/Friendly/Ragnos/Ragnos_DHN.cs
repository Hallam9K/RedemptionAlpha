using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.NPCs.DHN;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Friendly.Ragnos
{
    public class Ragnos_DHN : DynamicNPC
    {
        public override string Texture => "Redemption/NPCs/Friendly/Ragnos/RagnosAtlas";
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            TeleportPotion,
            KnockedDown,
            BossDefeated,
            TeleportPotionAway = 10
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        public float[] oldRot = new float[6];
        public Vector2[] oldPos = new Vector2[6];

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Daerel");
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
            NPC.width = 24;
            NPC.height = 46;
            NPC.damage = 160;
            NPC.defense = 140;
            NPC.lifeMax = 2500;
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = -1;
            NPC.friendly = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.Redemption().visionRange = 1400;
            NPC.Redemption().friendlyFixedProjDamage = true;

            SetFrameCounts(14, 3, 3, 3);
            SetOrigins(new(0, 7), new(2, 6), new(-1, -6), new(1, -15));
            AddWeaponToFrontHand(NPCWeaponManager.Create<AnglonicLongsword_DNW>(), new(1, 9));
            AddWeaponToBackHand(NPCWeaponManager.Create<WoodenBuckler_DNW>(), new(1, 9));
        }
        private Rectangle ShieldHitbox;
        private bool blocked;
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= .25f;
            if (blocked)
            {
                for (int i = 0; i < 6; i++)
                    Dust.NewDust(ShieldHitbox.TopLeft() + NPC.velocity, ShieldHitbox.Width, ShieldHitbox.Height, DustID.WoodFurniture, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

                SoundEngine.PlaySound(SoundID.Dig, NPC.position);
                modifiers.Defense.Flat += 40;
                modifiers.DisableKnockback();
            }
            blocked = false;
        }
        private readonly List<int> projBlocked = new();
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (Weapon[0] == null || Weapon[0].FrameX != 0)
                return;

            Vector2 projImpact = projectile.Center - projectile.velocity;
            if (NPC.Center.RightOf(projImpact) && NPC.spriteDirection == 1 || (NPC != null && projImpact.RightOf(NPC.Center) && NPC.spriteDirection == -1))
                return;

            if (!projBlocked.Contains(projectile.whoAmI) && (!projectile.active || !ProjReflect.FriendlyReflectCheck(projectile, NPC, 10000)))
                return;

            Rectangle projectileHitbox = projectile.Hitbox;
            if (projectile.Redemption().swordHitbox != default)
                projectileHitbox = projectile.Redemption().swordHitbox;
            if (projectile.Colliding(projectileHitbox, ShieldHitbox))
            {
                projBlocked.Remove(projectile.whoAmI);
                if (!ProjReflect.ProjBlockBlacklist(projectile) && projectile.penetrate > 1)
                    projectile.timeLeft = Math.Min(projectile.timeLeft, 2);
                if (blocked)
                {
                    for (int i = 0; i < 6; i++)
                        Dust.NewDust(ShieldHitbox.TopLeft() + NPC.velocity, ShieldHitbox.Width, ShieldHitbox.Height, DustID.WoodFurniture, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

                    SoundEngine.PlaySound(SoundID.Dig, NPC.position);
                    modifiers.Defense.Flat += 40;
                    modifiers.DisableKnockback();
                    blocked = false;
                }
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 10; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override bool SpecialNPCTargets(NPC target) => !target.friendly;

        static bool QueenSlimeOrGolemActive() => NPC.AnyNPCs(NPCID.QueenSlimeBoss) || NPC.AnyNPCs(NPCID.Golem);
        public override bool CheckActive()
        {
            return !QueenSlimeOrGolemActive();
        }

        private int runCooldown;
        public override void SafeAI()
        {
            if (Weapon[0] != null && Weapon[0].FrameX == 0)
            {
                Weapon[0].GetPosition(NPC.Center + new Vector2(0, 2));
                ShieldHitbox = Weapon[0].WeaponHitbox();
                if (!NPC.dontTakeDamage)
                {
                    foreach (Projectile projectile in Main.ActiveProjectiles)
                    {
                        if (!ProjReflect.FriendlyReflectCheck(projectile, NPC, 10000) || ProjReflect.ProjBlockBlacklist(projectile))
                            continue;

                        Vector2 projImpact = projectile.Center - projectile.velocity;
                        if ((NPC.Center.RightOf(projImpact) && NPC.spriteDirection == -1 || projImpact.RightOf(NPC.Center) && NPC.spriteDirection == 1) && projectile.Colliding(projectile.Hitbox, ShieldHitbox))
                        {
                            if (!ProjReflect.ProjBlockBlacklist(projectile) && projectile.penetrate != -1)
                            {
                                blocked = true;
                                NPC.SimpleStrikeNPC(projectile.damage, 1);
                                projectile.Kill();
                            }
                            if (!projBlocked.Contains(projectile.whoAmI))
                                projBlocked.Add(projectile.whoAmI);
                        }
                    }
                }
            }

            if (NPC.position.Y < 20 * 16)
                NPC.position.Y = 20 * 16;

            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            if (RedeQuest.RagnosQuestComplete && AIState != ActionState.BossDefeated && AIState != ActionState.TeleportPotionAway && !QueenSlimeOrGolemActive() && !MovesetActive[1])
            {
                AIState = ActionState.BossDefeated;
                AITimer = 0;
                NPC.netUpdate = true;
                return;
            }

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
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1.4f * GetMoveSpeed(), 12, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    SightCheck(true);
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, deaggroDist: 9999))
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
                        if (!Main.rand.NextBool(20))
                            ChooseMoveForFrontWeapon(attacker);
                        else
                            ChooseMoveForBackWeapon(attacker);
                    }

                    if (NPC.HasNPCTarget && (Main.npc[NPC.TranslatedTargetIndex].type is NPCID.QueenSlimeBoss or NPCID.Golem or NPCID.GolemHead) && runCooldown >= 260 && !MovesetActive[1])
                    {
                        AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<TeleportationPotion_DNW>(), new(1, 9));
                        ChooseMoveForFrontWeapon(attacker, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));

                        runCooldown = 0;
                        AITimer = 0;
                        AIState = ActionState.TeleportPotion;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (NPC.velocity.Y == 0 && Main.rand.NextBool(50))
                    {
                        if (NPC.DistanceSQ(attacker.Center) > 1200 * 1200)
                        {
                            float y = BaseWorldGen.GetFirstTileFloor((int)attacker.Center.X / 16, (int)attacker.Center.Y / 16) * 16;
                            AddAfterimageOpacity(.4f);
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .2f }, NPC.position);
                            for (int l = 0; l < 20; l++)
                            {
                                int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke);
                                Main.dust[dust].velocity *= 0.2f;
                                Main.dust[dust].noGravity = true;
                            }
                            NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(attacker.Center.X, y), NPC.gravity, 10, 60, 20);
                        }
                        if (attacker.Center.Y + 300 < NPC.Center.Y)
                        {
                            AddAfterimageOpacity(1f);
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = .2f }, NPC.position);
                            for (int l = 0; l < 20; l++)
                            {
                                int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke);
                                Main.dust[dust].velocity *= 0.2f;
                                Main.dust[dust].noGravity = true;
                            }
                            NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(attacker.Center.X, attacker.position.Y) + (attacker.velocity * 40), NPC.gravity, 10, 600, 20);
                        }
                        break;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + Weapon[1].AttackDistance) * NPC.RightOfDir(attacker), 0), 0.2f, 5f * GetMoveSpeed(), 16, 30, NPC.Center.Y > attacker.Center.Y, attacker);

                    break;
                case ActionState.TeleportPotion:
                    if (AITimer++ > 16)
                    {
                        AddWeaponToFrontHand(NPCWeaponManager.Create<AnglonicLongsword_DNW>(), new(1, 9));

                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.KnockedDown:
                    if (!NPC.dontTakeDamage)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.netUpdate = true;
                    }

                    NPC.frameCounter = 0;
                    NPC.velocity.X *= 0.9f;
                    if (BaseAI.HitTileOnSide(NPC, 3))
                    {
                        NPC.velocity.X = 0;
                        NPC.life += NPC.lifeMax / 900;
                        if (NPC.life > NPC.lifeMax)
                            NPC.life = NPC.lifeMax;
                        if (NPC.life >= NPC.lifeMax)
                        {
                            NPC.dontTakeDamage = false;

                            AITimer = 0;
                            TimerRand = Main.rand.Next(80, 280);
                            AIState = ActionState.Idle;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case ActionState.BossDefeated:
                    if (AITimer++ == 1 && (NPC.DistanceSQ(player.Center) > 1400 * 1400 || !NPC.Sight(player, -1, false, true, true)))
                    {
                        HideWeapon[1] = false;
                        AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<WormholePotion_DNW>(), new(1, 9));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.WormholePotion, player));
                    }
                    if (AITimer > 17)
                    {
                        NPC.SetDefaults(NPCType<Ragnos>());
                        NPC.GivenName = Language.GetTextValue("Mods.Redemption.NPCs.Ragnos_Intro.DisplayName");
                        NPC.homeless = true;
                        (NPC.ModNPC as Ragnos).DefeatedQueenSlime = true;
                        NPC.netUpdate = true;
                        return;
                    }
                    break;
                case ActionState.TeleportPotionAway:
                    NPC.target = -1;
                    if (AITimer++ == 0)
                    {
                        HideWeapon[1] = false;
                        AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<TeleportationPotion_DNW>(), new(1, 9));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));
                    }
                    if (AITimer > 16)
                        NPC.active = false;
                    break;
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
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override bool CheckDead()
        {
            if (AIState is ActionState.KnockedDown)
            {
                if (NPC.life < 1)
                    NPC.life = 1;
                NPC.netUpdate = true;
                return true;
            }
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            AIState = ActionState.KnockedDown;
            NPC.netUpdate = true;
            return false;
        }
        public void SightCheck(bool focused = false)
        {
            int gotNPC = SSBase.GetNearestNPC(NPC);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), false, true, false))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
                return;
            }
            gotNPC = NPC.FindFirstNPC(NPCID.QueenSlimeBoss);
            if (gotNPC == -1)
                gotNPC = NPC.FindFirstNPC(NPCID.GolemHead);
            if (gotNPC == -1)
                gotNPC = NPC.FindFirstNPC(NPCID.Golem);
            if (gotNPC != -1)
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public override bool PreUpdateMovesetEffects(DynamicNPCWeapon weapon, ref int timer)
        {
            int windUp = weapon.CurrentMove.attackWindUp;
            switch (weapon.CurrentMove)
            {
                case NormalSwing_DNM or DownUpSwing_DNM:
                    if (weapon.CurrentMove is DownUpSwing_DNM)
                    {
                        if (weapon.CurrentMove.State == 0)
                        {
                            if (timer >= windUp && timer < windUp + 15)
                            {
                                HeadFrame = 2;
                                BodyFrame = 0;
                            }
                        }
                        else
                        {
                            if (timer >= windUp && timer < windUp + 15)
                            {
                                HeadFrame = 2;
                                BodyFrame = 2;
                            }
                        }
                        break;
                    }

                    if (timer >= windUp && timer < windUp + 15)
                    {
                        HeadFrame = 2;
                        BodyFrame = 0;
                    }
                    break;
                case UpwardSwing_DNM:
                    if (timer >= windUp && timer < windUp + 15)
                    {
                        HeadFrame = 2;
                        BodyFrame = 2;
                    }
                    break;
                case ShieldBash_DNM or SwordLunge_DNM:
                    HeadFrame = 2;
                    break;
            }
            return true;
        }
        float swayTimer;
        int starsFrame;
        int starsCounter;
        void FindFrame()
        {
            HeadFrame = 0;
            BodyFrame = 1;

            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    LegsFrame = 0;
                    ArmsRotation[0] = 0;
                    ArmsRotation[1] = 0;
                    Weapon[0].FrameY = 0;
                }
                else
                {
                    swayTimer += NPC.velocity.X * 1.5f;
                    if (LegsFrame < 2)
                        LegsFrame = 2;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;

                    if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                    {
                        if ((NPC.frameCounter < 0 && NPC.spriteDirection == -1) || (NPC.frameCounter >= 0 && NPC.spriteDirection == 1))
                            LegsFrame++;
                        else
                            LegsFrame--;

                        NPC.frameCounter = 0;

                        ArmsRotation[0] = (float)(Math.Sin(swayTimer / 20) / 6);
                        ArmsRotation[1] = -(float)(Math.Sin(swayTimer / 20) / 6);

                        if (LegsFrame > _walkingLegFrameCount)
                            LegsFrame = 2;
                        if (LegsFrame < 2)
                            LegsFrame = (sbyte)_walkingLegFrameCount;

                        Weapon[0].FrameY = LegsFrame;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                LegsFrame = 1;
                if (NPC.velocity.Y <= 0)
                {
                    ArmsFrame[0] = 2;
                    ArmsFrame[1] = 2;
                    ArmsRotation[0] = 0;
                    ArmsRotation[1] = 0;
                }
                else
                {
                    ArmsFrame[0] = 0;
                    ArmsFrame[1] = 0;
                    ArmsRotation[0] = NPC.velocity.Y * 0.05f * -NPC.spriteDirection;
                    ArmsRotation[1] = -NPC.velocity.Y * 0.05f * -NPC.spriteDirection;
                }
            }

            if (AIState is ActionState.KnockedDown)
            {
                if (NPC.velocity.Y != 0)
                    HeadFrame = 1;
                if (++starsCounter >= 10)
                {
                    starsCounter = 0;
                    if (++starsFrame > 3)
                    {
                        starsCounter = 0;
                        starsFrame = 0;
                    }
                }
            }

            Weapon[1].Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;

            if (AIState is ActionState.Alert)
            {
                Weapon[0].FrameX = 0;
                DrawBackWeaponOrder = DRAW_ABOVE;
            }
            else
            {
                Weapon[0].FrameX = 1;
                DrawBackWeaponOrder = DRAW_SHIELD;
            }
        }

        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(2, 1),
                2 or 4 or 5 => new(4, -4),
                3 => new(2, -4),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(2, 1),
                2 or 4 or 5 => new(4, -4),
                3 => new(2, -4),
                _ => Vector2.Zero,
            };
        }
        protected override void SetHeldRotationOffset()
        {
            HeldRotationOffset[0] = ArmsFrame[0] switch
            {
                1 => -MathHelper.PiOver4 * NPC.spriteDirection,
                2 or 3 or 4 or 5 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
            HeldRotationOffset[1] = ArmsFrame[1] switch
            {
                1 => -MathHelper.PiOver4 * NPC.spriteDirection,
                2 or 3 or 4 or 5 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
        }
        protected override void SetTiltedBodyOffset()
        {
            _tiltedBodyOffset = BodyFrame switch
            {
                0 => 4,
                2 => -4,
                _ => 0,
            };
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            if (AIState is ActionState.KnockedDown)
            {
                SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Asset<Texture2D> stars = CommonTextures.StunVisual;
                Rectangle starsRect = stars.Frame(1, 4, 0, starsFrame);
                Vector2 starsOrigin = starsRect.Size() / 2;

                int offsetY = NPC.velocity.Y == 0 ? 6 : 0;
                spriteBatch.Draw(stars.Value, NPC.Center - new Vector2(0, 22 + offsetY) - screenPos, starsRect, NPC.GetAlpha(drawColor), NPC.rotation, starsOrigin, NPC.scale, effects, 0);

                if (NPC.velocity.Y == 0)
                {
                    spriteBatch.Draw(Ragnos.unconsciousTexture.Value, NPC.Center + new Vector2(0, 4) - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, Ragnos.unconsciousTexture.Size() / 2, NPC.scale, effects, 0);
                    return false;
                }
            }

            int bobOffset = LegsFrame switch
            {
                3 or 4 or 5 or 10 or 11 or 12 => -2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldOffset();
            SetHeldRotationOffset();
            SetBodyParams(new Vector2(1, 7 + bobOffset), new Rectangle(0, (BodyFrame * 16) + 104, 38, 16));
            SetHeadParams(new Vector2(-2, -12), new Rectangle(0, HeadFrame * 26, 38, 26));
            SetLegsParams(texture.Frame(2, 17, 1, LegsFrame));
            SetArmsParams(
                new Vector2(4, -8), new Rectangle(18, (ArmsFrame[0] * 20) + 152, 16, 20),
                new Vector2(-10, -8), new Rectangle(0, (ArmsFrame[1] * 20) + 152, 16, 20));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, screenPos, NPC.GetAlpha(drawColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i]);
                }
            }
            DrawDynamicNPC(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, ShieldHitbox.TopLeft() - Main.screenPosition, ShieldHitbox, Color.Red * .5f);
            return false;
        }
    }
}