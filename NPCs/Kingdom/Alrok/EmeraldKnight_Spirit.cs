using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Weapons.PostML.Melee;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    [AutoloadBossHead]
    public class EmeraldKnight_Spirit : EmeraldKnight
    {
        public override string Texture => "Redemption/NPCs/Kingdom/Alrok/EmeraldKnight";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lifeMax = 50000 * 5;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) { }
        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedAlrok, -1);
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedAlrokSpirit, -1);
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<AlrokRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<HauntedChains>(), 4));

            npcLoot.Add(ItemDropRule.Common(ItemType<AlrokTrophy>(), 10));
            npcLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<AlrokHelmet>(), 7));

            npcLoot.Add(ItemDropRule.ByCondition(new NotOwnedCondition(), ItemType<EmeraldDance>()));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 40; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 2);
                    Main.dust[dustIndex].velocity *= .5f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit);
        }
        public override bool PreAI()
        {
            if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
            {
                NPC.alpha += 10;
                if (NPC.alpha >= 255)
                {
                    bool oneActive = false;
                    for (int i = 0; i < Main.maxPlayers; i++)
                    {
                        Player player2 = Main.player[i];
                        if (!player2.active || player2.dead || !player2.RedemptionAbility().SpiritwalkerActive)
                            continue;

                        oneActive = true;
                    }
                    if (!oneActive)
                        NPC.active = false;
                }
                return false;
            }
            return true;
        }
        public override bool CheckDead() => true;
    }
}