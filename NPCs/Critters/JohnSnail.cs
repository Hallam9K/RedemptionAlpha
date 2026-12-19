using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items.Critters;
using Redemption.WorldGeneration.Space;
using SubworldLibrary;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace Redemption.NPCs.Critters
{
    public class JohnSnail : ModNPC
    {
        public float SnailType;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.ShimmerTransformToNPC[NPC.type] = NPCType<AntiJohnSnail>();
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 22;
            NPC.height = 16;
            NPC.defense = 0;
            NPC.lifeMax = 5;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0;
            NPC.knockBackResist = 0.5f;
            NPC.npcSlots = 0.25f;
            NPC.aiStyle = NPCAIStyleID.Snail;
            AIType = NPCID.Snail;
            AnimationType = NPCID.Snail;
            NPC.catchItem = (short)ItemType<JohnSnailItem>();
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.JohnSnail"))
            });
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (SnailType is 0)
            {
                if (Main.rand.NextBool(400))
                    NPC.SetDefaults(NPCType<JohnGrail>());
            }
        }
        bool fallen;
        public override void ModifyTypeName(ref string typeName)
        {
            switch (SnailType)
            {
                case 1:
                    typeName = Language.GetTextValue("Mods.Redemption.NPCs.JohnSnail.DisplayName2");
                    break;
                case 2:
                    typeName = Language.GetTextValue("Mods.Redemption.NPCs.JohnSnail.DisplayName3");
                    break;
            }
        }
        public override bool PreAI()
        {
            if (SnailType is 1 && !fallen)
            {
                NPC.noGravity = true;
                NPC.rotation += NPC.velocity.Length() / 20;
                if (Collision.SolidCollision(NPC.position + new Vector2(-1, 4), NPC.width + 2, NPC.height - 3))
                {
                    fallen = true;
                    NPC.noGravity = false;
                }
                return false;
            }
            return base.PreAI();
        }
        public override void PostAI()
        {
            switch (SnailType)
            {
                case 1:
                    NPC.catchItem = (short)ItemType<JohnSlayerItem>();
                    break;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            base.FindFrame(frameHeight);
            if (Main.netMode != NetmodeID.Server)
                NPC.frame.Width = TextureAssets.Npc[Type].Width() / 3;
            NPC.frame.X = (int)SnailType * NPC.frame.Width;
            if (SnailType is 1 && !fallen)
                NPC.frame.Y = 100;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => SpawnCondition.SnailCritter.Chance * 0.01f;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            if (SnailType > 0)
            {
                Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
                spriteBatch.Draw(glow, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            }
            return false;
        }
        public override bool CheckActive()
        {
            if (SubworldSystem.IsActive<SpaceSub>())
            {
                Point v = NPC.position.ToTileCoordinates();
                return !WorldGen.InWorld(v.X, v.Y);
            }
            return true;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 4; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.t_Slime, NPC.velocity.X * 0.5f,
                        NPC.velocity.Y * 0.5f);
            }

            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.t_Slime, NPC.velocity.X * 0.5f,
                NPC.velocity.Y * 0.5f);
        }
    }
}