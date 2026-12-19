using Redemption.Globals;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants
{
    public class ShadowGrassSeeds : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.maxStack = Item.CommonMaxStack;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.consumable = true;
            Item.rare = RarityType<SoullessRarity>();
            Item.value = Item.buyPrice(0, 0, 5, 0);
        }
        public override void HoldItem(Player player)
        {
            if (player.IsTargetTileInItemRange(Item))
            {
                player.cursorItemIconEnabled = true;
                player.cursorItemIconID = Type;
            }
        }
        public override bool? UseItem(Player player)
        {
            if (Main.myPlayer == player.whoAmI)
            {
                Tile tile = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY);
                if (!player.IsTargetTileInItemRange(Item) || !tile.HasTile)
                    return null;

                if (tile.TileType == TileType<ShadestoneTile>())
                {
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<ShadestoneGrassTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
            }
            return null;
        }
    }
}