using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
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
    public class BloodGoober_SS : SSBase
    {
        public override string Texture => "Redemption/NPCs/Kingdom/BloodGoober";
        public enum ActionState
        {
            Roll,
            Emerge,
            Alert,
            SoulMove = 10
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 10;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            ElementID.NPCBlood[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            NPC.width = 28;
            NPC.height = 34;
            NPC.damage = 600;
            NPC.defense = 90;
            NPC.lifeMax = 3000;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.knockBackResist = 0.5f;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 10; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 6; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            NPC host = Main.npc[(int)NPC.ai[2]];
            if (!host.active || host.ModNPC is not CoffinSkeleton_SS)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.StrikeInstantKill();
                return;
            }
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            Lighting.AddLight(NPC.Center, .4f * NPC.Opacity, .1f * NPC.Opacity, .1f * NPC.Opacity);
            if (Main.rand.NextBool(1500) && !Main.dedServ)
            {
                switch (Main.rand.Next(3))
                {
                    default:
                        SoundEngine.PlaySound(SoundID.Zombie23 with { Pitch = 1 }, NPC.position);
                        break;
                    case 1:
                        SoundEngine.PlaySound(SoundID.Zombie21 with { Pitch = 1 }, NPC.position);
                        break;
                    case 2:
                        SoundEngine.PlaySound(SoundID.Zombie3 with { Pitch = .8f }, NPC.position);
                        break;
                }
            }
            switch (AIState)
            {
                case ActionState.Roll:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= .96f;

                    if (NPC.velocity.Length() < 2)
                    {
                        AIState = ActionState.Emerge;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Emerge:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= .96f;

                    NPC.rotation.SlowRotation(0, (float)Math.PI / 60);

                    if (NPC.ai[1]++ >= 60 || NPC.rotation == 0)
                    {
                        NPC.ai[1] = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Alert:
                    int cd = 0;
                    NPC.Redemption().ignoreNewTargeting = true;

                    if (NPC.ThreatenedCheck(ref cd, 300))
                    {
                        NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 12, host.Center.Y);
                        NPCHelper.HorizontallyMove(NPC, host.Center, 0.2f, 7f * GetMoveSpeed(), 18, 12, NPC.Center.Y > host.Center.Y, host);
                        break;
                    }
                    NPC.ai[1]--;

                    if (NPC.velocity.Y != 0)
                        NPC.DamageAnyAttackers(0, 5, true);

                    if (NPC.Sight(attacker, 120, true, true) && NPC.ai[1] <= 0 && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        NPC.velocity.X *= 2.4f;
                        NPC.velocity.Y = -Main.rand.NextFloat(2f, 5f);
                        NPC.ai[1] = Main.rand.Next(30, 61);
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 12, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.2f, 7f * GetMoveSpeed(), 18, 12, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;
                case ActionState.SoulMove:
                    cd = 0;
                    SoulMoveState(NPC, ref NPC.ai[0], player, ref NPC.ai[1], ref cd, ref moveTo, yOffset: 4);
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
        public override void FindFrame(int frameHeight)
        {
            if (AIState is ActionState.Roll or ActionState.Emerge)
            {
                NPC.rotation += NPC.velocity.X * 0.07f;
                NPC.frame.Y = 0;
                return;
            }
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation.SlowRotation(0, (float)Math.PI / 20);
                if (NPC.velocity.X == 0)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y = frameHeight;
                }
                else
                {
                    if (NPC.frame.Y < frameHeight)
                        NPC.frame.Y = frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 3 or <= -3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 9 * frameHeight)
                            NPC.frame.Y = frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = -NPC.velocity.X * 0.07f;
                NPC.frame.Y = 9 * frameHeight;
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

            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(0, 0) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);

            if (!noSpiritEffect)
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        public override bool CanHitNPC(NPC target) => NPC.velocity.Y != 0;
    }
}