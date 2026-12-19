using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Rarities;
using Terraria;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class CruxCardPicket : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemEarth[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            SpiritTypes = new int[2] { NPCType<KeepGuardian_SS>(), NPCType<KeepPicket_SS>() };
            SoulCost = 35;
            SpiritHealth = new int[2] { 76000, 21000 };
            SpiritDefense = new int[2] { 180, 70 };
            SpiritDamage = new int[2] { 1100, 800 };
            Item.knockBack = 9f;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(0, 9, 99, 0);
            Item.Redemption().CanSwordClash = true;
            Item.Redemption().TechnicallySlash = true;

            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BrokenArmorDebuff>());
        }
        public override void SpawnSpirits(Player player)
        {
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 0);
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 1);
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 1);
        }
    }
}