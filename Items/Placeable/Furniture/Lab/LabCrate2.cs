using Redemption.Items.Accessories.HM;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Lore;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.HM.Ranged;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.Items.Weapons.HM.Summon;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Tiles.Furniture.Lab;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Lab
{
    public class LabCrate2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Reinforced Laboratory Crate");
            // Tooltip.SetDefault("{$CommonItemTooltip.RightClickToOpen}");
            ItemID.Sets.IsFishingCrate[Type] = true;
            ItemID.Sets.IsFishingCrateHardmode[Type] = true;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<LabCrate>();
            Item.ResearchUnlockCount = 5;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<LabCrate2Tile>(), 0);
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Lime;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.Crates;
        }
        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            var entitySource = player.GetSource_OpenItem(Type);
            int[] LabChestLoot = new int[] { ItemType<GasMask>(), ItemType<Holoshield>(), ItemType<PrototypeAtomRifle>(), ItemType<MiniWarhead>(), ItemType<GravityHammer>(), ItemType<DroneDeployer>(),  ItemType<TeslaGenerator>(), ItemType<LightningRod>(), ItemType<HoloWrench>() };
            int[] LabChestLoot4 = new int[] { ItemType<HazmatSuit>(), ItemType<MysteriousXenomiteFragment>(), ItemType<EmptyMutagen>(), ItemType<Hacksaw>(), ItemType<DepletedCrossbow>(), ItemType<TeslaCoil>(), ItemType<Criticade>(), ItemType<OpenFacedDefibrillator>() };
            int[] FloppyDiskLoot = new int[]
            {
                ItemType<FloppyDisk1>(),
                ItemType<FloppyDisk3>(),
                ItemType<FloppyDisk3_1>(),
                ItemType<FloppyDisk5>(),
                ItemType<FloppyDisk5_1>(),
                ItemType<FloppyDisk5_2>(),
                ItemType<FloppyDisk5_3>()
            };
            int[] LabChestLoot2 = new int[]
            {
                ItemType<ScrapMetal>(),
                ItemType<AIChip>(),
                ItemType<Capacitor>(),
                ItemType<Plating>(),
                ItemType<RawXenium>()
            };
            int[] LabChestLoot3 = new int[]
            {
                ItemType<XenomiteShard>(),
                ItemID.LunarOre,
                ItemType<Uranium>(),
                ItemType<Plutonium>()
            };
            int[] LabChestLoot5 = new int[]
            {
                ItemType<TerraBombaTail>(),
                ItemType<TerraBombaCore>(),
                ItemType<TerraBombaNose>()
            };
            int[] OreLoot = new int[] { ItemID.CobaltOre, ItemID.PalladiumOre, ItemID.MythrilOre, ItemID.OrichalcumOre, ItemID.AdamantiteOre, ItemID.TitaniumOre };
            int[] BarLoot = new int[] { ItemID.CobaltBar, ItemID.PalladiumBar, ItemID.MythrilBar, ItemID.OrichalcumBar, ItemID.AdamantiteBar, ItemID.TitaniumBar };
            int[] PotionLoot = new int[] { ItemID.ObsidianSkinPotion, ItemID.SpelunkerPotion, ItemID.HunterPotion, ItemID.GravitationPotion, ItemID.MiningPotion, ItemID.HeartreachPotion };
            int[] PotionLoot2 = new int[] { ItemID.SuperHealingPotion, ItemID.SuperManaPotion };
            int[] BaitLoot = new int[] { ItemID.JourneymanBait, ItemID.MasterBait };
            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, LabChestLoot));
            else
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, LabChestLoot4));
            player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, LabChestLoot2), Main.rand.Next(1, 3));
            player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, LabChestLoot3), Main.rand.Next(8, 12));

            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, FloppyDiskLoot));
            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, Utils.Next(WorldGen.genRand, LabChestLoot5));

            if (Main.rand.NextBool(14))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, OreLoot), Main.rand.Next(30, 50));
            if (Main.rand.NextBool(6))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, BarLoot), Main.rand.Next(8, 21));
            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PotionLoot), Main.rand.Next(2, 5));
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PotionLoot2), Main.rand.Next(5, 18));
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, BaitLoot), Main.rand.Next(2, 7));
            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, ItemID.GoldCoin, Main.rand.Next(8, 19));
        }
    }
}
