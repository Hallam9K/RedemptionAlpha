using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Donator.Uncon
{
    [AutoloadEquip(EquipType.Body)]
    public class UnconBody2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Dominator Suit (Skinless)");
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 20;
            Item.value = Item.buyPrice(0, 0, 5, 0);
            Item.vanity = true;
            Item.rare = RarityType<DonatorRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<UnconBody>())
                .Register();
        }
    }
    [AutoloadEquip(EquipType.Head)]
    public class UnconHead2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Dominator Visage (Skinless)");
            Item.ResearchUnlockCount = 1;
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 34;
            Item.value = Item.buyPrice(0, 0, 5, 0);
            Item.vanity = true;
            Item.rare = RarityType<DonatorRarity>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<UnconHead>())
                .Register();
        }
    }
    [AutoloadEquip(EquipType.Legs)]
    public class UnconLegs2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 16;
            Item.value = Item.buyPrice(0, 0, 5, 0);
            Item.vanity = true;
            Item.rare = RarityType<DonatorRarity>();
        }
        public override void SetMatch(bool male, ref int equipSlot, ref bool robes)
        {
            if (male) equipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
            if (!male) equipSlot = Redemption.unconFemLeg2ID;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<UnconLegs>())
                .Register();
        }
    }
}
