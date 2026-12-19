using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly.SpiritSummons
{
    public class BloodAmalgam_SS : SSBase
    {
        public override string Texture => "Redemption/NPCs/Kingdom/BloodAmalgam";
        public enum ActionState
        {
            Awaking,
            Idle,
            Wander,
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
            Main.npcFrameCount[NPC.type] = 15;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            ElementID.NPCBlood[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.width = 80;
            NPC.height = 48;
            NPC.damage = 1800;
            NPC.defense = 120;
            NPC.lifeMax = 18000;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.knockBackResist = 0f;
            NPC.Redemption().visionRange = 700;
            CooldownTime = 40 * 60;
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }

        private int runCooldown;
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            if (AIState is ActionState.Awaking)
                Lighting.AddLight(NPC.Center, .2f * NPC.Opacity, 0, 0);
            else
                Lighting.AddLight(NPC.Center, .8f * NPC.Opacity, .1f * NPC.Opacity, .1f * NPC.Opacity);

            if (Main.rand.NextBool(1000))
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
                case ActionState.Awaking:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (AITimer++ == 1 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.SoulfulSkeletonNotice with { Pitch = -1 }, NPC.position);
                    if (AITimer < 100)
                        NPC.rotation = Main.rand.NextFloat(-.1f, .1f);
                    if (AITimer == 100)
                    {
                        player.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                        player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 15;
                        SoundEngine.PlaySound(SoundID.NPCDeath51 with { Volume = 2, Pitch = -1 }, NPC.position);
                        Flare = true;
                        NPC.rotation = 0;
                        NPC.velocity.Y -= 4;
                    }
                    if (AITimer >= 110)
                    {
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;

                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
                    if (AITimer >= TimerRand || NPC.DistanceSQ(player.Center) > 200 * 200)
                    {
                        moveTo = NPC.FindGround(30);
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
                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 120);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 30, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.1f, 3f * GetMoveSpeed(), 20, 14, NPC.Center.Y > moveTo.Y * 16, player);

                    SightCheck();
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 380))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }

                    if (!NPC.Sight(attacker, NPC.GetVisionRange() + 100, false, true, blind: true, moveThreshold: 4))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPC.DamageAnyAttackers(0, 8);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.15f, 22f * GetMoveSpeed(), 40, 14, NPC.Center.Y > attacker.Center.Y, attacker);

                    break;
                case ActionState.SoulMove:
                    SoulMoveState(NPC, ref AITimer, player, ref TimerRand, ref runCooldown, ref moveTo, 1, 1.5f, 20);
                    break;
            }
            if (Main.myPlayer == player.whoAmI && NPC.DistanceSQ(player.Center) > 2000 * 2000)
            {
                NPC.Center = player.Center;
                NPC.velocity *= 0.1f;
                NPC.netUpdate = true;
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
            if (AIState is ActionState.Awaking)
            {
                NPC.width = 56;
                NPC.height = 48;
            }
            else
            {
                NPC.width = 80;
                NPC.height = 48;
            }
            if (Flare)
            {
                FlareTimer++;
                if (FlareTimer > 60)
                {
                    Flare = false;
                    FlareTimer = 0;
                }
            }
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (AIState is ActionState.Awaking)
            {
                NPC.frame.Y = 14 * frameHeight;
                return;
            }
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 7 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                }
                else
                {
                    if (NPC.frame.Y < 8 * frameHeight)
                        NPC.frame.Y = 8 * frameHeight;
                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 5 or <= -5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 13 * frameHeight)
                            NPC.frame.Y = 8 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 11 * frameHeight;
            }
        }

        public void SightCheck()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            int gotNPC = GetNearestNPC(NPC);
            if (player.MinionAttackTargetNPC != -1)
                gotNPC = player.MinionAttackTargetNPC;
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, true, blind: true, moveThreshold: 4))
            {
                SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        private bool Flare;
        private float FlareTimer;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Texture2D trail = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int y = -8;
            if (AIState is ActionState.Awaking)
                y = 8;

            bool noSpiritEffect = NoSpiritEffect(NPC);
            Color color = noSpiritEffect ? drawColor : Color.White;
            if (!noSpiritEffect)
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(trail, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, y + NPC.gfxOffY), NPC.frame, NPC.GetAlpha(RedeColor.VlitchGlowColour) * 0.4f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            }

            spriteBatch.Draw(texture, NPC.Center + new Vector2(0, y) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Flare)
            {
                int y = -8;
                if (AIState is ActionState.Awaking)
                    y = 8;

                Vector2 position = NPC.Center - screenPos + new Vector2(0, y + NPC.gfxOffY);
                Vector2 position2 = NPC.Center - screenPos + new Vector2(11 * NPC.spriteDirection, y + 1 + NPC.gfxOffY);
                Vector2 position3 = NPC.Center - screenPos + new Vector2(-16 * NPC.spriteDirection, y + 5 + NPC.gfxOffY);
                Vector2 position4 = NPC.Center - screenPos + new Vector2(-16 * NPC.spriteDirection, y + -8 + NPC.gfxOffY);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position, Color.Red, NPC.rotation);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position2, Color.Red, NPC.rotation, .95f);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position3, Color.Red, NPC.rotation, .7f);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position4, Color.Red, NPC.rotation, .5f);
            }
        }

        public override bool CanHitNPC(NPC target) => AIState == ActionState.Alert;

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.Awaking)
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
                for (int i = 0; i < 30; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 2f);
                    Main.dust[dustIndex].velocity *= 2f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, 0, 0, Scale: 2);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }
    }
}