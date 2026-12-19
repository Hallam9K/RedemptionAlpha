using Redemption.Globals.Players;
using Redemption.Items.Weapons.PostML.Ritualist;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class Criticade : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<OpenFacedDefibrillator>();
        }
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 36;
            Item.value = Item.sellPrice(0, 8, 50, 0);
            Item.rare = ItemRarityID.Purple;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<RitualistPlayer>().criticade = true;
        }
    }
}