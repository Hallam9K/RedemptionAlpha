using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Critters;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class Cragfish : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 22;
            NPC.defense = 500;
            NPC.lifeMax = 5;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0;
            NPC.knockBackResist = 0.2f;
            NPC.npcSlots = 0.1f;
            NPC.aiStyle = NPCAIStyleID.Piranha;
            AIType = NPCID.Pupfish;
            NPC.noGravity = true;
            NPC.catchItem = (short)ItemType<CragfishItem>();
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Cragfish"))
            });
        }

        public override void PostAI()
        {
            if (NPC.type == NPCType<EvilCragfish>())
            {
                Lighting.AddLight(NPC.Center, .6f * NPC.Opacity, .1f * NPC.Opacity, .1f * NPC.Opacity);
            }
            NPC.LookByVelocity();
            float overlapVelocity2 = 0.2f;
            foreach (NPC other in Main.ActiveNPCs)
            {
                if (other.whoAmI != NPC.whoAmI && other.type == NPC.type && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width)
                {
                    if (NPC.position.X < other.position.X)
                        NPC.velocity.X -= overlapVelocity2;
                    else
                        NPC.velocity.X += overlapVelocity2;
                }
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 3 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/CragfishGore1").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/CragfishGore2").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/CragfishGore3").Type, 1);
            }
        }
    }
}