using Redemption.BaseExtension;
using Redemption.Buffs.Pets;
using Redemption.Projectiles.Pets;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class VagrantsLantern : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ProjectileType<VagrantsLanternPet>(), BuffType<VagrantsLanternPetBuff>());
            Item.rare = ItemRarityID.Green;
            Item.holdStyle = ItemHoldStyleID.HoldLamp;
            Item.width = 22;
            Item.height = 34;
            Item.value = Item.sellPrice(silver: 25);
        }
        public override void HoldItem(Player player)
        {
            if (player.ownedProjectileCounts[Item.shoot] > 0)
            {
                Item.holdStyle = ItemHoldStyleID.None;
                return;
            }
            Item.holdStyle = ItemHoldStyleID.HoldLamp;

            player.RedemptionPlayerBuff().vagrantsLantern = true;

            Vector2 position = player.RotatedRelativePoint(new Vector2(player.itemLocation.X + 12f * player.direction + player.velocity.X, player.itemLocation.Y - 14f + player.velocity.Y), true);

            Lighting.AddLight(position, .5f, .3f, .2f);
        }
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, .5f, .3f, .2f);
        }
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            if (player.whoAmI == Main.myPlayer && player.itemTime == 0)
                player.AddBuff(Item.buffType, 3600);
        }
    }
}