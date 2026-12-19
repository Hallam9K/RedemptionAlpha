using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.Bosses.Warden;
using Redemption.Particles;
using Redemption.Textures;
using Redemption.Tiles.Tiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class LostLight : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 10),
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 250;
            NPC.damage = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 30;
            NPC.height = 30;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.immortal = true;
            NPC.rarity = 3;
            NPC.alpha = 255;
            NPC.npcSlots = 0;
            SpawnModBiomes = new int[2] { GetInstance<SoullessBiome>().Type, GetInstance<SpiritRealmBiome>().Type };
        }
        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
                return NPC.GetBestiaryEntryColor();
            return null;
        }
        private float alpha;
        private bool canFade;
        private readonly Point offset = SoullessArea.Offset;
        private int timer;
        Vector2 moveTo;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (NPC.ai[3] >= 0)
                RedeParticleManager.CreateSpiritParticle(RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(1) - NPC.velocity / 4, 2, RedeParticleManager.soulColors, Main.rand.Next(90, 121), opacityScale: .1f);

            Vector2 vector;
            double angle2 = Main.rand.NextDouble() * 2d * Math.PI;
            vector.X = (float)(Math.Sin(angle2) * 90);
            vector.Y = (float)(Math.Cos(angle2) * 90);
            Dust dust3 = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 1f)];
            dust3.noGravity = true;
            dust3.velocity = -NPC.DirectionTo(dust3.position) * 4f;
            Lighting.AddLight(NPC.Center, 1, 1, 1);

            if (++NPC.ai[3] % 180 == 0 && NPC.ai[0] != 11 && NPC.ai[0] != 13 && SoullessArea.soullessInts[2] != 4)
            {
                bool trueSight = Main.LocalPlayer.RedemptionAbility().Truesight;
                string s = trueSight ? "Do not lose sight..." : "Dunn olv syht...";
                switch (Main.rand.Next(9))
                {
                    case 1:
                        s = trueSight ? "I will light your way..." : "I il lyht ka wye...";
                        break;
                    case 2:
                        s = trueSight ? "Follow..." : "Folke...";
                        break;
                    case 3:
                        s = trueSight ? "Follow me..." : "Folke ufe...";
                        break;
                    case 4:
                        s = trueSight ? "Deeper..." : "Dozmu...";
                        break;
                    case 5:
                        s = trueSight ? "Escape..." : "Jugh...";
                        break;
                    case 6:
                        s = trueSight ? "Be wary of the darkness..." : "Qua sudki uque ka senkar'ka...";
                        break;
                    case 7:
                        s = trueSight ? "I will light the darkness..." : "I il lyht ka senkar'ka...";
                        break;
                    case 8:
                        s = trueSight ? "Wander warily..." : "Roma sudki'nin...";
                        break;
                }
                CombatText.NewText(NPC.getRect(), Color.GhostWhite, s, true, true);
            }
            Vector2 v;
            switch (NPC.ai[0])
            {
                // Spawns from Twinface Soulless.cs, circles around the rubble left of starting prison cell
                case 0:
                    switch (NPC.ai[1])
                    {
                        case 0:
                            v = (new Vector2(430, 787) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 4, 50);
                            break;
                        case 1:
                            if (NPC.ai[2]++ < 120)
                                NPC.velocity *= 0.94f;
                            else
                            {
                                NPC.ai[2] += 2;
                                v = ((new Vector2(424, 798) + offset.ToVector2()) * 16) + (Vector2.One.RotatedBy(MathHelper.ToRadians(NPC.ai[2])) * 40);
                                NPC.Move(v, 4, 20);
                            }
                            if (NPC.ai[2] >= 360 * 2)
                            {
                                NPC.ai[2] = 0;
                                NPC.ai[1]++;
                            }
                            break;
                        case 2:
                            v = (new Vector2(414, 802) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 4, 50);
                            break;
                        case 3:
                            canFade = true;
                            NPC.velocity *= 0.96f;
                            NPC.alpha += 2;
                            if (NPC.alpha >= 255)
                            {
                                bool trueSight = Main.LocalPlayer.RedemptionAbility().Truesight;
                                Main.BestiaryTracker.Kills.RegisterKill(NPC);
                                CombatText.NewText(NPC.getRect(), Color.GhostWhite, trueSight ? "Dig..." : "Kliq...", true, false);
                                NPC.active = false;
                            }
                            break;
                    }
                    break;
                // Guides from small pond during first Handyman Chase
                case 1:
                    switch (NPC.ai[1])
                    {
                        case 0:
                            v = (new Vector2(340, 1115) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 6, 50);
                            break;
                        case 1:
                            Fade("Jugh...", "Escape...");
                            break;
                    }
                    break;
                // Guides to the monolith of the first Handyman Chase, once player reaches it the chase ends
                case 2:
                    if (SoullessArea.soullessInts[2] is 0 && NPC.ai[1] < 5)
                        NPC.active = false;

                    switch (NPC.ai[1])
                    {
                        case 0:
                            v = (new Vector2(327, 1084) + offset.ToVector2()) * 16;
                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 200 * 200)
                                NPC.ai[1]++;

                            NPC.Move(v, 4, 30);
                            break;
                        case 1:
                            v = (new Vector2(339, 1083) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 5, 30);
                            break;
                        case 2:
                            v = (new Vector2(349, 1074) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 5, 30);
                            break;
                        case 3:
                            v = (new Vector2(378, 1053) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 60 * 60)
                                NPC.ai[1]++;

                            NPC.Move(v, 5, 30);
                            break;
                        case 4:
                            NPC.ai[2] += 3;
                            v = ((new Vector2(378, 1053) + offset.ToVector2()) * 16) + (Vector2.One.RotatedBy(MathHelper.ToRadians(NPC.ai[2])) * 80);
                            NPC.Move(v, 4, 20);
                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 120 * 120)
                            {
                                SoundEngine.PlaySound(SoundID.AbigailCry, NPC.position);
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    if (SoullessArea.soullessInts[1] < 5)
                                        SoullessArea.soullessInts[1] = 5;
                                    SoullessArea.soullessInts[2] = 0;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                NPC.ai[2] = 0;
                                NPC.ai[1]++;
                            }
                            break;
                        case 5:
                            v = (new Vector2(378, 1053) + offset.ToVector2()) * 16;
                            NPC.Move(v, 3, 1);
                            NPC.velocity *= .9f;
                            NPC.scale += 0.2f;
                            canFade = true;
                            NPC.velocity *= 0.96f;
                            NPC.alpha += 2;
                            if (NPC.alpha >= 255)
                            {
                                for (int x = 573 + offset.X; x < 585 + offset.X; x++)
                                {
                                    for (int y = 1117 + offset.Y; y < 1127 + offset.Y; y++)
                                    {
                                        if (Framing.GetTileSafely(x, y).TileType == TileType<ShadestoneTile>())
                                            WorldGen.KillTile(x, y, false, false, true);
                                    }
                                }
                                RedeHelper.SpawnNPC(new EntitySource_WorldGen(), (414 + offset.X) * 16, (1059 + offset.Y) * 16, NPCType<LostLight>(), 3);
                                bool trueSight = Main.LocalPlayer.RedemptionAbility().Truesight;
                                CombatText.NewText(NPC.getRect(), Color.GhostWhite, trueSight ? "Be lighted..." : "Qua lyht'ned...", true, false);
                                NPC.active = false;
                            }
                            break;
                    }
                    break;
                // Guides from the first monolith to the newly opened area to continue progression
                case 3:
                    switch (NPC.ai[1])
                    {
                        case 0:
                            v = (new Vector2(394, 1053) + offset.ToVector2()) * 16;
                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 200 * 200)
                                NPC.ai[1]++;

                            NPC.Move(v, 2, 50);
                            break;
                        case 1:
                            v = (new Vector2(424, 1070) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 6, 50);
                            break;
                        case 2:
                            v = (new Vector2(477, 1071) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 6, 50);
                            break;
                        case 3:
                            v = (new Vector2(480, 1102) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 6, 50);
                            break;
                        case 4:
                            v = (new Vector2(563, 1105) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 6, 50);
                            break;
                        case 5:
                            v = (new Vector2(575, 1124) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            NPC.Move(v, 6, 50);
                            break;
                        case 6:
                            Fade("Jugh...", "Escape...");
                            break;
                    }
                    break;
                // Appears to circle around the Handyman at the final bridge of the prison, and slams down breaking it and making Handyman fall to its death
                case 4:
                    if (SoullessArea.soullessInts[2] == 0)
                        NPC.active = false;
                    switch (NPC.ai[1])
                    {
                        case 0:
                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 100 * 100)
                                NPC.ai[1]++;
                            break;
                        case 1:
                            v = (new Vector2(568, 1242) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 80 * 80)
                                NPC.ai[1]++;

                            NPC.Move(v, 8, 20);
                            break;
                        case 2:
                            NPC.velocity *= .9f;
                            Rectangle activeZone = new((567 + SoullessArea.Offset.X) * 16, (1233 + SoullessArea.Offset.Y) * 16, 28 * 16, 11 * 16);
                            if (Main.LocalPlayer.Hitbox.Intersects(activeZone))
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[1] = 7;
                                    SoullessArea.soullessInts[2] = 3;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }

                                NPC.ai[1]++;
                            }
                            break;
                        case 3:
                            Vector2 stalkerPos = (new Vector2(524, 1243) + offset.ToVector2()) * 16;
                            Vector2 stalkerPos2 = (new Vector2(552, 1243) + offset.ToVector2()) * 16;
                            NPC.velocity *= .9f;

                            if (NPC.ai[2]++ == 120)
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)stalkerPos.X, (int)stalkerPos.Y, NPCType<Handyman_Fake>(), 3, 0, 0, NPC.whoAmI);

                            if (NPC.ai[2] >= 160 && NPC.ai[2] < 365)
                            {
                                float aiOffset = NPC.ai[2] - 160;
                                v = stalkerPos2 + (Vector2.One.RotatedBy(MathHelper.ToRadians(NPC.ai[2] * (aiOffset / 100))) * (100 - (aiOffset / 4)));
                                NPC.Move(v, 5 + (aiOffset / 2), 30);
                                if (NPC.ai[2] == 220)
                                    SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = -.4f }, NPC.position);
                                if (NPC.ai[2] >= 220)
                                {
                                    Vector2 vector2;
                                    vector2.X = (float)(Math.Sin(angle2) * 200);
                                    vector2.Y = (float)(Math.Cos(angle2) * 200);
                                    Dust dust4 = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 2f)];
                                    dust4.noGravity = true;
                                    dust4.velocity = -NPC.DirectionTo(dust3.position) * 10f;
                                }
                            }
                            else if (NPC.ai[2] >= 365 && NPC.ai[2] < 500)
                            {
                                v = (new Vector2(552, 1242 - 18) + offset.ToVector2()) * 16;
                                if (NPC.DistanceSQ(v) <= 80 * 80)
                                    NPC.ai[2] = 500;
                                NPC.Move(v, 40, 40);
                            }
                            else if (NPC.ai[2] >= 500)
                            {
                                if (NPC.ai[2] == 500)
                                    SoundEngine.PlaySound(SoundID.DD2_WitherBeastAuraPulse with { Pitch = .5f }, NPC.position);
                                NPC.velocity.X *= .7f;
                                if (NPC.ai[2] < 540)
                                {
                                    if (NPC.Center.X < stalkerPos2.X)
                                        NPC.velocity.X += 1;
                                    else if (NPC.Center.X > stalkerPos2.X)
                                        NPC.velocity.X -= 1;
                                }
                                else
                                    NPC.velocity.Y += 8;

                                if (NPC.Center.Y >= stalkerPos2.Y + 16)
                                {
                                    SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = -.1f }, NPC.position);
                                    NPC.velocity *= 0;
                                    NPC.ai[1]++;
                                }
                            }
                            break;
                        case 4:
                            NPC.scale += 0.4f;
                            canFade = true;
                            NPC.alpha += 5;
                            if (NPC.alpha >= 255)
                            {
                                if (SoullessArea.soullessInts[3] < 3)
                                {
                                    Point pos = new((SoullessArea.Offset.X + 395) * 16, (SoullessArea.Offset.Y + 1429) * 16);
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), pos.X, pos.Y, NPCType<ShadowBlob_Handyman2>());
                                }
                                NPC.active = false;
                            }
                            break;
                    }
                    break;
                // Appears from Candle Braziers to give the player a candle
                case 5:
                    Player candlePlayer = Main.player[(int)NPC.ai[2]];
                    if (!SoullessArea.PlayerInCandleZone(candlePlayer))
                        NPC.active = false;
                    switch (NPC.ai[1])
                    {
                        case 0:
                            NPC.velocity.Y -= 10;
                            NPC.ai[1]++;
                            break;
                        case 1:
                            NPC.velocity *= .96f;
                            if (NPC.velocity.Y > -2)
                                NPC.ai[1]++;
                            break;
                        case 2:
                            v = candlePlayer.Center - new Vector2(0, 80);
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                            {
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), candlePlayer.Center, Vector2.Zero, ProjectileType<WardenCandle>(), 0, 0, candlePlayer.whoAmI);

                                SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = -.1f }, NPC.position);
                                NPC.velocity *= 0;
                                NPC.ai[1]++;
                            }
                            NPC.Move(v, 10, 50);
                            break;
                        case 3:
                            NPC.velocity *= 0.96f;
                            NPC.scale += 0.4f;
                            canFade = true;
                            NPC.alpha += 5;
                            if (NPC.alpha >= 255)
                                NPC.active = false;
                            break;
                    }
                    break;
                // Guides to Celestine Dreamsong tower
                case 6:
                    switch (NPC.ai[1])
                    {
                        case 0://746, 1128
                            v = (new Vector2(782, 1135) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 200 * 200)
                                NPC.Move(v, 6, 50);
                            else
                                NPC.velocity *= .98f;
                            break;
                        case 1:
                            Fade("Roma qui lyht niqui...", "Travel with light within...");
                            break;
                    }
                    break;
                // Guides to path to Shadow Forest 
                case 7:
                    switch (NPC.ai[1])
                    {
                        case 0://816, 1059
                            v = (new Vector2(834, 1042) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 200 * 200)
                                NPC.Move(v, 6, 50);
                            else
                                NPC.velocity *= .98f;
                            break;
                        case 1:
                            Fade("Ka forunst...", "The forest...");
                            break;
                    }
                    break;
                // Guides to path to the Aqueducts
                case 8:
                    switch (NPC.ai[1])
                    {
                        case 0://816, 1059
                            v = (new Vector2(831, 1072) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 200 * 200)
                                NPC.Move(v, 6, 50);
                            else
                                NPC.velocity *= .98f;
                            break;
                        case 1:
                            Fade("Ka aquis...", "The water...");
                            break;
                    }
                    break;
                // Guides to path to the Temple
                case 9:
                    switch (NPC.ai[1])
                    {
                        case 0://1091, 1377
                            v = (new Vector2(1158, 1348) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 200 * 200)
                                NPC.Move(v, 6, 50);
                            else
                                NPC.velocity *= .98f;
                            break;
                        case 1:
                            Fade("", "");
                            break;
                    }
                    break;
                // Appears after Warden's defeat, guides to the door leading to the Mural room
                case 10:
                    switch (NPC.ai[1])
                    {
                        case 0://1478, 1074
                            v = (new Vector2(1326, 1074) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                                NPC.ai[1]++;

                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 200 * 200)
                                NPC.Move(v, 6, 50);
                            else
                                NPC.velocity *= .98f;
                            break;
                        case 1:
                            Fade("", "");
                            break;
                    }
                    break;
                // Appears while in the Hallway past the Ancient Mural, so that they can turn into the white gateway
                case 11:
                    if (SoullessArea.soullessBools[7])
                        NPC.ai[1] = 1;
                    switch (NPC.ai[1])
                    {
                        case 0:
                            NPC.ai[2] += 2;
                            v = Main.LocalPlayer.Center + (Vector2.One.RotatedBy(MathHelper.ToRadians(NPC.ai[2])) * Main.rand.Next(40, 141));
                            if (Main.LocalPlayer.Center.X > (1262 + offset.X) * 16)
                                NPC.ai[1]++;

                            if (Main.LocalPlayer.Center.X < (994 + offset.X) * 16)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Transformation with { Pitch = -.62f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew });
                                NPC.ai[1] = 2;
                                NPC.ai[2] = Main.rand.Next(0, 361);
                                NPC.ai[3] = 0;
                                NPC.netUpdate = true;
                            }

                            NPC.Move(v, 14, 50);
                            break;
                        case 1:
                            Fade("", "");
                            break;
                        case 2:
                            timer += 2;
                            int radius = 80;
                            radius -= timer / 10;
                            radius = (int)MathHelper.Max(radius, 1);
                            v = ((new Vector2(969, 1072) + offset.ToVector2()) * 16) + (Vector2.One.RotatedBy(MathHelper.ToRadians((timer * 3f) + NPC.ai[2])) * radius);

                            NPC.Move(v, timer / 20, 10);

                            if (timer >= 720)
                            {
                                if (!SoullessArea.soullessBools[7] && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeDraw.SpawnExplosion(NPC.Center, Color.White, shakeAmount: 0, tex: "Redemption/Textures/BigFlare", noDust: true);
                                    Point pos = new((offset.X + 969) * 16, (offset.Y + 1077) * 16);
                                    NPC.NewNPC(new EntitySource_SpawnNPC(), pos.X, pos.Y, NPCType<SoullessPortal2>(), 0, 2);

                                    SoullessArea.soullessBools[7] = true;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = -.1f }, NPC.position);
                                NPC.velocity *= 0;
                                NPC.ai[1] = 3;
                            }
                            break;
                        case 3:
                            NPC.velocity *= 0.96f;
                            NPC.scale += 0.4f;
                            canFade = true;
                            NPC.alpha += 5;
                            if (NPC.alpha >= 255)
                            {
                                NPC.active = false;
                            }
                            break;
                    }
                    break;
                // Guides from final stage Spectral Tree to the Wanderer chase, or to the end of Shadow Forest afterwards
                case 12:
                    switch (NPC.ai[1])
                    {
                        case 0:
                            v = (new Vector2(899, 940) + offset.ToVector2()) * 16;
                            if (SoullessArea.soullessInts[3] is 5)
                            {
                                if (NPC.DistanceSQ(v) <= 200 * 200)
                                {
                                    NPC.ai[1] = 2;
                                    NPC.netUpdate = true;
                                }
                            }
                            else
                            {
                                if (SoullessArea.soullessInts[2] is 4)
                                {
                                    NPC.ai[1]++;
                                    NPC.netUpdate = true;
                                }
                            }

                            if (Main.LocalPlayer.position.X < NPC.position.X + 300)
                                NPC.Move(v, 14, 50);
                            else
                                NPC.velocity *= .96f;
                            break;
                        case 1:
                            int wanderer = NPC.FindFirstNPC(NPCType<ShadowBlob_Player>());
                            if (wanderer == -1)
                            {
                                NPC.active = false;
                                return;
                            }
                            Vector2 wandererPos = Main.npc[wanderer].Center;
                            if (NPC.ai[2]++ == 80)
                                SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = -.1f }, NPC.position);

                            if (NPC.ai[2] == 300)
                            {
                                NPC.behindTiles = true;
                                SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = .3f }, NPC.position);
                                NPC.Shoot(wandererPos, ProjectileType<ShadowBlob_Handyman_Hand2>(), 0, Vector2.Zero, 0, NPC.whoAmI, ai2: wanderer);
                            }
                            if (NPC.ai[2] < 300)
                            {
                                float aiOffset = NPC.ai[2];
                                v = wandererPos - (Vector2.One.RotatedBy(MathHelper.ToRadians((NPC.ai[2] * 3) + 50)) * 190);
                                NPC.Move(v, 20, 30);
                                if (NPC.ai[2] == 320)
                                    SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = -.4f }, NPC.position);
                                if (NPC.ai[2] >= 320)
                                {
                                    Vector2 vector2;
                                    vector2.X = (float)(Math.Sin(angle2) * 200);
                                    vector2.Y = (float)(Math.Cos(angle2) * 200);
                                    Dust dust4 = Main.dust[Dust.NewDust(NPC.Center + vector2, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 2f)];
                                    dust4.noGravity = true;
                                    dust4.velocity = -NPC.DirectionTo(dust3.position) * 10f;
                                }
                            }
                            else
                            {
                                if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += .2f;

                                NPC.velocity *= .5f;
                            }
                            break;
                        case 2:
                            v = (new Vector2(858, 954) + offset.ToVector2()) * 16;
                            if (NPC.DistanceSQ(v) <= 20 * 20)
                            {
                                NPC.ai[1]++;
                                NPC.netUpdate = true;
                            }

                            NPC.Move(v, 6, 50);
                            break;
                        case 3:
                            Fade("Jugh ka forunst...", "Escape the forest...");
                            break;
                    }
                    break;
                // Moves around the Spectral Tree
                case 13:
                    v = new Vector2(NPC.ai[1], NPC.ai[2]);
                    if (moveTo == Vector2.Zero || NPC.DistanceSQ(moveTo) <= 40 * 40)
                        moveTo = v + new Vector2(Main.rand.Next(-400, 401), Main.rand.Next(-400, 401));

                    NPC.Move(moveTo, 6, 50);
                    break;
            }
            NPC.LookByVelocity();
            NPC.rotation = NPC.velocity.X * 0.05f;
            alpha += Main.rand.NextFloat(-0.05f, 0.05f);
            alpha = MathHelper.Clamp(alpha, 0, 0.3f);
            if (NPC.alpha > 100 && !canFade)
                NPC.alpha -= 2;
            else if (!canFade)
            {
                NPC.alpha += Main.rand.Next(-10, 11);
                NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 50, 100);
            }
        }
        private void Fade(string normal, string translated)
        {
            canFade = true;
            NPC.velocity *= 0.96f;
            NPC.alpha += 2;
            if (NPC.alpha >= 255)
            {
                bool trueSight = Main.LocalPlayer.RedemptionAbility().Truesight;
                if (normal != string.Empty)
                    CombatText.NewText(NPC.getRect(), Color.GhostWhite, trueSight ? translated : normal, true, false);
                NPC.active = false;
            }
        }
        public override bool CheckActive() => NPC.ai[0] is 13;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> LightGlow = CommonTextures.WhiteGlow;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.2f, 0.8f, 1.2f);
            float scale2 = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.4f, 0.8f, 0.4f);
            Vector2 drawOrigin = new(LightGlow.Width() / 2, LightGlow.Height() / 2);

            if (NPC.IsABestiaryIconDummy)
            {
                spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, Color.White * alpha, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                return true;
            }

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, Color.White * alpha, NPC.rotation, NPC.frame.Size() / 2, 1, effects, 0);
            spriteBatch.Draw(LightGlow.Value, NPC.Center - screenPos, null, NPC.GetAlpha(Color.White), NPC.rotation, drawOrigin, NPC.scale * 0.2f, effects, 0);
            spriteBatch.Draw(LightGlow.Value, NPC.Center - screenPos, null, NPC.GetAlpha(Color.White) * 0.6f, NPC.rotation, drawOrigin, NPC.scale * scale, effects, 0);
            spriteBatch.Draw(LightGlow.Value, NPC.Center - screenPos, null, NPC.GetAlpha(Color.White) * 0.8f, NPC.rotation, drawOrigin, NPC.scale * scale2, effects, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], true, 1);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.LostLight"))
            });
        }
    }
}