using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class ElderKey : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 18;
            Item.rare = ItemRarityID.Pink;
            Item.maxStack = 1;
        }
    }
}