using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Keeper;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class KeeperBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Treasure Bag (The Keeper)");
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
            Item.height = 32;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }

        public override bool CanRightClick() => true;
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<KeepersVeil>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1, ItemType<SoulScepter>(), ItemType<KeepersClaw>(), ItemType<FanOShivs>(), ItemType<KeepersKnife>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<GrimShard>(), 1, 3, 5));
            itemLoot.Add(ItemDropRule.Common(ItemType<HeartInsignia>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<Keeper>()));
        }
    }
}