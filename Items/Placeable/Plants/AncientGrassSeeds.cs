using Redemption.Globals;
using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Plants
{
    public class AncientGrassSeeds : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GrassSeeds[Type] = true;
            ItemID.Sets.GrassSeedDirtTiles[Type] = [TileType<AncientDirtTile>(), TileType<AncientLushDirtTile>(), TileType<AncientGoldGrassTile>(), TileType<AncientGoldGrassTile2>(), TileType<AncientSlateBrickTileSafe>(), TileType<AncientSlateBeamTileSafe>(), TileType<OvergrownAncientSlateBrickTile2>(), TileType<OvergrownAncientSlateBeamTile2>(), TileType<OvergrownAncientSlateBrickTile3>(), TileType<OvergrownAncientSlateBeamTile3>()];

            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
            Item.ResearchUnlockCount = 25;
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.maxStack = Item.CommonMaxStack;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.consumable = true;
            Item.rare = ItemRarityID.Green;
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

                if (tile.TileType == TileType<AncientDirtTile>())
                {
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<AncientGrassTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<AncientLushDirtTile>())
                {
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<AncientLushGrassTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<AncientGoldGrassTile>())
                {
                    Collision.HitTiles(new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates(), Vector2.Zero, 8, 8);
                    SoundEngine.PlaySound(SoundID.Dig, new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates());
                    tile.TileType = (ushort)TileType<AncientGoldGrassTile2>();
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<AncientGoldGrassTile2>())
                {
                    Collision.HitTiles(new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates(), Vector2.Zero, 8, 8);
                    SoundEngine.PlaySound(SoundID.Dig, new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates());
                    tile.TileType = (ushort)TileType<AncientLushGrassTile>();
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<AncientSlateBrickTileSafe>())
                {
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<OvergrownAncientSlateBrickTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<AncientSlateBeamTileSafe>())
                {
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<OvergrownAncientSlateBeamTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<OvergrownAncientSlateBrickTile2>())
                {
                    Collision.HitTiles(new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates(), Vector2.Zero, 8, 8);
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<OvergrownAncientSlateBrickTile3>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<OvergrownAncientSlateBeamTile2>())
                {
                    Collision.HitTiles(new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates(), Vector2.Zero, 8, 8);
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<OvergrownAncientSlateBeamTile3>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<OvergrownAncientSlateBrickTile3>())
                {
                    Collision.HitTiles(new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates(), Vector2.Zero, 8, 8);
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<OvergrownAncientSlateBrickTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
                else if (tile.TileType == TileType<OvergrownAncientSlateBeamTile3>())
                {
                    Collision.HitTiles(new Point(Player.tileTargetX, Player.tileTargetY).ToWorldCoordinates(), Vector2.Zero, 8, 8);
                    WorldGen.PlaceTile(Player.tileTargetX, Player.tileTargetY, TileType<OvergrownAncientSlateBeamTile>(), forced: true);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                        NetMessage.SendTileSquare(player.whoAmI, Player.tileTargetX, Player.tileTargetY);

                    return true;
                }
            }
            return null;
        }
    }
}