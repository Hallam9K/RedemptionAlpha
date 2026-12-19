using Redemption.Globals;
using Redemption.NPCs.Minibosses.FowlEmperor;
using Redemption.Tiles.Furniture.Templar;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Templar
{
    public class TemplarTent : ModItem
    {
        public override string Texture => "Redemption/Items/Placeable/Furniture/Templar/WhiteTent";
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<TemplarTentTile>());
            Item.width = 56;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 1000;
        }
    }
    public class TentMarker : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<TentMarkerTile>());
            Item.width = 36;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void Update(ref float gravity, ref float maxFallSpeed)
        {
            if (!RedeBossDowned.GoldenGateway)
                return;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Item.TurnToAir();
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, Item.whoAmI);
            }
        }
    }
}