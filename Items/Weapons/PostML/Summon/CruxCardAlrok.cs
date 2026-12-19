using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Rarities;
using Terraria;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CruxCardAlrok : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            BossCard = true;
            SpiritTypes = new int[1] { NPCType<EmeraldKnight_SS>() };
            SoulCost = 45;
            //MoveCost = 2;
            SpiritHealth = new int[1] { 45000 };
            SpiritDefense = new int[1] { 78 };
            SpiritDamage = new int[1] { 1700 };
            Item.knockBack = 4.5f;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 9, 99, 0);
            Item.Redemption().CanSwordClash = true;
            Item.Redemption().TechnicallySlash = true;
        }
        public override void SpawnSpirits(Player player)
        {
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10);
        }
    }
}