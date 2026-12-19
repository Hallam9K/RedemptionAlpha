using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Vorti
{
    [AutoloadEquip(EquipType.Body)]
    public class VortiRobes : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.HidesArms[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = true;
            ArmorIDs.Body.Sets.HidesTopSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = true;
            ArmorIDs.Body.Sets.HidesBottomSkin[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = true;
            ArmorIDs.Body.Sets.IncludedCapeBack[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.vortiCapeID;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body)] = Redemption.vortiCapeID;
        }
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 30;
            Item.value = Item.sellPrice(0, 7, 95, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 20;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MagicDamageClass>() += .12f;
            player.GetCritChance<MagicDamageClass>() += 12;
            player.manaCost *= .8f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<GildedStar>(), 10)
                .AddIngredient(ItemID.Silk, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}