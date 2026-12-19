using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class TeleporterDrive : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 34;
            Item.value = 0;
            Item.maxStack = 1;
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}