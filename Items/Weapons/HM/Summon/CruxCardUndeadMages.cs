using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.HM.Summon
{
    public class CruxCardUndeadMages : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemFire[Type] = true;
            ElementID.ItemNature[Type] = true;
            ElementID.ItemHoly[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            SpiritTypes = new int[2] { NPCType<MoonflareSkeleton_SS>(), NPCType<CorpseWalkerPriest_SS>() };
            SoulCost = 20;
            //MoveCost = 4;
            SpiritHealth = new int[2] { 237, 198 };
            SpiritDefense = new int[2] { 27, 24 };
            SpiritDamage = new int[2] { 72, 72 };
            Item.knockBack = 9;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 3, 99, 0);
        }
        public override void SpawnSpirits(Player player)
        {
            for (int i = 0; i < 3; i++)
            {
                NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y, 0);
            }
            for (int i = 0; i < 3; i++)
            {
                NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y, 1);
            }
        }
    }
}