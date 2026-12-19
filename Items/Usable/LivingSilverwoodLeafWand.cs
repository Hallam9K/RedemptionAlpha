using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class LivingSilverwoodLeafWand : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.autoReuse = true;
            Item.maxStack = 1;
            Item.tileWand = ItemType<Silverwood>();
            Item.consumable = false;
            Item.createTile = TileType<SilverwoodLeafTile>();
            Item.width = 36;
            Item.height = 32;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.buyPrice(silver: 20);
        }
    }
}