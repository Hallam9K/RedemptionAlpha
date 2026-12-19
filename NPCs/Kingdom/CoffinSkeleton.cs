using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Items.Placeable.Trophies;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameInput;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class CoffinSkeleton : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Alert,
            Grab,
            Yummers,
            SpewMinions,
            Hop,
            Death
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
            Main.npcFrameCount[NPC.type] = 25;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1f,
                Position = new Vector2(0, 50),
                PortraitPositionYOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCBlood[Type] = true;

            SpiritHelper.AddUndead(Type);
        }
        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 50;
            NPC.friendly = false;
            NPC.damage = 170;
            NPC.defense = 120;
            NPC.lifeMax = 82000;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.aiStyle = -1;
            NPC.value = 9500;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.scale = 2;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 900;
            NPC.Redemption().EvEDamageScale = 10;
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void OnKill()
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.NewLocation);

            if (!RedeQuest.spiritAutomatonQuest)
            {
                RedeQuest.spiritAutomatonQuest = true;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<CoffinFigurine>()));
        }

        public override bool CheckActive() => false;
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            Lighting.AddLight(NPC.Center, NPC.Opacity, 0, 0);

            if (Main.rand.NextBool(2000))
            {
                switch (Main.rand.Next(2))
                {
                    default:
                        SoundEngine.PlaySound(SoundID.Zombie23 with { Pitch = -1 }, NPC.position);
                        break;
                    case 1:
                        SoundEngine.PlaySound(SoundID.Zombie21 with { Pitch = -1 }, NPC.position);
                        break;
                }
            }
            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    SightCheck();
                    break;

                case ActionState.Alert:
                    if (!attacker.active || player.dead)
                    {
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        return;
                    }

                    //NPC.DamageAttackers(1000, 8);
                    AITimer++;
                    if (AITimer % 60 == 0 && Main.rand.NextBool(3) && NPC.velocity.Y == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Zombie24 with { Pitch = -1f }, NPC.position);

                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        aniType = 1;
                        NPC.frameCounter = 0;
                        NPC.velocity.X = 0;
                        AIState = ActionState.Grab;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (AITimer % 60 == 0 && Main.rand.NextBool(3) && NPC.velocity.Y == 0)
                    {
                        if (!SubworldSystem.IsActive<SoullessSub_AutomatonQuest>() || attacker.Center.X <= (144 + SoullessArea.Offset.X) * 16)
                        {
                            NPC.LookAtEntity(attacker);
                            AITimer = 0;
                            NPC.velocity.X = 0;
                            AIState = ActionState.Hop;
                            NPC.netUpdate = true;
                            break;
                        }
                    }
                    if (AITimer % 60 == 0 && Main.rand.NextBool(2) && NPC.velocity.Y == 0 && NPC.CountNPCS(NPCType<BloodGoober>()) < 6)
                    {
                        SoundEngine.PlaySound(SoundID.Zombie24 with { Pitch = -1f }, NPC.position);

                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        aniType = 1;
                        NPC.frameCounter = 0;
                        NPC.velocity.X = 0;
                        AIState = ActionState.SpewMinions;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.05f, 1f * GetMoveSpeed(), 10, 5, NPC.Center.Y > attacker.Center.Y, attacker, false);

                    break;
                case ActionState.Grab:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (player.DistanceSQ(NPC.Center) < 20 * 20)
                    {
                        aniType = 2;
                        AITimer = 0;
                        AIState = ActionState.Yummers;
                        NPC.netUpdate = true;
                        break;
                    }
                    int runCD = 0;
                    if (NPC.ThreatenedCheck(ref runCD, 300) || (AITimer > 30 && !RedeHelper.AnyProjectiles(ProjectileType<CoffinSkeleton_RibHook>())))
                    {
                        aniType = 3;
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (AITimer++ == 30)
                    {
                        NPC.LookAtEntity(attacker);

                        Vector2 originPos2 = NPC.Center + new Vector2(0 * NPC.spriteDirection, -2);
                        Shoot(originPos2, ProjectileType<CoffinSkeleton_RibHook>(), NPC.damage, Vector2.Zero, SoundID.DD2_SkeletonDeath);
                    }
                    break;
                case ActionState.Yummers:
                    GrabPlayer grabPlayer = player.GetModPlayer<GrabPlayer>();
                    if (player.dead || !player.active)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath23, NPC.position);
                        aniType = 0;

                        grabPlayer.StruggleCounter = 0;
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    grabPlayer.BeingGrabbed(NPC.whoAmI, CustomSounds.StoneHit with { Volume = .3f });

                    player.position = NPC.Center - player.Size / 2;

                    if (AITimer > 0 && AITimer % 60 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -.5f }, NPC.position);
                        player.RedemptionScreen().ScreenShakeIntensity += 6;
                        BaseAI.DamagePlayer(player, NPC.damage, 0, NPC);

                        for (int i = 0; i < 20; i++)
                        {
                            int d = Dust.NewDust(NPC.Center + new Vector2(14 * NPC.spriteDirection, -28), 2, 58, DustID.Blood);
                            Main.dust[d].velocity *= 0;
                        }
                    }
                    if (AITimer++ >= 190 - (grabPlayer.StruggleCounter * 2))
                    {
                        grabPlayer.StruggleCounter = 0;
                        SoundEngine.PlaySound(SoundID.NPCDeath23, NPC.position);
                        aniType = 3;
                        player.velocity = new Vector2(14 * NPC.spriteDirection, -2);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.SpewMinions:
                    NPC.Redemption().ignoreNewTargeting = true;

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (AITimer++ >= 30 && AITimer % 6 == 0 && AITimer < 65)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_SkeletonDeath, NPC.position);

                        NPC.LookAtEntity(attacker);
                        int goober = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<BloodGoober>());
                        Main.npc[goober].velocity = new Vector2(16 * NPC.spriteDirection, -3) * Main.rand.NextFloat(.3f, 1.2f);
                        Main.npc[goober].netUpdate = true;
                    }
                    if (AITimer >= 80)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath23, NPC.position);
                        aniType = 3;
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Hop:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (AITimer++ == 60)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Volume = -.6f }, NPC.position);
                        NPC.velocity = RedeHelper.GetArcVel(NPC, attacker.Center, .3f, 100, 400, 12);
                    }
                    if (AITimer >= 60)
                        NPC.DamageAttackers(0, 8);

                    if (AITimer > 62 && NPC.velocity.Y == 0)
                    {
                        PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, -1f * RedeConfigClient.Instance.ShakeIntensity), 5f, 6f, 30, 1000f, "CoffinSkeleton");
                        Main.instance.CameraModifiers.Add(camPunch);

                        for (int i = 0; i < 20; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>(), Scale: 1);
                            Main.dust[dustIndex].velocity.Y -= 2f;
                            Main.dust[dustIndex].noGravity = false;
                        }
                        for (int i = 0; i < 30; i++)
                        {
                            int d = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 10), NPC.width, 2, DustType<SlateRubbleDust>());
                            Main.dust[d].fadeIn = 300;
                            Main.dust[d].velocity.Y -= Main.rand.Next(1, 4);
                        }

                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Center);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
            }
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        int aniType;
        public override void FindFrame(int frameHeight)
        {
            switch (aniType)
            {
                default:
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X == 0)
                        {
                            if (++NPC.frameCounter >= 10)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                                if (NPC.frame.Y > 4 * frameHeight)
                                    NPC.frame.Y = 0;
                            }
                        }
                        else
                        {
                            if (NPC.frame.Y < 5 * frameHeight)
                                NPC.frame.Y = 5 * frameHeight;
                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter is >= 3 or <= -3)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                                if (NPC.frame.Y > 14 * frameHeight)
                                    NPC.frame.Y = 5 * frameHeight;
                            }
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.05f;
                        NPC.frame.Y = 13 * frameHeight;
                    }
                    break;
                case 1:
                    if (NPC.frame.Y < 15 * frameHeight)
                        NPC.frame.Y = 15 * frameHeight;
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 19 * frameHeight)
                            NPC.frame.Y = 19 * frameHeight;
                    }
                    break;
                case 2:
                    if (NPC.frame.Y < 20 * frameHeight)
                        NPC.frame.Y = 20 * frameHeight;
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;

                        if (NPC.frame.Y == 22 * frameHeight)
                        {
                            SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { Pitch = -.5f }, NPC.position);
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.StoneHit, NPC.position);
                        }

                        if (NPC.frame.Y > 24 * frameHeight)
                            NPC.frame.Y = 22 * frameHeight;
                    }
                    break;
                case 3:
                    if (NPC.frame.Y > 21 * frameHeight)
                        NPC.frame.Y = 21 * frameHeight;
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y -= frameHeight;
                        if (NPC.frame.Y < 15 * frameHeight)
                            aniType = 0;
                    }
                    break;
            }
        }

        public int GetNearestNPC(int[] WhitelistNPC = default)
        {
            WhitelistNPC ??= new int[] { NPCID.Guide };

            float nearestNPCDist = -1;
            int nearestNPC = -1;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == NPC.whoAmI || target.dontTakeDamage || target.type == NPCID.OldMan || target.type == NPCID.TargetDummy)
                    continue;

                if (!WhitelistNPC.Contains(target.type) && (target.lifeMax <= 5 || (!target.friendly && !NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[target.type])))
                    continue;

                if (nearestNPCDist != -1 && !(target.Distance(NPC.Center) < nearestNPCDist))
                    continue;

                nearestNPCDist = target.Distance(NPC.Center);
                nearestNPC = target.whoAmI;
            }

            return nearestNPC;
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = GetNearestNPC();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), false, true))
            {
                SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                NPC.target = gotPlayer;
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true))
            {
                SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(texture.Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(RedeColor.VlitchGlowColour with { A = 0 }) * 0.4f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            }

            float scale = 1;
            if (NPC.IsABestiaryIconDummy)
                scale = 2;
            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(0, 0) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale * scale, effects, 0f);
            return false;
        }

        public override bool CanHitNPC(NPC target) => NPC.velocity.Length() > 5;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.velocity.Length() > 5;

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Main.rand.NextBool(2))
                target.AddBuff(BuffType<BoilingBloodDebuff>(), Main.rand.Next(600));
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (!(NPC.frame.Y >= 17 * 55 && NPC.frame.Y <= 21 * 55))
            {
                SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact with { Pitch = -.5f }, NPC.position);
                modifiers.FinalDamage *= 0.1f;
                modifiers.Knockback *= 0f;
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;
                for (int i = 0; i < 50; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<SlateDust>(), Scale: 2f);
                    Main.dust[dustIndex].velocity *= 2f;
                }
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, Scale: 2f);

                for (int i = 0; i < 5; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/TheCoffinGore" + (i + 1)).Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.LifeDrain, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is ActionState.Idle)
            {
                SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], false, 1);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.CoffinSkeleton"))
            });
        }
    }
}