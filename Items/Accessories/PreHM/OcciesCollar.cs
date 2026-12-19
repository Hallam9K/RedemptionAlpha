using Redemption.Buffs.Pets;
using Redemption.Projectiles.Pets;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class OcciesCollar : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Occie's Collar");
            // Tooltip.SetDefault("Summons Occie, Octavia's cat, to follow you");

            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<Occie>(), BuffType<OcciePetBuff>());
            Item.width = 36;
            Item.height = 22;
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