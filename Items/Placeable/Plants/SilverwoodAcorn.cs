using Redemption.Globals;
using Redemption.Rarities;
using Redemption.Tiles.Trees;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants;

public class SilverwoodAcorn : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 50;
        ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
        ItemLists.CustomAcorn.Add(Type);
    }
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(TileType<SilverwoodSapling>(), 0);
        Item.width = 22;
        Item.height = 22;
        Item.value = 10;
        Item.rare = RarityType<KingdomRarity>();
    }
}