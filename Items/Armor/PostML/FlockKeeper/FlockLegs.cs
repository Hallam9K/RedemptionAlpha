using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.FlockKeeper
{
    [AutoloadEquip(EquipType.Legs)]
    public class FlockLegs : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 16;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 15;
        }
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed *= 1.3f;
            player.maxMinions += 2;
            player.GetDamage(DamageClass.Summon) += .25f;
        }
    }
}