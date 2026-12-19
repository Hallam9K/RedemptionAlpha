using Redemption.Buffs;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Potions
{
    public class DevilCake : ModItem
    {
        public override void SetStaticDefaults()
        {
            /* Tooltip.SetDefault("Massive improvements to all stats" +
                "\n'Fluffy'"); */
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(int.MaxValue, 3));
            ItemID.Sets.FoodParticleColors[Item.type] = new Color[3] {
                new Color(196, 146, 114),
                new Color(118, 75, 70),
                new Color(66, 50, 52)
            };
            ItemID.Sets.IsFood[Type] = true;
            Item.ResearchUnlockCount = 5;
        }

        public override void SetDefaults()
        {
            Item.DefaultToFood(40, 42, BuffType<WellFed4>(), 28800);
            Item.value = 120;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<TurquoiseRarity>();
        }
    }
}