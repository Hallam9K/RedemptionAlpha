using Redemption.BaseExtension;
using Redemption.Items.Materials.PreHM;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PreHM.Devilish
{
    [AutoloadEquip(EquipType.Legs)]
    public class DevilishTreads : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 16;
            Item.value = Item.sellPrice(silver: 60);
            Item.rare = ItemRarityID.Orange;
            Item.defense = 7;
        }
        public override void UpdateEquip(Player player)
        {
            player.RedemptionPlayerBuff().statSpiritScale += .04f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ItemID.Bone, 3)
                .AddIngredient<LostSoul>(4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}