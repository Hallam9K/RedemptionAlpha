using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.Vanity
{
    [AutoloadEquip(EquipType.Head)]
    public class KingChickenMask : ModItem
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("King Chicken Mask");
            //Tooltip.SetDefault("'... Uh...'");
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<FowlCrown>();
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 12;
            Item.height = 18;
            Item.rare = ItemRarityID.Green;
            Item.vanity = true;
        }
    }
}