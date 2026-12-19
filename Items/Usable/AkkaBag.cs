using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.PostML.FlockKeeper;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bosses.ADD;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class AkkaBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }
        public override bool CanRightClick()
        {
            return true;
        }
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<AkkaMask>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1, ItemType<PoemOfIlmatar>(), ItemType<Pihlajasauva>(), ItemType<BranchOfRauni>(), ItemType<AkkaRoseSentry>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<ViisaanKantele>(), 10));
            itemLoot.Add(ItemDropRule.Common(ItemType<FlockHead>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<FlockHead2>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<FlockBody>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<FlockLegs>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<WaterfowlEgg>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<Akka>()));
        }
    }
}