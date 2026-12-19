using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.PreHM;
using Redemption.Projectiles.Hostile;
using ReLogic.Content;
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
    public class MoonflareSkeleton_SS : SkeletonBase
    {
        public override string Texture => "Redemption/NPCs/PreHM/MoonflareSkeleton";
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            Cast,
            SoulMove = 10
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public bool HasCrown;
        public bool HasHood;

        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 19;

            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCNature[Type] = true;
            ElementID.NPCFire[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 48;
            NPC.damage = 72;
            NPC.friendly = true;
            NPC.defense = 27;
            NPC.lifeMax = 237;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Nature] *= .8f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Fire] *= .8f;
            NPC.Redemption().visionRange = 600;
            NPC.Redemption().spiritSummon = true;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 10; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.SkeletonNotice with { Volume = .5f }, NPC.position);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(HasCrown);
            writer.Write(HasHood);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            HasCrown = reader.ReadBoolean();
            HasHood = reader.ReadBoolean();
        }


        public override bool SpecialNPCTargets(NPC target) => !target.friendly;

        public override bool CheckActive() => false;
        private int runCooldown;
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }
        public override void OnSpawn(IEntitySource source)
        {
            ChoosePersonality();
            SetStats();

            TimerRand = Main.rand.Next(80, 280);
        }
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            SSBase.SpiritBasicAI(NPC, player);

            Entity attacker = Attacker();

            if (Main.rand.NextBool(1500) && !Main.dedServ)
                SoundEngine.PlaySound(AmbientSound, NPC.position);

            switch (AIState)
            {
                case ActionState.Idle:
                    NPC.LookByVelocity();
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
                    NPC.LookByVelocity();
                    SightCheck();

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 280);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, interactDoorStyle: HasEyes ? 2 : 0);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1 * GetMoveSpeed(), 12, 8, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    NPC.LookByVelocity();
                    if (NPC.ThreatenedCheck(ref runCooldown, 180, 2))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, interactDoorStyle: HasEyes ? 2 : 0);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), HasEyes, HasEyes, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    if (NPC.velocity.Y == 0 && NPC.DistanceSQ(attacker.Center) < 100 * 100)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaiveImpactGhost, NPC.position);
                        AITimer = 0;
                        AIState = ActionState.Cast;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.2f, 2f * GetMoveSpeed(), 12, 8, NPC.Center.Y > attacker.Center.Y, attacker, false);

                    break;

                case ActionState.Cast:
                    if (NPC.ThreatenedCheck(ref runCooldown, 180, 2))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }

                    int chargeReduce = HasEyes ? 20 : 0;
                    if (HasCrown)
                        chargeReduce -= 10;

                    if (AITimer < 60 - chargeReduce)
                        NPC.LookAtEntity(attacker);
                    NPC.velocity *= 0;

                    for (int i = 0; i < 2; i++)
                    {
                        int dustIndex = Dust.NewDust(NPC.BottomLeft - new Vector2(0, 1), NPC.width, 1, DustType<MoonflareDust>(), 0f, 0f, 100, default, .8f);
                        Main.dust[dustIndex].velocity.Y -= 4f;
                        Main.dust[dustIndex].velocity.X *= 0f;
                        Main.dust[dustIndex].noGravity = true;
                    }

                    AITimer++;

                    if (AITimer == 60 - chargeReduce)
                    {
                        Vector2 shootPos = new(NPC.Center.X + (17 * NPC.spriteDirection), NPC.Center.Y - 20);
                        DustHelper.DrawCircle(shootPos, DustID.AmberBolt, 10, dustDensity: 2f, dustSize: 2, nogravity: true);
                        DustHelper.DrawCircle(shootPos, DustID.AmberBolt, 12f, dustDensity: 2f, dustSize: 1.6f, nogravity: true);
                        DustHelper.DrawCircle(shootPos, DustID.AmberBolt, 14f, dustDensity: 2f, dustSize: 1.2f, nogravity: true);
                        DustHelper.DrawCircle(shootPos, DustID.AmberBolt, 16f, dustDensity: 2f, dustSize: 1f, nogravity: true);
                        Shoot(shootPos, ProjectileType<MoonflareForce_Proj_SS>(), NPC.damage, Vector2.Zero, SoundID.DD2_EtherianPortalDryadTouch, knockback: 9);
                    }
                    if (AITimer >= 120 - chargeReduce)
                    {
                        AITimer = 0;
                        AIState = ActionState.Alert;
                    }
                    break;
                case ActionState.SoulMove:
                    SSBase.SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, ref moveTo);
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
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (AIState is ActionState.Cast)
            {
                if (NPC.frame.Y < 13 * frameHeight)
                    NPC.frame.Y = 13 * frameHeight;

                NPC.rotation = 0;
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;

                    int chargeReduce = HasEyes ? 20 : 0;
                    if (HasCrown)
                        chargeReduce -= 10;

                    if (AITimer < 55 - chargeReduce)
                    {
                        if (NPC.frame.Y > 14 * frameHeight)
                            NPC.frame.Y = 13 * frameHeight;
                    }
                    else
                    {
                        if (NPC.frame.Y > 18 * frameHeight)
                            NPC.frame.Y = 17 * frameHeight;
                    }
                }
                return;
            }
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 3 * frameHeight)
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
                        if (NPC.frame.Y > 12 * frameHeight)
                            NPC.frame.Y = 5 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 4 * frameHeight;
            }
        }
        public void SightCheck()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = SSBase.GetNearestNPC(NPC);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && (NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), HasEyes, HasEyes, false) || gotNPC == player.MinionAttackTargetNPC))
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(NoticeSound, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public void ChoosePersonality()
        {
            if (Main.rand.NextBool(3))
                HasHood = true;
            if (Main.rand.NextBool(3))
                HasCrown = true;

            if (Main.rand.NextBool(3))
                HasEyes = true;
            NPC.netUpdate = true;
        }
        public override void SetStats()
        {
            int VisionIncrease = 0;
            if (HasCrown)
            {
                NPC.defense += 1;
                NPC.value = (int)(NPC.value * 1.25f);
            }
            if (HasHood)
            {
                NPC.defense += 3;
                VisionIncrease -= 60;
            }

            if (HasEyes)
            {
                NPC.lifeMax = (int)(NPC.lifeMax * 1.1f);
                NPC.life = (int)(NPC.life * 1.1f);
                NPC.defense = (int)(NPC.defense * 1.05f);
                NPC.damage = (int)(NPC.damage * 1.05f);
                NPC.value = (int)(NPC.value * 1.1f);
                NPC.Redemption().visionRange = 600 + VisionIncrease;
            }
            else
                NPC.Redemption().visionRange = 200 + VisionIncrease;
            NPC.netUpdate = true;
        }
        Asset<Texture2D> glow;
        Asset<Texture2D> staffGlow;
        Asset<Texture2D> hood;
        Asset<Texture2D> crown;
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

            glow ??= Request<Texture2D>(Texture + "_Glow");
            staffGlow ??= Request<Texture2D>(Texture + "_Glow2");
            crown ??= Request<Texture2D>(Texture + "_Crown");
            hood ??= Request<Texture2D>(Texture + "_Hood");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center - new Vector2(0, 5);

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (HasEyes && !HasHood)
                spriteBatch.Draw(glow.Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            spriteBatch.Draw(staffGlow.Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (HasHood)
            {
                Rectangle rect = hood.Frame(1, 19, 0, NPC.frame.Y / 66);
                spriteBatch.Draw(hood.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(color), NPC.rotation, new Vector2(rect.Width / 2 + (1 * NPC.spriteDirection), NPC.frame.Height / 2 - 6), NPC.scale, effects, 0);
            }
            if (HasCrown)
            {
                Rectangle rect = crown.Frame(1, 19, 0, NPC.frame.Y / 66);
                spriteBatch.Draw(crown.Value, pos - screenPos, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, new Vector2(rect.Width / 2 + (1 * NPC.spriteDirection), NPC.frame.Height / 2 - 8), NPC.scale, effects, 0);
            }
            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool PreKill()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            SSBase.AddCruxCooldown(player, 15 * 60);
            return base.PreKill();
        }
        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(0f, 0.4f));
        }
    }
    public class MoonflareForce_Proj_SS : MoonflareForce_Proj
    {
        public override string Texture => "Redemption/Textures/BubbleShield2";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjNature[Type] = true;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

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
    }
}