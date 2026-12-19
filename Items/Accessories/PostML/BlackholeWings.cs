using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    [AutoloadEquip(EquipType.Wings)]
	public class BlackholeWings : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.CelestialS, ElementID.ShadowS);
        public override void SetStaticDefaults()
        {
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(180, 9f, 2.5f);
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<CreationWings>();
        }
        public override void SetDefaults()
		{
			Item.width = 30;
            Item.height = 26;
            Item.value = Item.sellPrice(0, 8);
            Item.rare = ItemRarityID.Red;
            Item.accessory = true;
        }
        public override bool WingUpdate(Player player, bool inUse)
        {
            if (inUse)
            {
                Dust.NewDust(new Vector2(player.position.X + (-24 * player.direction), player.position.Y), player.width, player.height, DustID.OrangeTorch, Scale: 1);
            }
            return false;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Celestial] += 0.1f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Shadow] += 0.1f;
            player.wingTimeMax = 180;
		}
		public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
			ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
		{
			ascentWhenFalling = 0.85f;
			ascentWhenRising = 0.15f;
			maxCanAscendMultiplier = 1f;
			maxAscentMultiplier = 3f;
			constantAscend = 0.135f;
		}
        public override void AddRecipes()
        {
            CreateRecipe()
				.AddIngredient(ItemType<BlackholeFragment>(), 14)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}