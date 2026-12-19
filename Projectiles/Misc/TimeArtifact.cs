using Microsoft.Build.Execution;
using Microsoft.Build.Framework;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Friendly;
using Redemption.Particles;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.UI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class TimeArtifact : ModProjectile
    {
        public Point16 Parent;
        protected Tile GetParent => Framing.GetTileSafely(Parent);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 9;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.alpha = 0;
            Projectile.scale = 2;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (drawAbove)
                overPlayers.Add(index);
            else
                behindNPCs.Add(index);
        }

        bool drawAbove;
        Player player;
        public override void AI()
        {
            Tile parent = GetParent;
            if (!parent.HasTile || (parent.type != TileType<AncientStatueTile_TimeMother>()))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 10;
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 9)
                {
                    frameX++;
                    Projectile.frame = 0;
                }
                if (frameX >= 13)
                    frameX = 0;
            }
            if (Projectile.scale > 2f)
                drawAbove = true;
            else
                drawAbove = false;

            //Projectile.Kill();
            switch (Projectile.ai[0])
            {
                default:
                    Projectile.position.Y += (float)Math.Sin(Projectile.localAI[0]++ / 40) / 10;

                    if (RedeBossDowned.downedFool)
                    {
                        drawAbove = true;
                        if (Main.LocalPlayer.DistanceSQ(Projectile.Center) <= 140 * 140)
                        {
                            SoundEngine.PlaySound(CustomSounds.EpochWard);

                            player = Main.LocalPlayer;
                            Projectile.ai[0] = 10;
                            Projectile.netUpdate = true;
                        }
                    }
                    break;
                case 1:
                    SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
                    SoundEngine.PlaySound(CustomSounds.EpochWard, Projectile.position);
                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                    {
                        PositionInWorld = Projectile.position,
                        MovementVector = Vector2.Zero
                    });

                    Projectile.velocity = new(6, -4);
                    Projectile.ai[0] = 2;
                    break;
                case 2:
                    int fool = NPC.FindFirstNPC(NPCType<FoolBoss>());
                    if (fool <= -1)
                    {
                        Projectile.Kill();
                        break;
                    }
                    Projectile.velocity *= 0.94f;
                    if (Projectile.ai[1]++ >= 40)
                    {
                        SoundEngine.PlaySound(CustomSounds.RapturousAdvent.WithPitchOffset(-0.8f), Projectile.position);
                        Projectile.ai[0] = 3;
                        Projectile.ai[1] = 0;
                    }
                    break;
                case 3:
                    fool = NPC.FindFirstNPC(NPCType<FoolBoss>());
                    if (fool <= -1)
                    {
                        Projectile.Kill();
                        break;
                    }

                    if (Projectile.ai[1]++ <= 80)
                    {
                        Projectile.scale = MathHelper.Lerp(2, 1.6f, EaseFunction.EaseCircularInOut.Ease(Projectile.ai[1] / 80f));
                        Projectile.Move(Main.npc[fool].Center + new Vector2(-200, 0), 10, 40);
                    }
                    else
                    {
                        Projectile.scale = MathHelper.Lerp(1.6f, 2.4f, EaseFunction.EaseCircularOut.Ease((Projectile.ai[1] - 80) / 120f));
                        Projectile.Move(Main.npc[fool].Center + new Vector2(200, 0), 10, 40);
                    }

                    if (Projectile.ai[1] >= 200)
                    {
                        SoundEngine.PlaySound(CustomSounds.Rouse.WithPitchOffset(-0.8f), Projectile.position);
                        Projectile.ai[0] = 4;
                        Projectile.ai[1] = 0;
                    }
                    break;
                case 4:
                    fool = NPC.FindFirstNPC(NPCType<FoolBoss>());
                    if (fool <= -1)
                    {
                        Projectile.Kill();
                        break;
                    }
                    float resist = MathHelper.Lerp(80, 1, Projectile.ai[1] / 180f);
                    if (Projectile.ai[1]++ <= 120)
                    {
                        Projectile.scale = MathHelper.Lerp(2.4f, 1.6f, EaseFunction.EaseCircularOut.Ease(Projectile.ai[1] / 120f));
                        Projectile.Move(Main.npc[fool].Center + new Vector2(-150, -40), 20, 60);
                    }
                    else
                    {
                        if (Projectile.ai[1] <= 120 + 120)
                            Projectile.scale = MathHelper.Lerp(1.6f, 2f, EaseFunction.EaseCircularInOut.Ease((Projectile.ai[1] - 180) / 120f));

                        drawAbove = true;

                        glowOpacity += 0.05f;
                        if (Projectile.DistanceSQ(Main.npc[fool].Center) < 20 * 20)
                        {
                            Projectile.ai[0] = 5;
                            Projectile.ai[1] = 0;
                        }
                        else
                            Projectile.Move(Main.npc[fool].Center, 30, 20);
                    }
                    if (Projectile.ai[1] == 60)
                        SoundEngine.PlaySound(CustomSounds.RapturousAdvent, Projectile.position);

                    break;
                case 5:
                    fool = NPC.FindFirstNPC(NPCType<FoolBoss>());
                    if (fool <= -1)
                    {
                        Projectile.Kill();
                        break;
                    }
                    drawAbove = true;

                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 100;
                    FadeEffect.StartFadeIn(0.01, true, false, Color.PaleVioletRed * .3f);

                    SoundEngine.PlaySound(CustomSounds.NebMeteor);
                    SoundEngine.PlaySound(CustomSounds.EpochWard);
                    SoundEngine.PlaySound(CustomSounds.EmpyreanAegis.WithPitchOffset(0.5f));

                    string path = "Redemption/Textures/BigFlare";
                    Vector2 pos = Main.npc[fool].Center;
                    Projectile.Center = pos;

                    for (int i = 0; i < 100; i++)
                    {
                        RedeParticleManager.CreateQuadParticle2(pos + RedeHelper.Spread(300), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.5f, 1f)), new Color(255, 10, 112, 0), Color.Purple.WithAlpha(0), 120, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                    }

                    RedeDraw.SpawnExplosion(pos, Color.Purple, scale: 1, tex: path, noDust: true, shakeAmount: 0);
                    RedeDraw.SpawnExplosion(pos, Color.PaleVioletRed * .7f, scale: 2, tex: path, noDust: true, shakeAmount: 0);
                    RedeDraw.SpawnExplosion(pos, Color.Pink * .5f, scale: 4, tex: path, noDust: true, shakeAmount: 0);
                    RedeDraw.SpawnExplosion(pos, Color.MediumPurple * .2f, scale: 6, tex: path, noDust: true, shakeAmount: 0);

                    for (int i = 0; i < 6; i++)
                    {
                        ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                        {
                            PositionInWorld = pos + RedeHelper.Spread(4),
                            MovementVector = Vector2.Zero
                        });
                    }

                    for (int i = 0; i < 100; i++)
                    {
                        RedeParticleManager.CreateQuadParticle2(pos, RedeHelper.PolarVector(Main.rand.NextFloat(10, 100), RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(255, 10, 112, 0), Color.Purple.WithAlpha(0), Main.rand.Next(60, 180), .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                        Projectile.Kill();
                    }
                    break;

                case 10:

                    RedeSystem.Silence = true;

                    ScreenPlayer.CutsceneLock(player, player.Center, ScreenPlayer.CutscenePriority.Max, 1000, 1000, 1000);
                    drawAbove = true;

                    player.position = Vector2.Lerp(player.position, Projectile.position - (player.Size / 2), 0.1f);
                    player.AddBuff(BuffType<StunnedDebuff>(), 10);
                    player.RedemptionPlayerBuff().HidePlayerStunVisual = true;
                    player.velocity *= 0;

                    if (Projectile.ai[1]++ == 180 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge.WithPitchOffset(-1f), player.position);

                    if (Projectile.ai[1] >= 180)
                    {
                        glowOpacity += 0.01f;

                        player.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(player.RedemptionScreen().ScreenShakeIntensity, Projectile.ai[1] / 30);
                        for (int k = 0; k < 3; k++)
                        {
                            Vector2 vector;
                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                            vector.X = (float)(Math.Sin(angle) * 1000);
                            vector.Y = (float)(Math.Cos(angle) * 1000);
                            Dust dust2 = Main.dust[Dust.NewDust(player.Center + vector, 2, 2, DustType<GlowDust>(), Scale: 4)];
                            dust2.noGravity = true;
                            dust2.noLight = true;
                            Color dustColor = Color.MediumPurple.WithAlpha(0);
                            dust2.color = dustColor;
                            dust2.velocity = dust2.position.DirectionTo(player.Center) * 40f;
                        }
                    }
                    if (Projectile.ai[1] >= 400)
                    {
                        if (!Main.dedServ)
                        {
                            TitleCard.DisplayTitle(Language.GetTextValue("Mods.Redemption.UI.TimeArtifact.Name"), 300, 90, 1f, new Color(182, 91, 255), "?????? ??? ??????? ?? ???? ???? ????");
                            SoundEngine.PlaySound(CustomSounds.NewLocation);
                            SoundEngine.PlaySound(CustomSounds.TimeJingle);
                        }
                        path = "Redemption/Textures/BigFlare";
                        pos = player.Center;
                        Projectile.Center = pos;

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                        FadeEffect.StartFadeIn(0.01, true, false, Color.MediumPurple * .3f);

                        for (int i = 0; i < 100; i++)
                        {
                            RedeParticleManager.CreateQuadParticle2(pos + RedeHelper.Spread(300), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.5f, 1f)), new Color(255, 10, 112, 0), Color.MediumPurple.WithAlpha(0), 120, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                        }

                        RedeDraw.SpawnExplosion(pos, Color.Purple, scale: 1, tex: path, noDust: true, shakeAmount: 0);
                        RedeDraw.SpawnExplosion(pos, Color.PaleVioletRed * .7f, scale: 2, tex: path, noDust: true, shakeAmount: 0);
                        RedeDraw.SpawnExplosion(pos, Color.Pink * .5f, scale: 4, tex: path, noDust: true, shakeAmount: 0);
                        RedeDraw.SpawnExplosion(pos, Color.MediumPurple * .2f, scale: 6, tex: path, noDust: true, shakeAmount: 0);

                        for (int i = 0; i < 6; i++)
                        {
                            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TerraBlade, new ParticleOrchestraSettings
                            {
                                PositionInWorld = pos + RedeHelper.Spread(4),
                                MovementVector = Vector2.Zero
                            });
                        }

                        for (int i = 0; i < 100; i++)
                        {
                            RedeParticleManager.CreateQuadParticle2(pos, RedeHelper.PolarVector(Main.rand.NextFloat(10, 100), RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(255, 10, 112, 0), Color.MediumPurple.WithAlpha(0), Main.rand.Next(60, 180), .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                        }

                        for (int i = 0; i < 40; i++)
                            RedeParticleManager.CreateRainbowParticle(player.Center, RedeHelper.Spread(10), Main.rand.NextFloat(1, 2), Color.MediumPurple.WithAlpha(0), 1, Main.rand.Next(160, 200));

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeWorld.timeArtifactObtained = true;
                            RedeWorld.SyncData();
                        }

                        Projectile.alpha = 255;
                        Projectile.ai[0] = 11;
                        Projectile.ai[1] = 0;
                    }
                    break;
                case 11:
                    RedeSystem.Silence = true;
                    glowOpacity = 0;
                    if (Projectile.ai[1]++ >= 300)
                        Projectile.Kill();
                    break;
            }
            if (Projectile.localAI[1]++ % 3 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                    oldPos[k] = oldPos[k - 1];
                oldPos[0] = Projectile.Center;
            }
        }

        int frameX;
        public Vector2[] oldPos = new Vector2[12];

        float glowOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = texture.Frame(13, 9, frameX, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Asset<Texture2D> flare = CommonTextures.BigFlare;
            Vector2 flareOrigin = flare.Size() / 2;

            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .8f / 7) * 20;
            float offset2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .5f / 10) * 2;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(242, 0, 238)) * .8f, offset, flareOrigin, .2f * offset2, 0, 0);

            offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .9f / 8) * 20;
            offset2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .6f / 10) * 2;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 185, 185)) * .8f, -offset, flareOrigin, .4f * offset2, 0, 0);

            offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .7f / 9) * 20;
            offset2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .4f / 10) * 2;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(242, 0, 238)) * .7f, -offset, flareOrigin, .3f * offset2, 0, 0);

            offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .8f / 11) * 20;
            offset2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .6f / 10) * 2;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 185, 185)) * .6f, offset, flareOrigin, 0.4f * offset2, 0, 0);

            Asset<Texture2D> orb = CommonTextures.WhiteGlow;
            Vector2 orbOrigin = orb.Size() / 2;

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color color = Projectile.GetAlpha(Color.Purple) * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(orb.Value, drawPos, null, color, 0, orbOrigin, Projectile.scale * .2f, 0, 0);
                Main.EntitySpriteDraw(orb.Value, drawPos, null, color, 0, orbOrigin, Projectile.scale * .1f, 0, 0);
                Main.EntitySpriteDraw(orb.Value, drawPos, null, color, 0, orbOrigin, Projectile.scale * .1f, 0, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .9f / 9) * 20;
            offset2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .6f / 10) * 2;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 185, 185)) * .5f, -offset, flareOrigin, .4f * offset2, 0, 0);

            offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .7f / 6) * 20;
            offset2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * .3f / 10) * 2;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(new Color(255, 185, 185)) * .5f, offset, flareOrigin, 0.4f * offset2, 0, 0);

            if (glowOpacity > 0)
            {
                Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, new Color(255, 255, 255) * glowOpacity, 0, flareOrigin, .3f * glowOpacity, 0, 0);
                Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, new Color(255, 0, 220) * glowOpacity, 0, flareOrigin, 1 * glowOpacity, 0, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}