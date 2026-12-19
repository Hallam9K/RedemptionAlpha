using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Placeable.Trophies;
using Redemption.Particles;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class Handyman : ModNPC
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("");
            Main.npcFrameCount[NPC.type] = 8;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            ContentSamples.NpcBestiaryRarityStars[Type] = 5;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 25),
                PortraitPositionYOverride = 0
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 54;
            NPC.height = 66;
            NPC.lifeMax = 1;
            NPC.damage = 0;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = false;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.ShowNameOnHover = false;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CritterUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Handyman"))
            });
        }

        public static bool RAAGH;
        public override void AI()
        {
            if (!SubworldSystem.IsActive<SoullessSub>() || SoullessArea.soullessInts[2] > 1)
                NPC.active = false;

            if (NPC.ai[3] > -1)
                NPC.target = (int)NPC.ai[3];
            Player player = Main.LocalPlayer;
            if (!Main.player[NPC.target].active || !Main.player[NPC.target].dead)
                player = Main.player[NPC.target];

            switch (NPC.ai[0])
            {
                case 0:
                    Lighting.AddLight(NPC.Center, .4f, .4f, .4f);
                    if (SoullessArea.soullessInts[1] > 1)
                        NPC.active = false;
                    break;
                case 1:
                    switch (NPC.ai[1])
                    {
                        case 0:
                            NPC.spriteDirection = 1;
                            Rectangle activeZone = new((473 + SoullessArea.Offset.X) * 16, (1097 + SoullessArea.Offset.Y) * 16, 17 * 16, 9 * 16);
                            if (player.Hitbox.Intersects(activeZone))
                            {
                                if (SoullessArea.soullessBools[4])
                                {
                                    RedeHelper.SpawnNPC(new EntitySource_WorldGen(), (396 + SoullessArea.Offset.X) * 16, (1136 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 1);
                                    RedeHelper.SpawnNPC(new EntitySource_WorldGen(), (309 + SoullessArea.Offset.X) * 16, (1084 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 2);
                                }

                                NPC.ai[1] = 1;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[2] = 1;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                            }
                            break;
                        case 1:
                            if (SoullessArea.soullessInts[1] > 4)
                                NPC.active = false;

                            if (NPC.ai[2]++ == 0)
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    Vector2 eyesPos = RedeHelper.RandomPosition(new Vector2(510 + SoullessArea.Offset.X, 1118 + SoullessArea.Offset.Y), new Vector2(554 + SoullessArea.Offset.X, 1125 + SoullessArea.Offset.Y)) * 16;
                                    NPC.NewNPC(new EntitySource_SpawnNPC(), (int)eyesPos.X, (int)eyesPos.Y, NPCType<StalkingEyes>());
                                }
                                NPC.Shoot(NPC.Center + new Vector2(18, 0), ProjectileType<Handyman_Hand>(), 0, Vector2.Zero, NPC.whoAmI);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (284 + SoullessArea.Offset.X) * 16, (1084 + SoullessArea.Offset.Y) * 16, NPCType<Handyman_Fake>());
                            }
                            if (!RedeHelper.AnyProjectiles(ProjectileType<Handyman_Hand>()))
                            {
                                NPC.ai[2] = 0;
                                NPC.ai[1] = 0;
                            }
                            break;
                    }
                    break;
                case 2:
                    switch (NPC.ai[1])
                    {
                        case 0:
                            if (NPC.ai[2]++ == 0)
                            {
                                NPC.Shoot(new Vector2(459 + SoullessArea.Offset.X, 1175 + SoullessArea.Offset.Y) * 16, ProjectileType<Handyman_Hand>(), 0, Vector2.Zero, NPC.whoAmI, 1);
                                NPC.Shoot(new Vector2(518 + SoullessArea.Offset.X, 1190 + SoullessArea.Offset.Y) * 16, ProjectileType<Handyman_Hand>(), 0, Vector2.Zero, NPC.whoAmI, 4);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (434 + SoullessArea.Offset.X) * 16, (1169 + SoullessArea.Offset.Y) * 16, NPCType<Handyman_Fake>(), 1);
                            }

                            NPC.spriteDirection = 1;
                            if (SoullessArea.soullessInts[1] <= 5 && !RedeHelper.AnyProjectiles(ProjectileType<Handyman_Hand>()))
                                NPC.ai[2] = 0;

                            Rectangle activeZone = new((376 + SoullessArea.Offset.X) * 16, (1201 + SoullessArea.Offset.Y) * 16, 40 * 16, 12 * 16);
                            if (player.Hitbox.Intersects(activeZone))
                            {
                                NPC.ai[2] = 0;
                                NPC.ai[1] = 1;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[2] = 1;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                            }
                            break;
                        case 1:
                            if (SoullessArea.soullessInts[1] > 6)
                                NPC.active = false;

                            if (NPC.ai[2]++ == 0)
                            {
                                for (int i = 0; i < 15; i++)
                                {
                                    Vector2 eyesPos = RedeHelper.RandomPosition(new Vector2(411 + SoullessArea.Offset.X, 1202 + SoullessArea.Offset.Y), new Vector2(448 + SoullessArea.Offset.X, 1210 + SoullessArea.Offset.Y)) * 16;
                                    RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)eyesPos.X, (int)eyesPos.Y, NPCType<StalkingEyes>(), 1);
                                }
                                NPC.Shoot(NPC.Center + new Vector2(18, 0), ProjectileType<Handyman_Hand>(), 0, Vector2.Zero, NPC.whoAmI, 10);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (439 + SoullessArea.Offset.X) * 16, (1234 + SoullessArea.Offset.Y) * 16, NPCType<Handyman_Fake>(), 2);
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (520 + SoullessArea.Offset.X) * 16, (1238 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 4);
                            }
                            if (!RedeHelper.AnyProjectiles(ProjectileType<Handyman_Hand>()))
                            {
                                NPC.ai[2] = 0;
                                NPC.ai[1] = 0;
                            }
                            break;
                    }
                    break;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y > 3)
                    NPC.frame.Y = 0;
            }
        }
        Asset<Texture2D> chase;
        Asset<Texture2D> caught;

        Asset<Texture2D> beast;
        Asset<Texture2D> beast_arms;
        Asset<Texture2D> beast_hand;
        protected float twitchRot;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.ai[0] != 3 && NPC.ai[3] > 0)
                return false;

            Rectangle rect;
            Vector2 origin;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.NegativeDye);
            caught ??= Request<Texture2D>(Texture + "_Caught");

            if (NPC.ModNPC is Handyman_Fake && NPC.ai[0] is 3)
            {
                beast ??= Request<Texture2D>(Texture + "_Beast");
                beast_arms ??= Request<Texture2D>(Texture + "_Beast_Arms");
                beast_hand ??= Request<Texture2D>(Texture + "_Beast_Hand");

                rect = beast.Frame(1, 12, 0, NPC.frame.Y);
                origin = new Vector2(rect.Width / 2, rect.Height / 2);
                Vector2 pos = NPC.Center - new Vector2(0, 18);

                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                spriteBatch.Draw(beast.Value, pos + RedeHelper.Spread(2) - screenPos, rect, NPC.GetAlpha(drawColor) * .5f, NPC.rotation, origin, NPC.scale * 2, effects, 0);

                spriteBatch.End();
                spriteBatch.BeginDefault();

                spriteBatch.Draw(beast.Value, pos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale * 2, effects, 0);

                spriteBatch.Draw(beast_arms.Value, pos - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, new Vector2(beast_arms.Width() / 2 - (26 * NPC.spriteDirection), beast_arms.Height() / 2 + 20), NPC.scale, effects, 0);

                for (int i = 0; i < 3; i++)
                {
                    Rectangle handRect = beast_hand.Frame(3, 1, i);
                    Vector2 handOrigin;
                    Vector2 handPos;
                    switch (i)
                    {
                        default:
                            handOrigin = new(handRect.Width / 2 - (10 * NPC.spriteDirection), handRect.Height / 2 + 17);
                            handPos = new(35 * NPC.spriteDirection, -64);
                            break;
                        case 1:
                            handOrigin = new(handRect.Width / 2 - (17 * NPC.spriteDirection), handRect.Height / 2 - 9);
                            handPos = new(54 * NPC.spriteDirection, -12);
                            break;
                        case 2:
                            handOrigin = new(handRect.Width / 2 + (14 * NPC.spriteDirection), handRect.Height / 2 - 3);
                            handPos = new(11 * NPC.spriteDirection, 22);
                            break;
                    }
                    spriteBatch.Draw(beast_hand.Value, pos + handPos - screenPos, handRect, NPC.GetAlpha(drawColor), NPC.rotation + twitchRot, handOrigin, NPC.scale, effects, 0);
                }
                return false;
            }
            Asset<Texture2D> tex = TextureAssets.Npc[NPC.type];
            chase ??= Request<Texture2D>(Texture + "_Chase");
            rect = tex.Frame(1, 8, 0, NPC.frame.Y);
            origin = NPC.frame.Size() / 2;
            if (SoullessArea.soullessInts[2] is 1)
            {
                rect = chase.Frame(1, 4, 0, NPC.frame.Y);
                origin = new Vector2(rect.Width / 2 - (9 * NPC.spriteDirection), rect.Height / 2);
                tex = chase;
            }

            if (NPC.IsABestiaryIconDummy)
            {
                spriteBatch.Draw(tex.Value, NPC.Center + RedeHelper.Spread(2) - screenPos, rect, NPC.GetAlpha(Color.White.WithAlpha(0)) * .5f, NPC.rotation, origin, NPC.scale, effects, 0);
                spriteBatch.Draw(tex.Value, NPC.Center - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            if (RAAGH)
                spriteBatch.Draw(caught.Value, NPC.Center - new Vector2(0, 12) + RedeHelper.Spread(2) - screenPos, null, NPC.GetAlpha(drawColor) * .5f, NPC.rotation, caught.Size() / 2, NPC.scale, effects, 0);
            else
                spriteBatch.Draw(tex.Value, NPC.Center + RedeHelper.Spread(2) - screenPos, rect, NPC.GetAlpha(drawColor) * .5f, NPC.rotation, origin, NPC.scale, effects, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();

            if (RAAGH)
                spriteBatch.Draw(caught.Value, NPC.Center - new Vector2(0, 12) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, caught.Size() / 2, NPC.scale, effects, 0);
            else
                spriteBatch.Draw(tex.Value, NPC.Center - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
        public override bool CheckActive() => false;
    }
    public class Handyman_Fake : Handyman
    {
        public override string Texture => "Redemption/NPCs/Soulless/Handyman";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("");
            Main.npcFrameCount[NPC.type] = 8;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.alpha = 255;
        }
        public override bool PreAI()
        {
            if (NPC.ai[0] != 3 && NPC.ai[3] > -1)
                NPC.target = (int)NPC.ai[3];
            Player player = Main.LocalPlayer;
            if (NPC.target > -1 && !Main.player[NPC.target].active || !Main.player[NPC.target].dead)
                player = Main.player[NPC.target];

            if ((NPC.ai[0] != 1 && NPC.ai[0] != 3 && SoullessArea.soullessInts[2] != 1) || !SubworldSystem.IsActive<SoullessSub>())
                NPC.active = false;
            switch (NPC.ai[0])
            {
                case 0:
                    NPC.alpha = 0;
                    switch (NPC.ai[1])
                    {
                        case 0:
                            NPC.spriteDirection = 1;
                            Rectangle activeZone = new((300 + SoullessArea.Offset.X) * 16, (1071 + SoullessArea.Offset.Y) * 16, 36 * 16, 21 * 16);
                            if (player.Hitbox.Intersects(activeZone))
                                NPC.ai[1] = 1;
                            break;
                        case 1:
                            if (NPC.ai[2]++ == 0)
                            {
                                NPC.Shoot(NPC.Center + new Vector2(18, 0), ProjectileType<Handyman_Hand>(), 0, Vector2.Zero, NPC.whoAmI);
                            }
                            if (!RedeHelper.AnyProjectiles(ProjectileType<Handyman_Hand>()))
                            {
                                NPC.ai[2] = 0;
                                NPC.ai[1] = 0;
                            }
                            break;
                    }
                    break;
                case 1:
                    NPC.alpha = 0;
                    if (SoullessArea.soullessInts[2] != 0)
                        NPC.active = false;
                    switch (NPC.ai[1])
                    {
                        case 0:
                            NPC.spriteDirection = -1;
                            Rectangle activeZone = new((379 + SoullessArea.Offset.X) * 16, (1167 + SoullessArea.Offset.Y) * 16, 24 * 16, 12 * 16);
                            if (player.Hitbox.Intersects(activeZone))
                                NPC.ai[1] = 1;
                            break;
                        case 1:
                            if (NPC.ai[2]++ == 0)
                            {
                                NPC.Shoot(NPC.Center + new Vector2(18, 0), ProjectileType<Handyman_Hand>(), 0, Vector2.Zero, NPC.whoAmI, 10);
                            }
                            if (!RedeHelper.AnyProjectiles(ProjectileType<Handyman_Hand>()))
                            {
                                NPC.ai[2] = 0;
                                NPC.ai[1] = 0;
                            }
                            break;
                    }
                    break;
                case 2:
                    NPC.alpha = 0;
                    switch (NPC.ai[1])
                    {
                        case 0:
                            NPC.spriteDirection = 1;
                            Rectangle activeZone = new((436 + SoullessArea.Offset.X) * 16, (1232 + SoullessArea.Offset.Y) * 16, 67 * 16, 19 * 16);
                            if (player.Hitbox.Intersects(activeZone))
                                NPC.ai[1] = 1;
                            break;
                        case 1:
                            if (NPC.ai[2]++ == 0)
                            {
                                NPC.Shoot(NPC.Center + new Vector2(18, 0), ProjectileType<Handyman_Hand>(), 0, Vector2.Zero, NPC.whoAmI, 10);
                            }
                            if (!RedeHelper.AnyProjectiles(ProjectileType<Handyman_Hand>()))
                            {
                                NPC.ai[2] = 0;
                                NPC.ai[1] = 0;
                            }
                            break;
                    }
                    break;
                case 3:
                    switch (NPC.ai[1])
                    {
                        case 0:
                            RAAGH = true;
                            NPC.spriteDirection = 1;
                            NPC.alpha = 255;
                            NPC.ai[1] = 1;
                            NPC.velocity.X = 18;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = -.3f });
                            break;
                        case 1:
                            NPC.velocity.X *= .96f;
                            if (NPC.alpha > 0)
                                NPC.alpha -= 20;
                            if (++NPC.ai[2] >= 128)
                            {
                                NPC.alpha = 0;
                                NPC.ai[1] = 2;
                                NPC.ai[2] = 0;
                            }
                            break;
                        case 2:
                            NPC.velocity.X *= 0f;
                            if (NPC.ai[2]++ == 200 && !Main.dedServ)
                                SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise3"), NPC.position);
                            NPC light = Main.npc[(int)NPC.ai[3]];
                            if (light.ai[1] is 4)
                            {
                                for (int i = 0; i < 40; i++)
                                {
                                    Vector2 particlePos = RedeHelper.RandomPosition(new Vector2(545 + SoullessArea.Offset.X, 1244 + SoullessArea.Offset.Y), new Vector2(560 + SoullessArea.Offset.X, 1245 + SoullessArea.Offset.Y)) * 16;

                                    RedeParticleManager.CreateSpiritParticle(particlePos, new Vector2(Main.rand.NextFloat(-1, 1), -Main.rand.NextFloat(1, 6)), 0.5f, RedeParticleManager.soulColors, Main.rand.Next(90, 121));
                                }
                                if (Main.netMode != NetmodeID.Server)
                                {
                                    for (int x = 544 + SoullessArea.Offset.X; x < 559 + SoullessArea.Offset.X; x += 3)
                                    {
                                        Gore.NewGore(NPC.GetSource_OnHit(NPC), new Vector2(x, 1244) * 16, NPC.velocity, Find<ModGore>("Redemption/ShadestoneSlabGore").Type, 1);
                                    }
                                    for (int x = 546 + SoullessArea.Offset.X; x < 558 + SoullessArea.Offset.X; x += 3)
                                    {
                                        Gore.NewGore(NPC.GetSource_OnHit(NPC), new Vector2(x, 1244) * 16, NPC.velocity, Find<ModGore>("Redemption/ShadestoneSlabGore").Type, 1);
                                    }
                                }
                                for (int x = 545 + SoullessArea.Offset.X; x < 560 + SoullessArea.Offset.X; x++)
                                {
                                    for (int y = 1242 + SoullessArea.Offset.Y; y < 1247 + SoullessArea.Offset.Y; y++)
                                        WorldGen.KillTile(x, y, false, false, true);
                                }
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 30;
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Custom/ElevatorImpact"), NPC.position);
                                NPC.velocity = new(-2, -2);
                                NPC.ai[2] = 0;
                                NPC.ai[1] = 3;
                            }
                            break;
                        case 3:
                            int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Wraith, 0f, 0f, 100, default, 2f);
                            Main.dust[dustIndex].noGravity = true;
                            Main.dust[dustIndex].velocity.X = 0f;
                            Main.dust[dustIndex].velocity.Y = -2f;

                            NPC.velocity.X *= .97f;
                            NPC.rotation -= .01f;
                            if (NPC.ai[2]++ == 20 && !Main.dedServ)
                                SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = .2f }, NPC.position);
                            if (NPC.ai[2] >= 120)
                            {
                                Main.BestiaryTracker.Sights.SetWasSeenDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPCType<Handyman>()]);

                                NPC.active = false;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    SoullessArea.soullessInts[1] = 8;
                                    SoullessArea.figurineReadyToCollect[0] = true;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                            }
                            break;
                    }
                    break;
            }
            return false;
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[0] is 3)
            {
                if (Main.rand.NextBool(2))
                    twitchRot = 0;
                if (Main.rand.NextBool(10))
                {
                    twitchRot = Main.rand.NextFloat(-.3f, .3f);
                }
                if (NPC.velocity.X == 0)
                {
                    if (++NPC.frameCounter >= 7)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y > 3)
                            NPC.frame.Y = 0;
                    }
                }
                else
                {
                    if (NPC.frame.Y < 4)
                        NPC.frame.Y = 4;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 2 or <= -2)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y++;
                        if (NPC.frame.Y is 9 or 4 && !Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.StalkerHandSnap with { Pitch = -1f }, NPC.Bottom);

                        if (NPC.frame.Y > 11)
                            NPC.frame.Y = 4;
                    }
                }
                return;
            }
            base.FindFrame(frameHeight);
        }
    }
}