using Redemption.Buffs;
using Redemption.Globals;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Potions
{
    public class DeviousStew : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS, ElementID.ShadowS);
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 30;
            Item.useTurn = true;
            Item.maxStack = 1;
            Item.healLife = 80;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3;
            Item.consumable = false;
            Item.potion = true;
            //Item.buffType = BuffType<DeviousStewBuff>();
            //Item.buffTime = 1800;
            Item.value = Item.sellPrice(0, 0, 40, 0);
            Item.rare = ItemRarityID.Green;
        }
        public override bool? UseItem(Player player)
        {
            player.AddBuff(BuffType<DeviousStewBuff>(), 1800);
            return base.UseItem(player);
        }
        public override bool ConsumeItem(Player player) => false;
    }
}