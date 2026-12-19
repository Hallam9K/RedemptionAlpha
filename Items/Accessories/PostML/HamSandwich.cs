using Redemption.Buffs.Pets;
using Redemption.Projectiles.Pets;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class HamSandwich : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Ham Sandwich");
            /* Tooltip.SetDefault("'Unleash doomsday upon this fragile universe'" +
                "\nSummons !!??"); */
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<StrangeSkull>();
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<HalPet>(), BuffType<HalPetBuff>());
            Item.width = 24;
            Item.height = 20;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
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