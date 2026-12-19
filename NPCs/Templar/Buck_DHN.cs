using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.NPCs.DHN;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Templar
{
    public class Buck_DHN : DynamicNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            RecallPotion,
            Heal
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
            Main.npcFrameCount[Type] = 7;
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
            NPC.width = 26;
            NPC.height = 44;
            NPC.damage = 34;
            NPC.defense = 13;
            NPC.lifeMax = 450;
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.PlayerKilled with { Pitch = .1f };
            NPC.Redemption().visionRange = 1400;
            NPC.boss = true;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossForest1");

            SetFrameCounts(14, 3, 3, 3);
            SetOrigins(new(0, 9), new(4, 0), new(0, -6), new(2, -16));
            AddWeaponToFrontHand(NPCWeaponManager.Create<AnglonicHalberd_DNW>(), new(0, 10));
            if (Main.getGoodWorld)
                AddWeaponToBackHand(NPCWeaponManager.Create<AnglonicHalberd_DNW>(), new(0, 10));
            else
                AddWeaponToBackHand(NPCWeaponManager.Create<Empty_DNW>(), new(0, 10));
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.7f * balance);
            NPC.damage = (int)(NPC.damage * 0.7f);
        }

        public override LocalizedText DeathMessage => Language.GetText("Mods.Redemption.StatusMessage.Other.Slain");
        public override bool ModifyDeathMessage(ref NetworkText customText, ref Color color)
        {
            color = Color.Red;
            return true;
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.Heart;
        }
        public override void OnKill()
        {
            if (!RedeBossDowned.downedBuck)
            {
                RedeWorld.Alignment -= 2;
                RedeBossDowned.downedBuck = true;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<BuckFigurine>()));

            npcLoot.Add(ItemDropRule.Common(ItemType<AnglonicHalberd>()));
            npcLoot.Add(ItemDropRule.Common(ItemID.RecallPotion, 1, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ItemID.RestorationPotion, 1, 4, 8));
            npcLoot.Add(ItemDropRule.Common(ItemID.RoastedDuck));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (hit.Damage > 1)
                SoundEngine.PlaySound(SoundID.NPCHit4, NPC.position);

            if (NPC.life <= 0)
            {
                for (int i = 0; i < 50; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 2);
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 5; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BuckGore" + (i + 1)).Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BuckGore2").Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BuckGore3").Type, 1);
                    Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BuckGore4").Type, 1);
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        public override bool BlacklistNPCTargets(NPC target) => target.townNPC || NPCLists.GoodEnemy.Contains(target.type);

        private int runCooldown;
        private int healCooldown;
        public float[] doorVars = new float[3];
        public override void SafeAI()
        {
            TargetPlayerByDefault();
            Entity attacker = Attacker();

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
                        if (Main.rand.NextBool())
                        {
                            AITimer = 0;
                            AIState = ActionState.RecallPotion;
                            NPC.netUpdate = true;
                            break;
                        }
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

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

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
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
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

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    if (NPC.life < 200 && healCooldown <= 0 && !MovesetActive[1])
                    {
                        AITimer = 0;
                        AIState = ActionState.Heal;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (MiscHelper.CheckCircularCollision(NPC.Center, NPCID.Sets.DangerDetectRange[Type], attacker.Hitbox))
                    {
                        NPC.LookAtEntity(attacker);
                        ChooseMoveForFrontWeapon(attacker);
                        ChooseMoveForBackWeapon(attacker);
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + Weapon[1].AttackDistance) * NPC.RightOfDir(attacker), 0), 0.2f, 4f * GetMoveSpeed(), 16, 16, NPC.Center.Y > attacker.Center.Y, attacker);

                    break;
                case ActionState.RecallPotion:
                    if (AITimer++ == 1)
                    {
                        Weapon[1].Position = Weapon[1].GetPosition(NPC.Center + new Vector2(0, 2), 1);
                        HideWeapon[1] = false;
                        AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<RecallPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));
                    }
                    if (AITimer > 17)
                    {
                        NPC.SetDefaults(NPCType<Buck>());
                        Vector2 pos = new(((RedeGen.TemplarPoint.X + 22) * 16) + 26, ((RedeGen.TemplarPoint.Y + 38) * 16) + 0);
                        NPC.position = pos - NPC.Size;
                        NPC.netUpdate = true;

                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.MagicMirror);
                        return;
                    }
                    break;
                case ActionState.Heal:
                    NPC.LookAtEntity(attacker);

                    if (AITimer++ == 1)
                    {
                        Weapon[0].Position = Weapon[0].GetPosition(NPC.Center + new Vector2(0, 2), 1);
                        HideWeapon[1] = false;
                        AddWeaponToBackHand(NPCWeaponManager.CreateWeapon<RestorationPotion_DNW>(), new(0, 10));
                        ChooseMoveForBackWeapon(null, new Drink_DNM(Weapon[0], ItemID.RestorationPotion));
                    }
                    if (AITimer > 17)
                    {
                        RemoveWeaponFromBackHand();

                        healCooldown = 2700;
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + Weapon[1].AttackDistance) * NPC.RightOfDir(attacker), 0), 0.2f, 4f * GetMoveSpeed(), 16, 16, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;
            }

            healCooldown--;
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
            {
                oldRot[k] = oldRot[k - 1];
                oldPos[k] = oldPos[k - 1];
            }
            oldRot[0] = NPC.rotation;
            oldPos[0] = NPC.Center;

            FindFrame();
        }
        public override void PostAI()
        {
            base.PostAI();
            if (!Main.rand.NextBool(60))
                return;
            int sparkle = Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y), NPC.width, NPC.height,
                DustID.SilverCoin, 0, 0, 20);
            Main.dust[sparkle].velocity *= 0;
            Main.dust[sparkle].noGravity = true;
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public void SightCheck(bool focused = false)
        {
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]) / (focused ? 10 : 1), true, true))
            {
                NPC.target = gotPlayer;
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
                case PolearmSwing_DNM:
                    if (timer >= windUp && timer < windUp + 15)
                        BodyFrame = 0;
                    break;
            }
            return true;
        }
        float swayTimer;
        float extraArmRot;
        void FindFrame()
        {
            HeadFrame = 0;
            BodyFrame = 1;

            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    extraArmRot = 0;
                    LegsFrame = 0;
                    ArmsRotation[1] = 0;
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

                        extraArmRot = -(float)(Math.Sin(swayTimer / 20) / 6) * 1.4f;

                        if (LegsFrame > _walkingLegFrameCount)
                            LegsFrame = 2;
                        if (LegsFrame < 2)
                            LegsFrame = (sbyte)_walkingLegFrameCount;
                    }
                }
            }
            else
            {
                extraArmRot = 0;
                NPC.rotation = NPC.velocity.X * 0.05f;
                LegsFrame = 1;
                if (NPC.velocity.Y <= 0)
                {
                    ArmsFrame[0] = 2;
                    ArmsFrame[1] = 2;
                    ArmsRotation[1] = 0;
                }
                else
                {
                    ArmsFrame[0] = 0;
                    ArmsFrame[1] = 0;
                    extraArmRot = -NPC.velocity.Y * 0.05f * -NPC.spriteDirection;
                }
            }

            if (Weapon[0] != null)
            {
                ArmsRotation[0] = Weapon[0].DefaultHeldArmRotation * NPC.spriteDirection - extraArmRot;
                ArmsFrame[0] = Weapon[0].DefaultHeldArmFrame;
            }
            if (Weapon[1] != null)
            {
                ArmsRotation[1] = Weapon[1].DefaultHeldArmRotation * NPC.spriteDirection + extraArmRot;
                ArmsFrame[1] = Weapon[1].DefaultHeldArmFrame;
            }

            if (Weapon[0] != null)
                Weapon[0].Rotation = Weapon[0].DefaultHeldRotation * NPC.spriteDirection;
            if (Weapon[1] != null)
                Weapon[1].Rotation = Weapon[1].DefaultHeldRotation * NPC.spriteDirection;
        }

        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(4, 0),
                2 or 4 or 5 => new(4, -4),
                3 => new(2, -4),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(4, 0),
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
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            int bobOffset = LegsFrame switch
            {
                3 or 4 or 5 or 10 or 11 or 12 => -2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldOffset();
            SetHeldRotationOffset();
            SetBodyParams(new Vector2(0, 5 + bobOffset), new Rectangle(0, (BodyFrame * 22) + 30, 38, 22));
            SetHeadParams(new Vector2(-2, -11), new Rectangle(0, HeadFrame * 30, 38, 30));
            SetLegsParams(texture.Frame(2, 16, 1, LegsFrame));
            SetArmsParams(
                new Vector2(4, -8), new Rectangle(18, (ArmsFrame[0] * 22) + 96, 18, 22),
                new Vector2(-10, -8), new Rectangle(0, (ArmsFrame[1] * 22) + 96, 18, 22));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, screenPos, NPC.GetAlpha(drawColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i]);
                }
            }
            DrawDynamicNPC(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, new Vector2(Weapon[1].Left(), Weapon[1].Top()) - Main.screenPosition, new Rectangle((int)Weapon[1].Left(), (int)Weapon[1].Top(), Weapon[1].Hitbox.X, Weapon[1].Hitbox.Y), Color.Red * .5f);
            return false;
        }
        protected override void PreDrawBody(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle backpackFrame = new(0, 224, 22, 24);
            Vector2 backpackOrigin = backpackFrame.Size() / 2 + new Vector2(8 * NPC.spriteDirection, 3);

            spriteBatch.Draw(texture.Value, pos + BodyPos, backpackFrame, drawColor, NPC.rotation + BodyRotation, backpackOrigin, NPC.scale, effects, 0);
        }
    }
}