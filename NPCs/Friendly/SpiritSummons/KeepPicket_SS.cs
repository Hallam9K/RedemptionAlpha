using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Projectiles.Hostile;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class KeepPicket_SS : SSBase
    {
        public override string Texture => "Redemption/NPCs/Kingdom/KeepPicket";
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Shoot,
            JumpShoot,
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
            Main.npcFrameCount[NPC.type] = 10;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.width = 44;
            NPC.height = 48;
            NPC.damage = 800;
            NPC.defense = 70;
            NPC.lifeMax = 21000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0.3f;
            NPC.Redemption().visionRange = 1200;
            CooldownTime = 30 * 60;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .75f;
        }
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

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.JumpShoot)
                modifiers.Knockback *= 0;
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }

        private int runCooldown;
        public float[] doorVars = new float[3];
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();
            NPC.LookByVelocity();

            switch (AIState)
            {
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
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
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, interactDoorStyle: 2);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 3 * GetMoveSpeed(), 18, 12, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    SightCheck(true);

                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, interactDoorStyle: 2);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    int shootChance;
                    if (NPC.DistanceSQ(attacker.Center) < 200 * 200)
                    {
                        shootChance = NPC.velocity.X == 0 ? 50 : 300;
                        NPCHelper.HorizontallyMove(NPC, NPCHelper.RunAwayVector(NPC, attacker), 0.3f, 7f * GetMoveSpeed(), 30, 18, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    }
                    else if (NPC.DistanceSQ(attacker.Center) > 600 * 600 || !NPC.Sight(attacker, -1, false, true))
                    {
                        shootChance = NPC.velocity.X == 0 ? 10 : 50;
                        NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.3f, 7f * GetMoveSpeed(), 30, 18, NPC.Center.Y > attacker.Center.Y, attacker, false);
                    }
                    else
                    {
                        if (NPC.velocity.X < 1 && NPC.velocity.X > -1)
                            NPC.LookAtEntity(attacker);
                        shootChance = 50;
                        if (NPC.velocity.Y == 0)
                            NPC.velocity.X *= .8f;
                    }
                    if (NPC.velocity.Y == 0 && Main.rand.NextBool(shootChance) && NPC.Sight(attacker, -1, false, true, true))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ShootChange with { Pitch = .2f }, NPC.position);
                        AITimer = 0;
                        if (!Main.rand.NextBool(4) && attacker.Bottom.Y < NPC.Center.Y - 4)
                        {
                            shootGlow = .2f;
                            NPC.LookAtEntity(attacker);
                            SwapAnimation(JUMPSHOOT);
                            AIState = ActionState.JumpShoot;
                            NPC.netUpdate = true;
                            bool far = NPC.DistanceSQ(attacker.Center) > 800 * 800;
                            NPC.velocity = new Vector2((far ? 4 : -4) * NPC.spriteDirection, -Main.rand.Next(6, 13));
                            break;
                        }
                        SwapAnimation(SHOOT);
                        AIState = ActionState.Shoot;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Shoot:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 300))
                    {
                        SwapAnimation(IDLE);
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }
                    NPC.LookAtEntity(attacker);
                    NPC.velocity.X *= 0.5f;

                    if (AITimer++ == 0)
                        shootGlow = 1;
                    if (AITimer is 40 or 45)
                    {
                        Shoot(new Vector2(NPC.Center.X + (25 * NPC.spriteDirection), NPC.Center.Y + 2), ProjectileType<PicketBolt_Proj_SS>(), NPC.damage, new Vector2(8 * NPC.spriteDirection, Main.rand.NextFloat(-.01f, .01f)), SoundID.Item99);
                    }
                    if (AITimer >= 66)
                    {
                        AITimer = 0;
                        if (attacker.Bottom.Y < NPC.Center.Y - 4 || attacker.Top.Y > NPC.Center.Y + 8)
                        {
                            NPC.LookAtEntity(attacker);
                            SwapAnimation(JUMPSHOOT);
                            AIState = ActionState.JumpShoot;
                            bool far = NPC.DistanceSQ(attacker.Center) > 800 * 800 || attacker.Top.Y > NPC.Center.Y + 8;
                            NPC.velocity = new Vector2((far ? 4 : -4) * NPC.spriteDirection, -Main.rand.Next(8, 15));
                            break;
                        }
                        SwapAnimation(IDLE);
                        AIState = ActionState.Alert;
                    }
                    break;
                case ActionState.JumpShoot:
                    NPC.Redemption().ignoreNewTargeting = true;
                    NPC.LookAtEntity(attacker);
                    AITimer++;
                    if (AITimer % 10 == 0 && NPC.velocity.Y < 0)
                    {
                        Shoot(new Vector2(NPC.Center.X + (25 * NPC.spriteDirection), NPC.Center.Y + 2), ProjectileType<PicketBolt_Proj_SS>(), NPC.damage, new Vector2(8 * NPC.spriteDirection, Main.rand.NextFloat(-.01f, .01f)), SoundID.Item99);
                    }
                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    if (BaseAI.HitTileOnSide(NPC, 3, true, !NPC.Redemption().fallDownPlatform))
                    {
                        AITimer = 0;
                        SwapAnimation(IDLE);
                        AIState = ActionState.Alert;
                    }
                    break;
                case ActionState.SoulMove:
                    SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, ref moveTo, yOffset: 4);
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

            shootGlow -= .03f;
            shootGlow = MathHelper.Max(shootGlow, 0);
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            switch (aniType)
            {
                case IDLE:
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X == 0)
                            NPC.frame.Y = 0;
                        else
                        {
                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter is >= 3 or <= -3)
                            {
                                NPC.frameCounter = 0;
                                NPC.frame.Y += frameHeight;
                                if (NPC.frame.Y > 4 * frameHeight)
                                    NPC.frame.Y = 0;
                            }
                        }
                    }
                    else
                    {
                        NPC.rotation = NPC.velocity.X * 0.05f;
                        NPC.frame.Y = 5 * frameHeight;
                    }
                    break;
                case SHOOT:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 6 * frameHeight)
                        NPC.frame.Y = 6 * frameHeight;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 7 * frameHeight)
                            NPC.frame.Y = 6 * frameHeight;
                    }
                    break;
                case JUMPSHOOT:
                    NPC.rotation = 0;
                    if (NPC.frame.Y < 8 * frameHeight)
                        NPC.frame.Y = 8 * frameHeight;

                    if (NPC.frameCounter++ >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 9 * frameHeight)
                            NPC.frame.Y = 8 * frameHeight;
                    }
                    break;
            }
        }
        public int aniType;
        const short IDLE = 0, SHOOT = 1, JUMPSHOOT = 2;
        private void SwapAnimation(int type = 0)
        {
            NPC.frameCounter = 0;
            NPC.frame.Y = 0;
            aniType = type;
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

            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;

            if (AIState is ActionState.JumpShoot)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(color) * 0.8f * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                }
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            spriteBatch.Draw(glow, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        private float shootGlow;
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (shootGlow > 0)
            {
                Vector2 pos = new(NPC.Center.X + (25 * NPC.spriteDirection), NPC.Center.Y + 2);
                Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
                spriteBatch.Draw(glow, pos - screenPos, null, Color.LightGreen with { A = 0 } * (1 - shootGlow) * .7f, 0, glow.Size() / 2, NPC.scale * shootGlow, 0, 0);
            }
        }
        public void SightCheck(bool focused = false)
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = GetNearestNPC(NPC, 1);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && (NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), !focused, true, false, false) || gotNPC == player.MinionAttackTargetNPC))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                TimerRand = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(1.6f, 2.6f));
        }
    }
    public class PicketBolt_Proj_SS : PicketBolt_Proj
    {
        public override string Texture => "Redemption/NPCs/Kingdom/Alrok/AlrokEyeBolt";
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
    }
}