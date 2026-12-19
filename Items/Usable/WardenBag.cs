using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Tools.PostML;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bosses.Warden;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class WardenBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Treasure Bag (The Keeper)");
            // Tooltip.SetDefault("{$CommonItemTooltip.RightClickToOpen}");

            ItemID.Sets.BossBag[Type] = true;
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
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<WardenMask>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1, ItemType<LightOfTheAbyss>(), ItemType<Lament>(), ItemType<EchoOfDismay>(), ItemType<StaffOfShadows>(), ItemType<GrimKris>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<VesselFragment>(), 1, 24, 36));
            itemLoot.Add(ItemDropRule.Common(ItemType<VesselPickaxeAxe>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<WardensKey>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<BlackenedHeart>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<MaskOfSorrows>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<ShadeLute>(), 10));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<Warden>()));
        }
    }
}
