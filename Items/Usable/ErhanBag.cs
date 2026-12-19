using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Erhan;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class ErhanBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Treasure Bag (Erhan)");
            // Tooltip.SetDefault("{$CommonItemTooltip.RightClickToOpen}");

            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;

            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 32;
            Item.height = 34;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }
        public override bool CanRightClick() => true;
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<ErhanHelmet>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1,
                ItemType<Bindeklinge>(),
                ItemType<HolyBible>(),
                ItemType<HallowedHandGrenade>(),
                ItemType<ErhanMagnifyingGlass>(),
                ItemType<SacredDagger>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<ErhanCross>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<Erhan>()));
        }
    }
}