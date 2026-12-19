using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.PostML.Lightning;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bosses.ADD;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class UkkoBag : ModItem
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
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<UkkoMask>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1, ItemType<Salamanisku>(), ItemType<Ukonvasara>(), ItemType<UkonRuno>(), ItemType<KalevanPuukko>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<LightningQuartzVisor>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<LightningQuartzBreastplate>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<LightningQuartzLeggings>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<EarthenHeart>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<VasaraPendant>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<Ukko>()));
        }
    }
}