using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Bastion.Noza
{
    public class VolcanoMinion : ModRedeNPC
    {
        public override string Texture => "Redemption/Projectiles/Pets/VolcanoPet_Proj";

        public static int BodyType() => NPCType<Noza>();

        public enum ActionState
        {
            Start,
            AttackingInQuotationMarks,
            Defeat
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(Type);
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            ElementID.NPCFire[Type] = true;
            ElementID.NPCEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 1;
            NPC.damage = 1;
            NPC.defense = 1;
            NPC.knockBackResist = 0f;
            NPC.width = 32;
            NPC.height = 26;
            NPC.SpawnWithHigherTime(30);
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.DD2_WitherBeastCrystalImpact;
            NPC.DeathSound = SoundID.NPCDeath3.WithPitchOffset(1f);

            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            int associatedNPCType = BodyType();
            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], quickUnlock: true);

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.VolcanoMinion"))
            });
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = 1;
            NPC.damage = 1;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion);
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Torch);
            RedeDraw.SpawnExplosion(NPC.Center, Color.Orange, shakeAmount: 5, scale: .5f);
            if (Main.netMode != NetmodeID.Server)
            {
                for (int g = 0; g < 10; g++)
                {
                    int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, default, Main.rand.Next(61, 64));
                    Main.gore[goreIndex].scale = .5f;
                    Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                }
                for (int g = 0; g < 5; g++)
                {
                    int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, default, Main.rand.Next(61, 64));
                    Main.gore[goreIndex].scale = .5f;
                    Main.gore[goreIndex].velocity.X *= .1f;
                    Main.gore[goreIndex].velocity.Y -= 3;
                    Main.gore[goreIndex].velocity *= Main.rand.NextFloat(2f, 4f);
                }
            }
        }

        public override bool CanHitNPC(NPC target) => AIState is ActionState.AttackingInQuotationMarks;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState is ActionState.AttackingInQuotationMarks;

        public override bool CheckActive() => false;

        public override void AI()
        {
            if (AIState != ActionState.Start || TimerRand >= 2)
                Lighting.AddLight(NPC.Center, 1.4f, .7f, .4f);

            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();

            switch (AIState)
            {
                case ActionState.Start:
                    switch (TimerRand)
                    {
                        default:
                            NPC.ShowNameOnHover = false;
                            if (AITimer++ > 20 && NPC.velocity.Y == 0)
                            {
                                while (Collision.SolidCollision(NPC.Center - Vector2.One, 2, NPC.height / 2))
                                    NPC.position.Y -= 2;

                                SoundEngine.PlaySound(CustomSounds.Slam1, NPC.position);
                                SoundEngine.PlaySound(CustomSounds.EarthBoom.WithVolume(0.7f), NPC.position);

                                RedeDraw.SpawnExplosion(NPC.Bottom, Color.IndianRed, 0, 0, noDust: true, scale: .5f, tex: "Redemption/Textures/BigFlare");

                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.Bottom - new Vector2(45, 8), 90, 8, DustType<ShinkiteDust>(), 0, -4, Scale: 2);
                                    Main.dust[d].fadeIn = 120;

                                    Dust.NewDust(NPC.Bottom - new Vector2(45, 8), 90, 8, DustID.Smoke, 0, -4);
                                }
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 30;

                                NPC.noGravity = false;
                                AITimer = 0;
                                TimerRand = 1;
                                NPC.netUpdate = true;
                                break;
                            }

                            if (AITimer < 20)
                                NPC.noTileCollide = true;
                            else
                                NPC.noTileCollide = false;

                            NPC.noGravity = true;
                            NPC.velocity.Y = 32;

                            break;
                        case 1:
                            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);
                            if (AITimer < 160)
                                player.RedemptionScreen().customZoom = 1.3f;
                            else if (AITimer >= 160 && AITimer < 240)
                                player.RedemptionScreen().customZoom = 1.4f;
                            else if (AITimer >= 240)
                                player.RedemptionScreen().customZoom = 1.5f;


                            if (NPC.velocity.Y == 0)
                            {
                                NPC.velocity.X *= .5f;
                                NPC.rotation = 0;
                            }
                            else
                            {
                                NPC.rotation = (float)Math.Sin(AITimer / 5f) / 10f;
                            }

                            if (AITimer++ == 160)
                            {
                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.Center - new Vector2(45, 65), 90, 76, DustID.Lead, 0, 0, Scale: 1.5f);
                                    Main.dust[d].fadeIn = 120;
                                }

                                SoundEngine.PlaySound(CustomSounds.Slam1.WithPitchOffset(-0.3f), NPC.position);
                                NPC.velocity.Y -= 3;
                                NPC.velocity.X -= .4f;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 6;
                            }
                            if (AITimer == 240)
                            {
                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.Center - new Vector2(45, 65), 90, 76, DustID.Lead, 0, 0, Scale: 1.5f);
                                    Main.dust[d].fadeIn = 120;
                                }

                                SoundEngine.PlaySound(CustomSounds.Slam1.WithPitchOffset(-0.2f), NPC.position);
                                NPC.velocity.Y -= 6;
                                NPC.velocity.X += .8f;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 12;
                            }
                            if (AITimer == 340)
                            {
                                for (int i = 0; i < 20; i++)
                                {
                                    int d = Dust.NewDust(NPC.Center - new Vector2(45, 65), 90, 76, DustID.Lead, 0, 0, Scale: 1.5f);
                                    Main.dust[d].fadeIn = 120;
                                }

                                SoundEngine.PlaySound(CustomSounds.Slam1.WithPitchOffset(-0.1f), NPC.position);
                                NPC.velocity.Y -= 7;
                                NPC.velocity.X -= .1f;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 24;
                            }
                            if (AITimer >= 360)
                            {
                                SoundEngine.PlaySound(CustomSounds.Choir.WithPitchOffset(-0.5f), NPC.position);

                                MoonlordDeathDrama.RequestLight(1f, NPC.Center);
                                godrayFade += .1f;
                                NPC.noGravity = true;
                                NPC.velocity *= .97f;
                            }

                            if (AITimer >= 420)
                            {
                                godrayFade = 0;
                                SoundEngine.PlaySound(CustomSounds.Slam1.WithPitchOffset(-1), NPC.position);
                                SoundEngine.PlaySound(CustomSounds.EarthBoom.WithPitchOffset(-1f), NPC.position);
                                for (int i = 0; i < 60; i++)
                                {
                                    int d = Dust.NewDust(NPC.Center - new Vector2(45, 65), 90, 76, DustID.Lead, 0, 0, Scale: 1.5f);
                                    Main.dust[d].fadeIn = 120;
                                    Main.dust[d].velocity *= 2;
                                }
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 24;

                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.ShowNameOnHover = true;
                            NPC.LookAtEntity(player);

                            if (AITimer++ >= 120)
                            {
                                player.RedemptionScreen().customZoom = MathHelper.Lerp(1.5f, 1f, EaseFunction.EaseCubicIn.Ease(AITimer - 120f) / 120f);
                            }
                            else
                            {
                                NPC.noGravity = false;
                                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC.Center, ScreenPlayer.CutscenePriority.Max, 2000, 4000, 2000);
                                player.RedemptionScreen().customZoom = 1.5f;
                            }

                            if (AITimer is 80 or 100)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion.WithPitchOffset(1), NPC.position);
                                NPC.velocity.Y -= 3;
                            }

                            if (AITimer >= 240)
                            {
                                NPC.dontTakeDamage = false;
                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.AttackingInQuotationMarks;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.AttackingInQuotationMarks:
                    NPC.LookAtEntity(player);

                    NPC.dontTakeDamage = false;
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (AITimer++ % 120 == 0)
                    {
                        NPC.velocity.X = 3 * NPC.spriteDirection;
                        NPC.velocity.Y -= Main.rand.Next(3, 7);
                    }
                    break;
                case ActionState.Defeat:

                    break;
            }
        }
        public override bool? CanFallThroughPlatforms() => true;

        public override void FindFrame(int frameHeight)
        {
            if (NPC.frameCounter++ >= 4)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y >= 5)
                    NPC.frame.Y = 0;
            }
        }
        Asset<Texture2D> cageTex;
        private float godrayFade;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            cageTex ??= Request<Texture2D>("Redemption/NPCs/Bastion/Noza/VolcanoCage");

            if (!NPC.IsABestiaryIconDummy && AIState == ActionState.Start && TimerRand < 2)
            {
                spriteBatch.Draw(cageTex.Value, NPC.Center - new Vector2(0, 27) - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, cageTex.Size() / 2, NPC.scale, 0, 0);

                if (godrayFade > 0)
                {
                    float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                    float modifiedScale = NPC.scale * (1 + fluctuate);

                    RedeDraw.DrawBossrays(spriteBatch, NPC.Center - new Vector2(0, 27) - Main.screenPosition, Color.White with { A = 0 } * godrayFade * .2f, 40 * modifiedScale * godrayFade, 10 * modifiedScale * godrayFade, 17);
                }
                return false;
            }

            Rectangle frame = texture.Frame(1, 8, 0, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            Vector2 pos = NPC.Center - new Vector2(0, 9);
            var effects = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(texture.Value, pos - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
    }
}