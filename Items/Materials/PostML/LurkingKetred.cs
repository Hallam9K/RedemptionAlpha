using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class LurkingKetred : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 44;
            Item.value = Item.sellPrice(0, 0, 54, 0);
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<SoullessRarity>();
        }
    }
}