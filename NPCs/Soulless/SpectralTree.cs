using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Warden;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.Tiles.Furniture.Shade;
using Redemption.Tiles.Tiles;
using Redemption.Tiles.Trees;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class SpectralTree : ModNPC
    {
        private Asset<Texture2D> MidTreeTex;
        private Asset<Texture2D> MidTreeGlow;
        private Asset<Texture2D> MidTreeGlow2;

        public ref float AIState => ref NPC.ai[0];
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 84;
            NPC.height = 124;
            NPC.lifeMax = 1000;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.behindTiles = true;
            NPC.ShowNameOnHover = false;
        }
        public override bool CheckActive() => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void AI()
        {
            RedeGlobalTile.DisableTileDrops = false;
            switch (SoullessArea.soullessInts[3])
            {
                case 0:
                    if (SoullessArea.soullessInts[4] >= 2)
                        TreeGrowthCutscene();

                    switch (NPC.ai[3])
                    {
                        default:
                            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                            {
                                if (!NPC.AnyNPCs(NPCType<ShadowBlob_Deer>()))
                                {
                                    Point pos = new((SoullessArea.Offset.X + 1036) * 16, (SoullessArea.Offset.Y + 856) * 16);
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Deer>(), 0, 0, NPC.whoAmI);
                                }
                                if (!NPC.AnyNPCs(NPCType<ShadowBlob_Player>()))
                                {
                                    Point pos = new((SoullessArea.Offset.X + 1243) * 16, (SoullessArea.Offset.Y + 863) * 16 + 2);
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Player>());
                                }
                                NPC.ai[3] = 1;
                            }
                            break;
                        case 1:
                            break;
                    }
                    break;
                case 1:
                    if (SoullessArea.soullessInts[4] >= 5)
                        TreeGrowthCutscene();

                    switch (NPC.ai[3])
                    {
                        default:
                            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                            {
                                Point pos = new((SoullessArea.Offset.X + 1049) * 16, (SoullessArea.Offset.Y + 959) * 16);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Player>(), 1);
                                pos = new((SoullessArea.Offset.X + 1200) * 16, (SoullessArea.Offset.Y + 970) * 16);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Handyman>());

                                NPC.ai[3] = 2;
                            }
                            break;
                        case 2:
                            break;
                    }
                    break;
                case 2:
                    if (SoullessArea.soullessInts[4] >= 8)
                    {
                        if (NPC.ai[3] < 4 && (Main.LocalPlayer.position.X >= (SoullessArea.Offset.X + 1033) * 16 || Main.LocalPlayer.position.Y <= (SoullessArea.Offset.Y + 890) * 16) && !NPC.AnyNPCs(NPCType<ShadowBlob_Restrained>()))
                            NPC.ai[3] = 4;

                        if (NPC.ai[3] >= 4)
                            TreeGrowthCutscene();
                    }

                    switch (NPC.ai[3])
                    {
                        default:
                            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                            {
                                Point pos = new((SoullessArea.Offset.X + 966) * 16, (SoullessArea.Offset.Y + 855) * 16);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Deer>(), 1, 0, NPC.whoAmI);
                                pos = new((SoullessArea.Offset.X + 1070) * 16, (SoullessArea.Offset.Y + 851) * 16);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Player>(), 2);
                                pos = new((SoullessArea.Offset.X + 1025) * 16, (SoullessArea.Offset.Y + 956) * 16);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Restrained>());

                                NPC.ai[3] = 3;
                            }
                            break;
                        case 3 or 4:
                            break;
                    }
                    break;
                case 3:
                    switch (NPC.ai[3])
                    {
                        default:
                            if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                            {
                                if (SoullessArea.soullessInts[2] is 4 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[2] = 3;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                Point pos = (NPC.Center - new Vector2(0, 405)).ToPoint();
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<LostLight>(), 12);
                                pos = new((SoullessArea.Offset.X + 873) * 16, (SoullessArea.Offset.Y + 925) * 16);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Player>(), 3);

                                NPC.ai[3] = 5;
                            }
                            break;
                        case 5:
                            break;
                    }
                    break;
                case 4 or 5:
                    RedeSystem.Silence = true;

                    if (NPC.ai[3] == 10)
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.GigaLaserCharge with { Pitch = -.5f }, NPC.position);
                        }
                    }
                    if (NPC.ai[3] >= 10 && NPC.ai[3] < 465)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .2f;
                        glowSize += .001f;
                    }

                    if (NPC.ai[3] == 205)
                    {
                        if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 200f;

                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = 1f, Volume = .5f });
                            SoundEngine.PlaySound(CustomSounds.NebBeam with { Pitch = -1f, Volume = .5f }, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.NebBeam with { Volume = .7f }, NPC.position);
                        }
                    }
                    if (NPC.ai[3]++ >= 205 && NPC.ai[3] < 325)
                    {
                        if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                            Main.LocalPlayer.RedemptionSubworld().noVignette = true;

                        if (NPC.ai[3] % 30 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 405), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 2000f);

                            Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                            succModProj.effectColor = Color.Cyan;
                        }

                        glowSize += .1f;

                        for (int i = 0; i < 4; i++)
                        {
                            RedeParticleManager.CreateQuadParticle2(NPC.Center - new Vector2(0, 405), RedeHelper.PolarVector(Main.rand.Next(30, 300), RedeHelper.RandomRotation()), new Vector2(Main.rand.NextFloat(.5f, 1f)), new Color(167, 255, 255, 0), Color.DarkCyan.WithAlpha(0), 300, .7f);
                        }

                        if (Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 1f;
                    }
                    if (NPC.ai[3] >= 325 && NPC.ai[3] < 800 + 200)
                    {
                        MoonlordDeathDrama.RequestLight(1f, NPC.Center);
                    }

                    if ((int)NPC.ai[3] == 440)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            SoullessArea.soullessInts[3] = 5;
                            SoullessArea.figurineReadyToCollect[1] = true;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }
                        SoundEngine.PlaySound(CustomSounds.Whispers);
                    }
                    if (NPC.ai[3] >= 465)
                    {
                        glowSize -= .5f;
                        if (glowSize <= 1)
                            glowSize = 1;

                        if (NPC.ai[3] < 465 + 200)
                        {
                            if (!FadeEffect.IsFading)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeOutText(Mod.GetLocalization("Cutscene.SpectralTree.3").Value, new Color(167, 255, 255), 0.02, selfDraw: true, false, Color.White);
                            }
                            else if (NPC.ai[3] >= 465 + 50)
                                FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.SpectralTree.3").Value, new Color(167, 255, 255), 0.02, selfDraw: true, false, Color.White);
                        }
                        if (NPC.ai[3] == 465 + 200)
                        {
                            if (!FadeEffect.IsFading)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.SpectralTree.3").Value, new Color(167, 255, 255), 0.02, selfDraw: true, false, Color.White);
                            }
                        }
                    }
                    if (NPC.ai[3] >= 800)
                    {
                        if (NPC.ai[3] < 800 + 200)
                        {
                            if (!FadeEffect.IsFading)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeOutText(Mod.GetLocalization("Cutscene.SpectralTree.4").Value, new Color(167, 255, 255), 0.02, selfDraw: true, false, Color.White);
                            }
                            else if (NPC.ai[3] >= 800 + 50)
                                FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.SpectralTree.4").Value, new Color(167, 255, 255), 0.01, selfDraw: true, false, Color.White);
                        }
                        if (NPC.ai[3] == 800 + 200)
                        {
                            if (!FadeEffect.IsFading)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeInText(Mod.GetLocalization("Cutscene.SpectralTree.4").Value, new Color(167, 255, 255), 0.01, selfDraw: true, false, Color.White);
                            }
                        }
                    }

                    if (NPC.ai[3] >= 800 + 200)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            SoullessArea.soullessInts[3] = 6;
                            SoullessArea.figurineReadyToCollect[1] = true;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        int offsetX = SoullessArea.Offset.X;
                        int offsetY = SoullessArea.Offset.Y;

                        for (int i = 854 + offsetX; i < 862 + offsetX; i++)
                        {
                            for (int j = 941 + offsetY; j < 947 + offsetY; j++)
                            {
                                if (Framing.GetTileSafely(i, j).TileType == TileType<ShadestoneSlabTile>())
                                    WorldGen.KillTile(i, j, noItem: true);
                            }
                        }
                        for (int i = 1039 + offsetX; i < 1051 + offsetX; i++)
                        {
                            for (int j = 1281 + offsetY; j < 1288 + offsetY; j++)
                            {
                                if (Framing.GetTileSafely(i, j).TileType == TileType<ShadestoneSlabTile>())
                                    WorldGen.KillTile(i, j, noItem: true);
                            }
                        }

                        Main.LocalPlayer.ClearBuff(BuffType<StalkerDebuff>());

                        Point pos = (NPC.Center - new Vector2(0, 405)).ToPoint();
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<LostLight>(), 12);
                    }
                    break;
            }
            if (SoullessArea.soullessInts[3] > 0 && Main.LocalPlayer.active && !Main.LocalPlayer.dead && Main.LocalPlayer.DistanceSQ(NPC.Center) < 800 * 800)
            {
                Main.LocalPlayer.RedemptionSubworld().noVignette = true;
                Main.LocalPlayer.RedemptionSubworld().candleDie = false;
                if (Main.LocalPlayer.ownedProjectileCounts[ProjectileType<WardenCandle>()] > 0)
                {
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type != ProjectileType<WardenCandle>() || proj.owner != Main.LocalPlayer.whoAmI || proj.frame == 0)
                            continue;

                        SoundEngine.PlaySound(SoundID.Item20, Main.LocalPlayer.position);
                        proj.frame = 0;
                    }
                }
                else
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Main.LocalPlayer.Center, Vector2.Zero, ProjectileType<WardenCandle>(), 0, 0, Main.LocalPlayer.whoAmI);
                }
            }
            if (SoullessArea.soullessInts[3] > 1 && TimerRand++ % 120 == 0)
            {
                int lightCount = 0;
                foreach (NPC lostLight in Main.ActiveNPCs)
                {
                    if (lostLight.ModNPC == null && lostLight.ModNPC is not LostLight)
                        continue;

                    if (lostLight.ai[0] != 13)
                        continue;

                    lightCount++;
                }
                if (lightCount < (SoullessArea.soullessInts[3] is 2 ? 4 : 6))
                {
                    Point pos = (NPC.Center - new Vector2(0, 405)).ToPoint();
                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<LostLight>(), 13, pos.X, pos.Y);
                }
            }
        }
        private readonly List<Point> OilPosList = new() { new Point(1008, 965), new Point(1023, 952), new Point(1008, 955), new Point(997, 941), new Point(1025, 937) };
        private List<Point> CopyList = null;

        private void TreeGrowthCutscene()
        {
            Player player = Main.LocalPlayer;
            if (player.RedemptionSubworld().inShadowForest)
            {
                player.position = player.oldPosition;
                player.velocity *= 0;
            }
            switch (AIState)
            {
                default:
                    if (AITimer++ == 0 && !Main.dedServ)
                    {
                        player.RedemptionSubworld().candleDie = false;
                        if (player.RedemptionSubworld().inShadowForest && player.ownedProjectileCounts[ProjectileType<WardenCandle>()] > 0)
                        {
                            for (int p = 0; p < Main.maxProjectiles; p++)
                            {
                                if (!Main.projectile[p].active || Main.projectile[p].type != ProjectileType<WardenCandle>())
                                    continue;
                                Main.projectile[p].Kill();
                            }
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ProjectileType<WardenCandle>(), 0, 0, player.whoAmI);
                        }

                        SoundEngine.PlaySound(CustomSounds.SeleneGrace with { Pitch = -1f });
                        SoundEngine.PlaySound(CustomSounds.RapturousAdvent with { Pitch = -1f });
                    }
                    if (AITimer < 80)
                    {
                        if (!FadeEffect.IsFading)
                        {
                            FadeEffect.ResetFade();
                            FadeEffect.StartFadeOut(0.02, selfDraw: true);
                        }
                        else if (AITimer >= 40)
                            FadeEffect.StartFadeIn(0.02, selfDraw: true);
                    }
                    else
                    {
                        Main.LocalPlayer.RedemptionScreen().interpolantTimer = 100;
                        Main.LocalPlayer.RedemptionScreen().ScreenFocusPosition = NPC.Center - new Vector2(0, SoullessArea.soullessInts[3] >= 2 ? 120 : 60);
                        Main.LocalPlayer.RedemptionScreen().lockScreen = true;
                        Main.LocalPlayer.RedemptionScreen().cutscene = true;
                    }
                    if (AITimer == 80)
                    {
                        if (!FadeEffect.IsFading)
                        {
                            FadeEffect.ResetFade();
                            FadeEffect.StartFadeIn(0.02, selfDraw: true);
                        }
                    }

                    if (AITimer >= 180)
                    {
                        FadeEffect.ResetFade();
                        AITimer = 0;
                        AIState = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    Main.LocalPlayer.RedemptionScreen().interpolantTimer = 100;
                    Main.LocalPlayer.RedemptionScreen().ScreenFocusPosition = NPC.Center - new Vector2(0, SoullessArea.soullessInts[3] >= 2 ? 120 : 60);
                    Main.LocalPlayer.RedemptionScreen().lockScreen = true;
                    Main.LocalPlayer.RedemptionScreen().cutscene = true;
                    if (AITimer++ == 30)
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.Magic1 with { Pitch = .1f });
                            SoundEngine.PlaySound(CustomSounds.SeleneGrace);
                        }
                        for (int i = 0; i < 300; i++)
                        {
                            int dust = Dust.NewDust(NPC.Center - new Vector2(800), 1600, 1600, DustID.DungeonSpirit, Scale: Main.rand.NextFloat(.8f, 1.8f));
                            Main.dust[dust].noGravity = true;
                            Main.dust[dust].velocity.X = 0;
                            Main.dust[dust].velocity.Y = -Main.rand.NextFloat(1, 3);

                            RedeParticleManager.CreateQuadParticle2(NPC.Center + RedeHelper.Spread(1800), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.8f, 1.8f)), new Color(167, 255, 255, 0), Color.DarkCyan.WithAlpha(0), 3000, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                        }
                    }
                    if (AITimer >= 30 && player.RedemptionSubworld().inShadowForest)
                        player.RedemptionSubworld().noVignette = true;
                    if (AITimer >= 80)
                        MoonlordDeathDrama.RequestLight(1f, Main.LocalPlayer.Center);

                    if (AITimer == 120)
                    {
                        SoundEngine.PlaySound(CustomSounds.Whispers);
                    }
                    if (AITimer >= 140)
                    {
                        string s = "";
                        switch (SoullessArea.soullessInts[3])
                        {
                            case 0:
                                string s2 = Main.rand.Next(8) switch
                                {
                                    1 => Mod.GetLocalization("Cutscene.SpectralTree.0A").Value,
                                    2 => Mod.GetLocalization("Cutscene.SpectralTree.0B").Value,
                                    3 => Mod.GetLocalization("Cutscene.SpectralTree.0C").Value,
                                    4 => Mod.GetLocalization("Cutscene.SpectralTree.0D").Value,
                                    5 => Mod.GetLocalization("Cutscene.SpectralTree.0E").Value,
                                    6 => Mod.GetLocalization("Cutscene.SpectralTree.0F").Value,
                                    7 => Mod.GetLocalization("Cutscene.SpectralTree.0G").Value,
                                    _ => Mod.GetLocalization("Cutscene.SpectralTree.0H").Value,
                                };
                                s = Mod.GetLocalization("Cutscene.SpectralTree.0").WithFormatArgs(s2).Value;
                                break;
                            case 1:
                                string s3 = Main.rand.Next(3) switch
                                {
                                    1 => Mod.GetLocalization("Cutscene.SpectralTree.1A").Value,
                                    2 => Mod.GetLocalization("Cutscene.SpectralTree.1B").Value,
                                    _ => Mod.GetLocalization("Cutscene.SpectralTree.1C").Value,
                                };
                                s = Mod.GetLocalization("Cutscene.SpectralTree.1").WithFormatArgs(s3).Value;
                                break;
                            case 2:
                                string s4 = Mod.GetLocalization("Cutscene.SpectralTree.2A").Value;
                                if (Main.rand.NextBool(7))
                                    s4 = Mod.GetLocalization("Cutscene.SpectralTree.2B").Value;
                                string s5 = Main.rand.Next(5) switch
                                {
                                    1 => Mod.GetLocalization("Cutscene.SpectralTree.2C").Value,
                                    2 => Mod.GetLocalization("Cutscene.SpectralTree.2D").Value,
                                    3 => Mod.GetLocalization("Cutscene.SpectralTree.2E").Value,
                                    4 => Mod.GetLocalization("Cutscene.SpectralTree.2F").Value,
                                    _ => Mod.GetLocalization("Cutscene.SpectralTree.2G").Value,
                                };
                                s = Mod.GetLocalization("Cutscene.SpectralTree.2").WithFormatArgs(s4, s5).Value;
                                break;
                        }

                        FadeEffect.ChangeText(s);

                        if (AITimer < 140 + 200)
                        {
                            if (!FadeEffect.IsFading)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeOutText(s, new Color(167, 255, 255), 0.02, selfDraw: true, false, Color.White);
                            }
                            else if (AITimer >= 140 + 50)
                                FadeEffect.StartFadeInText(s, new Color(167, 255, 255), 0.02, selfDraw: true, false, Color.White);
                        }
                        if (AITimer == 140 + 200)
                        {
                            if (!FadeEffect.IsFading)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeInText(s, new Color(167, 255, 255), 0.02, selfDraw: true, false, Color.White);
                            }
                        }
                    }

                    if (AITimer >= 400)
                    {
                        for (int i = 0; i < 300; i++)
                        {
                            RedeParticleManager.CreateQuadParticle2(NPC.Center + RedeHelper.Spread(300), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(1f, 2f)), new Color(167, 255, 255, 0), Color.DarkCyan.WithAlpha(0), 120, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.NewLocation with { Pitch = 0.2f });

                        foreach (Player player2 in Main.ActivePlayers)
                        {
                            if (player2.dead || !player2.RedemptionSubworld().inShadowForest)
                                continue;

                            player2.position = NPC.Center + new Vector2(0, 20);
                        }

                        Main.spawnTileX = 1120 + SoullessArea.Offset.X;
                        Main.spawnTileY = 970 + SoullessArea.Offset.Y;

                        int offsetX = SoullessArea.Offset.X;
                        int offsetY = SoullessArea.Offset.Y;

                        #region Environment Changes
                        RedeGlobalTile.DisableTileDrops = true;
                        switch (SoullessArea.soullessInts[3])
                        {
                            case 0:
                                Point16 cabinPos = new(988 + offsetX, 911 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/ShadowCabin3", cabinPos);

                                PlaceStructure("WorldGeneration/Soulless/Clearing1", new Point16(958 + offsetX, 830 + offsetY));

                                cabinPos = new(1283 + offsetX, 827 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/ShadowCabin1", cabinPos);

                                cabinPos = new(1173 + offsetX, 838 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/ShadowCabin2", cabinPos);

                                cabinPos = new(1261 + offsetX, 823 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/SCForestScaff2", cabinPos);

                                for (int i = 1128 - 2; i < 1128 + 3; i++)
                                    for (int j = 858 - 5; j < 858 + 1; j++)
                                        WorldGen.KillTile(i + offsetX, j + offsetY, noItem: true);
                                for (int i = 1225 - 2; i < 1225 + 3; i++)
                                    for (int j = 777 - 5; j < 777 + 1; j++)
                                        WorldGen.KillTile(i + offsetX, j + offsetY);
                                for (int i = 1076 - 2; i < 1076 + 3; i++)
                                    for (int j = 968 - 5; j < 968 + 1; j++)
                                        WorldGen.KillTile(i + offsetX, j + offsetY);

                                GenUtils.ObjectPlace(1014 + offsetX, 966 + offsetY, TileType<LastLightTile>());

                                GenUtils.ObjectPlace(1128 + offsetX, 858 + offsetY, TileType<SpectralLanternTile>());
                                GenUtils.ObjectPlace(1225 + offsetX, 777 + offsetY, TileType<SpectralLanternTile>());
                                GenUtils.ObjectPlace(1076 + offsetX, 968 + offsetY, TileType<SpectralLanternTile>());

                                GenUtils.ObjectPlace(1228 + offsetX, 934 + offsetY, TileType<SpectralOilTile>());

                                Point house2Pos = Main.rand.NextBool() ? new Point(1193 + offsetX, 856 + offsetY) : new Point(1191 + offsetX, 849 + offsetY);
                                GenUtils.ObjectPlace(house2Pos.X, house2Pos.Y, TileType<SpectralOilTile>());
                                Point house1Pos = Main.rand.NextBool() ? new Point(1293 + offsetX, 847 + offsetY) : new Point(1311 + offsetX, 840 + offsetY);
                                GenUtils.ObjectPlace(house1Pos.X, house1Pos.Y, TileType<SpectralOilTile>());

                                CopyList = new List<Point>(OilPosList);
                                for (int i = 0; i < 3; i++)
                                {
                                    Point oilPos = CopyList[Main.rand.Next(0, CopyList.Count)];
                                    CopyList.Remove(oilPos);
                                    NPC.netUpdate = true;

                                    GenUtils.ObjectPlace(oilPos.X + offsetX, oilPos.Y + offsetY, TileType<SpectralOilTile>());
                                }

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[3]++;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                break;
                            case 1:
                                PlaceStructure("WorldGeneration/Soulless/Clearing2", new Point16(1173 + offsetX, 838 + offsetY));

                                cabinPos = new(892 + offsetX, 831 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/ShadowCabin2", cabinPos);

                                cabinPos = new(1129 + offsetX, 809 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/ShadowCabin4", cabinPos);

                                cabinPos = new(892 + offsetX, 902 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/SCForestScaff3", cabinPos);

                                for (int i = 930 - 2; i < 930 + 3; i++)
                                    for (int j = 851 - 5; j < 851 + 1; j++)
                                        WorldGen.KillTile(i + offsetX, j + offsetY);
                                for (int i = 1250 - 2; i < 1250 + 3; i++)
                                    for (int j = 812 - 5; j < 812 + 1; j++)
                                        WorldGen.KillTile(i + offsetX, j + offsetY);
                                for (int i = 916 - 2; i < 916 + 3; i++)
                                    for (int j = 913 - 5; j < 913 + 1; j++)
                                        WorldGen.KillTile(i + offsetX, j + offsetY);

                                GenUtils.ObjectPlace(930 + offsetX, 851 + offsetY, TileType<SpectralLanternTile>());
                                GenUtils.ObjectPlace(1250 + offsetX, 812 + offsetY, TileType<SpectralLanternTile>());
                                GenUtils.ObjectPlace(916 + offsetX, 913 + offsetY, TileType<SpectralLanternTile>());

                                Point towerPos = Main.rand.NextBool() ? new Point(1138 + offsetX, 838 + offsetY) : new Point(1145 + offsetX, 837 + offsetY);
                                GenUtils.ObjectPlace(towerPos.X, towerPos.Y, TileType<SpectralOilTile>());

                                house1Pos = Main.rand.NextBool() ? new Point(1293 + offsetX, 847 + offsetY) : new Point(1311 + offsetX, 840 + offsetY);
                                GenUtils.ObjectPlace(house1Pos.X, house1Pos.Y, TileType<SpectralOilTile>());
                                house2Pos = Main.rand.NextBool() ? new Point(908 + offsetX, 834 + offsetY) : new Point(899 + offsetX, 851 + offsetY);
                                GenUtils.ObjectPlace(house2Pos.X, house2Pos.Y, TileType<SpectralOilTile>());

                                CopyList = new List<Point>(OilPosList);
                                for (int i = 0; i < 3; i++)
                                {
                                    Point oilPos = CopyList[Main.rand.Next(0, CopyList.Count)];
                                    CopyList.Remove(oilPos);
                                    NPC.netUpdate = true;

                                    GenUtils.ObjectPlace(oilPos.X + offsetX, oilPos.Y + offsetY, TileType<SpectralOilTile>());
                                }

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[3]++;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                break;
                            case 2:
                                cabinPos = new(988 + offsetX, 911 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/Clearing3", cabinPos);

                                cabinPos = new(1011 + offsetX, 824 + offsetY);
                                PlaceStructure("WorldGeneration/Soulless/SCForestScaff4", cabinPos);

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[3]++;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                break;
                        }
                        #endregion

                        string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.ShadowForestChange");
                        if (Main.netMode == NetmodeID.Server)
                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(167, 255, 255));
                        else if (Main.netMode == NetmodeID.SinglePlayer)
                            Main.NewText(Language.GetTextValue(status), new Color(167, 255, 255));

                        AITimer = 0;
                        AIState = 0;
                        NPC.netUpdate = true;
                    }
                    break;
            }
        }
        private static void PlaceStructure(string dims, Point16 cabinPos)
        {
            Mod mod = Redemption.Instance;
            Point16 point = StructureHelper.API.Generator.GetStructureDimensions(dims, mod);

            for (int i = cabinPos.X - 1; i < cabinPos.X + point.X + 1; i++)
            {
                for (int j = cabinPos.Y - 10; j < cabinPos.Y + point.Y; j++)
                {
                    if (Framing.GetTileSafely(i, j).TileType == TileType<ShadowTree>())
                        WorldGen.KillTile(i, j, noItem: true);
                }
            }

            StructureHelper.API.Generator.GenerateStructure(dims, cabinPos, mod);

            for (int i = cabinPos.X; i < cabinPos.X + point.X; i++)
            {
                for (int j = cabinPos.Y; j < cabinPos.Y + point.Y; j++)
                    WorldGen.KillTile(i, j, true);
            }
        }
        float drawTimer;
        float glowSize = 1;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            MidTreeTex ??= Request<Texture2D>(Texture + "2");
            MidTreeGlow ??= Request<Texture2D>(Texture + "2_Glow");
            MidTreeGlow2 ??= Request<Texture2D>(Texture + "3_Glow");

            Asset<Texture2D> tex = SoullessArea.soullessInts[3] switch
            {
                0 => TextureAssets.Npc[Type],
                _ => MidTreeTex,
            };
            Vector2 offset = SoullessArea.soullessInts[3] switch
            {
                0 => new Vector2(0, 36),
                1 => new Vector2(-120, -284),
                _ => new Vector2(-180, -426),
            };
            float scale = SoullessArea.soullessInts[3] switch
            {
                0 => 1f,
                1 => 1.5f,
                _ => 2f,
            };
            spriteBatch.Draw(tex.Value, NPC.Center + offset - screenPos, null, Color.White, 0, NPC.frame.Size() / 2, NPC.scale * scale, 0, 0);
            if (SoullessArea.soullessInts[3] >= 1)
            {
                float s = .75f;
                float offsetIncrease = 1;
                if (SoullessArea.soullessInts[3] is 2)
                    s = 1f;
                if (SoullessArea.soullessInts[3] >= 3)
                {
                    s = 2f;
                    offsetIncrease = 1.5f;
                }
                spriteBatch.Draw(CommonTextures.BigFlare.Value, NPC.Center + offset + new Vector2(70, 0) - screenPos, null, Color.Cyan with { A = 0 } * .5f, 0.1f, CommonTextures.BigFlare.Size() / 2, NPC.scale * scale * 2 * s * glowSize, 0, 0);
                spriteBatch.Draw(CommonTextures.BigFlare.Value, NPC.Center + offset + new Vector2(70, 0) - screenPos, null, Color.LightCyan with { A = 0 }, 0.1f, CommonTextures.BigFlare.Size() / 2, NPC.scale * scale * s * glowSize, 0, 0);
            }
            if (SoullessArea.soullessInts[3] >= 2)
            {
                float c = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.05f, 0.1f, 0.05f);
                if (SoullessArea.soullessInts[3] >= 3)
                    c = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.9f, 1f, 0.9f);

                RedeDraw.DrawTreasureBagEffect(spriteBatch, MidTreeGlow2.Value, ref drawTimer, NPC.Center + offset - screenPos, null, Color.White, 0, NPC.frame.Size() / 2, NPC.scale * scale, 0, c);
            }
            return false;
        }
    }
}