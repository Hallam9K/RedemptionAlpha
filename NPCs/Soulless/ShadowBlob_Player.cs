using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Trophies;
using Redemption.Particles;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Shade;
using Redemption.WorldGeneration;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class ShadowBlob_Player : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Wasteland/NuclearShadow";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 17;
            NPCID.Sets.MustAlwaysDraw[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            ContentSamples.NpcBestiaryRarityStars[Type] = 5;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                CustomTexturePath = "Redemption/Textures/Bestiary/TheWanderer_Bestiary",
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 1;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.width = 24;
            NPC.height = 38;
            NPC.lavaImmune = true;
            NPC.chaseable = false;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
            NPC.hide = true;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= -99f;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CritterUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.ShadowBlob"))
            });
        }

        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsOverPlayers.Add(index);
        }
        public float[] doorVars = new float[3];

        public override bool CheckActive() => false;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();
            Player player = Main.player[NPC.target];

            switch (NPC.ai[0])
            {
                #region Normal
                default:
                    if (SoullessArea.soullessInts[3] >= 3)
                        NPC.active = false;

                    if (NPC.ai[2] is 1)
                    {
                        NPC.LookByVelocity();
                        if (NPC.velocity.X < 2)
                            NPC.velocity.X += .1f;
                        if (NPC.ai[1]++ is 60)
                            NPC.noGravity = false;
                        if (NPC.ai[1] >= 140)
                            NPC.active = false;
                    }
                    else
                    {
                        NPC.noGravity = true;
                        NPC.spriteDirection = -1;
                        if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 600 * 600)
                        {
                            NPC.ai[2] = 1;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 1:
                    if (SoullessArea.soullessInts[3] >= 3)
                        NPC.active = false;

                    if (NPC.ai[2] is 1)
                    {
                        NPC.LookByVelocity();
                        if (NPC.velocity.X > -2)
                            NPC.velocity.X -= .1f;

                        if (NPC.ai[1]++ >= 200)
                        {
                            NPC.alpha += 4;
                            if (NPC.alpha >= 255)
                                NPC.active = false;
                        }

                        BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 5, interactDoorStyle: 2);
                        BaseAI.WalkupHalfBricks(NPC);
                    }
                    else
                    {
                        NPC.spriteDirection = 1;
                        if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 600 * 600)
                        {
                            NPC.ai[2] = 1;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 2:
                    if (SoullessArea.soullessInts[3] >= 3)
                        NPC.active = false;

                    if (NPC.ai[2] is 1)
                    {
                        NPC.spriteDirection = 1;
                        if (NPC.velocity.Y == 0)
                        {
                            if (NPC.velocity.X < 2)
                                NPC.velocity.X += .1f;
                        }
                        else
                            NPC.velocity.X *= .98f;

                        if (NPC.ai[1]++ >= 140)
                        {
                            NPC.alpha += 4;
                            if (NPC.alpha >= 255)
                                NPC.active = false;
                        }

                        BaseAI.WalkupHalfBricks(NPC);
                    }
                    else
                    {
                        NPC.spriteDirection = 1;
                        if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 900 * 900)
                        {
                            NPC.ai[2] = 1;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                #endregion

                #region True Form
                case 3:
                    if (NPC.ai[2] > 0 && NPC.ai[2] < 8)
                    {
                        if (!player.active || player.dead)
                        {
                            NPC.TargetClosest(false);
                            player = Main.player[NPC.target];
                            if (!player.active || player.dead)
                            {
                                ResetTrueFormVars();
                                break;
                            }
                        }
                        if (!player.RedemptionSubworld().inShadowForest)
                        {
                            ResetTrueFormVars();
                            break;
                        }
                    }
                    if (!Main.LocalPlayer.dead && Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                    {
                        Main.LocalPlayer.AddBuff(BuffType<StalkerDebuff>(), 120);
                        if (NPC.ai[2] > 0 && NPC.ai[2] <= 5)
                        {
                            Main.LocalPlayer.velocity.X = 0;
                            Main.LocalPlayer.AddBuff(BuffType<StunnedDebuff>(), 10);
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                        }
                    }

                    NPC.spriteDirection = 1;
                    switch (NPC.ai[2])
                    {
                        // Reset Vars
                        case -1:
                            RedeSystem.Silence = true;

                            Rectangle zone = new((SoullessArea.Offset.X + 873) * 16, (SoullessArea.Offset.Y + 903) * 16, 32 * 16, 47 * 16);
                            if (!Main.LocalPlayer.dead && Main.LocalPlayer.RedemptionSubworld().inShadowForest && Main.LocalPlayer.Hitbox.Intersects(zone))
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[2] = 4;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise, NPC.position);

                                NPC.target = Main.LocalPlayer.whoAmI;

                                NPC.ai[1] = 80;
                                NPC.ai[2] = 4;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 0:
                            RedeSystem.Silence = true;
                            int dust1 = Dust.NewDust(NPC.position + new Vector2(2), NPC.width - 4, NPC.height - 4, DustType<ShadowMatterDust>(), Scale: Main.rand.NextFloat(.25f, .5f));
                            Main.dust[dust1].velocity *= .1f;

                            zone = new((SoullessArea.Offset.X + 873) * 16, (SoullessArea.Offset.Y + 903) * 16, 32 * 16, 47 * 16);
                            if (!Main.LocalPlayer.dead && Main.LocalPlayer.RedemptionSubworld().inShadowForest && Main.LocalPlayer.Hitbox.Intersects(zone))
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[2] = 4;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise, NPC.position);

                                NPC.target = Main.LocalPlayer.whoAmI;

                                NPC.ai[1] = 0;
                                NPC.ai[2] = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            RedeSystem.Silence = true;

                            dust1 = Dust.NewDust(NPC.position + new Vector2(2), NPC.width - 4, NPC.height - 4, DustType<ShadowMatterDust>(), Scale: Main.rand.NextFloat(.25f, .5f));
                            Main.dust[dust1].velocity *= .1f;

                            if (NPC.ai[1]++ == 160)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.ShadeMaw with { Pitch = -1f }, NPC.position);
                            }
                            if (NPC.ai[1] >= 560)
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[2] = 1;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                for (int i = 0; i < 20; i++)
                                {
                                    RedeParticleManager.CreateShadowParticle(RedeHelper.RandAreaInEntity(NPC), RedeHelper.SpreadUp(2), new Vector2(Main.rand.NextFloat(.5f, 1f)), Main.rand.Next(10, 40), .99f, .94f, Layer.BeforeNPCs);
                                }

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .5f }, NPC.position);

                                for (int i = 0; i < 20; i++)
                                {
                                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShadowMatterDust>(), Main.rand.NextFloat(.5f, 1));
                                }
                                SoundEngine.PlaySound(SoundID.NPCDeath19 with { Pitch = -1f }, NPC.position);

                                FadeEffect.StartFadeIn(.02, true);
                                NPC.ai[1] = 0;
                                NPC.ai[2] = 2;
                                NPC.netUpdate = true;
                            }
                            break;

                        // Deer
                        case 2:
                            Dust dust = Dust.NewDustPerfect(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(30), RedeHelper.RandomRotation()), DustType<ShadowMatterDust>(), Vector2.Zero, Scale: Main.rand.NextFloat(.5f, .8f));

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .2f;

                            NPC.spriteDirection = -1;
                            if (NPC.ai[1]++ >= 80)
                            {
                                for (int i = 0; i < 45; i++)
                                {
                                    RedeParticleManager.CreateShadowParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(30), RedeHelper.RandomRotation()), RedeHelper.SpreadUp(2), new Vector2(Main.rand.NextFloat(.5f, 1f)), Main.rand.Next(10, 40), .99f, .94f, Layer.BeforeNPCs);
                                }

                                for (int i = 0; i < 20; i++)
                                {
                                    int dust2 = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShadowMatterDust>(), Main.rand.NextFloat(.5f, 1));
                                    Main.dust[dust2].velocity *= 2f;
                                }
                                SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -1f }, NPC.position);


                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .7f }, NPC.position);

                                FadeEffect.StartFadeIn(.02, true);
                                NPC.ai[1] = 0;
                                NPC.ai[2] = 3;
                                NPC.netUpdate = true;
                            }
                            break;

                        // Handyman
                        case 3:
                            dust = Dust.NewDustPerfect(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(20), RedeHelper.RandomRotation()), DustType<ShadowMatterDust>(), Vector2.Zero, Scale: Main.rand.NextFloat(.5f, 1f));

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .3f;

                            if (NPC.ai[1]++ >= 80)
                            {
                                for (int i = 0; i < 60; i++)
                                {
                                    RedeParticleManager.CreateShadowParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(50), RedeHelper.RandomRotation()), RedeHelper.SpreadUp(2), new Vector2(Main.rand.NextFloat(.5f, 1f)), Main.rand.Next(10, 40), .99f, .94f, Layer.BeforeNPCs);
                                }

                                for (int i = 0; i < 20; i++)
                                {
                                    int dust2 = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShadowMatterDust>(), Main.rand.NextFloat(.5f, 1));
                                    Main.dust[dust2].velocity *= 3f;
                                }
                                SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -1f }, NPC.position);


                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .9f }, NPC.position);

                                FadeEffect.StartFadeIn(.02, true);
                                NPC.ai[1] = 0;
                                NPC.ai[2] = 4;
                                NPC.netUpdate = true;
                            }
                            break;

                        // Restrained
                        case 4:
                            dust = Dust.NewDustPerfect(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(40), RedeHelper.RandomRotation()), DustType<ShadowMatterDust>(), Vector2.Zero, Scale: Main.rand.NextFloat(.5f, 1f));

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .4f;

                            if (NPC.ai[1]++ >= 80)
                            {
                                NPC.noTileCollide = true;
                                NPC.noGravity = true;

                                for (int i = 0; i < 100; i++)
                                {
                                    RedeParticleManager.CreateShadowParticle(NPC.Center + RedeHelper.PolarVector(Main.rand.Next(70), RedeHelper.RandomRotation()), RedeHelper.SpreadUp(2), new Vector2(Main.rand.NextFloat(.5f, 1f)), Main.rand.Next(10, 40), .99f, .94f, Layer.BeforeNPCs);
                                }

                                for (int i = 0; i < 20; i++)
                                {
                                    int dust2 = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShadowMatterDust>(), Main.rand.NextFloat(.5f, 1));
                                    Main.dust[dust2].velocity *= 4f;
                                }
                                SoundEngine.PlaySound(SoundID.NPCDeath19 with { Pitch = -1f }, NPC.position);

                                int offsetX = SoullessArea.Offset.X;
                                int offsetY = SoullessArea.Offset.Y;

                                // Unlights most Spectral Lanterns (excluding the 2 very top right ones)
                                for (int i = 873 + offsetX; i < 1175 + offsetX; i++)
                                {
                                    for (int j = 820 + offsetY; j < 977 + offsetY; j++)
                                    {
                                        if (WorldGen.InWorld(i, j) && Framing.GetTileSafely(i, j).TileType == TileType<SpectralLanternTile>() && Framing.GetTileSafely(i, j).TileFrameX >= 72)
                                            Framing.GetTileSafely(i, j).TileFrameX -= 72;
                                    }
                                }
                                GenUtils.ObjectPlace(912 + offsetX, 849 + offsetY, TileType<SpectralOilTile2>());
                                GenUtils.ObjectPlace(1144 + offsetX, 832 + offsetY, TileType<SpectralOilTile2>());

                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[4] = 8;
                                    SoullessArea.spectralOilCount = 0;

                                    SoullessArea.soullessInts[2] = 1;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                if (!Main.dedServ)
                                {
                                    SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = .2f });
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = -1f }, NPC.position);
                                }

                                FadeEffect.StartFadeIn(.02, true);
                                NPC.ai[1] = 0;
                                NPC.ai[2] = 5;
                                NPC.netUpdate = true;
                            }
                            break;

                        // True Form Reveal
                        case 5:
                            if (Main.rand.NextBool(3) && NPC.ai[1] % 10 == 0)
                            {
                                NPC.Shoot(NPC.Center, ProjectileType<ShadowBlob_Tendril>(), 0, RedeHelper.PolarVector(Main.rand.NextFloat(2f, 4f), Main.rand.NextFloat(-MathHelper.PiOver2, MathHelper.PiOver2)));
                            }

                            fogOpacity += .05f;
                            if (NPC.ai[1]++ < 120)
                                NPC.velocity.Y -= .01f;
                            else
                                NPC.velocity.Y *= .98f;

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .5f;

                            if (NPC.ai[1] >= 180 && fogOpacity >= 1)
                            {
                                NPC.ai[1] = 0;
                                fogOpacity = 1;
                                NPC.ai[2] = 6;
                                NPC.netUpdate = true;
                            }
                            break;

                        // Chase - (6 - Below Section) (7 - Above Section)
                        case 6 or 7:

                            NPC.ai[1]++;
                            if (NPC.ai[1] % 10 == 0)
                            {
                                NPC.Shoot(NPC.Center, ProjectileType<ShadowBlob_Tendril>(), 0, RedeHelper.PolarVector(Main.rand.NextFloat(2f, 5f), Main.rand.NextFloat(-MathHelper.PiOver2, MathHelper.PiOver2)));
                            }

                            DrainLifeFromEntities();

                            int moveSpeed = 30;
                            Vector2 moveTo = player.Center;
                            Vector2 move = moveTo - NPC.Center;
                            float magnitude = NPCHelper.Magnitude(move);
                            if (magnitude > moveSpeed)
                            {
                                move *= moveSpeed / magnitude;
                            }

                            move = (NPC.velocity * 15 + move) / (15 + 1f);
                            magnitude = NPCHelper.Magnitude(move);
                            if (magnitude > moveSpeed)
                            {
                                move *= moveSpeed / magnitude;
                            }

                            NPC.velocity.Y = move.Y;

                            int moveXMax = 3;
                            if (NPC.DistanceSQ(player.Center) > 900 * 900)
                                moveXMax = 6;
                            else if (NPC.DistanceSQ(player.Center) < 300 * 300)
                                moveXMax = 2;

                            if (NPC.velocity.X < moveXMax)
                                NPC.velocity.X += 0.1f;
                            else
                                NPC.velocity.X -= 0.1f;

                            // If reached end of below section
                            if (NPC.ai[2] is 6 && player.position.X >= (SoullessArea.Offset.X + 1077) * 16)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = -1f });

                                FadeEffect.StartFadeIn(.02, true);

                                // If all lanterns are relit
                                if (SoullessArea.soullessInts[4] >= 14)
                                {
                                    foreach (Player player2 in Main.ActivePlayers)
                                    {
                                        if (player2.dead)
                                            continue;

                                        player2.position = new Vector2((SoullessArea.Offset.X + 1120) * 16, (SoullessArea.Offset.Y + 970) * 16);
                                    }
                                    NPC.position = new Vector2((SoullessArea.Offset.X + 1080) * 16, (SoullessArea.Offset.Y + 954) * 16);

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        SoullessArea.soullessInts[3] = 4;
                                        SoullessArea.soullessInts[2] = 4;
                                        if (Main.netMode == NetmodeID.Server)
                                            NetMessage.SendData(MessageID.WorldData);
                                    }

                                    NPC.ai[1] = 0;
                                    NPC.ai[3] = 1;
                                    NPC.ai[2] = 8;
                                }
                                else
                                {
                                    int offsetX = SoullessArea.Offset.X;
                                    int offsetY = SoullessArea.Offset.Y;

                                    // If all lanterns from Upper Section are lit, teleport back in Below Section instead

                                    bool unlitUpperLantern = false;
                                    for (int i = 880 + offsetX; i < 1200 + offsetX; i++)
                                    {
                                        for (int j = 820 + offsetY; j < 860 + offsetY; j++)
                                        {
                                            if (!WorldGen.InWorld(i, j))
                                                continue;
                                            if (Framing.GetTileSafely(i, j).TileType == TileType<SpectralOilTile2>())
                                            {
                                                unlitUpperLantern = true;
                                                break;
                                            }
                                            if (Framing.GetTileSafely(i, j).TileType == TileType<SpectralLanternTile>() && Framing.GetTileSafely(i, j).TileFrameX < 72)
                                            {
                                                unlitUpperLantern = true;
                                                break;
                                            }
                                        }
                                    }
                                    if (unlitUpperLantern)
                                        TeleportPlayerToUpper();
                                    else
                                        TeleportPlayerToBelow();
                                }
                                NPC.netUpdate = true;
                            }
                            // If reached end of upper section
                            else if (NPC.ai[2] is 7 && ((player.position.X >= (SoullessArea.Offset.X + 1087) * 16 && player.position.Y >= (SoullessArea.Offset.Y + 890) * 16) || player.position.X >= (SoullessArea.Offset.X + 1209) * 16))
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = -1f });

                                FadeEffect.StartFadeIn(.02, true);

                                // If all lanterns are relit
                                if (SoullessArea.soullessInts[4] >= 14)
                                {
                                    foreach (Player player2 in Main.ActivePlayers)
                                    {
                                        if (player2.dead)
                                            continue;

                                        player2.position = new Vector2((SoullessArea.Offset.X + 1120) * 16, (SoullessArea.Offset.Y + 970) * 16);
                                    }
                                    NPC.position = new Vector2((SoullessArea.Offset.X + 1080) * 16, (SoullessArea.Offset.Y + 954) * 16);

                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        SoullessArea.soullessInts[3] = 4;
                                        SoullessArea.soullessInts[2] = 4;
                                        if (Main.netMode == NetmodeID.Server)
                                            NetMessage.SendData(MessageID.WorldData);
                                    }

                                    NPC.ai[1] = 0;
                                    NPC.ai[3] = 1;
                                    NPC.ai[2] = 8;
                                }
                                else
                                {
                                    TeleportPlayerToBelow();
                                }
                                NPC.netUpdate = true;
                            }
                            break;

                        // Tree go RAAAAA and it disappears
                        case 8:
                            Vector2 pos = new((SoullessArea.Offset.X + 1119) * 16, (SoullessArea.Offset.Y + 950) * 16);
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, pos, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);

                            Main.LocalPlayer.velocity.X *= 0;
                            if (Main.LocalPlayer.velocity.Y < 0)
                                Main.LocalPlayer.velocity.Y = 0;

                            NPC.velocity *= .9f;

                            NPC.ai[1]++;
                            if (NPC.ai[1] % 4 == 0 && NPC.ai[3] <= .3f)
                            {
                                NPC.Shoot(NPC.Center, ProjectileType<ShadowBlob_Tendril>(), 100, RedeHelper.PolarVector(Main.rand.NextFloat(2f, 5f) * NPC.ai[3], RedeHelper.RandomRotation()));
                            }

                            if (NPC.ai[1] >= 200)
                            {
                                if (fogOpacity > 0)
                                    fogOpacity -= .05f;
                                if (NPC.ai[3] > 0f)
                                    NPC.ai[3] -= .004f;
                            }
                            if (NPC.ai[1] >= 360)
                            {
                                Main.BestiaryTracker.Sights.SetWasSeenDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
                                NPC.active = false;
                            }
                            break;
                    }
                    break;
                    #endregion
            }
        }

        private void DrainLifeFromEntities()
        {
            foreach (Player player2 in Main.ActivePlayers)
            {
                if (player2.dead)
                    continue;

                if (player2.DistanceSQ(NPC.Center) <= 500 * 500)
                {
                    if (player2.lifeRegen > 0)
                        player2.lifeRegen = 0;

                    if (player2.lifeRegenCount > 0)
                        player2.lifeRegenCount = 0;

                    player2.lifeRegenTime = 0;
                    float speed = player2.Distance(NPC.Center) / 500;
                    NPC.localAI[0] += MathHelper.Lerp(60, 0, speed);
                    if (NPC.localAI[0] >= 120)
                    {
                        if (speed < .1f)
                            player2.statLife -= 40;
                        player2.statLife -= 10;
                        if (player2.statLife <= 0)
                        {
                            player2.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Wanderer" + (Main.rand.NextBool() ? 1 : 2), player2.name)), 99999, 1);
                            FadeEffect.StartFadeIn(.004, true);
                        }

                        NPC.localAI[0] = 0;
                    }

                    RedeParticleManager.CreateAdditiveGlowParticle(RedeHelper.RandAreaInEntity(player2), player2.DirectionTo(NPC.Center) * 15, new Vector2(.8f, .4f) * Main.rand.NextFloat(0.7f, 1.3f), new Color(178, 100, 255), 30, .95f);
                }
                else if (player2.Center.X < NPC.Center.X)
                {
                    if (player2.lifeRegen > 0)
                        player2.lifeRegen = 0;

                    if (player2.lifeRegenCount > 0)
                        player2.lifeRegenCount = 0;

                    player2.lifeRegenTime = 0;

                    float speed = player2.Distance(NPC.Center) / 300;
                    NPC.localAI[0] += MathHelper.Lerp(0, 60, speed);
                    if (NPC.localAI[0] >= 60)
                    {
                        player2.statLife -= 10;
                        if (player2.statLife <= 0)
                        {
                            player2.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Wanderer" + (Main.rand.NextBool() ? 1 : 2), player2.name)), 99999, 1);
                            FadeEffect.StartFadeIn(.004, true);
                        }
                        NPC.localAI[0] = 0;
                    }

                    RedeParticleManager.CreateAdditiveGlowParticle(RedeHelper.RandAreaInEntity(player2), player2.DirectionTo(NPC.Center) * 15, new Vector2(.8f, .4f) * Main.rand.NextFloat(0.7f, 1.3f), new Color(178, 100, 255), 30, .95f);
                }
            }
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.dontTakeDamage || npc.immortal)
                    continue;

                if (npc.DistanceSQ(NPC.Center) <= 500 * 500)
                {
                    float speed = npc.Distance(NPC.Center) / 500;
                    NPC.localAI[1] += MathHelper.Lerp(60, 0, speed);
                    if (NPC.localAI[1] >= 60)
                    {
                        BaseAI.DamageNPC(npc, 1000, 0, NPC);
                        NPC.localAI[1] = 0;
                    }
                    RedeParticleManager.CreateAdditiveGlowParticle(RedeHelper.RandAreaInEntity(npc), npc.DirectionTo(NPC.Center) * 15, new Vector2(.8f, .4f) * Main.rand.NextFloat(0.7f, 1.3f), new Color(178, 100, 255), 30, .95f);
                }
                else if (npc.Center.X < NPC.Center.X)
                {
                    if (npc.DistanceSQ(NPC.Center) <= 2000 * 2000)
                    {
                        float speed = npc.Distance(NPC.Center) / 300;
                        NPC.localAI[1] += MathHelper.Lerp(0, 60, speed);
                        if (NPC.localAI[1] >= 60)
                        {
                            BaseAI.DamageNPC(npc, 1000, 0, NPC);
                            NPC.localAI[1] = 0;
                        }
                        RedeParticleManager.CreateAdditiveGlowParticle(RedeHelper.RandAreaInEntity(npc), npc.DirectionTo(NPC.Center) * 15, new Vector2(.8f, .4f) * Main.rand.NextFloat(0.7f, 1.3f), new Color(178, 100, 255), 30, .95f);
                    }
                }
            }
        }

        private void TeleportPlayerToUpper()
        {
            foreach (Player player2 in Main.ActivePlayers)
            {
                if (player2.dead)
                    continue;

                player2.position = new Vector2((SoullessArea.Offset.X + 819) * 16, (SoullessArea.Offset.Y + 850) * 16);
            }
            NPC.position = new Vector2((SoullessArea.Offset.X + 774) * 16, (SoullessArea.Offset.Y + 841) * 16);

            NPC.ai[2] = 7;
        }
        private void TeleportPlayerToBelow()
        {
            foreach (Player player2 in Main.ActivePlayers)
            {
                if (player2.dead)
                    continue;

                player2.position = new Vector2((SoullessArea.Offset.X + 869) * 16, (SoullessArea.Offset.Y + 923) * 16);
            }
            NPC.position = new Vector2((SoullessArea.Offset.X + 821) * 16, (SoullessArea.Offset.Y + 924) * 16);

            NPC.ai[2] = 6;
        }

        void ResetTrueFormVars()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                SoullessArea.soullessInts[2] = 3;
                SoullessArea.soullessInts[4] = 8;
                SoullessArea.spectralOilCount = 0;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }

            Vector2 pos = new((SoullessArea.Offset.X + 873) * 16, (SoullessArea.Offset.Y + 925) * 16);
            NPC.position = pos;
            NPC.velocity *= 0;
            NPC.ai[1] = 0;
            NPC.ai[2] = -1;
            NPC.ai[3] = 0;
            NPC.netUpdate = true;
        }
        Asset<Texture2D> deer;
        Asset<Texture2D> restrained;
        Asset<Texture2D> handyman;
        Asset<Texture2D> fog;
        Asset<Texture2D> blackSquare;
        float fogOpacity;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> tex = TextureAssets.Npc[Type];
            deer ??= Request<Texture2D>("Redemption/NPCs/Soulless/ShadowBlob_Deer");
            restrained ??= Request<Texture2D>("Redemption/NPCs/Soulless/ShadowBlob_Restrained");
            handyman ??= Request<Texture2D>("Redemption/NPCs/Soulless/ShadowBlob_Handyman2");
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            switch (NPC.ai[2])
            {
                default:
                    spriteBatch.Draw(tex.Value, NPC.Center + new Vector2(0, 4) - screenPos, NPC.frame, Color.White * NPC.Opacity, 0, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                    break;
                case 2:
                    Rectangle frame = deer.Frame(1, 15, 0, 14);
                    Vector2 origin = frame.Size() / 2;
                    spriteBatch.Draw(deer.Value, NPC.Center - new Vector2(0, 26) - screenPos, frame, Color.White * NPC.Opacity, 0, origin, NPC.scale * 2, effects, 0);
                    break;
                case 3:
                    frame = handyman.Frame(1, 1, 0, 0);
                    origin = frame.Size() / 2;
                    spriteBatch.Draw(handyman.Value, NPC.Center - new Vector2(0, 10) - screenPos, frame, Color.White * NPC.Opacity, 0, origin, NPC.scale, effects, 0);
                    break;
                case 4:
                    frame = restrained.Frame(1, 26, 0, 0);
                    origin = frame.Size() / 2;
                    spriteBatch.Draw(restrained.Value, NPC.Center - new Vector2(10, 40) - screenPos, frame, Color.White * NPC.Opacity, 0, origin, NPC.scale * 2, effects, 0);
                    break;
                case 5 or 6 or 7 or 8:
                    fog ??= Request<Texture2D>("Redemption/NPCs/Soulless/ShadowBlob_Fog");
                    blackSquare ??= Request<Texture2D>("Redemption/Textures/BlackSquare");

                    Vector2 drawPos = new(NPC.Center.X - 900, (762 + SoullessArea.Offset.Y) * 16);
                    Vector2 drawPos2 = new((710 + SoullessArea.Offset.Y) * 16, (762 + SoullessArea.Offset.Y) * 16);

                    spriteBatch.Draw(blackSquare.Value, drawPos2 - Main.screenPosition, new Rectangle(0, 0, (int)(drawPos.X - drawPos2.X) + 10, 3488), NPC.GetAlpha(Color.White) * fogOpacity, 0, Vector2.Zero, 1, 0, 0);

                    for (int i = 0; i < 2; i++)
                        spriteBatch.Draw(fog.Value, drawPos - Main.screenPosition, new Rectangle(0, 0, 900, 3488), NPC.GetAlpha(Color.White) * fogOpacity * .5f, 0, Vector2.Zero, new Vector2(Main.rand.NextFloat(.99f, 1.01f), 1), 0, 0);

                    float fade = NPC.ai[2] >= 8 ? NPC.ai[3] : 1;
                    for (int i = 0; i < 3; i++)
                    {
                        float rand = Main.rand.NextFloat(.9f, 1.1f);
                        spriteBatch.Draw(CommonTextures.TransitionTex.Value, NPC.Center - screenPos, null, new Color(0, 0, 0) * NPC.Opacity * rand * fade, 0, CommonTextures.TransitionTex.Size() / 2, NPC.scale * 4.2f * rand * fade, 0, 0);
                    }

                    spriteBatch.Draw(CommonTextures.WhiteGlow.Value, NPC.Center - new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 2)) - screenPos, null, new Color(99, 84, 140) * NPC.Opacity, 0, CommonTextures.WhiteGlow.Size() / 2, NPC.scale / 2, effects, 0);

                    spriteBatch.Draw(CommonTextures.BigFlare.Value, NPC.Center - new Vector2(Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1)) - screenPos, null, new Color(99, 84, 140) * NPC.Opacity, 0, CommonTextures.BigFlare.Size() / 2, NPC.scale, effects, 0);
                    spriteBatch.Draw(CommonTextures.WhiteGlow.Value, NPC.Center - new Vector2(Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1)) - screenPos, null, Color.White * NPC.Opacity, 0, CommonTextures.WhiteGlow.Size() / 2, NPC.scale / 4, effects, 0);

                    break;
            }
            return false;
        }
        public override Color? GetAlpha(Color drawColor)
        {
            return Color.White * NPC.Opacity;
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.noGravity || NPC.velocity.Y == 0)
            {
                if (NPC.velocity.X == 0)
                    NPC.frame.Y = frameHeight;
                else
                {
                    if (NPC.frame.Y < 3 * frameHeight)
                        NPC.frame.Y = 3 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 3 or <= -3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 15 * frameHeight)
                            NPC.frame.Y = 3 * frameHeight;
                    }
                }
            }
            else
                NPC.frame.Y = 2 * frameHeight;
        }
    }
    public class ShadowBlob_Tendril : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Dark Tendril");
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.extraUpdates = 50;
            Projectile.timeLeft = 500;
            Projectile.penetrate = 8;
            Projectile.tileCollide = false;
            Projectile.localAI[0] = Main.rand.NextFloat(-0.01f, 0.01f);
            Projectile.localAI[1] = 20;
            decrease = Main.rand.Next(1, 3);
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }
        private int decrease;
        public override void AI()
        {
            if (Projectile.ai[0]++ % 20 == 0)
            {
                Projectile.localAI[1] -= decrease;
            }
            Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.localAI[0]);

            RedeParticleManager.CreateShadowParticle(Projectile.position + new Vector2((int)Projectile.localAI[1]), Vector2.Zero, new Vector2(Projectile.localAI[1] / 6 / 6), Main.rand.Next(10, 40), .99f, .94f, Layer.BeforeNPCs);

            if (Projectile.localAI[1] <= 1)
                Projectile.Kill();
        }
    }
    public class ShadowBlob_Small : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 1;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.friendly = false;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.width = 54;
            NPC.height = 66;
            NPC.lavaImmune = true;
            NPC.chaseable = false;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.ShowNameOnHover = false;
        }
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (!player.active || player.dead || !player.RedemptionSubworld().inShadowForest || !player.RedemptionSubworld().candleDie)
            {
                NPC.active = false;
                return;
            }

            for (int i = 0; i < 4; i++)
            {
                RedeParticleManager.CreateShadowParticle(NPC.Center, Vector2.Zero, new Vector2(Main.rand.NextFloat(.5f, .875f)), Main.rand.Next(10, 40), .99f, .94f, Layer.BeforeNPCs);
            }

            DrainLifeFromEntities();

            NPC.ai[1]++;
            if (NPC.ai[1] % 20 == 0)
            {
                NPC.Shoot(NPC.Center, ProjectileType<ShadowBlob_Tendril>(), 0, RedeHelper.PolarVector(Main.rand.NextFloat(.5f, 1.25f), RedeHelper.RandomRotation()));
            }

            NPC.ai[0] += 1f / 60f;
            NPC.Move(player.Center, 1 + NPC.ai[0], 3);
        }
        private void DrainLifeFromEntities()
        {
            foreach (Player player2 in Main.ActivePlayers)
            {
                if (player2.dead)
                    continue;

                if (player2.DistanceSQ(NPC.Center) <= 100 * 100)
                {
                    if (player2.lifeRegen > 0)
                        player2.lifeRegen = 0;

                    if (player2.lifeRegenCount > 0)
                        player2.lifeRegenCount = 0;

                    player2.lifeRegenTime = 0;
                    float speed = player2.Distance(NPC.Center) / 100;
                    NPC.localAI[0] += MathHelper.Lerp(30, 0, speed);
                    if (NPC.localAI[0] >= 120)
                    {
                        player2.statLife -= 1;
                        if (player2.statLife <= 0)
                        {
                            player2.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Wanderer" + (Main.rand.NextBool() ? 1 : 2), player2.name)), 99999, 1);
                            FadeEffect.StartFadeIn(.004, true);
                        }

                        NPC.localAI[0] = 0;
                    }

                    RedeParticleManager.CreateAdditiveGlowParticle(RedeHelper.RandAreaInEntity(player2), player2.DirectionTo(NPC.Center) * 15, new Vector2(.8f, .4f) * Main.rand.NextFloat(0.7f, 1.3f), new Color(178, 100, 255), 30, .95f);
                }
            }
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.dontTakeDamage || npc.immortal)
                    continue;

                if (npc.DistanceSQ(NPC.Center) <= 100 * 100)
                {
                    float speed = npc.Distance(NPC.Center) / 100;
                    NPC.localAI[1] += MathHelper.Lerp(30, 0, speed);
                    if (NPC.localAI[1] >= 120)
                    {
                        BaseAI.DamageNPC(npc, 500, 0, NPC);
                        NPC.localAI[1] = 0;
                    }
                    RedeParticleManager.CreateAdditiveGlowParticle(RedeHelper.RandAreaInEntity(npc), npc.DirectionTo(NPC.Center) * 15, new Vector2(.8f, .4f) * Main.rand.NextFloat(0.7f, 1.3f), new Color(178, 100, 255), 30, .95f);
                }
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(CommonTextures.WhiteGlow.Value, NPC.Center - new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 2)) - screenPos, null, new Color(99, 84, 140) * NPC.Opacity, 0, CommonTextures.WhiteGlow.Size() / 2, NPC.scale / 6, effects, 0);

            spriteBatch.Draw(CommonTextures.BigFlare.Value, NPC.Center - new Vector2(Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1)) - screenPos, null, new Color(99, 84, 140) * NPC.Opacity, 0, CommonTextures.BigFlare.Size() / 2, NPC.scale / 4, effects, 0);
            spriteBatch.Draw(CommonTextures.WhiteGlow.Value, NPC.Center - new Vector2(Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1)) - screenPos, null, Color.White * NPC.Opacity, 0, CommonTextures.WhiteGlow.Size() / 2, NPC.scale / 8, effects, 0);
            return false;
        }
    }
}