using Redemption.Rarities;
using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants
{
    public class Nooseroot : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<NooserootVines>(), 0);
            Item.maxStack = Item.CommonMaxStack;
            Item.width = 18;
            Item.height = 32;
            Item.value = 200;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override bool CanUseItem(Player player)
        {
            Tile tile = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY - 1);
            if (tile.HasTile && (tile.TileType == TileType<ShadestoneMossyTile>() || tile.TileType == TileType<ShadestoneBrickMossyTile>()))
                return true;
            return false;
        }
    }
}