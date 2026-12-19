using Redemption.Rarities;
using Redemption.Tiles.Ores;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class UnrefinedShinkite : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 110;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShinkiteTile>(), 0);
            Item.width = 22;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 0, 10);
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}
