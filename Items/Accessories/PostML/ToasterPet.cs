using Redemption.Buffs.Pets;
using Redemption.Projectiles.Pets;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class ToasterPet : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Household Heatray");
            /* Tooltip.SetDefault("Summons a toaster to follow you" +
                "\n'Remember, all toasters toast toast!'"); */
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<ToasterPet_Proj>(), BuffType<ToasterPetBuff>());
            Item.width = 20;
            Item.height = 20;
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