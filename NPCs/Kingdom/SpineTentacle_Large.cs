using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class SpineTentacle_Large : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 8;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCEarth[Type] = true;

            SpiritHelper.AddUndead(Type, true);
        }
        public override void SetDefaults()
        {
            NPC.width = 22;
            NPC.height = 114;
            NPC.damage = 80;
            NPC.friendly = false;
            NPC.defense = 140;
            NPC.lifeMax = 12000;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.value = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            NPC.behindTiles = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };

            NPC.Redemption().EvEDamageScale = 10;
            physChain = new SpineTentacle_LargeChain();
        }
        private static IPhysChain physChain;
        public override void AI()
        {
            TargetPlayerByDefault();
            Entity attacker = Attacker();

            switch (NPC.ai[0])
            {
                default:
                    if (Main.rand.NextBool(200) && attacker.DistanceSQ(NPC.Center) < 144 * 144)
                    {
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = 1 }, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.BoneHit, NPC.position);
                        }
                        NPC.LookAtEntity(attacker);
                        NPC.ai[0] = 1;
                    }
                    break;
                case 1:
                    NPC.ai[1]++;
                    if (NPC.ai[1] >= 0 && NPC.ai[1] <= 10)
                    {
                        Rectangle newRect = new((int)NPC.Center.X - NPC.height, (int)NPC.Center.Y, NPC.height, NPC.height);
                        if (NPC.spriteDirection == 1)
                            newRect.X += newRect.Width;
                        DamageInHitbox(newRect, NPC.damage, 6.5f, false);

                        float strength = MathHelper.Lerp(0f, 4f, Utils.GetLerpValue(0, 10, NPC.ai[1]));
                        if (Main.netMode != NetmodeID.Server)
                        {
                            NPCPhysChain chains = NPC.GetGlobalNPC<NPCPhysChain>();
                            NPCPhysChain.ModifyChainPhysics(NPC, physChain, ref chains.bodyPhysChainPositions[0], NPCChainHelper.GetNPCDrawAnchor(chains.npcPhysChainOffset[0], NPC), new Vector2(40f * NPC.spriteDirection, 50f) * strength);
                        }
                    }
                    if (NPC.ai[1] > 10)
                    {
                        NPC.ai[0] = 0;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                    }
                    break;
            }
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/SpineTentacleGore1").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(0, 16), NPC.velocity, Find<ModGore>("Redemption/SpineTentacleGore2").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(0, 30), NPC.velocity, Find<ModGore>("Redemption/SpineTentacleGore2").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(0, 48), NPC.velocity, Find<ModGore>("Redemption/SpineTentacleGore3").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(0, 64), NPC.velocity, Find<ModGore>("Redemption/SpineTentacleGore3").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(0, 82), NPC.velocity, Find<ModGore>("Redemption/SpineTentacleGore4").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(0, 100), NPC.velocity, Find<ModGore>("Redemption/SpineTentacleGore4").Type, 1);
            }
        }
        public override void OnKill()
        {
            NPC nPC = new();
            nPC.SetDefaults(NPCType<SpineTentacle_Small>());
            Main.BestiaryTracker.Kills.RegisterKill(nPC);
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChain[0] = physChain;
            NPC.GetGlobalNPC<NPCPhysChain>().npcPhysChainDir[0] = NPC.spriteDirection;

            NPC.frameCounter++;
            if (NPC.frameCounter >= 15)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 8 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!NPC.IsABestiaryIconDummy)
            {
                NPCChainHelper.DrawPhysChain(NPC, spriteBatch, screenPos, drawColor);
                return false;
            }
            return base.PreDraw(spriteBatch, screenPos, drawColor);
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.SpineTentacle"))
            });
        }
    }
    internal class SpineTentacle_LargeChain : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Kingdom/SpineTentacle_LargeChain").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 7;
        public int MaxFrames => 1;
        public int FrameCounterMax => 1;
        public bool Glow => false;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(-6, -74);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                1 => new Vector2(-8, 0),
                2 => new Vector2(-12, 0),
                3 => new Vector2(-16, 0),
                4 => new Vector2(-20, 0),
                5 => new Vector2(-24, 0),
                6 => new Vector2(-28, 0),
                _ => new Vector2(-4, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                4 or 5 or 6 => 20,
                _ => 18,
            };
        }

        public Rectangle GetSourceRect(Texture2D texture, int index)
        {
            return texture.Frame(NumberOfSegments, 1, NumberOfSegments - 1 - index, 0);
        }
        public Vector2 Force(Player player, int index, int dir, float gravDir, float time, NPC npc = null, Projectile proj = null)
        {
            Vector2 force = new(
                -dir * 0.5f,
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index)) // Apply scaling gravity that weakens at the tip of the chain
                );

            if (!Main.gameMenu)
            {
                float windPower = 0.7f * dir * -10;

                // Wave in the wind
                force.Y -= 40;
                force -= npc.velocity * 2;
                force.X += (float)(Math.Sin(time * 0.5f * windPower - index * Math.Sign(force.X)) * 0.25f * windPower) * 6f * dir;
            }
            return force;
        }
    }
}