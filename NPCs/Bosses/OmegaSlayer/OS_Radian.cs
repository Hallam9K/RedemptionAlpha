using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Radian : ModRedeNPC
    {
        public static int BodyType() => NPCType<OS>();

        public int AITimer
        {
            get => (int)NPC.ai[1];
            set => NPC.ai[1] = value;
        }

        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 44;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);

            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 4000;
            NPC.damage = 0;
            NPC.defense = 200;
            NPC.knockBackResist = 0f;
            NPC.width = 50;
            NPC.height = 46;
            NPC.value = 0;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            SpawnModBiomes = new int[2] { GetInstance<LidenBiome>().Type, GetInstance<LidenBiomeOmega>().Type };
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsOverPlayers.Add(index);
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, .8f, .3f, .6f);

            NPC host = Main.npc[(int)NPC.ai[0]];
            if (!host.active || host.type != BodyType() || host.ai[2] >= 10 || host.ai[0] != (int)OS.ActionState.Phase3Transition)
            {
                NPC.active = false;
                return;
            }

            switch (TimerRand)
            {
                default:
                    NPC.Center = Vector2.Lerp(NPC.Center, host.Center - new Vector2(1 * host.spriteDirection, 51), 0.05f);
                    if (NPC.soundDelay == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item24.WithPitchOffset(-0.5f));
                        NPC.soundDelay = 20;
                    }

                    NPC.direction = host.direction;
                    NPC.spriteDirection = NPC.direction;

                    if (AITimer++ >= 120)
                        SoundEngine.PlaySound(CustomSounds.CyberAura.WithPitchOffset(-0.5f));

                    if (AITimer >= 240)
                    {
                        TimerRand = 1;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    NPC.Center = host.Center - new Vector2(1 * host.spriteDirection, 51);
                    NPC.velocity *= 0;
                    NPC.direction = host.direction;
                    NPC.spriteDirection = NPC.direction;

                    if (NPC.soundDelay == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item24.WithPitchOffset(-0.5f));
                        NPC.soundDelay = 20;
                    }

                    if (AITimer++ % 16 == 0)
                    {
                        if (Main.rand.NextBool())
                            SoundEngine.PlaySound(SoundID.NPCDeath19.WithPitchOffset(1));
                        else
                            SoundEngine.PlaySound(SoundID.NPCDeath21.WithPitchOffset(1));
                    }

                    if (AITimer >= 120)
                    {
                        SoundEngine.PlaySound(CustomSounds.PermanentDeletion);
                        SoundEngine.PlaySound(CustomSounds.StaticFlare.WithPitchOffset(-0.5f));

                        TimerRand = 2;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    NPC.Center = host.Center - new Vector2(1 * host.spriteDirection, 51);
                    NPC.velocity *= 0;
                    NPC.direction = host.direction;
                    NPC.spriteDirection = NPC.direction;

                    if (AITimer++ == 180 - 20)
                        SoundEngine.PlaySound(CustomSounds.OODashReady.WithPitchOffset(-1.8f));

                    if (AITimer >= 180)
                    {
                        TimerRand = 3;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    NPC.Center = host.Center - new Vector2(1 * host.spriteDirection, 51);
                    NPC.velocity *= 0;
                    NPC.direction = host.direction;
                    NPC.spriteDirection = NPC.direction;

                    if (AITimer++ >= 128)
                    {
                        SoundEngine.PlaySound(CustomSounds.CyberAura);

                        TimerRand = 4;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    Vector2 offset = new(0, 0);
                    if (AITimer++ >= 3 * 8)
                        offset = new(2 * host.spriteDirection, -2);
                    if (AITimer >= 6 * 8)
                        offset = new(4 * host.spriteDirection, -4);

                    NPC.Center = host.Center - new Vector2(1 * host.spriteDirection, 51) + offset;
                    NPC.velocity *= 0;
                    NPC.direction = host.direction;
                    NPC.spriteDirection = NPC.direction;

                    if (AITimer <= 8)
                        NPC.frameCounter = 0;
                    break;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            switch (TimerRand)
            {
                default:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (AITimer >= 180)
                        {
                            if (NPC.frame.Y > 7 * frameHeight)
                                NPC.frame.Y = 4 * frameHeight;
                        }
                        else
                        {
                            if (NPC.frame.Y > 3 * frameHeight)
                                NPC.frame.Y = 0;
                        }
                    }
                    break;
                case 1:
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 11 * frameHeight)
                            NPC.frame.Y = 8 * frameHeight;
                    }
                    break;
                case 2:
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 25 * frameHeight)
                            NPC.frame.Y = 25 * frameHeight;
                    }
                    break;
                case 3:
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 29 * frameHeight)
                            NPC.frame.Y = 26 * frameHeight;
                    }
                    break;
                case 4:
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 41 * frameHeight)
                            NPC.frame.Y = 41 * frameHeight;
                    }
                    break;
            }
        }

        Asset<Texture2D> glow;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            glow ??= Request<Texture2D>("Redemption/NPCs/Bosses/OmegaSlayer/Glowmasks/OS_Radian_Glow");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 2, effects, 0f);
            spriteBatch.Draw(glow.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 2, effects, 0f);
            return false;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            int associatedNPCType = BodyType();
            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], quickUnlock: true);

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.OS_Radian"))
            });
        }
    }
}