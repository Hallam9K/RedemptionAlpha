using Redemption.Buffs.Pets;
using Redemption.Projectiles.Pets;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class GildedBonnet : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<GildedBonnet2>();
        }
        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<NebPet_Proj>(), BuffType<NebPetBuff>());
            Item.width = 38;
            Item.height = 34;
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
    public class GildedBonnet2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<GildedBonnet>();
        }
        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<NebPet2_Proj>(), BuffType<NebPetBuff2>());
            Item.width = 38;
            Item.height = 34;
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