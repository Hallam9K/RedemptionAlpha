using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class CavernBiomeKey : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.UsesCursedByPlanteraTooltip[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 30;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Yellow;
        }
    }
}