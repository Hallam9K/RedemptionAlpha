using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CruxCardTemplar : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemHoly[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            SpiritTypes = new int[1] { NPCType<AnglonTemplar_SS>() };
            SoulCost = 30;
            SpiritHealth = new int[1] { 8000 };
            SpiritDefense = new int[1] { 80 };
            SpiritDamage = new int[1] { 600 };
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
                NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y, 0);
            }
        }
    }
}