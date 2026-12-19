using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.HM.Summon
{
    public class CruxCardSunkenCaptain : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemWater[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            SpiritTypes = new int[1] { NPCType<SunkenCaptain_SS>() };
            SoulCost = 18;
            //MoveCost = 1;
            SpiritHealth = new int[1] { 1500 };
            SpiritDefense = new int[1] { 0 };
            SpiritDamage = new int[1] { 66 };
            Item.knockBack = 4;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4, 33, 0);
        }
        public override void SpawnSpirits(Player player)
        {
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y, 0);
        }
    }
}