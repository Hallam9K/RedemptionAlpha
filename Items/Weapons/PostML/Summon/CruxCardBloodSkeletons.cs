using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CruxCardBloodSkeletons : BaseCruxCard
    {
        public override void SafeSetDefaults()
        {
            SpiritTypes = new int[2] { NPCType<BloodSkeleton_SS>(), NPCType<BloodAmalgam_SS>() };
            SoulCost = 35;
            //MoveCost = 5;
            SpiritHealth = new int[2] { 5600, 18000 };
            SpiritDefense = new int[2] { 90, 120 };
            SpiritDamage = new int[2] { 800, 1800 };
            Item.knockBack = 8;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 9, 99, 0);
        }
        public override void SpawnSpirits(Player player)
        {
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 0);
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 0);
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 1);
        }
    }
}