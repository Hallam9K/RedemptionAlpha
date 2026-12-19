using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CruxCardTheCoffin : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemBlood[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            BossCard = true;
            SpiritTypes = new int[1] { NPCType<CoffinSkeleton_SS>() };
            SoulCost = 45;
            //MoveCost = 4;
            SpiritHealth = new int[1] { 82000 };
            SpiritDefense = new int[1] { 120 };
            SpiritDamage = new int[1] { 1700 };
            Item.knockBack = 4.5f;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 9, 99, 0);
        }
        public override void SpawnSpirits(Player player)
        {
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10);
        }
    }
}