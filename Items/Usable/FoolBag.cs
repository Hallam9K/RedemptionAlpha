using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.PostML.FlockKeeper;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Fool.P2;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class FoolBag : ModItem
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
            Item.width = 36;
            Item.height = 32;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }
        public override bool CanRightClick()
        {
            return true;
        }
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<ReversedCrown>(), 7));

            itemLoot.Add(ItemDropRule.Common(ItemType<EmeraldOpus>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<KingsEmeraldGreatblade>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<EmeraldJavelin>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<EmeraldCutter>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<StrungGemstones>()));

            itemLoot.Add(ItemDropRule.Common(ItemType<ProtectorsDagger>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<FoolBoss_P2>()));
        }
    }
}