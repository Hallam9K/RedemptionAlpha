using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Furniture.Misc;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Summon.ShadestoneShackle;
using Redemption.Tiles.Furniture.Shade;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Furniture.Shade
{
    public class ShadestoneCrate : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Shadestone Crate");
            // Tooltip.SetDefault("{$CommonItemTooltip.RightClickToOpen}");
            Item.ResearchUnlockCount = 5;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<ShadestoneCrateTile>(), 0);
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Blue;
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

            int[] ChestLoot2 = new int[] {
                ItemID.MiningPotion, ItemID.BattlePotion, ItemType<LurkingKetredPotion>(), ItemID.InvisibilityPotion, ItemID.EndurancePotion, ItemID.WrathPotion, ItemType<InsulatiumPotion>(), ItemType<ChakrogAnglerPotion>(), };
            int[] ChestLoot1 = new int[]
            { ItemType<SoulScroll>(), ItemType<MaskOfGrief>(), ItemType<StatuetteOfFaith>(), ItemType<ManiacsLantern>(), ItemType<CageFlail>(), ItemType<SoulCandles>(), ItemType<VesselDagger>(), ItemType<ShadestoneShackle>() };

            int[] PotionLoot2 = new int[] { ItemID.SuperHealingPotion, ItemID.SuperManaPotion };
            int[] BaitLoot = new int[] { ItemID.JourneymanBait, ItemID.MasterBait };

            player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, ChestLoot1));
            player.QuickSpawnItem(entitySource, ItemType<Shadesoul>(), Main.rand.Next(1, 4));

            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, ChestLoot2), Main.rand.Next(2, 5));
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PotionLoot2), Main.rand.Next(5, 18));
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, BaitLoot), Main.rand.Next(2, 7));
            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, ItemID.GoldCoin, Main.rand.Next(8, 19));
        }
    }
}