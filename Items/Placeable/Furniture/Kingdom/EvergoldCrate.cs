using Redemption.Items.Accessories.HM;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Rarities;
using Redemption.Tiles.Furniture.Kingdom;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Kingdom
{
    public class EvergoldCrate : ModItem
    {
        public override void SetStaticDefaults()
        {
            // Tooltip.SetDefault("{$CommonItemTooltip.RightClickToOpen}");
            ItemID.Sets.IsFishingCrate[Type] = true;
            ItemID.Sets.IsFishingCrateHardmode[Type] = true;
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<EvergoldCrateTile>());
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
        }
        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.Crates;
        }
        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            var entitySource = player.GetSource_OpenItem(Type);
            int[] PrimaryLoot = new int[] { ItemType<ClockworkDrillSpear>(), ItemType<EvergoldPistol>(), ItemType<CogworkGauche>(), ItemType<ClockworkSpringbot>(), ItemType<SilverwoodScepter>(), ItemType<CrackedDrillHead>(), ItemType<EmeraldPendant>(), ItemType<EvergoldPauldron>(), ItemType<AncientCommanderStaff>(), ItemType<ClockworkSword>() };
            int[] Wands = new int[] { ItemType<LivingSilverwoodWand>(), ItemType<LivingSilverwoodWand2>(), ItemType<LivingSilverwoodLeafWand>() };
            int[] BarLoot = new int[] { ItemType<AncientAlloy>(), ItemType<EvergoldOre>() };
            int[] PotionLoot = new int[] { ItemType<MantlePotion>(), ItemType<CharismaPotion>(), ItemType<SoulStealerPotion>(), ItemType<AscensionPotion>(), ItemID.LuckPotionGreater, ItemID.FishingPotion, ItemID.LifeforcePotion, ItemID.WrathPotion, ItemID.BuilderPotion };
            int[] PotionLoot2 = new int[] { ItemID.SuperHealingPotion, ItemID.SuperManaPotion };
            int[] BaitLoot = new int[] { ItemID.JourneymanBait, ItemID.MasterBait };

            player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PrimaryLoot));

            if (!Main.rand.NextBool(3))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, Wands));

            if (Main.rand.NextBool(6))
            {
                if (Main.rand.NextBool(10))
                    player.QuickSpawnItem(entitySource, ItemType<ToxicAngel>(), Main.rand.Next(1, 4));
                else
                    player.QuickSpawnItem(entitySource, ItemType<PaleBrittlecap>(), Main.rand.Next(1, 4));
            }
            if (Main.rand.NextBool(6))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, BarLoot), Main.rand.Next(8, 21));
            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PotionLoot), Main.rand.Next(2, 5));
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PotionLoot2), Main.rand.Next(5, 18));
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, BaitLoot), Main.rand.Next(2, 7));
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, ItemType<EvergoldDagger>(), Main.rand.Next(25, 50));
            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, ItemID.GoldCoin, Main.rand.Next(5, 13));
        }
    }
}