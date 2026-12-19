using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants
{
    public class TallAncientGrassSeeds : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
            Item.ResearchUnlockCount = 25;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<AncientShrub_NoFlowers>());
            Item.rare = ItemRarityID.White;
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.buyPrice(0, 0, 5, 0);
        }
        public override bool CanUseItem(Player player)
        {
            Tile tileBelow = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY + 1);
            if (tileBelow.type == TileType<AncientGoldGrassTile>() || tileBelow.type == TileType<AncientGoldGrassTile2>() || tileBelow.type == TileType<OvergrownAncientSlateBeamTile2>() || tileBelow.type == TileType<OvergrownAncientSlateBrickTile2>() || tileBelow.type == TileType<OvergrownAncientSlateBeamTile3>() || tileBelow.type == TileType<OvergrownAncientSlateBrickTile3>())
                Item.createTile = TileType<AncientShrub_Gold_NoFlowers>();
            else
                Item.createTile = TileType<AncientShrub_NoFlowers>();

            return true;
        }
    }
}