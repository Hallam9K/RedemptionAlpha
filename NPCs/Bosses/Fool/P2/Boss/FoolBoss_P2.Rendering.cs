using Microsoft.Build.Tasks;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Soulless;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        int aniType;
        const short IDLE = 0, WALL_IDLE = 1, MIDAIR_THROW = 2, CHARGE_SLASH = 3, DRILLRUSH = 4, RAPID_STAB_PREPARE = 5, RAPID_STAB = 6, SIDE_SPELL = 7, DOWN_SPELL = 8, UP_SPELL = 9, WALL_CAST = 10, WALL_CAST_END = 11, WALL_DRILLRUSH = 12, COUNTER_STANCE = 13, CHRONO_COUNTER = 14, MIDAIR_SPELL = 15, CONJURE_BLADE = 16, CONJURE_BLADE_END = 17, MIDAIR_KICK = 18, FORWARD_SPIKE = 19, DOWNWARD_THRUST = 20, GROUNDED = 21, GRAB = 22, GRAB_END = 23, STOMP = 24, DEFEAT = 25, DESP_RAISE = 26, DESP_RAISE2 = 27, DESP_SHOUT = 28;

        bool inAir;
        int drillSFXFrame;

        float pillarOpacity;
        Vector2 pillarPos;
        Vector2 pillarLastPos;
        float pillarRotation;
        public bool noBlade;
        public bool greatBlade;
        private void AnimationFrames()
        {
            Player player = GetAnyPlayerTarget();
            noBlade = phase > 0 || greatBlade;

            int maxFrames = aniType switch
            {
                RAPID_STAB_PREPARE or WALL_IDLE => 4,
                WALL_DRILLRUSH or GRAB => 5,
                CHARGE_SLASH or RAPID_STAB => 9,
                DOWN_SPELL or SIDE_SPELL or UP_SPELL or MIDAIR_SPELL or DRILLRUSH => 10,
                WALL_CAST => 9,
                FORWARD_SPIKE or STOMP or GRAB_END => 7,
                MIDAIR_KICK => 3,
                CONJURE_BLADE_END => 12,
                _ => 4,
            };
            if (noBlade)
            {
                if (aniType == STOMP)
                    maxFrames += 2;
                if (aniType == DOWN_SPELL)
                    maxFrames++;
                if (aniType == CONJURE_BLADE_END)
                    maxFrames--;
            }
            int maxCounter = aniType switch
            {
                FORWARD_SPIKE or WALL_CAST => 4,
                _ => 5,
            };
            NPC.frame.X = 0;
            switch (aniType)
            {
                default:
                    if (++NPC.frameCounter % maxCounter == 0)
                    {
                        AnimationBeginEffects(player);
                        if (++NPC.frame.Y >= maxFrames)
                        {
                            if (aniType is FORWARD_SPIKE or WALL_DRILLRUSH or RAPID_STAB_PREPARE or WALL_CAST or GRAB)
                                NPC.frame.Y = maxFrames - 1;
                            else
                            {
                                SwapAnimation(IDLE);
                            }
                        }
                    }
                    break;
                case IDLE:
                    NPC.frame.X = 0;
                    if (NPC.collideY || NPC.velocity.Y == 0)
                    {
                        if (inAir)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y = 0;
                            inAir = false;
                        }
                        NPC.rotation = 0;
                        if (noBlade)
                        {
                            if (++NPC.frameCounter % 10 == 0)
                            {
                                NPC.frameCounter = 0;
                                if (++NPC.frame.Y >= 6)
                                    NPC.frame.Y = 0;
                            }
                        }
                        else
                        {
                            if (NPC.velocity.X == 0)
                            {
                                if (NPC.frame.Y >= 4)
                                    NPC.frame.Y = 0;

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
                                if (NPC.frameCounter >= 5 || NPC.frameCounter <= -5)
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
                    }
                    else
                    {
                        if (!inAir)
                        {
                            NPC.frameCounter = 0;
                            NPC.frame.Y = 0;
                            inAir = true;
                        }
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
                case WALL_IDLE:
                    NPC.rotation = 0;
                    if (NPC.velocity.X == 0)
                    {
                        if (++NPC.frameCounter > 4)
                        {
                            NPC.frameCounter = 0;
                            int endFrame = noBlade ? 6 : 4;
                            if (++NPC.frame.Y >= endFrame)
                                NPC.frame.Y = 0;
                        }
                    }
                    break;
                case MIDAIR_THROW:
                    NPC.frame.Y = 0;
                    break;
                case DRILLRUSH:
                    for (int i = 0; i < 10; i++)
                    {
                        Vector2 dir = NPC.velocity.RotatedBy(.3f);
                        Vector2 vel = dir * Main.rand.NextFloat(.2f, .5f);
                        Vector2 pos = NPC.Center + NPC.velocity * 4;
                        Dust d = Dust.NewDustPerfect(pos + RedeHelper.OffsetWithRotation(NPC, -20 * NPC.spriteDirection, 0), DustType<DustSpark>(), -vel, Scale: Main.rand.NextFloat(1, 2));
                        d.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                        d.noGravity = true;
                        dir = NPC.velocity.RotatedBy(-0.3f);
                        vel = dir * Main.rand.NextFloat(.2f, .5f);
                        pos = NPC.Center + NPC.velocity * 4;
                        d = Dust.NewDustPerfect(pos + RedeHelper.OffsetWithRotation(NPC, 20 * NPC.spriteDirection, 0), DustType<DustSpark>(), -vel, Scale: Main.rand.NextFloat(1, 2));
                        d.color = !noBlade ? new Color(232, 177, 18) : new Color(18, 255, 150);
                        d.noGravity = true;
                    }

                    if (++NPC.frameCounter > 3)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 10)
                            NPC.frame.Y = 0;
                        if (++drillSFXFrame >= 3)
                        {
                            drillSFXFrame = 0;
                        }
                        SoundEngine.PlaySound(SoundID.Item23.WithVolumeScale(.8f).WithPitchOffset(.5f).WithPitchVariance(1), NPC.position);
                    }
                    break;
                case RAPID_STAB:
                    if (++NPC.frameCounter > 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 9)
                            NPC.frame.Y = 0;

                        if (NPC.frame.Y % 2 == 1)
                        {
                            SoundEngine.PlaySound(CustomSounds.PlungingJavelin.WithPitchOffset(-0.5f) with { MaxInstances = 5 }, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.NimbleThrust.WithPitchOffset(-0.2f).WithPitchVariance(0.5f) with { Volume = 1, MaxInstances = 5 }, NPC.position);
                        }
                    }
                    break;
                case WALL_CAST:
                    if (++NPC.frameCounter % maxCounter == 0)
                    {
                        if (noBlade)
                            maxFrames = 6;

                        AnimationBeginEffects(player);
                        if (++NPC.frame.Y >= maxFrames)
                            NPC.frame.Y = maxFrames - 1;
                    }
                    break;
                case WALL_CAST_END:
                    if (++NPC.frameCounter > 4)
                    {
                        maxFrames = 12;
                        if (noBlade)
                            maxFrames = 10;

                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= maxFrames)
                            SwapAnimation(WALL_IDLE);
                    }
                    break;
                case COUNTER_STANCE:
                    NPC.rotation = 0;
                    NPC.frame.Y = 0;
                    break;
                case CHRONO_COUNTER:
                    NPC.rotation = 0;
                    NPC.frame.Y = 0;
                    break;
                case CONJURE_BLADE:
                    if (++NPC.frameCounter > 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 8)
                            NPC.frame.Y = 5;
                    }
                    break;
                case DOWNWARD_THRUST:
                    NPC.rotation = 0;
                    if (++NPC.frameCounter > 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 6)
                            NPC.frame.Y = 4;
                    }
                    break;
                case MIDAIR_KICK:
                    if (++NPC.frameCounter > 4)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 2)
                            NPC.frame.Y = 0;
                    }
                    break;
                case GROUNDED:
                    NPC.frameCounter = 0;
                    if (noBlade)
                    {
                        if (NPC.frame.Y < 1 || NPC.frame.Y > 2)
                            NPC.frame.Y = 1;
                        break;
                    }
                    NPC.frame.Y = 0;
                    break;
                case DEFEAT:
                    NPC.frameCounter = 0;
                    break;
                case DESP_RAISE:
                    if (NPC.frame.Y < 3)
                        NPC.frame.Y = 3;

                    if (++NPC.frameCounter > 4)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 7)
                            NPC.frame.Y = 5;
                    }
                    break;
                case DESP_RAISE2:
                    if (NPC.frame.Y < 8)
                        NPC.frame.Y = 8;

                    if (++NPC.frameCounter > 4)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 11)
                            NPC.frame.Y = 9;
                    }
                    break;
                case DESP_SHOUT:
                    if (NPC.frame.Y < 12)
                        NPC.frame.Y = 12;

                    if (++NPC.frameCounter > 4)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y > 15)
                            NPC.frame.Y = 13;
                    }
                    break;
            }
        }
        float afterimageOpacity;
        float magicOpacity;
        float drawTimer;
        float eyeFlareOpacity;
        float guardPointOpacity;
        Vector2 posShake;
        float posShake2;
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Kingdom.Value : null;

        float clockOpacity;
        float handRot;
        Asset<Texture2D> magicRing;
        Asset<Texture2D> handMinute;
        Asset<Texture2D> handHour;

        Vector2 eyeFlareOffset;
        private float godrayFade;
        private float crumblingTimer;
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
                    int yOffset = 0;
                    int yOffset2 = 0;
                    if (noBlade)
                    {
                        yOffset = 12;
                        yOffset2 = 648;
                    }

                    if (NPC.frame.X == 1)
                        rect = new(130, yOffset2 + (NPC.frame.Y * 66), 130, 66);
                    else
                        rect = texture.Frame(2, 20, 0, NPC.frame.Y + yOffset);
                    origin = rect.Size() / 2 + new Vector2(5 * NPC.spriteDirection, -3);
                    break;
                case CONJURE_BLADE or CONJURE_BLADE_END:
                    texture = P2_ConjureBlade.Value;
                    rect = texture.Frame(2, 12, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-13 * NPC.spriteDirection, 22);
                    break;
                case WALL_IDLE:
                    texture = P2_Wall_Idle.Value;
                    if (noBlade)
                        rect = texture.Frame(2, 6, 1, NPC.frame.Y);
                    else
                        rect = texture.Frame(2, 6, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 - new Vector2(8 * NPC.spriteDirection, 16);
                    break;
                case MIDAIR_THROW:
                    texture = P2_Jump.Value;
                    rect = texture.Frame();
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -5);
                    break;
                case CHARGE_SLASH:
                    texture = P2_ChargeSlash.Value;
                    rect = texture.Frame(1, 9, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(12 * NPC.spriteDirection, 13);
                    break;
                case DRILLRUSH:
                    texture = P2_DrillRush.Value;
                    if (noBlade)
                    {
                        rect = texture.Frame(2, 10, 1, NPC.frame.Y);
                        origin = rect.Size() / 2 - new Vector2(0, -1);
                    }
                    else
                    {
                        rect = new(0, NPC.frame.Y * 102, 102, 44);
                        origin = rect.Size() / 2 - new Vector2(0, -10);
                    }
                    break;
                case RAPID_STAB_PREPARE:
                    texture = P2_RapidStabs1.Value;
                    rect = texture.Frame(1, 4, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -5);
                    break;
                case RAPID_STAB:
                    texture = P2_RapidStabs2.Value;
                    rect = texture.Frame(1, 9, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-32 * NPC.spriteDirection, -10);
                    break;
                case DOWN_SPELL:
                    texture = P2_DownSpell.Value;
                    rect = texture.Frame(2, 11, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    break;
                case SIDE_SPELL:
                    texture = P2_SideSpell.Value;
                    rect = texture.Frame(2, 10, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    break;
                case UP_SPELL:
                    texture = P2_UpSpell.Value;
                    rect = texture.Frame(2, 10, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    break;
                case MIDAIR_SPELL:
                    texture = P2_MidAirSpell.Value;
                    rect = texture.Frame(2, 10, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(24 * NPC.spriteDirection, -1);
                    break;
                case WALL_CAST or WALL_CAST_END:
                    texture = P2_Wall_Cast.Value;
                    rect = texture.Frame(2, 12, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-30 * NPC.spriteDirection, 11);
                    break;
                case WALL_DRILLRUSH:
                    texture = P2_Wall_DrillRush.Value;
                    rect = texture.Frame(1, 5, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-24 * NPC.spriteDirection, -7);
                    break;
                case FORWARD_SPIKE:
                    texture = P2_ForwardSpike.Value;
                    rect = texture.Frame(1, 7, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-5 * NPC.spriteDirection, 8);
                    break;
                case DOWNWARD_THRUST:
                    texture = P2_DownwardThrust.Value;
                    rect = texture.Frame(1, 7, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-8 * NPC.spriteDirection, -7);
                    break;
                case GROUNDED or DESP_RAISE or DESP_RAISE2 or DESP_SHOUT:
                    texture = P2_Grounded.Value;
                    rect = texture.Frame(1, 16, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, 0);
                    break;
                case GRAB or GRAB_END:
                    texture = P2_Grab.Value;
                    rect = texture.Frame(1, 7, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(2 * NPC.spriteDirection, -1);
                    break;
                case MIDAIR_KICK:
                    texture = P2_Kick.Value;
                    rect = texture.Frame(2, 3, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(2 * NPC.spriteDirection, 9);
                    break;
                case STOMP:
                    texture = P2_Stomp.Value;
                    rect = texture.Frame(2, 9, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-19 * NPC.spriteDirection, -1);
                    break;
                case DEFEAT:
                    texture = TextureAssets.Npc[Type].Value;
                    rect = new(NPC.frame.Y * 48, 1022, 48, 58);
                    origin = rect.Size() / 2;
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

            Vector2 shake = RedeHelper.Spread(posShake2);

            if (!NPC.IsABestiaryIconDummy && magicOpacity > 0)
            {
                Main.EntitySpriteDraw(glow2.Value, drawCenter - screenPos, null, NPC.GetAlpha(Color.LightGreen with { A = 0 }) * magicOpacity, 0, glow2.Size() / 2, NPC.scale * .5f * magicOpacity, effects, 0);
                Main.EntitySpriteDraw(glow2.Value, drawCenter - screenPos, null, NPC.GetAlpha(new Color(233, 0, 255, 100)) * magicOpacity * .5f, 0, glow2.Size() / 2, NPC.scale * .3f * magicOpacity, effects, 0);
                Main.EntitySpriteDraw(glow2.Value, drawCenter - screenPos, null, NPC.GetAlpha(new Color(233, 0, 255, 100)) * magicOpacity * .5f, 0, glow2.Size() / 2, NPC.scale * .1f * magicOpacity, effects, 0);

                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawCenter - screenPos + shake, rect, Color.LightGreen, NPC.rotation + rot, origin, NPC.scale, effects, magicOpacity * NPC.Opacity);
                shake = RedeHelper.Spread(posShake2);
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawCenter - screenPos + shake, rect, Color.HotPink, NPC.rotation + rot, origin, NPC.scale, effects, .25f * magicOpacity * 2 * NPC.Opacity);
            }

            switch (aniType)
            {
                case DRILLRUSH:
                    Rectangle rect2 = P2_DrillRush_FX2_Back.Frame(2, 3, noBlade ? 1 : 0, drillSFXFrame);
                    Vector2 origin2 = rect2.Size() / 2 - new Vector2(7 * NPC.spriteDirection, 0);
                    //Color drawColor2 = NPC.GetAlpha(Color.White) * afterimageOpacity * 0.5f;
                    for (int i = 0; i < oldPos.Length; i++)
                    {
                        Color color = drawColor * ((oldPos.Length - i) / (float)oldPos.Length);
                        color.A = 0;
                        spriteBatch.Draw(P2_DrillRush_FX2_Back.Value, oldPos[i] - screenPos + new Vector2(0, NPC.gfxOffY), rect2, color, NPC.rotation + 1.57f * NPC.spriteDirection, origin2, NPC.scale, effects, 0);
                    }
                    spriteBatch.Draw(P2_DrillRush_FX2_Back.Value, drawCenter - screenPos, rect2, drawColor.WithAlpha(0), NPC.rotation + 1.57f * NPC.spriteDirection, origin2, NPC.scale, effects, 0f);
                    break;
            }
            if (!NPC.IsABestiaryIconDummy && afterimageOpacity > 0)
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    Color color = drawColor * ((oldPos.Length - i) / (float)oldPos.Length);
                    float rotation = aniType == DRILLRUSH ? NPC.rotation : oldRot[i];
                    spriteBatch.Draw(texture, oldPos[i] - screenPos + new Vector2(0, NPC.gfxOffY) + shake, rect, NPC.GetAlpha(color) * afterimageOpacity, rotation + rot, origin, NPC.scale, effects, 0);
                }
            }
            shake = RedeHelper.Spread(posShake2);

            if (crumblingTimer == 0)
                spriteBatch.Draw(texture, drawCenter - screenPos + shake, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
            else
            {
                spriteBatch.End();
                Effect effect = Request<Effect>("Redemption/Effects/Dissolve").Value;
                Texture2D noise = Request<Texture2D>("Redemption/Textures/Noise/noise").Value;

                float progress = crumblingTimer / 360f;
                Color col = new Color(120, 20, 20);
                texture = P2_Defeated.Value;
                rect = texture.Frame();
                origin = rect.Size() / 2;

                effect.Parameters["noiseTexture"]?.SetValue(noise);
                effect.Parameters["noiseSize"]?.SetValue(new Vector2(2 / texture.Size().X, 2 / texture.Size().Y));
                effect.Parameters["uImageSize0"]?.SetValue(texture.Size());
                effect.Parameters["uSourceRect"]?.SetValue(new Vector4(rect.X, rect.Y, rect.Width, rect.Height));
                effect.Parameters["noiseStrength"]?.SetValue(0.3f);
                effect.Parameters["discolorSpeed"]?.SetValue(0.75f);
                effect.Parameters["pileHeight"]?.SetValue(5);
                effect.Parameters["progress"]?.SetValue(progress);
                effect.Parameters["uColor"]?.SetValue(col.ToVector4());

                spriteBatch.Begin(SpriteSortMode.Immediate, default, SamplerState.PointClamp, default, default, default, Main.GameViewMatrix.ZoomMatrix);
                effect.CurrentTechnique.Passes[0].Apply();
                spriteBatch.Draw(texture, drawCenter - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
                effect.CurrentTechnique.Passes[1].Apply();
                spriteBatch.Draw(texture, drawCenter - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + rot, origin, NPC.scale, effects, 0f);

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }

            if (guardPointOpacity > 0)
                RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, drawCenter - screenPos, rect, Color.SandyBrown, NPC.rotation + rot, origin, NPC.scale, effects, guardPointOpacity * NPC.Opacity);
            switch (aniType)
            {
                case CHARGE_SLASH:
                    if (NPC.frame.Y < 6)
                    {
                        rect = P2_ChargeSlash_SFX.Frame(1, 6, 0, NPC.frame.Y);
                        origin = rect.Size() / 2 - new Vector2((19 - 8) * NPC.spriteDirection, -15 + 12);
                        spriteBatch.Draw(P2_ChargeSlash_SFX.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case DRILLRUSH:
                    rect = P2_DrillRush_FX2.Frame(2, 3, noBlade ? 1 : 0, drillSFXFrame);
                    origin = rect.Size() / 2 - new Vector2(7 * NPC.spriteDirection, 0);
                    for (int i = 0; i < oldPos.Length; i++)
                    {
                        Color color = drawColor * ((oldPos.Length - i) / (float)oldPos.Length);
                        color.A = 0;
                        spriteBatch.Draw(P2_DrillRush_FX2.Value, oldPos[i] - screenPos + new Vector2(0, NPC.gfxOffY), rect, color, NPC.rotation + 1.57f * NPC.spriteDirection, origin, NPC.scale, effects, 0);
                    }
                    spriteBatch.Draw(P2_DrillRush_FX2.Value, drawCenter - screenPos, rect, drawColor.WithAlpha(0), NPC.rotation + 1.57f * NPC.spriteDirection, origin, NPC.scale, effects, 0f);

                    rect = P2_DrillRush_FX1.Frame(1, 6, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 - new Vector2(0 * NPC.spriteDirection, -30);
                    drawColor = NPC.GetAlpha(Color.White);
                    spriteBatch.Draw(P2_DrillRush_FX1.Value, drawCenter - screenPos, rect, drawColor.WithAlpha(0) * 5, NPC.rotation, origin, NPC.scale, effects, 0f);
                    origin = rect.Size() / 2 - new Vector2(0 * NPC.spriteDirection, 60);
                    spriteBatch.Draw(P2_DrillRush_FX1.Value, drawCenter - screenPos, rect, drawColor.WithAlpha(0) * 5, NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case RAPID_STAB:
                    rect = P2_SlashEffect_RapidStabs.Frame(1, 8, 0, NPC.frame.Y);
                    origin = rect.Size() / 2 - new Vector2(66 * NPC.spriteDirection, 10);
                    spriteBatch.Draw(P2_SlashEffect_RapidStabs.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White).WithAlpha(0), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case FORWARD_SPIKE:
                    if (NPC.frame.Y >= 4)
                    {
                        rect = P2_ForwardSpike_SFX.Frame(1, 3, 0, NPC.frame.Y - 4);
                        origin = rect.Size() / 2 - new Vector2(31 * NPC.spriteDirection, 1);
                        spriteBatch.Draw(P2_ForwardSpike_SFX.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation + rot, origin, NPC.scale, effects, 0f);
                    }
                    break;
                case DOWN_SPELL:
                    rect = P2_DownSpell_Glow.Frame(2, 11, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    spriteBatch.Draw(P2_DownSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case SIDE_SPELL:
                    rect = P2_SideSpell_Glow.Frame(2, 10, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    spriteBatch.Draw(P2_SideSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case UP_SPELL:
                    rect = P2_UpSpell_Glow.Frame(2, 10, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, -1);
                    spriteBatch.Draw(P2_UpSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case MIDAIR_SPELL:
                    rect = P2_MidAirSpell_Glow.Frame(2, 10, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(24 * NPC.spriteDirection, -1);
                    spriteBatch.Draw(P2_MidAirSpell_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case WALL_CAST or WALL_CAST_END:
                    rect = P2_Wall_Cast_Glow.Frame(2, 12, noBlade ? 1 : 0, NPC.frame.Y);
                    origin = rect.Size() / 2 + new Vector2(-30 * NPC.spriteDirection, 11);
                    spriteBatch.Draw(P2_Wall_Cast_Glow.Value, drawCenter - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, effects, 0f);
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

                for (int i = 0; i < oldPillarPos.Length; i++)
                {
                    Color color = NPC.GetAlpha(pillarColor) * ((oldPillarPos.Length - i) / (float)oldPillarPos.Length);
                    spriteBatch.Draw(pillarTex.Value, oldPillarPos[i] - screenPos, null, color * pillarOpacity, oldPillarRot[i], pillarTex.Size() / 2, 1, 0, 0);
                }

                spriteBatch.Draw(pillarTex.Value, pillarPos - screenPos, null, NPC.GetAlpha(pillarColor) * pillarOpacity, pillarRotation, pillarTex.Size() / 2, 1, 0, 0);
            }

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = NPC.scale * (1 + fluctuate);

                RedeDraw.DrawBossrays(spriteBatch, NPC.Center - Main.screenPosition, Color.LightGreen with { A = 0 } * godrayFade, 160 * modifiedScale * godrayFade, 27 * modifiedScale * godrayFade, 17);
            }

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, newRect.TopLeft() - Main.screenPosition, newRect, Color.Red * .5f);

            return false;
        }
    }
}