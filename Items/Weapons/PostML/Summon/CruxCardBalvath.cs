using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CruxCardBalvath : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            Infernal = true;
            SpiritTypes = new int[1] { NPCType<Balvath_SS>() };
            SoulCost = 30;
            SpiritHealth = new int[1] { 12500 };
            SpiritDefense = new int[1] { 140 };
            SpiritDamage = new int[1] { 960 };
            Item.knockBack = 4.5f;
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 8, 88, 0);
            Item.Redemption().CanSwordClash = true;
            Item.Redemption().TechnicallySlash = true;
        }
        public override void SpawnSpirits(Player player)
        {
            for (int i = 0; i < 3; i++)
            {
                NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y - 10, 0);
            }
        }
    }
}