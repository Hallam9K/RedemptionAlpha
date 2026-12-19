using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.SeedOfInfection;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class SoIBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Treasure Bag (Seed of Infection)");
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
        public override void RightClick(Player player)
        {
            if (Main.rand.NextBool(20))
            {
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<TiedsMask>());
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<TiedsSuit>());
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<TiedsLeggings>());
            }
        }
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<InfectedMask>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1, ItemType<XenoXyston>(), ItemType<CystlingSummon>(), ItemType<ContagionSpreader>(), ItemType<XenomiteSecespita>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<ToxicGrenade>(), 1, 30, 40));
            itemLoot.Add(ItemDropRule.Common(ItemType<XenomiteShard>(), 1, 12, 22));
            itemLoot.Add(ItemDropRule.Common(ItemType<NecklaceOfSight>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<SoI>()));
        }
    }
}