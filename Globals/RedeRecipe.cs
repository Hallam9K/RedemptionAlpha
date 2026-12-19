using Redemption.Items.Accessories.HM;
using Redemption.Items.Critters;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Furniture.Kingdom;
using Redemption.Items.Placeable.Furniture.Misc;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.PreHM.Ranged;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Globals
{
    public class RedeRecipe : ModSystem
    {
        public static RecipeGroup ChickenRecipeGroup;
        public static RecipeGroup GoldRecipeGroup;
        public static RecipeGroup SilverRecipeGroup;
        public static RecipeGroup CopperRecipeGroup;
        public static RecipeGroup GathicStoneRecipeGroup;
        public static RecipeGroup HazmatSuitRecipeGroup;
        public static RecipeGroup PlantRecipeGroup;
        public static RecipeGroup TorchRecipeGroup;
        public static RecipeGroup StoneRecipeGroup;
        public static RecipeGroup StainedGlassRecipeGroup;

        public override void Unload()
        {
            ChickenRecipeGroup = null;
            GoldRecipeGroup = null;
            SilverRecipeGroup = null;
            CopperRecipeGroup = null;
            GathicStoneRecipeGroup = null;
            HazmatSuitRecipeGroup = null;
            PlantRecipeGroup = null;
            TorchRecipeGroup = null;
            StoneRecipeGroup = null;
            StainedGlassRecipeGroup = null;
        }

        public override void AddRecipeGroups()
        {
            ChickenRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemType<ChickenItem>())}", ItemType<ChickenItem>(), ItemType<RedChickenItem>(), ItemType<LeghornChickenItem>(), ItemType<BlackChickenItem>());
            RecipeGroup.RegisterGroup("Redemption:Chickens", ChickenRecipeGroup);

            GoldRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.GoldBar)}", ItemID.GoldBar, ItemID.PlatinumBar);
            RecipeGroup.RegisterGroup("Redemption:GoldBar", GoldRecipeGroup);

            SilverRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.SilverBar)}", ItemID.SilverBar, ItemID.TungstenBar);
            RecipeGroup.RegisterGroup("Redemption:SilverBar", SilverRecipeGroup);

            CopperRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.CopperBar)}", ItemID.CopperBar, ItemID.TinBar);
            RecipeGroup.RegisterGroup("Redemption:CopperBar", CopperRecipeGroup);

            GathicStoneRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemType<GathicStone>())}", ItemType<GathicStone>(), ItemType<GathicGladestone>(), ItemType<GathicStoneBrick>(), ItemType<GathicGladestoneBrick>());
            RecipeGroup.RegisterGroup("Redemption:GathicStone", GathicStoneRecipeGroup);

            HazmatSuitRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemType<HazmatSuit>())}", ItemType<HazmatSuit>(), ItemType<HazmatSuit2>(), ItemType<HazmatSuit3>());
            RecipeGroup.RegisterGroup("Redemption:HazmatSuits", HazmatSuitRecipeGroup);

            PlantRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Mod.GetLocalization("GenericTerms.Words.Herb")}", ItemID.Daybloom, ItemID.Waterleaf, ItemID.Blinkroot, ItemID.Deathweed, ItemID.Fireblossom, ItemID.Moonglow, ItemID.Shiverthorn, ItemType<Nightshade>());
            RecipeGroup.RegisterGroup("Redemption:Plants", PlantRecipeGroup);

            TorchRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.Torch)}", ItemID.Torch, ItemID.BlueTorch, ItemID.BoneTorch, ItemID.CoralTorch, ItemID.CorruptTorch, ItemID.CrimsonTorch, ItemID.CursedTorch, ItemID.DemonTorch, ItemID.DesertTorch, ItemID.GreenTorch, ItemID.HallowedTorch, ItemID.IceTorch, ItemID.IchorTorch, ItemID.JungleTorch, ItemID.OrangeTorch, ItemID.PinkTorch, ItemID.PurpleTorch, ItemID.RainbowTorch, ItemID.RedTorch, ItemID.UltrabrightTorch, ItemID.WhiteTorch, ItemID.YellowTorch, ItemType<WastelandTorch>(), ItemType<KingdomTorch>());
            RecipeGroup.RegisterGroup("Redemption:Torches", TorchRecipeGroup);

            StoneRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.StoneBlock)}", ItemID.StoneBlock, ItemType<IrradiatedStone>());
            RecipeGroup.RegisterGroup("Redemption:Stones", StoneRecipeGroup);

            StainedGlassRecipeGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.MulticoloredStainedGlass)}", ItemID.BlueStainedGlass, ItemID.GreenStainedGlass, ItemID.MulticoloredStainedGlass, ItemID.OrangeStainedGlass, ItemID.PurpleStainedGlass, ItemID.RedStainedGlass, ItemID.YellowStainedGlass);
            RecipeGroup.RegisterGroup("Redemption:StainedGlass", StainedGlassRecipeGroup);

            RecipeGroup.RegisterGroup("Fruit", new RecipeGroup(null, ItemType<Olives>(), ItemType<ClockworkOrange>(), ItemType<Groundcherry>(), ItemType<Avocado>()));
            RecipeGroup.RegisterGroup("Sand", new RecipeGroup(null, ItemType<IrradiatedSand>(), ItemType<IrradiatedHardenedSand>()));
            RecipeGroup.RegisterGroup("Snails", new RecipeGroup(null, ItemType<JohnSnailItem>(), ItemType<AntiJohnSnailItem>(), ItemType<SlateShell>()));
            RecipeGroup.RegisterGroup("Wood", new RecipeGroup(null, ItemType<ElderWood>(), ItemType<PetrifiedWood>(), ItemType<Silverwood>(), ItemType<Onyxwood>()));
            RecipeGroup.RegisterGroup("Butterflies", new RecipeGroup(null, ItemType<GhostwingItem>()));
        }
        public override void PostAddRecipes()
        {
            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe recipe = Main.recipe[i];
                if (recipe.Disabled)
                    continue;

                if (recipe.HasResult(ItemID.Zenith))
                    recipe.AddIngredient<GildedStar>(10);
                if (recipe.HasIngredient(ItemID.StoneBlock) && !recipe.HasResult(ItemID.StoneWall))
                    recipe.acceptedGroups.Add(StoneRecipeGroup.RegisteredId);
            }

            // End of the mod loading process
            Redemption.Instance.IsModLoading = false;
        }
        public override void AddRecipes()
        {
            Recipe.Create(ItemID.GreenDye)
                .AddIngredient<TreeBugShell>()
                .AddTile(TileID.DyeVat)
                .Register();

            Recipe.Create(ItemID.CyanDye)
                .AddIngredient<CoastScarabShell>()
                .AddTile(TileID.DyeVat)
                .Register();

            Recipe.Create(ItemID.ReflectiveGoldDye)
                .AddIngredient<SilverwoodShrub>()
                .AddTile(TileID.DyeVat)
                .Register();

            Recipe.Create(ItemID.ReflectiveSilverDye)
                .AddIngredient<SilverwoodShrub2>()
                .AddTile(TileID.DyeVat)
                .Register();

            Recipe.Create(ItemID.BlackInk)
                .AddIngredient<InkEelItem>()
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.Escargot)
                .AddIngredient<JohnSnailItem>()
                .AddTile(TileID.CookingPots)
                .Register();

            Recipe.Create(ItemID.RottenEgg, 15)
                .AddIngredient<ChickenEgg>(15)
                .AddIngredient(ItemID.VilePowder)
                .AddTile(TileID.WorkBenches)
                .AddDecraftCondition(Condition.CrimsonWorld)
                .Register();
            Recipe.Create(ItemID.RottenEgg, 15)
                .AddIngredient<ChickenEgg>(15)
                .AddIngredient(ItemID.ViciousPowder)
                .AddTile(TileID.WorkBenches)
                .AddDecraftCondition(Condition.CorruptWorld)
                .Register();

            Recipe.Create(ItemID.BunnyStew)
                .AddIngredient<HazmatBunnyItem>()
                .AddTile(TileID.CookingPots)
                .DisableDecraft()
                .Register();

            Recipe.Create(ItemID.DryadCoverings)
                .AddIngredient(ItemID.Vine, 6)
                .AddTile(TileID.Loom)
                .Register();
            Recipe.Create(ItemID.DryadLoincloth)
                .AddIngredient(ItemID.Vine, 4)
                .AddTile(TileID.Loom)
                .Register();

            Recipe.Create(ItemID.NightOwlPotion)
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient<Nightshade>()
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.InvisibilityPotion, 3)
                .AddIngredient(ItemID.BottledWater, 3)
                .AddIngredient<GhostCrab>()
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.CalmingPotion, 3)
                .AddIngredient(ItemID.BottledWater, 3)
                .AddIngredient<GhostCrab>()
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.EndurancePotion, 2)
                .AddIngredient(ItemID.BottledWater, 2)
                .AddIngredient<Boulderslate>()
                .AddIngredient(ItemID.Blinkroot)
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.GravitationPotion, 3)
                .AddIngredient(ItemID.BottledWater, 3)
                .AddIngredient<StormShrimp>()
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.HunterPotion, 3)
                .AddIngredient(ItemID.BottledWater, 3)
                .AddIngredient<StormShrimp>()
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.MiningPotion)
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient<SlateShell>()
                .AddIngredient(ItemID.Blinkroot)
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.TitanPotion, 2)
                .AddIngredient(ItemID.BottledWater, 2)
                .AddIngredient<Boulderslate>()
                .AddIngredient(ItemID.Deathweed)
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.SpelunkerPotion)
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient<SlateShell>()
                .AddIngredient(ItemID.Moonglow)
                .AddTile(TileID.Bottles)
                .Register();

            Recipe.Create(ItemID.SlimeStaff)
                .AddIngredient<ElderWood>(12)
                .AddIngredient(ItemID.Gel, 25)
                .AddTile(TileID.Anvils)
                .Register();

            Recipe.Create(ItemID.WoodenArrow, 25)
                .AddIngredient<ElderWood>()
                .AddRecipeGroup(GathicStoneRecipeGroup)
                .AddTile(TileID.WorkBenches)
                .Register();

            Recipe.Create(ItemID.ThrowingKnife, 33)
                .AddIngredient<GraveSteelAlloy>()
                .AddRecipeGroup(RecipeGroupID.Wood)
                .AddTile(TileID.Anvils)
                .Register();

            Recipe.Create(ItemID.ChainKnife)
                .AddIngredient<GraveSteelAlloy>(9)
                .AddIngredient(ItemID.Chain, 3)
                .AddCondition(Condition.NotRemixWorld)
                .AddTile(TileID.Anvils)
                .Register();

            Recipe.Create(ItemID.KOCannon)
                .AddIngredient<GraveSteelAlloy>(9)
                .AddIngredient(ItemID.Chain, 3)
                .AddCondition(Condition.RemixWorld)
                .AddTile(TileID.Anvils)
                .Register();

            Recipe.Create(ItemID.AncientChisel)
                .AddIngredient<GraveSteelAlloy>(4)
                .AddIngredient<ElderWood>(20)
                .AddTile(TileID.Anvils)
                .Register();

            Recipe.Create(ItemID.Marrow)
                .AddIngredient(ItemID.Bone, 20)
                .AddIngredient<GraveSteelAlloy>(10)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            Recipe.Create(ItemID.HerbBag)
                .AddIngredient(ItemID.Leather, 4)
                .AddIngredient<PlantMatter>(20)
                .AddTile(TileID.WorkBenches)
                .Register();

            Recipe.Create(ItemID.Bone, 2)
                .AddIngredient<BoneSpiderItem>()
                .AddTile(TileID.BoneWelder)
                .Register();

            Recipe.Create(ItemID.CookedFish)
                .AddIngredient<BloatedTrout>()
                .AddTile(TileID.CookingPots)
                .DisableDecraft()
                .Register();

            Recipe.Create(ItemID.CookedFish)
                .AddIngredient<CragfishItem>()
                .AddTile(TileID.CookingPots)
                .DisableDecraft()
                .Register();

            Recipe.Create(ItemID.SeafoodDinner)
                .AddIngredient<GhostCrab>()
                .AddTile(TileID.CookingPots)
                .DisableDecraft()
                .Register();

            Recipe.Create(ItemID.CookedShrimp)
                .AddIngredient<StormShrimp>()
                .AddTile(TileID.CookingPots)
                .DisableDecraft()
                .Register();

            Recipe.Create(ItemID.MudstoneBlock)
                .AddIngredient(ItemID.StoneBlock)
                .AddIngredient<IrradiatedMud>()
                .AddTile(TileID.Furnaces)
                .Register();

            Recipe.Create(ItemID.Snowball, 15)
                .AddIngredient<IrradiatedSnow>()
                .Register();

            Recipe.Create(ItemID.BananaDaiquiri)
                .AddIngredient(ItemID.Banana)
                .AddIngredient(ItemID.Bottle)
                .AddIngredient<IrradiatedSnow>()
                .AddTile(TileID.CookingPots)
                .Register();

            Recipe.Create(ItemID.SoulofLight)
                .AddIngredient<LostSoul>(5)
                .AddIngredient(ItemID.CrystalShard)
                .AddTile(TileID.CrystalBall)
                .Register();
            Recipe.Create(ItemID.SoulofNight)
                .AddIngredient<LostSoul>(5)
                .AddIngredient(ItemID.CursedFlame)
                .AddTile(TileID.CrystalBall)
                .Register();
            Recipe.Create(ItemID.SoulofNight)
                .AddIngredient<LostSoul>(5)
                .AddIngredient(ItemID.Ichor)
                .AddTile(TileID.CrystalBall)
                .Register();

            Recipe.Create(ItemID.AvengerEmblem)
                .AddIngredient<RitualistEmblem>()
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddIngredient(ItemID.SoulofSight, 5)
                .AddIngredient(ItemID.SoulofFright, 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // Living Furniture
            Recipe.Create(ItemID.LivingLoom)
                .AddIngredient(ItemType<LivingTwig>(), 50)
                .AddIngredient(ItemID.Vine, 3)
                .AddTile(TileID.Sawmill)
                .Register();
            Recipe.Create(ItemID.LivingWoodWand)
                .AddIngredient(ItemType<LivingTwig>(), 32)
                .AddIngredient(ItemID.Vine)
                .AddTile(TileID.LivingLoom)
                .Register();
            Recipe.Create(ItemID.LivingMahoganyWand)
                .AddIngredient(ItemType<LivingTwig>(), 32)
                .AddIngredient(ItemID.RichMahogany, 6)
                .AddIngredient(ItemID.Vine)
                .AddTile(TileID.LivingLoom)
                .Register();
            Recipe.Create(ItemID.LeafWand)
                .AddIngredient(ItemType<LivingTwig>(), 32)
                .AddIngredient(ItemID.Vine)
                .AddTile(TileID.LivingLoom)
                .Register();
            Recipe.Create(ItemID.LivingMahoganyLeafWand)
                .AddIngredient(ItemType<LivingTwig>(), 32)
                .AddIngredient(ItemID.RichMahogany, 6)
                .AddIngredient(ItemID.Vine)
                .AddTile(TileID.LivingLoom)
                .Register();
            Recipe.Create(ItemID.LivingLeafWall, 4)
                .AddIngredient(ItemType<LivingTwig>())
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodWall, 4)
                .AddIngredient(ItemType<LivingTwig>())
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodDoor)
                .AddIngredient(ItemType<LivingTwig>(), 6)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodChair)
                .AddIngredient(ItemType<LivingTwig>(), 4)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodTable)
                .AddIngredient(ItemType<LivingTwig>(), 8)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodPiano)
                .AddIngredient(ItemType<LivingTwig>(), 15)
                .AddIngredient(ItemID.Bone, 4)
                .AddIngredient(ItemID.Book)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodBookcase)
                .AddIngredient(ItemType<LivingTwig>(), 20)
                .AddIngredient(ItemID.Book, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodBed)
                .AddIngredient(ItemType<LivingTwig>(), 15)
                .AddIngredient(ItemID.Silk, 5)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodSofa)
                .AddIngredient(ItemType<LivingTwig>(), 5)
                .AddIngredient(ItemID.Silk, 2)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodBathtub)
                .AddIngredient(ItemType<LivingTwig>(), 14)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodLantern)
                .AddIngredient(ItemType<LivingTwig>(), 6)
                .AddIngredient(ItemID.Torch)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodLamp)
                .AddIngredient(ItemType<LivingTwig>(), 3)
                .AddIngredient(ItemID.Torch)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodCandle)
                .AddIngredient(ItemType<LivingTwig>(), 4)
                .AddIngredient(ItemID.Torch)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodChandelier)
                .AddIngredient(ItemType<LivingTwig>(), 4)
                .AddIngredient(ItemID.Torch, 4)
                .AddIngredient(ItemID.Chain)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodCandelabra)
                .AddIngredient(ItemType<LivingTwig>(), 5)
                .AddIngredient(ItemID.Torch, 3)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodWorkBench)
                .AddIngredient(ItemType<LivingTwig>(), 10)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodPlatform, 2)
                .AddIngredient(ItemType<LivingTwig>())
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodClock)
                .AddIngredient(ItemType<LivingTwig>(), 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 3)
                .AddIngredient(ItemID.Glass, 6)
                .AddTile(TileID.WorkBenches)
                .Register();
            Recipe.Create(ItemID.LivingWoodSink)
                .AddIngredient(ItemType<LivingTwig>(), 6)
                .AddIngredient(ItemID.WaterBucket)
                .AddTile(TileID.WorkBenches)
                .Register();
            // --------------------
        }
    }
}
