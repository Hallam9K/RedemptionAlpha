using Redemption.Buffs.Pets;
using Redemption.Projectiles.Pets;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class BouquetOfThorns : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Bouquet of Thorns");
            // Tooltip.SetDefault("Summons a bouquet of thorns to follow you");

            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<BouquetOfThorns_Proj>(), BuffType<BouquetOfThornsBuff>());
            Item.width = 34;
            Item.height = 38;
            Item.rare = ItemRarityID.Master;
            Item.master = true;
            Item.value = Item.sellPrice(0, 5);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.AddBuff(Item.buffType, 3600);
            return true;
        }
    }
}