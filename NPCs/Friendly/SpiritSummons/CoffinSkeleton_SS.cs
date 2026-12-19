using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.Kingdom;
using ReLogic.Content;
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
    public class CoffinSkeleton_SS : SSBase
    {
        public override string Texture => "Redemption/NPCs/Kingdom/CoffinSkeleton";
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Grab,
            Yummers,
            SpewMinions,
            Hop,
            Death,
            SoulMove = 10
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float StruggleCount => ref NPC.ai[3];

        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 25;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            ElementID.NPCBlood[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.width = 26;
            NPC.height = 50;
            NPC.damage = 1700;
            NPC.defense = 120;
            NPC.lifeMax = 82000;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.knockBackResist = 0f;
            NPC.scale = 2;
            NPC.Redemption().visionRange = 900;
            NPC.Redemption().spiritSummonBoss = true;
            CooldownTime = 180 * 60;
        }

        private int runCooldown;
        bool spawnedMinions;
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];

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

                    if (AITimer >= TimerRand || NPC.DistanceSQ(player.Center) > 200 * 200)
                    {
                        moveTo = NPC.FindGround(20);
                        if (NPC.DistanceSQ(player.Center) > 200 * 200)
                            moveTo = (player.Center + new Vector2(20 * NPC.RightOfDir(player), 0)) / 16;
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
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1 * GetMoveSpeed(), 10, 5, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        runCooldown = 0;
                        AITimer = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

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
                        NPC.LookAtEntity(attacker);
                        AITimer = 0;
                        NPC.velocity.X = 0;
                        AIState = ActionState.Hop;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (!spawnedMinions && NPC.life <= NPC.lifeMax / 2 && AITimer % 60 == 0 && Main.rand.NextBool(2) && NPC.velocity.Y == 0 && NPC.CountNPCS(NPCType<BloodGoober>()) < 6)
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
                    if (attacker.DistanceSQ(NPC.Center) < 20 * 20 && attacker.width <= 44 && attacker.height <= 54 && NPC.HasNPCTarget && Main.npc[NPC.TranslatedTargetIndex].knockBackResist > 0)
                    {
                        aniType = 2;
                        AITimer = 0;
                        AIState = ActionState.Yummers;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (NPC.ThreatenedCheck(ref runCooldown, 300) || (AITimer > 30 && !RedeHelper.AnyProjectiles(ProjectileType<CoffinSkeleton_RibHook_SS>())))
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
                        Shoot(originPos2, ProjectileType<CoffinSkeleton_RibHook_SS>(), NPC.damage, Vector2.Zero, SoundID.DD2_SkeletonDeath);
                    }
                    break;
                case ActionState.Yummers:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath23, NPC.position);
                        aniType = 0;

                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    Main.npc[NPC.TranslatedTargetIndex].GetGlobalNPC<CoffinSkeleton_NPC>().Grabbed = true;
                    Main.npc[NPC.TranslatedTargetIndex].GetGlobalNPC<CoffinSkeleton_NPC>().NPCIndex = NPC.whoAmI;
                    attacker.position = NPC.Center - attacker.Size / 2;

                    if (AITimer > 0 && AITimer % 60 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -.5f }, NPC.position);
                        BaseAI.DamageNPC(attacker as NPC, NPC.damage, 0, NPC);

                        for (int i = 0; i < 20; i++)
                        {
                            int d = Dust.NewDust(NPC.Center + new Vector2(14 * NPC.spriteDirection, -28), 2, 58, DustID.Blood);
                            Main.dust[d].velocity *= 0;
                        }
                    }
                    if (AITimer++ >= 300)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath23, NPC.position);
                        aniType = 3;
                        attacker.velocity = new Vector2(14 * NPC.spriteDirection, -2);
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.SpewMinions:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.Y < 0)
                        NPC.velocity.Y = 0;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (AITimer++ >= 30 && AITimer % 6 == 0 && AITimer < 65)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_SkeletonDeath, NPC.position);

                        NPC.LookAtEntity(attacker);
                        int goober = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<BloodGoober_SS>(), ai2: NPC.whoAmI, ai3: NPC.ai[3]);
                        Main.npc[goober].velocity = new Vector2(16 * NPC.spriteDirection, -3) * Main.rand.NextFloat(.3f, 1.2f);
                        Main.npc[goober].netUpdate = true;
                    }
                    if (AITimer >= 80)
                    {
                        spawnedMinions = true;

                        SoundEngine.PlaySound(SoundID.NPCDeath23, NPC.position);
                        aniType = 3;
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Hop:
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.9f;

                    if (NPC.velocity.Length() > 1)
                        NPC.DamageAnyAttackers(0, 5);

                    if (AITimer++ == 60)
                    {
                        NPC.LookAtEntity(attacker);

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Volume = -.6f }, NPC.position);
                        NPC.velocity = RedeHelper.GetArcVel(NPC, attacker.Center + (attacker.velocity * 20), .3f, 100, 800, 18);
                    }

                    if (AITimer > 62 && NPC.velocity.Y == 0)
                    {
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
                case ActionState.SoulMove:
                    SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, ref moveTo, yOffset: 34);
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

        public void SightCheck()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = GetNearestNPC(NPC, 1);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && (NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true, false, false) || gotNPC == player.MinionAttackTargetNPC))
            {
                SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                TimerRand = 0;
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
            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(0, 0) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale * scale, effects, 0f);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }

        public override bool CanHitNPC(NPC target) => NPC.velocity.Length() > 1 && AIState is ActionState.Hop;

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (!(NPC.frame.Y >= 17 * 55 && NPC.frame.Y <= 21 * 55))
            {
                SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact with { Pitch = -.5f }, NPC.position);
                modifiers.FinalDamage *= 0.35f;
                modifiers.Knockback *= 0f;
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 50; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 2f);
                    Main.dust[dustIndex].velocity *= 2f;
                }
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 2f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(4f, 6f));
        }
    }
    public class CoffinSkeleton_RibHook_SS : CoffinSkeleton_RibHook
    {
        public override string Texture => "Redemption/NPCs/Kingdom/CoffinSkeleton_RibHook";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Summon;
            Projectile.hostile = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
            Projectile.Redemption().friendlyHostile = false;
            Projectile.Redemption().FromMinion = true;
        }
        public override bool? CanHitNPC(NPC target)
        {
            return !target.friendly ? null : false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) { }

        Vector2 attackerPos;
        public override bool PreAI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ai[0] != 3 || host.type != NPCType<CoffinSkeleton_SS>())
            {
                Projectile.Kill();
                return false;
            }

            Vector2 originPos = host.Center + new Vector2(0, -2);
            if (host.HasValidTarget)
                attackerPos = HostAttacker().Center;

            Projectile.timeLeft = 10;

            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.velocity = RedeHelper.PolarVector(12 + (Projectile.Distance(attackerPos) / 30), (attackerPos - Projectile.Center).ToRotation());
                    Projectile.ai[1] = 1;
                    break;
                case 1:
                    if (host.HasNPCTarget)
                    {
                        NPC npc = Main.npc[host.TranslatedTargetIndex];
                        if (Projectile.Hitbox.Intersects(npc.Hitbox) && npc.width <= 44 && npc.height <= 54 && npc.knockBackResist > 0)
                        {
                            Projectile.velocity *= 0f;
                            npc.position = Projectile.Center + Projectile.velocity - (npc.Size / 2);
                        }
                    }
                    Projectile.velocity *= 0.96f;
                    if (Projectile.velocity.Length() < 5)
                    {
                        Projectile.ai[1] = 2;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    Projectile.tileCollide = false;
                    if (host.HasNPCTarget)
                    {
                        NPC npc = Main.npc[host.TranslatedTargetIndex];
                        if (Projectile.Hitbox.Intersects(npc.Hitbox) && npc.width <= 44 && npc.height <= 54 && npc.knockBackResist > 0)
                            npc.position = Projectile.Center + Projectile.velocity - (npc.Size / 2);
                    }
                    Projectile.Move(originPos, 14, 10);
                    if (Projectile.DistanceSQ(originPos) < 20 * 20)
                    {
                        Projectile.Kill();
                    }
                    break;
            }
            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = originPos;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X);
            Projectile.alpha = host.alpha;
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X;
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.velocity.Y = -oldVelocity.Y;
            }
            Projectile.velocity *= 0.9f;
            return false;
        }
        public override bool CanHitPlayer(Player target) => false;

        public override bool PreDraw(ref Color lightColor)
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            bool noSpiritEffect = SSBase.NoSpiritEffect(host);
            Color color = noSpiritEffect ? lightColor : Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            Asset<Texture2D> ballTexture = TextureAssets.Projectile[Type];
            Vector2 anchorPos = Projectile.Center;
            Vector2 HeadPos = host.Center + new Vector2(0 * host.spriteDirection, -2);
            Vector2 HeadPosStatic = HeadPos;
            Rectangle rect1 = new(0, 0, chainTexture.Width(), 12);
            Rectangle rect2 = new(0, 12, chainTexture.Width(), 14);
            Vector2 origin = rect1.Size() / 2;
            Vector2 origin2 = rect2.Size() / 2;
            float num1 = 12;
            Vector2 vector2_4 = anchorPos - HeadPos;
            var effects = host.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
            bool flag = true;
            if (float.IsNaN(HeadPos.X) && float.IsNaN(HeadPos.Y))
                flag = false;
            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                flag = false;
            while (flag)
            {
                if (vector2_4.Length() < num1 + 1.0)
                    flag = false;
                else
                {
                    Vector2 vector2_1 = vector2_4;
                    vector2_1.Normalize();
                    HeadPos += vector2_1 * num1;
                    vector2_4 = anchorPos - HeadPos;

                    Main.EntitySpriteDraw(chainTexture.Value, HeadPos - Main.screenPosition, new Rectangle?(rect1), Projectile.GetAlpha(color), rotation, origin, 1, SpriteEffects.None, 0);
                }
            }
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin3 = ballTexture.Size() / 2;

            Main.EntitySpriteDraw(ballTexture.Value, position, null, Projectile.GetAlpha(color), Projectile.rotation, origin3, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(chainTexture.Value, HeadPosStatic - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(color), Projectile.rotation, origin2, Projectile.scale, 0, 0);

            if (!noSpiritEffect)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            return false;
        }
    }
    public class CoffinSkeleton_NPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool Grabbed;
        public int NPCIndex = -1;

        public override bool PreAI(NPC npc)
        {
            if (!Grabbed || NPCIndex < 0)
            {
                Grabbed = false;
                NPCIndex = -1;
                return base.PreAI(npc);
            }

            if (!Main.npc[NPCIndex].active || Main.npc[NPCIndex].ModNPC is not CoffinSkeleton_SS || Main.npc[NPCIndex].ai[0] != 4)
            {
                Grabbed = false;
                NPCIndex = -1;
                return base.PreAI(npc);
            }
            npc.velocity *= 0;
            npc.frameCounter = 0;
            return false;
        }
        public override bool? CanBeHitByItem(NPC npc, Player player, Item item)
        {
            if (Grabbed || NPCIndex != -1)
                return false;
            return base.CanBeHitByItem(npc, player, item);
        }
        public override bool CanBeHitByNPC(NPC npc, NPC attacker)
        {
            if (Grabbed || NPCIndex != -1)
                return attacker.whoAmI == NPCIndex;
            return base.CanBeHitByNPC(npc, attacker);
        }
        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (Grabbed || NPCIndex != -1)
                return false;
            return base.CanBeHitByProjectile(npc, projectile);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (Grabbed || NPCIndex != -1)
                return false;
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }
        public override bool CanHitNPC(NPC npc, NPC target)
        {
            if (Grabbed || NPCIndex != -1)
                return false;
            return base.CanHitNPC(npc, target);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!npc.IsABestiaryIconDummy && (Grabbed || NPCIndex != -1))
                return false;
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}