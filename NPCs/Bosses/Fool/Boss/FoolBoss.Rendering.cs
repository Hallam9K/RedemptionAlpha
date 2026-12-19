using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;

namespace Redemption.NPCs.Bosses.Fool
{
    public partial class FoolBoss
    {
        int aniType;

        float pillarOpacity;
        Vector2 pillarPos;
        float pillarRotation;

        const short IDLE = 0, CHARGE = 1, DUAL_SLASH1 = 2, DUAL_SLASH2 = 3, SHOVEL_SLASH1 = 4, SHOVEL_SLASH2 = 5, SIDEWAYS_SLASH = 6, DOWN_SPELL = 7, SIDE_SPELL = 8, UP_SPELL = 9, MISC_FRAMES = 10, CORKSCREW = 11, SPRINT_WINDUP = 12, SPRINT_SLASH = 13, PARRY = 14, PARRY_HIT = 15, PARRY_END = 16, JAVELIN_PREPARE = 17, JAVELIN_IDLE = 18, JAVELIN_JUMP = 19, JAVELIN_FALL = 20, JAVELIN_GROUNDED = 21, BACKFLIP = 22, P2_INTRO = 23, P2_INTRO2 = 24, P2_ANI = 25, P2_DOWN_SPELL = 26, P2_SIDE_SPELL = 27, P2_UP_SPELL = 28, P2_KICK = 29, P2_CONJURE = 30;
        private void AnimationFrames()
        {
            Player player = GetAnyPlayerTarget();

            int maxFrames = aniType switch
            {
                MISC_FRAMES or JAVELIN_GROUNDED or BACKFLIP => 1,
                JAVELIN_JUMP => 2,
                SPRINT_WINDUP or JAVELIN_FALL or P2_KICK => 3,
                CHARGE or DUAL_SLASH1 => 5,
                SHOVEL_SLASH2 => 8,
                SPRINT_SLASH or PARRY => 9,
                SHOVEL_SLASH1 or DOWN_SPELL or UP_SPELL or SIDE_SPELL or P2_DOWN_SPELL or P2_SIDE_SPELL or P2_UP_SPELL => 10,
                JAVELIN_PREPARE => 11,
                SIDEWAYS_SLASH => 12,
                DUAL_SLASH2 => 13,
                CORKSCREW => 15,
                P2_INTRO => 6,
                P2_ANI => 12,
                _ => 4,
            };
            switch (aniType)
            {
                default:
                    if (++NPC.frameCounter % 5 == 0)
                    {
                        AnimationBeginEffects(player);
                        if (++NPC.frame.Y >= maxFrames)
                        {
                            if (aniType is CHARGE or SHOVEL_SLASH1 or DUAL_SLASH1 or JAVELIN_IDLE or JAVELIN_FALL or JAVELIN_GROUNDED or JAVELIN_JUMP or BACKFLIP or P2_INTRO)
                                NPC.frame.Y = maxFrames - 1;
                            else
                            {
                                if (aniType is SHOVEL_SLASH2)
                                    NPC.position.X += 16 * NPC.spriteDirection;

                                if (aniType >= P2_INTRO)
                                    SwapAnimation(P2_ANI);
                                else
                                    SwapAnimation(IDLE);
                            }
                        }
                    }
                    if (aniType is CHARGE)
                    {
                        if (NPC.frameCounter % 5 == 0)
                        {
                            NPC.frameCounter = 0;
                            if (NPC.velocity.Length() > 5)
                            {
                                if (++NPC.frame.X >= 2)
                                    NPC.frame.X = 0;
                            }
                            else
                            {
                                if (++NPC.frame.X >= 4)
                                    NPC.frame.X = 4;
                            }
                        }
                    }
                    break;
                case IDLE:
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X == 0)
                            NPC.frame.Y = 0;
                        else
                        {
                            int s = 0;
                            if (AIState is ActionState.SprintSlash)
                                s = 10;

                            if (NPC.frame.Y < 4 + s)
                                NPC.frame.Y = 4 + s;
                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter >= (3 + (s / 2)) || NPC.frameCounter <= (-3 - (s / 2)))
                            {
                                if ((NPC.frame.Y is 7 or 11) && !Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.BrickHit with { Volume = .1f, Pitch = -0.6f }, NPC.position);
                                if ((NPC.frame.Y is 16 or 20) && !Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.BrickHit with { Volume = .4f, Pitch = -0.6f }, NPC.position);

                                NPC.frameCounter = 0;
                                if (++NPC.frame.Y > 11 + s)
                                    NPC.frame.Y = 4 + s;
                            }
                        }
                    }
                    else
                    {
                        if ((NPC.spriteDirection == -1 && NPC.velocity.X >= 8) || (NPC.spriteDirection == 1 && NPC.velocity.X <= -8))
                            NPC.frame.Y = 12;
                        else if ((NPC.spriteDirection == 1 && NPC.velocity.X >= 8) || (NPC.spriteDirection == -1 && NPC.velocity.X <= -8))
                            NPC.frame.Y = 13;
                        else
                            NPC.frame.Y = 3;
                    }
                    break;
                case P2_ANI:
                    NPC.frame.X = 0;
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        NPC.rotation = 0;
                        if (NPC.velocity.X == 0)
                        {
                            if (++NPC.frameCounter % 20 == 0)
                            {
                                NPC.frameCounter = 0;
                                if (++NPC.frame.Y >= 4)
                                    NPC.frame.Y = 0;
                            }
                        }
                        else
                        {
                            if (NPC.frame.Y < 4)
                                NPC.frame.Y = 4;
                            NPC.frameCounter += NPC.velocity.X * 0.5f;
                            if (NPC.frameCounter >= 3 || NPC.frameCounter <= -3)
                            {
                                if ((NPC.frame.Y is 6) && !Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.BrickHit with { Volume = .1f, Pitch = -0.6f }, NPC.position);
                                if ((NPC.frame.Y is 10) && !Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.BrickHit with { Volume = .4f, Pitch = -0.6f }, NPC.position);

                                NPC.frameCounter = 0;
                                if (++NPC.frame.Y > 11)
                                    NPC.frame.Y = 4;
                            }
                        }
                    }
                    else
                    {
                        NPC.frame.X = 1;
                        if (NPC.velocity.Y >= 0)
                        {
                            if (NPC.frame.Y < 2)
                                NPC.frame.Y = 2;

                            if (++NPC.frameCounter >= 5)
                            {
                                NPC.frameCounter = 0;
                                if (++NPC.frame.Y > 4)
                                    NPC.frame.Y = 4;
                            }
                        }
                        else
                        {
                            if (++NPC.frameCounter >= 5)
                            {
                                NPC.frameCounter = 0;
                                if (++NPC.frame.Y > 2)
                                    NPC.frame.Y = 2;
                            }
                        }
                    }
                    break;
                case PARRY:
                    if (++NPC.frameCounter % 5 == 0)
                    {
                        AnimationBeginEffects(player);
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 5)
                            NPC.frame.Y = 4;
                    }
                    break;
                case PARRY_END:
                    if (NPC.frame.Y < 7)
                        NPC.frame.Y = 7;

                    if (++NPC.frameCounter % 5 == 0)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 9)
                        {
                            NPC.frame.Y = 0;
                            SwapAnimation(IDLE);
                        }
                    }
                    break;
                case PARRY_HIT:
                    if (NPC.frame.Y < 5)
                        NPC.frame.Y = 5;

                    if (++NPC.frameCounter % 2 == 0)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 6)
                            SwapAnimation(PARRY, true);
                    }
                    break;
                case JAVELIN_IDLE:
                    if (++NPC.frameCounter % 8 == 0)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= maxFrames)
                            NPC.frame.Y = 0;
                    }
                    break;
                case P2_INTRO2:
                    if (NPC.frame.Y < 6)
                        NPC.frame.Y = 6;

                    if (++NPC.frameCounter % 8 == 0)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= maxFrames + 6)
                            NPC.frame.Y = 6;
                    }
                    break;
                case P2_KICK:
                    if (++NPC.frameCounter > 4)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 2)
                            NPC.frame.Y = 0;
                    }
                    break;
                case P2_CONJURE:
                    if (++NPC.frameCounter > 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 8)
                            NPC.frame.Y = 5;
                    }
                    break;
            }
        }
        float afterimageOpacity;
        float magicOpacity;
        float drawTimer;
        float eyeFlareOpacity;
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;

        float clockOpacity;
        float handRot;
        Asset<Texture2D> magicRing;
        Asset<Texture2D> handMinute;
        Asset<Texture2D> handHour;

        Vector2 eyeFlareOffset;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (IsEcho)
                drawColor = RedeColor.NebColour.WithAlpha(0.4f);

            Vector2 drawCenter = NPC.Center + new Vector2(0, NPC.gfxOffY);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture;
            Rectangle rect;
            Vector2 origin;
            switch (aniType)
            {
                default:
                    texture = TextureAssets.Npc[Type].Value;
                    rect = texture.Frame(1, Main.npcFrameCount[Type], 0, NPC.frame.Y);
                    origin = NPC.frame.Size() / 2 + new Vector2(46 * NPC.spriteDirection, 1);
                    break;
                case CHARGE:
                    texture = Charge.Value;
                    rect = texture.Frame(1, 5, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 - new Vector2(33 * NPC.spriteDirection, 0);
                    break;
                case DUAL_SLASH1:
                    texture = DualSlash1.Value;
                    rect = texture.Frame(1, 5, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(5 * NPC.spriteDirection, 38);
                    break;
                case DUAL_SLASH2:
                    texture = DualSlash2.Value;
                    rect = texture.Frame(1, 13, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(29 * NPC.spriteDirection, -1);
                    break;
                case SHOVEL_SLASH1:
                    texture = ShovelSlash1.Value;
                    rect = texture.Frame(1, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 - new Vector2(22 * NPC.spriteDirection, -10);
                    break;
                case SHOVEL_SLASH2:
                    texture = ShovelSlash2.Value;
                    rect = texture.Frame(1, 8, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 - new Vector2(21 * NPC.spriteDirection, -37);
                    break;
                case SIDEWAYS_SLASH:
                    texture = SidewaysSlash.Value;
                    rect = texture.Frame(1, 12, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(29 * NPC.spriteDirection, -1);
                    break;
                case DOWN_SPELL:
                    texture = DownSpell.Value;
                    rect = texture.Frame(1, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(42 * NPC.spriteDirection, -1);
                    break;
                case SIDE_SPELL:
                    texture = SideSpell.Value;
                    rect = texture.Frame(1, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(37 * NPC.spriteDirection, -1);
                    break;
                case UP_SPELL:
                    texture = UpSpell.Value;
                    rect = texture.Frame(1, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(42 * NPC.spriteDirection, 2);
                    break;
                case MISC_FRAMES:
                    texture = MiscFrames.Value;
                    rect = texture.Frame(1, 1, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(9 * NPC.spriteDirection, 3);
                    break;
                case CORKSCREW:
                    texture = Corkscrew.Value;
                    rect = texture.Frame(1, 15, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(11 * NPC.spriteDirection, 29);
                    break;
                case SPRINT_WINDUP:
                    texture = SprintWindup.Value;
                    rect = texture.Frame(1, 3, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(20 * NPC.spriteDirection, 31);
                    break;
                case SPRINT_SLASH:
                    texture = SprintSlash.Value;
                    rect = texture.Frame(1, 9, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(8 * NPC.spriteDirection, 32);
                    break;
                case PARRY or PARRY_END or PARRY_HIT:
                    texture = Parry.Value;
                    rect = texture.Frame(1, 9, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(25 * NPC.spriteDirection, 25);
                    break;
                case JAVELIN_PREPARE:
                    texture = JavelinPrepare.Value;
                    rect = texture.Frame(1, 11, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(15 * NPC.spriteDirection, 19);
                    break;
                case JAVELIN_IDLE:
                    texture = JavelinIdle.Value;
                    rect = texture.Frame(1, 4, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-12 * NPC.spriteDirection, -2);
                    break;
                case JAVELIN_JUMP:
                    texture = JavelinSlamJump.Value;
                    rect = texture.Frame(1, 2, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-8 * NPC.spriteDirection, 25);
                    break;
                case JAVELIN_FALL:
                    if (NPC.frame.Y < 1)
                    {
                        texture = JavelinSlamJumpToFall.Value;
                        rect = texture.Frame(1, 1, 0, NPC.frame.Y);
                        origin = rect.Size() / 2 + new Vector2(-24 * NPC.spriteDirection, -18);
                    }
                    else
                    {
                        texture = JavelinSlamFall.Value;
                        rect = texture.Frame(1, 2, 0, NPC.frame.Y - 1);
                        origin = rect.Size() / 2 + new Vector2(-6 * NPC.spriteDirection, -25);
                    }
                    break;
                case JAVELIN_GROUNDED:
                    texture = JavelinSlamGrounded.Value;
                    rect = texture.Frame(1, 1, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-9 * NPC.spriteDirection, -2);
                    break;
                case BACKFLIP:
                    texture = Backflip.Value;
                    rect = texture.Frame(1, 1, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-9 * NPC.spriteDirection, -24);
                    break;
                case P2_INTRO or P2_INTRO2:
                    texture = P2Intro.Value;
                    rect = texture.Frame(1, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-20 * NPC.spriteDirection, 10);
                    break;
                case P2_ANI:
                    texture = P2.Value;
                    if (NPC.frame.X == 1)
                        rect = new(130, NPC.frame.Y * 66, 130, 66);
                    else
                        rect = texture.Frame(2, 20, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(5 * NPC.spriteDirection, -1);
                    break;
                case P2_DOWN_SPELL:
                    texture = FoolBoss_P2.P2_DownSpell.Value;
                    rect = texture.Frame(2, 11, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    break;
                case P2_SIDE_SPELL:
                    texture = FoolBoss_P2.P2_SideSpell.Value;
                    rect = texture.Frame(2, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    break;
                case P2_UP_SPELL:
                    texture = FoolBoss_P2.P2_UpSpell.Value;
                    rect = texture.Frame(2, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, 2);
                    break;
                case P2_KICK:
                    texture = FoolBoss_P2.P2_Kick.Value;
                    rect = texture.Frame(2, 3, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(2 * NPC.spriteDirection, 9);
                    break;
                case P2_CONJURE:
                    texture = FoolBoss_P2.P2_ConjureBlade.Value;
                    rect = texture.Frame(2, 12, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-13 * NPC.spriteDirection, 22);
                    break;
            }

            float rot = 0;
            if (wackyRotation)
                rot = NPC.spriteDirection == -1 ? (float)Math.PI : 0;

            Asset<Texture2D> glow2 = CommonTextures.BigFlare;

            if (clockOpacity > 0)
            {
                magicRing ??= Request<Texture2D>("Redemption/Textures/magic_02");
                handMinute ??= Request<Texture2D>("Redemption/Textures/magic_hand2");
                handHour ??= Request<Texture2D>("Redemption/Textures/magic_hand1");
                spriteBatch.Draw(magicRing.Value, NPC.Center - screenPos, null, new Color(241, 215, 108, 0) * clockOpacity * .5f, 0, magicRing.Size() / 2, NPC.scale, 0, 0);
                spriteBatch.Draw(handMinute.Value, NPC.Center - screenPos, null, new Color(241, 215, 108, 0) * clockOpacity, handRot * 12, handMinute.Size() / 2, NPC.scale + .2f, 0, 0);
                spriteBatch.Draw(handHour.Value, NPC.Center - screenPos, null, new Color(241, 215, 108, 0) * clockOpacity, handRot, handHour.Size() / 2, NPC.scale + .2f, 0, 0);
            }

            if (!NPC.IsABestiaryIconDummy && magicOpacity > 0)
            {
                Main.EntitySpriteDraw(glow2.Value, drawCenter - screenPos, null, NPC.GetAlpha(Color.LightGreen with { A = 0 }) * magicOpacity, 0, glow2.Size() / 2, NPC.scale * .5f, effects, 0);

                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawCenter - screenPos, rect, Color.LightGreen, NPC.rotation + rot, origin, NPC.scale, effects, magicOpacity * NPC.Opacity);
            }
            if (!NPC.IsABestiaryIconDummy && afterimageOpacity > 0)
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    Color color = drawColor * ((oldPos.Length - i) / (float)oldPos.Length);
                    spriteBatch.Draw(texture, oldPos[i] - screenPos + new Vector2(0, NPC.gfxOffY), rect, NPC.GetAlpha(color) * afterimageOpacity, oldrot[i] + rot, origin, NPC.scale, effects, 0);
                }
            }
            spriteBatch.Draw(texture, drawCenter - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
            switch (aniType)
            {
                case CHARGE:
                    if (NPC.frame.Y >= 4 && NPC.frame.X < 4)
                    {
                        rect = SlashEffect_Charge.Frame(1, 4, 0, NPC.frame.X);
                        origin = rect.Size() / 2 - new Vector2(104 * NPC.spriteDirection, 5);
                        spriteBatch.Draw(SlashEffect_Charge.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case DUAL_SLASH2:
                    if (NPC.frame.Y is 0 or 1 or 2)
                    {
                        rect = SlashEffect_Down.Frame(1, 3, 0, NPC.frame.Y);
                        origin = rect.Size() / 2 - new Vector2(4 * NPC.spriteDirection, -19);
                        spriteBatch.Draw(SlashEffect_Down.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    if (NPC.frame.Y is 5 or 6 or 7)
                    {
                        rect = SlashEffect_Side.Frame(1, 3, 0, NPC.frame.Y - 5);
                        origin = rect.Size() / 2 - new Vector2(56 * NPC.spriteDirection, 9);
                        spriteBatch.Draw(SlashEffect_Side.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case SHOVEL_SLASH2:
                    if (NPC.frame.Y is 0 or 1 or 2)
                    {
                        rect = SlashEffect_Shovel.Frame(1, 3, 0, NPC.frame.Y);
                        origin = rect.Size() / 2 - new Vector2(66 * NPC.spriteDirection, -39);
                        spriteBatch.Draw(SlashEffect_Shovel.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case SIDEWAYS_SLASH:
                    if (NPC.frame.Y is 4 or 5 or 6)
                    {
                        rect = SlashEffect_Side.Frame(1, 3, 0, NPC.frame.Y - 4);
                        origin = rect.Size() / 2 - new Vector2(56 * NPC.spriteDirection, 9);
                        spriteBatch.Draw(SlashEffect_Side.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case DOWN_SPELL:
                    if (NPC.frame.Y is > 1 and <= 7)
                    {
                        rect = DownSpell_Glow.Frame(1, 7, 0, NPC.frame.Y - 1);
                        origin = rect.Size() / 2 + new Vector2(-15 * NPC.spriteDirection, -1);
                        spriteBatch.Draw(DownSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case SIDE_SPELL:
                    if (NPC.frame.Y is > 1 and <= 7)
                    {
                        rect = SideSpell_Glow.Frame(1, 7, 0, NPC.frame.Y - 1);
                        origin = rect.Size() / 2 + new Vector2(37 * NPC.spriteDirection, -1);
                        spriteBatch.Draw(SideSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case UP_SPELL:
                    if (NPC.frame.Y is > 1 and <= 7)
                    {
                        rect = UpSpell_Glow.Frame(1, 7, 0, NPC.frame.Y - 1);
                        origin = rect.Size() / 2 + new Vector2(-15 * NPC.spriteDirection, 2);
                        spriteBatch.Draw(UpSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case SPRINT_SLASH:
                    if (NPC.frame.Y is 1 or 2 or 3 or 4)
                    {
                        rect = SlashEffect_Sprint.Frame(1, 4, 0, NPC.frame.Y - 1);
                        origin = rect.Size() / 2 - new Vector2(-3 * NPC.spriteDirection, -17);
                        spriteBatch.Draw(SlashEffect_Sprint.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case P2_DOWN_SPELL:
                    rect = FoolBoss_P2.P2_DownSpell_Glow.Frame(2, 11, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    spriteBatch.Draw(FoolBoss_P2.P2_DownSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case P2_SIDE_SPELL:
                    rect = FoolBoss_P2.P2_SideSpell_Glow.Frame(2, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    spriteBatch.Draw(FoolBoss_P2.P2_SideSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case P2_UP_SPELL:
                    rect = FoolBoss_P2.P2_UpSpell_Glow.Frame(2, 10, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, 2);
                    spriteBatch.Draw(FoolBoss_P2.P2_UpSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
            }

            if (eyeFlareOpacity > 0)
            {
                spriteBatch.Draw(CommonTextures.WhiteFlare.Value, drawCenter + eyeFlareOffset - screenPos, null, NPC.GetAlpha(Color.LightGreen with { A = 0 }) * eyeFlareOpacity, 0, CommonTextures.WhiteFlare.Size() / 2, NPC.scale * .8f, 0, 0);
            }
            if (gleamFlare)
            {
                spriteBatch.Draw(glow2.Value, drawCenter + new Vector2(20 * NPC.spriteDirection, 0) - screenPos, null, NPC.GetAlpha(Color.LightGreen with { A = 0 }) * magicOpacity, MathHelper.PiOver2, glow2.Size() / 2, NPC.scale * .8f * Main.rand.NextFloat(.9f, 1f), effects, 0);
                spriteBatch.Draw(glow2.Value, drawCenter + new Vector2(20 * NPC.spriteDirection, 0) - screenPos, null, NPC.GetAlpha(Color.LightGreen with { A = 0 }) * magicOpacity * Main.rand.NextFloat(.7f, 1f), -MathHelper.PiOver2, glow2.Size() / 2, NPC.scale * Main.rand.NextFloat(.9f, 1f), effects, 0);
            }

            if (pillarOpacity > 0)
            {
                Asset<Texture2D> pillarTex = TextureAssets.Projectile[ProjectileType<FoolBoss_Pillar>()];
                Color pillarColor = Lighting.GetColor(pillarPos.ToTileCoordinates());

                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, pillarTex.Value, ref drawTimer, pillarPos - screenPos, null, Color.LightGreen, pillarRotation, pillarTex.Size() / 2, 1, 0, pillarOpacity);

                spriteBatch.Draw(pillarTex.Value, pillarPos - screenPos, null, NPC.GetAlpha(pillarColor) * pillarOpacity, pillarRotation, pillarTex.Size() / 2, 1, 0, 0);
            }
            return false;
        }

    }
}