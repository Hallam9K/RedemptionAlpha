using Redemption.Globals;
using Redemption.Items.Placeable.Tiles;
using Redemption.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class SlateShell : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
            ItemID.Sets.ExtractinatorMode[Item.type] = Item.type;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.value = Item.sellPrice(0, 0, 85, 0);
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = RarityType<KingdomRarity>();
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.consumable = true;
        }

        public override void ExtractinatorUse(int extractinatorBlockType, ref int resultType, ref int resultStack)
        {
            if (Main.rand.NextBool(40))
            {
                resultType = Main.rand.Next(3) switch
                {
                    1 => ItemID.BlackPearl,
                    2 => ItemID.WhitePearl,
                    _ => (int)ItemID.PinkPearl,
                };
                resultStack = 1;
                return;
            }
            if (Main.rand.NextBool(10))
            {
                resultType = ItemType<EvergoldOre>();
                resultStack = Main.rand.Next(1, 7);
                return;
            }
            if (Main.rand.NextBool(4) || !RedeBossDowned.downedAutomaton)
            {
                resultType = Main.rand.Next(6) switch
                {
                    1 => ItemID.Topaz,
                    2 => ItemID.Sapphire,
                    3 => ItemID.Emerald,
                    4 => ItemID.Ruby,
                    5 => ItemID.Diamond,
                    _ => (int)ItemID.Amethyst,
                };
                resultStack = Main.rand.Next(1, 7);
                return;
            }

            resultType = ItemType<AncientSlate>();
            resultStack = Main.rand.Next(3, 10);
        }
    }
}