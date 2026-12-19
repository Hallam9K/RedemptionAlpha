using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_FinalTimeBubble : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/BubbleShield2";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.scale = 8f;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3000;
            Projectile.alpha = 255;
            for (int i = 0; i < 8; i++)
                randomDir[i] = Main.rand.NextFloat(100, 140);
        }
        public float[] randomDir = new float[8];

        private float timer;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC == null || host.ModNPC is not FoolBoss_P2 )
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.frameCounter++ >= 3)
            {
                Projectile.frameCounter = 0;
                bubbleFrameX++;
                if (bubbleFrameX > (bubbleFrameY is 4 ? 1 : 4))
                {
                    bubbleFrameX = 0;
                    if (bubbleFrameY >= 4)
                        bubbleFrameY = 0;
                    else
                        bubbleFrameY++;

                    if (bubbleFrameY2 >= 4)
                        bubbleFrameY2 = 0;
                    else
                        bubbleFrameY2++;

                    if (bubbleFrameY3 >= 4)
                        bubbleFrameY3 = 0;
                    else
                        bubbleFrameY3++;
                }
            }
            if (timer % 4 == 0)
            {
                if (arrowFrame == 0)
                    arrowFrame = 1;
                else
                    arrowFrame = 0;
            }

            Projectile.alpha -= 5;
            Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 0);

            int maxTime = 80;
            float p = MathF.Min(timer / maxTime, 1);
            Projectile.scale = BaseUtility.MultiLerp(EaseFunction.EaseCubicOut.Ease(p), 8, 2f);

            // Crack Opacity
            Projectile.localAI[0] -= 0.02f;
            Projectile.localAI[0] = MathHelper.Max(Projectile.localAI[0], 0);
            // Crack Scale
            Projectile.localAI[1] = MathHelper.Clamp(Projectile.localAI[1], 0.5f, 1f);
            timer++;
        }
        int bubbleFrameX;
        int bubbleFrameY;
        int bubbleFrameY2 = 2;
        int bubbleFrameY3 = 4;
        int arrowFrame;
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            for (int i = 0; i < Projectile.localAI[2]; i++)
            {
                if (i >= 8)
                    break;
                DrawLight(Projectile.Center + RedeHelper.Spread(Projectile.localAI[2] / 2f), i);
            }

            Asset<Texture2D> radial = TextureAssets.Projectile[Type];
            Rectangle radialRect = radial.Frame(5, 5, bubbleFrameX, bubbleFrameY);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radialRect, new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY2), new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(radial.Value, Projectile.Center - Main.screenPosition, radial.Frame(5, 5, bubbleFrameX, bubbleFrameY3), new Color(241, 215, 108, 100) * Projectile.Opacity, Projectile.rotation, new Vector2(radialRect.Width, radialRect.Height) / 2, Projectile.scale * 1.5f, 0, 0);

            if (Projectile.localAI[0] > 0)
            {
                Asset<Texture2D> crack = CommonTextures.GlassCrack;
                Main.EntitySpriteDraw(crack.Value, Projectile.Center - Main.screenPosition, null, new Color(241, 215, 108) * Projectile.localAI[0], Projectile.rotation, crack.Size() / 2, (Projectile.scale - 0.5f) * 0.5f * Projectile.localAI[1], 0, 0);
                Main.EntitySpriteDraw(crack.Value, Projectile.Center - Main.screenPosition, null, new Color(241, 215, 108) * Projectile.localAI[0], Projectile.rotation, crack.Size() / 2, (Projectile.scale - 0.5f) * 1f * Projectile.localAI[1], 0, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Asset<Texture2D> struggleArrow = Request<Texture2D>("Redemption/Textures/StruggleArrows");
            Rectangle arrowRect = struggleArrow.Frame(1, 2, 0, arrowFrame);

            Main.EntitySpriteDraw(struggleArrow.Value, Main.LocalPlayer.Center - new Vector2(0, 50) - Main.screenPosition, arrowRect, Color.White, 0, arrowRect.Size() / 2, 1, 0, 0f);
            return false;
        }
        public void DrawLight(Vector2 pos, int flag)
        {
            Texture2D ray = Request<Texture2D>("Redemption/Textures/Ray2").Value;
            Rectangle rect = ray.Frame();
            Vector2 origin = new(rect.Size().X / 2, rect.Size().Y);
            Main.EntitySpriteDraw(ray, pos - Main.screenPosition, rect, Projectile.GetAlpha(Color.Yellow) * .5f, MathHelper.ToRadians(flag * randomDir[flag] + Main.GlobalTimeWrappedHourly * 16f), origin, Projectile.scale * 2, SpriteEffects.FlipVertically, 0);

            Texture2D beam = Request<Texture2D>("Redemption/Textures/WhiteLightBeam").Value;
            Rectangle rect2 = beam.Frame();
            Vector2 origin2 = new(rect2.Size().X / 2, rect2.Size().Y);
            Vector2 size = new Vector2(.25f, .75f) * Projectile.scale;
            Main.EntitySpriteDraw(beam, pos - Main.screenPosition, rect2, Projectile.GetAlpha(Color.White) * .5f, MathHelper.ToRadians(flag * randomDir[flag] + Main.GlobalTimeWrappedHourly * 16f), origin2, size, SpriteEffects.FlipVertically, 0);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
    }
    public class FoolBoss_P2_FinalGleamCharge : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteGlow";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.alpha = 255;
            Projectile.timeLeft = 3000;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune = true;
        }
        float oldScale;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            int fool = (int)Projectile.ai[2];
            if (!npc.active || npc.type != NPCType<FoolBoss_P2>() || npc.ai[0] != (int)FoolBoss_P2.ActionState.Desperation_TimeBubble)
                Projectile.Kill();

            Projectile.Center = npc.Center;

            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.scale = 0.01f;
                    Projectile.localAI[0] = 1;
                    break;
                case 1:
                    if (Projectile.ai[1]++ % 12 == 0)
                    {
                        Vector2 spawnPos = new Vector2(0f, -50f).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f)));
                        ParticleSystem.NewParticle(Projectile.Center, spawnPos.RotatedBy(Main.rand.NextFloat(-30f, 30f)), new Fool_EnergyGather(Projectile.Center), Color.White, 1f);
                    }
                    if (Projectile.ai[0] < 100)
                        Projectile.ai[0] += .1f;
                    Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.ai[0], true);

                    Projectile.scale = MathHelper.Lerp(0.01f, 6, EaseFunction.EaseQuadInOut.Ease(Projectile.localAI[1]));
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 10;

                    if (Projectile.ai[0] >= 100)
                    {
                        Projectile.ai[0] = 0;
                        oldScale = Projectile.scale;
                        Projectile.localAI[0] = 2;
                    }
                    break;
                case 2:
                    if (Projectile.ai[0] < 100)
                        Projectile.ai[0] += .1f;
                    Projectile.localAI[1] = Utils.GetLerpValue(0f, 100f, Projectile.ai[0], true);

                    Projectile.ai[1]++;
                    Projectile.scale = MathHelper.Lerp(oldScale, 0.01f, EaseFunction.EaseQuadIn.Ease(Projectile.localAI[1]));

                    if (Projectile.ai[0] >= 100)
                    {
                        SoundEngine.PlaySound(CustomSounds.HeavyMagic1.WithPitchOffset(-0.6f), Projectile.position);
                        SoundEngine.PlaySound(SoundID.Zombie104 with { Pitch = .4f }, Projectile.position);
                        Projectile.Kill();
                    }
                    Vector2 pos = Projectile.Center + Vector2.UnitX * Main.rand.Next(-50, 30);
                    Vector2 vel = Vector2.UnitY * Main.rand.Next(25, 35);
                    RedeParticleManager.CreateAdditiveGlowParticle(pos, vel, new Vector2(2, 1), Color.LightGreen, 24);
                    break;
            }

            Projectile.rotation += 0.01f + (Projectile.ai[1] / 400f);
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.6f, Projectile.Opacity, Projectile.Opacity * 0.6f);
        }
        Asset<Texture2D> flare;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            flare ??= Request<Texture2D>("Redemption/Textures/BigFlare");

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);


            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), Projectile.rotation, flare.Size() / 2, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen), -Projectile.rotation, flare.Size() / 2, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}