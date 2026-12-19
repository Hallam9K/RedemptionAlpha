using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Warden;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.NPCs.Soulless.Leviathan
{
    public class AbyssLevi : ModRedeNPC
    {
        public enum ActionState
        {
            Intro,
            RoamZone1,
            RoamZone2,
            Attack,
            Reset
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.localAI[0];
        public ref float TimerRand => ref NPC.localAI[1];

        private bool segmentsSpawned;

        private static Asset<Texture2D> NPCTexture;
        private static Asset<Texture2D> JawTexture;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;

            ContentSamples.NpcBestiaryRarityStars[Type] = 5;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                CustomTexturePath = "Redemption/Textures/Bestiary/AbyssalLeviathan_Bestiary",
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            //bools
            writer.Write(segmentsSpawned);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            //bools
            segmentsSpawned = reader.ReadBoolean();
        }

        public override void SetDefaults()
        {
            NPC.lifeMax = 4000000;
            NPC.damage = 8000;
            NPC.defense = 500;
            NPC.width = 214;
            NPC.height = 214;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.behindTiles = true;
            NPC.trapImmune = true;
            NPC.ShowNameOnHover = false;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.behindTiles = true;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CritterUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AbyssalLeviathan"))
            });
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        float JawRotation;
        private static Asset<Texture2D> FinTexture;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPCTexture ??= Request<Texture2D>(Texture);
            JawTexture ??= Request<Texture2D>(Texture + "_Jaw");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(JawTexture.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, 15, -124) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation + JawRotation, (JawTexture.Size() / 2) + new Vector2(-33 * NPC.spriteDirection, 74), NPC.scale, effects, 0);

            for (var i = 0; i < 100; i++)
            {
                var rand = new UnifiedRandom(428256862 + i);
                var progress = EaseFunction.EaseCircularOut.Ease((Main.GlobalTimeWrappedHourly * 0.1f + i * 0.3f + rand.NextFloat()) % 1f);
                var alpha = MathHelper.Lerp(0, 1 - progress, MathHelper.Clamp((1 - progress) * 5, 0, 1)) * 0.75f * MathHelper.Lerp(1, 0, progress * MathHelper.Clamp(JawRotation * -10, 0, 1));
                var scale = rand.NextFloat(0.5f, 1f);
                var position = NPC.Center + new Vector2(rand.NextFloat(-10, 10), (rand.NextFloat(-220, -50) * NPC.spriteDirection)).RotatedBy(NPC.rotation) + new Vector2((-20 + rand.NextFloat(70, 170)) * progress / scale, 0).RotatedBy(NPC.rotation + rand.NextFloat(-1.4f, -1f));

                spriteBatch.Draw(CommonTextures.WhiteOrb.Value, position - screenPos, null, new Color(24, 28, 38) * NPC.Opacity * alpha, 0, CommonTextures.WhiteOrb.Value.Size() / 2, scale, SpriteEffects.None, 0);
            }

            spriteBatch.Draw(NPCTexture.Value, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, (NPC.frame.Size() / 2) + new Vector2(0, 135), NPC.scale, effects, 0);

            FinTexture ??= Request<Texture2D>(Texture + "_Body_Fin");

            Main.EntitySpriteDraw(FinTexture.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, -19, 134) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, FinTexture.Size() / 2 + new Vector2(0, 109), NPC.scale, effects, 0);
            return false;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            NPC.LookByVelocity();

            NPC.rotation = (float)Math.Atan2(NPC.velocity.Y, NPC.velocity.X) + 1.57f;

            //Make the worm itself
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (!segmentsSpawned)
                {
                    NPC.realLife = NPC.whoAmI;
                    int latestNPC = NPC.whoAmI;

                    for (int Segment = 0; Segment < 7; Segment++)
                    {
                        int Type = NPCType<AbyssLevi_Body>();

                        latestNPC = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + (NPC.width / 2), (int)NPC.Center.Y + (NPC.height / 2), Type, NPC.whoAmI, 0, latestNPC);
                        Main.npc[latestNPC].lifeMax = NPC.lifeMax;
                        Main.npc[latestNPC].realLife = NPC.whoAmI;
                        Main.npc[latestNPC].ai[3] = NPC.whoAmI;
                        var frameY = Segment switch
                        {
                            1 => 246,
                            2 => 246 * 2,
                            3 => (246 * 3) + 32,
                            4 => (246 * 4) + 32,
                            5 => (246 * 5) + 32,
                            6 => (246 * 6) + 32,
                            _ => 0,
                        };
                        Main.npc[latestNPC].frame.Y = frameY;
                        NetMessage.SendData(MessageID.SyncNPC, number: latestNPC);
                    }

                    latestNPC = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + (NPC.width / 2), (int)NPC.Center.Y + (NPC.height / 2), NPCType<AbyssLevi_Tail>(), NPC.whoAmI, 0, latestNPC);
                    Main.npc[latestNPC].lifeMax = NPC.lifeMax;
                    Main.npc[latestNPC].realLife = NPC.whoAmI;
                    Main.npc[latestNPC].ai[3] = NPC.whoAmI;
                    NetMessage.SendData(MessageID.SyncNPC, number: latestNPC);

                    segmentsSpawned = true;
                    NPC.netUpdate = true;
                }
            }

            float offsetX = SoullessArea.Offset.X;
            float offsetY = SoullessArea.Offset.Y;
            switch (AIState)
            {
                case ActionState.Intro:
                    NPC.velocity.X = 0;
                    NPC.velocity.Y = 0;
                    //NPC.velocity = NPC.velocity.RotatedBy(.01f);
                    if (!Main.LocalPlayer.dead && Main.LocalPlayer.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = -1f }, NPC.position);
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = -1f }, NPC.position);
                        }

                        AIState = ActionState.RoamZone1;
                        AITimer = 0;
                    }
                    break;
                case ActionState.RoamZone1:
                    foreach (Player candlePlayer in Main.ActivePlayers)
                    {
                        if (candlePlayer.dead || !candlePlayer.RedemptionSubworld().candleDie || !candlePlayer.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                            continue;

                        NPC.target = candlePlayer.whoAmI;
                    }

                    if (Main.player[NPC.target].RedemptionSubworld().candleDie)
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = -1f }, NPC.position);
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = -1f }, NPC.position);
                        }
                        AIState = ActionState.Attack;
                        AITimer = 0;
                        TimerRand = 0;
                        break;
                    }

                    // Move to plaforming lake
                    Rectangle platformingAqua = SoullessArea.candleZoneAqua;
                    platformingAqua.Height -= 186 * 16;
                    platformingAqua.Width -= 20 * 16;
                    if (Main.LocalPlayer.Hitbox.Intersects(platformingAqua))
                    {
                        NPC.alpha += 4;
                        if (NPC.alpha >= 255)
                        {
                            Main.BestiaryTracker.Sights.SetWasSeenDirectly(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);

                            TimerRand = Main.rand.NextFloat(1f, 4f);
                            NPC.position = new Vector2((offsetX + 656) * 16, (offsetY + 1475) * 16);
                            AIState = ActionState.RoamZone2;
                            NPC.netUpdate = true;
                        }
                        break;
                    }
                    switch (TimerRand)
                    {
                        // Swim to side of water draining area
                        default:
                            var targetPos = AITimer switch
                            {
                                1 => new Vector2(710 + offsetX, 1664 + offsetY).ToWorldCoordinates(),
                                2 => new Vector2(745 + offsetX, 1618 + offsetY).ToWorldCoordinates(),
                                3 => new Vector2(790 + offsetX, 1600 + offsetY).ToWorldCoordinates(),
                                _ => new Vector2(670 + offsetX, 1680 + offsetY).ToWorldCoordinates(),
                            };
                            NPC.Move(targetPos, AITimer > 3 ? 10 : 2, 150);
                            if (NPC.DistanceSQ(targetPos) <= 100 * 100)
                            {
                                AITimer++;
                                if (AITimer > 2 && NPC.alpha < 100)
                                    AITimer = 3;
                            }
                            if (AITimer > 2)
                            {
                                NPC.alpha += 1;
                            }
                            else
                                NPC.alpha -= 1;

                            if (Main.LocalPlayer.dead || !Main.LocalPlayer.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                            {
                                NPC.alpha += 4;
                                break;
                            }

                            if (NPC.alpha >= 255)
                            {
                                AITimer++;
                                if (AITimer >= 400)
                                {
                                    AITimer = 0;
                                    if (player.Center.Y > (1620 + offsetY) * 16)
                                        TimerRand = Main.rand.Next(3, 5);
                                    else
                                        TimerRand = Main.rand.Next(1, 3);
                                }
                            }
                            break;
                        // Swim to near top of water
                        case 1 or 2:
                            NPC.LookByVelocity(TimerRand == 2);

                            targetPos = AITimer switch
                            {
                                1 => new Vector2(688 + offsetX, 1630 + offsetY).ToWorldCoordinates(),
                                2 => new Vector2(700 + offsetX, 1620 + offsetY).ToWorldCoordinates(),
                                3 => new Vector2(740 + offsetX, 1610 + offsetY).ToWorldCoordinates(),
                                4 => new Vector2(790 + offsetX, 1605 + offsetY).ToWorldCoordinates(),
                                _ => new Vector2(670 + offsetX, 1680 + offsetY).ToWorldCoordinates(),
                            };
                            NPC.Move(targetPos, AITimer > 4 ? 10 : 2, 100);
                            if (NPC.DistanceSQ(targetPos) <= 50 * 50)
                            {
                                AITimer++;
                                if (AITimer > 3 && NPC.alpha < 100)
                                    AITimer = 4;
                            }
                            if (AITimer > 3)
                            {
                                NPC.alpha += 1;
                            }
                            else
                                NPC.alpha -= 1;

                            if (Main.LocalPlayer.dead || !Main.LocalPlayer.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                            {
                                NPC.alpha += 4;
                                break;
                            }

                            if (NPC.alpha >= 255)
                            {
                                AITimer++;
                                if (AITimer >= 400)
                                {
                                    AITimer = 0;
                                    if (player.Center.Y > (1620 + offsetY) * 16)
                                        TimerRand = Main.rand.Next(3, 5);
                                    else
                                        TimerRand = 0;
                                }
                            }
                            break;
                        // Swim to below the water draining area
                        case 3 or 4:
                            NPC.LookByVelocity(TimerRand == 4);

                            targetPos = AITimer switch
                            {
                                1 => new Vector2(740 + offsetX, 1693 + offsetY).ToWorldCoordinates(),
                                2 => new Vector2(854 + offsetX, 1693 + offsetY).ToWorldCoordinates(),
                                3 => new Vector2(883 + offsetX, 1700 + offsetY).ToWorldCoordinates(),
                                _ => new Vector2(670 + offsetX, 1680 + offsetY).ToWorldCoordinates(),
                            };
                            NPC.Move(targetPos, AITimer > 3 ? 10 : 2, 100);
                            if (NPC.DistanceSQ(targetPos) <= 50 * 50)
                            {
                                AITimer++;
                                if (AITimer > 2 && NPC.alpha < 100)
                                    AITimer = 3;
                            }
                            if (AITimer > 2)
                            {
                                NPC.alpha += 1;
                            }
                            else
                                NPC.alpha -= 1;

                            if (Main.LocalPlayer.dead || !Main.LocalPlayer.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                            {
                                NPC.alpha += 4;
                                break;
                            }

                            if (NPC.alpha >= 255)
                            {
                                AITimer++;
                                if (AITimer >= 400)
                                {
                                    AITimer = 0;
                                    TimerRand = 0;
                                }
                            }
                            break;
                    }
                    break;
                case ActionState.RoamZone2:
                    foreach (Player candlePlayer in Main.ActivePlayers)
                    {
                        if (candlePlayer.dead || !candlePlayer.RedemptionSubworld().candleDie || !candlePlayer.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                            continue;

                        NPC.target = candlePlayer.whoAmI;
                    }

                    if (Main.player[NPC.target].RedemptionSubworld().candleDie)
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = -1f }, NPC.position);
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = -1f }, NPC.position);
                        }
                        AIState = ActionState.Attack;
                        AITimer = 0;
                        TimerRand = 0;
                        break;
                    }

                    switch (TimerRand)
                    {
                        default:
                            NPC.LookByVelocity(NPC.localAI[2] == 1);

                            var targetPos = AITimer switch
                            {
                                1 => new Vector2(656 + 36 + offsetX, 1475 - 7 + offsetY).ToWorldCoordinates(),
                                2 => new Vector2(656 + 57 + offsetX, 1475 - 0 + offsetY).ToWorldCoordinates(),
                                3 => new Vector2(656 + 70 + offsetX, 1475 + TimerRand + offsetY).ToWorldCoordinates(),
                                4 => new Vector2(656 + 170 + offsetX, 1475 + TimerRand + offsetY).ToWorldCoordinates(),
                                5 => new Vector2(656 + 200 + offsetX, 1475 + 10 + offsetY).ToWorldCoordinates(),
                                6 => new Vector2(656 + 210 + offsetX, 1475 - 10 + offsetY).ToWorldCoordinates(),
                                7 => new Vector2(656 + 170 + offsetX, 1475 + TimerRand + offsetY).ToWorldCoordinates(),
                                8 => new Vector2(656 + 140 + offsetX, 1475 + TimerRand + offsetY).ToWorldCoordinates(),
                                9 => new Vector2(656 + 70 + offsetX, 1475 + TimerRand + offsetY).ToWorldCoordinates(),
                                _ => new Vector2(656 + offsetX, 1475 + offsetY).ToWorldCoordinates(),
                            };
                            NPC.Move(targetPos, 2, 150);
                            if (NPC.DistanceSQ(targetPos) <= 100 * 100)
                            {
                                AITimer++;
                                if (AITimer == 6)
                                {
                                    TimerRand = Main.rand.NextFloat(1f, 4f);
                                    NPC.localAI[2] = Main.rand.Next(2);
                                }
                                if (AITimer > 9)
                                {
                                    TimerRand = Main.rand.NextFloat(1f, 4f);
                                    NPC.localAI[2] = Main.rand.Next(2);
                                    AITimer = 0;
                                }
                            }
                            if (AITimer is 5 or 6 or 7 or 8)
                            {
                                NPC.alpha += 1;
                            }
                            else
                                NPC.alpha -= 1;

                            if (Main.LocalPlayer.dead || !Main.LocalPlayer.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                            {
                                NPC.alpha += 4;
                                break;
                            }
                            break;
                    }
                    break;
                case ActionState.Attack:
                    if (!Main.player[NPC.target].active || Main.player[NPC.target].dead || !Main.player[NPC.target].RedemptionSubworld().candleDie || !Main.player[NPC.target].Hitbox.Intersects(SoullessArea.candleZoneAqua))
                    {
                        AIState = ActionState.Reset;
                        AITimer = 0;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.alpha -= 5;

                    AITimer++;
                    float rotation = MathHelper.Lerp(0, 1f, AITimer / 60f) * NPC.spriteDirection;
                    rotation = MathHelper.Clamp(rotation, -1f, 1f);
                    JawRotation = rotation;

                    foreach (Player target in Main.ActivePlayers)
                    {
                        if (target.dead || !target.Hitbox.Intersects(NPC.Hitbox))
                            continue;

                        if (target.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = -.5f }, NPC.position);

                            FadeEffect.StartFadeIn(.004, true);
                            target.KillMe(PlayerDeathReason.ByNPC(NPC.whoAmI), NPC.damage, 1);
                            if (!target.dead)
                            {
                                target.RedemptionSubworld().candleDie = false;
                                if (target.ownedProjectileCounts[ProjectileType<WardenCandle>()] > 0)
                                {
                                    for (int p = 0; p < Main.maxProjectiles; p++)
                                    {
                                        if (!Main.projectile[p].active || Main.projectile[p].type != ProjectileType<WardenCandle>() || Main.projectile[p].owner != target.whoAmI)
                                            continue;
                                        Main.projectile[p].Kill();
                                    }
                                }
                            }
                        }
                    }

                    NPC.Move(Main.player[NPC.target].Center, 20, 0);
                    break;
                case ActionState.Reset:
                    NPC.alpha += 4;
                    if (NPC.alpha >= 255)
                    {
                        NPC.position = new Vector2(670 + offsetX, 1680 + offsetY).ToWorldCoordinates();

                        AIState = ActionState.RoamZone1;
                        AITimer = 0;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                    }
                    break;
            }

            if (AIState != ActionState.Attack)
                JawRotation = (0.1f * NPC.spriteDirection) + (float)Math.Sin(Main.GlobalTimeWrappedHourly) / 10f;

            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 0, 255);
        }

        public override bool CheckActive() => false;
    }
}