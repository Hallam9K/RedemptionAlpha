using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Vorti
{
    [AutoloadEquip(EquipType.Legs)]
    public class VortiPants : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Legs.Sets.HidesBottomSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
            ArmorIDs.Legs.Sets.IncompatibleWithFrogLeg[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs)] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 18;
        }
        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += .35f;
            player.GetDamage<MagicDamageClass>() += .25f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<GildedStar>(), 8)
                .AddIngredient(ItemID.Silk, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}