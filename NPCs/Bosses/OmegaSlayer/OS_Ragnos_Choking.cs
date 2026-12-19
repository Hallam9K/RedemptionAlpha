using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.NPCs.DHN;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Ragnos_Choking : DynamicNPC
    {
        public override string Texture => "Redemption/NPCs/Friendly/Ragnos/RagnosAtlas";
        public float AIState
        {
            get => NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 7;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.SpawnsWithCustomName[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 24;
            NPC.height = 46;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.lifeMax = 2500;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.friendly = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.PlayerKilled;
            NPC.dontCountMe = true;
            NPC.dontTakeDamage = true;

            SetFrameCounts(14, 3, 3, 3);
            SetOrigins(new(0, 7), new(2, 6), new(-1, -6), new(1, -15));
            AddWeaponToFrontHand(NPCWeaponManager.Create<AnglonicLongsword_DNW>(), new(1, 9));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);
        }

        public override bool CheckActive()
        {
            return false;
        }

        public override List<string> SetNPCNameList()
        {
            return new List<string> { Language.GetTextValue("Mods.Redemption.NPCs.Ragnos_Intro.DisplayName") };
        }

        public override void SafeAI()
        {
            Lighting.AddLight(NPC.Center, .6f, 1, 1);

            NPC host = Main.npc[(int)NPC.ai[3]];
            if (host.Center.X > NPC.Center.X)
                NPC.spriteDirection = 1;
            else
                NPC.spriteDirection = -1;

            Vector2 Pos = new(host.Center.X + (180 * host.spriteDirection), host.Center.Y - 100);
            if (!host.active || host.ModNPC is not OS)
            {
                NPC.active = false;
                return;
            }

            NPC.position = Pos + new Vector2(0, -(float)Math.Sin(NPC.localAI[0]++ / 20) * 3);

            int steps = (int)host.Distance(NPC.Center) / 8;
            for (int i = 0; i < steps; i++)
            {
                RedeParticleManager.CreateAdditiveGlowParticle(Vector2.Lerp(host.Center + new Vector2(18 * host.spriteDirection, -14), NPC.Center + new Vector2(0, 0), (float)i / steps), NPC.DirectionFrom(host.Center) * Main.rand.NextFloat(1, 2), new Vector2(Main.rand.NextFloat(.3f, .5f), Main.rand.NextFloat(.1f, .2f)) * 1.5f, new Color(0, 228, 160) * .4f, 10);
            }
            RedeParticleManager.CreateAdditiveGlowParticle(NPC.Center + new Vector2(Main.rand.Next(-10, 11), 0), Vector2.Zero, new Vector2(Main.rand.NextFloat(.4f, .7f), Main.rand.NextFloat(.05f, .1f)), new Color(0, 228, 160), 15);

            switch (AIState)
            {
                default:
                    for (int i = 0; i < 10; i++)
                    {
                        int dustIndex = Dust.NewDust(NPC.Center, NPC.width, NPC.height, DustID.LifeDrain, 0f, 0f, 100, default, 3f);
                        Main.dust[dustIndex].velocity *= 4f;
                        Main.dust[dustIndex].noGravity = true;
                    }
                    AIState = 1;
                    break;

                case 1:
                    break;

                case 2:
                    break;

                case 3:
                    if (AITimer++ >= 3)
                    {
                        SoundEngine.PlaySound(SoundID.PlayerKilled, NPC.position);

                        var baseVel = RedeHelper.PolarVector(15, TimerRand);
                        for (var i = 0; i < 100; i++)
                        {
	                        var vel = baseVel.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.2f, 1);
	                        Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, vel.X, vel.Y, Scale: Main.rand.NextFloat(1.5f, 2.2f));
                        }

                        if (Main.netMode != NetmodeID.Server)
                        {
	                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, baseVel.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.2f, 1), Find<ModGore>("Redemption/RagnosGore2").Type, 1f);
	                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, baseVel.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.2f, 1), Find<ModGore>("Redemption/RagnosGore1").Type, 1f);
	                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, baseVel.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.2f, 1), Find<ModGore>("Redemption/RagnosGore1").Type, 1f);
	                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, baseVel.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.2f, 1), Find<ModGore>("Redemption/RagnosGore3").Type, 1f);
	                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, baseVel.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.2f, 1), Find<ModGore>("Redemption/RagnosGore3").Type, 1f);
                        }

                        string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Slain", NPC.FullName);
                        if (Main.netMode == NetmodeID.Server)
                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.Red);
                        else if (Main.netMode == NetmodeID.SinglePlayer)
                            Main.NewText(Language.GetTextValue(status), Color.Red);

                        NPC.active = false;
                    }
                    break;
            }

            FindFrame();
        }
        void FindFrame()
        {
            HeadFrame = 2;
            if (AIState == 2)
                HeadFrame = 3;
            BodyFrame = 1;

            NPC.rotation = 0;
            LegsFrame = 16;
            HeadRotation = -0.4f * NPC.spriteDirection + Main.rand.NextFloat(-0.06f, 0.06f);
            ArmsRotation[0] = -0.3f * NPC.spriteDirection + Main.rand.NextFloat(-0.06f, 0.06f);
            ArmsRotation[1] = 0.3f * NPC.spriteDirection + Main.rand.NextFloat(-0.06f, 0.06f);

            Weapon[1].Rotation = 2.1f * NPC.spriteDirection;
        }

        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(2, 1),
                2 or 4 or 5 => new(4, -4),
                3 => new(2, -4),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(2, 1),
                2 or 4 or 5 => new(4, -4),
                3 => new(2, -4),
                _ => Vector2.Zero,
            };
        }
        protected override void SetHeldRotationOffset()
        {
            HeldRotationOffset[0] = ArmsFrame[0] switch
            {
                1 => -MathHelper.PiOver4 * NPC.spriteDirection,
                2 or 3 or 4 or 5 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
            HeldRotationOffset[1] = ArmsFrame[1] switch
            {
                1 => -MathHelper.PiOver4 * NPC.spriteDirection,
                2 or 3 or 4 or 5 => -MathHelper.PiOver2 * NPC.spriteDirection,
                _ => 0,
            };
        }
        protected override void SetTiltedBodyOffset()
        {
            _tiltedBodyOffset = BodyFrame switch
            {
                0 => 4,
                2 => -4,
                _ => 0,
            };
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;

            int bobOffset = LegsFrame switch
            {
                3 or 4 or 5 or 10 or 11 or 12 => -2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldOffset();
            SetHeldRotationOffset();
            SetBodyParams(new Vector2(1, 7 + bobOffset), new Rectangle(0, (BodyFrame * 16) + 104, 38, 16));
            SetHeadParams(new Vector2(-2, -12), new Rectangle(0, HeadFrame * 26, 38, 26));
            SetLegsParams(texture.Frame(2, 17, 1, LegsFrame));
            SetArmsParams(
                new Vector2(4, -8), new Rectangle(18, (ArmsFrame[0] * 20) + 152, 16, 20),
                new Vector2(-10, -8), new Rectangle(0, (ArmsFrame[1] * 20) + 152, 16, 20));

            DrawDynamicNPC(spriteBatch, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, ShieldHitbox.TopLeft() - Main.screenPosition, ShieldHitbox, Color.Red * .5f);
            return false;
        }
    }
}