using Redemption.Items.Armor.Vanity;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Minibosses.EaglecrestGolem;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class EaglecrestSatchel : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }
        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 28;
            Item.height = 28;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }
        public override bool CanRightClick()
        {
            return true;
        }
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<EaglecrestHead>(), 7));
            itemLoot.Add(ItemDropRule.Common(ItemType<EaglecrestJavelin>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<EaglecrestSling>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<EaglecrestGlove>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<LightningStone>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<EaglecrestEffigy>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<EaglecrestGolem>()));
        }
    }
}
