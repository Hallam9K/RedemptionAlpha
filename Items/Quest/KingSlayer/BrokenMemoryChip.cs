using Redemption.Globals;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Quest.KingSlayer
{
    public class BrokenMemoryChip : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 42;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Gray;
        }
        public override void UpdateInventory(Player player)
        {
            if (RedeBossDowned.downedOmega4 && RedeWorld.GetAlignment() < 0)
            {
                Item.ChangeItemType(ItemType<BrokenMemoryChip>());
            }
        }
        public override void Update(ref float gravity, ref float maxFallSpeed)
        {
            if (RedeBossDowned.downedOmega4 && RedeWorld.GetAlignment() < 0)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Item.ChangeItemType(ItemType<BrokenMemoryChip>());
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, Item.whoAmI);
                }
            }
        }
    }
}