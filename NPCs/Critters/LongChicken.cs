using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Critters;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.PreHM.Ranged;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Critters
{
    public class LongChicken : BaseChicken
    {
        protected override int FeatherType => DustType<ChickenFeatherDust1>();
        protected override bool Evil => false;
        protected override bool Normal => false;

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("L o n g  Chicken");
            Main.npcFrameCount[Type] = 21;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;
            NPCID.Sets.TownCritter[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 58;
            NPC.catchItem = (short)ItemType<LongChickenItem>();
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<LongEgg>(), 1, 1, 2));
            npcLoot.Add(ItemDropRule.ByCondition(new OnFireCondition(), ItemType<FriedChicken>()));
        }

    }
}