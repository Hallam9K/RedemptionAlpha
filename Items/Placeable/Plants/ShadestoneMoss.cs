using Redemption.Globals;
using Redemption.Rarities;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants
{
    public class ShadestoneMoss : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
            Item.ResearchUnlockCount = 25;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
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

        public override bool CanUseItem(Player player)
        {
            return base.CanUseItem(player);
        }

        /// <param name="tileType"> The target tile type. </param>
        public virtual int GetPlaceType(int tileType)
        {
            if (tileType == TileType<ShadestoneBrickTileSafe>())
                return TileType<ShadestoneBrickMossyTileSafe>();
            else if (tileType == TileType<ShadestoneBrickTile>())
                return TileType<ShadestoneBrickMossyTile>();
            else if (tileType == TileType<ShadestoneTile>())
                TileType<ShadestoneMossyTile>();
            return -1;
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
                else if (tile.TileType == TileType<ShadestoneBrickTile>())
                {
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<ShadestoneBrickMossyTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<ShadestoneBrickTileSafe>())
                {
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<ShadestoneBrickMossyTileSafe>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
            }
            return null;
        }
    }
}