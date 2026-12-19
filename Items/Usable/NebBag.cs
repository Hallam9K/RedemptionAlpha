using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PostML;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Neb;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class NebBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Treasure Bag (Nebuleus)");
            // Tooltip.SetDefault("{$CommonItemTooltip.RightClickToOpen}");

            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 44;
            Item.height = 32;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }
        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            if (Main.rand.NextBool(7))
            {
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<NebuleusMask>());
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<NebuleusVanity>());
            }
        }
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.ByCondition(new Conditions.NeverTrue(), ItemType<NebuleusMask>(), 7));
            itemLoot.Add(ItemDropRule.ByCondition(new Conditions.NeverTrue(), ItemType<NebuleusVanity>(), 7));
            itemLoot.Add(ItemDropRule.Common(ItemType<LifeFragment>(), 1, 20, 40));
            itemLoot.Add(ItemDropRule.Common(ItemType<GalaxyHeart>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<NebWings>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<Nebuleus>()));
        }
    }
}