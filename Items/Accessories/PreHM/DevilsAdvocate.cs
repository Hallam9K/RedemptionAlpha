using Redemption.Buffs.Pets;
using Redemption.Projectiles.Pets;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class DevilsAdvocate : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Devil's Advocate");
            // Tooltip.SetDefault("Summons a tiny angel and devil to follow you");

            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<AngelErhan_Proj>(), BuffType<ErhanPetBuff>());
            Item.width = 36;
            Item.height = 28;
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