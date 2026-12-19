using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Furniture.Misc;
using Redemption.Items.Placeable.Furniture.Paintings;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.HM.Summon;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.Items.Quest
{
    public class RagnosGoodieBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 28;
            Item.height = 28;
            Item.rare = ItemRarityID.LightRed;
        }
        public override bool CanRightClick()
        {
            return true;
        }
        public override void RightClick(Player player)
        {
            var entitySource = player.GetSource_OpenItem(Type);

            WeightedRandom<int> loot = new(Main.rand);
            loot.Add(ItemID.Binoculars);
            loot.Add(ItemID.Aglet);
            loot.Add(ItemID.Compass);
            loot.Add(ItemID.DepthMeter);
            loot.Add(ItemType<GildedSeaEmblem>());
            loot.Add(ItemType<LeatherSheath>());
            loot.Add(ItemType<ShellNecklace>());
            loot.Add(ItemType<SeaAngelStaff>());
            loot.Add(ItemID.ArmorBracing, .4f);
            loot.Add(ItemID.CountercurseMantra, .4f);
            loot.Add(ItemID.MedicatedBandage, .4f);
            loot.Add(ItemID.ThePlan, .4f);

            WeightedRandom<int> materialLoot = new(Main.rand);
            materialLoot.Add(ItemType<Archcloth>());
            materialLoot.Add(ItemID.DarkShard, .6f);
            materialLoot.Add(ItemID.LightShard, .6f);
            materialLoot.Add(ItemID.FrostCore, .3f);
            materialLoot.Add(ItemID.AncientBattleArmorMaterial, .3f);

            WeightedRandom<int> paintingLoot = new(Main.rand);
            paintingLoot.Add(ItemType<WardenPainting>());
            paintingLoot.Add(ItemType<SkeletonGuardianPainting>());
            paintingLoot.Add(ItemType<MudGuardianPainting>());
            paintingLoot.Add(ItemType<AkkaPainting>());
            paintingLoot.Add(ItemType<HamPatPainting>(), .4);
            paintingLoot.Add(ItemType<TiedBoiPainting>(), .4);
            paintingLoot.Add(ItemType<UkkoPainting>());
            paintingLoot.Add(ItemType<EternalStrugglePainting>());
            paintingLoot.Add(ItemType<GardenOfGracePainting>());
            paintingLoot.Add(ItemType<LeviPainting>());
            paintingLoot.Add(ItemType<FoolOsakaPainting>(), .7f);
            paintingLoot.Add(ItemType<UglyCatPainting>(), .3f);

            int[] PotionLoot = new int[] { ItemID.BuilderPotion, ItemID.CalmingPotion, ItemID.IronskinPotion, ItemID.LuckPotion, ItemID.MiningPotion, ItemType<DruidEssence>() };
            int[] PotionLoot2 = new int[] { ItemID.HealingPotion, ItemID.ManaPotion, ItemID.RestorationPotion };

            player.QuickSpawnItem(entitySource, paintingLoot);
            player.QuickSpawnItem(entitySource, loot);
            if (Main.rand.NextBool(2))
                player.QuickSpawnItem(entitySource, materialLoot, Main.rand.Next(1, 3));

            if (Main.rand.NextBool(4))
                player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PotionLoot), Main.rand.Next(1, 3));
            player.QuickSpawnItem(entitySource, Utils.Next(Main.rand, PotionLoot2), Main.rand.Next(2, 7));
            player.QuickSpawnItem(entitySource, ItemID.SilverCoin, Main.rand.Next(10, 51));
        }
    }
}