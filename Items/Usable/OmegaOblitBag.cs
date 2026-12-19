using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Obliterator;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class OmegaOblitBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Treasure Box (Omega Obliterator)");
            // Tooltip.SetDefault("{$CommonItemTooltip.RightClickToOpen}");
            ItemID.Sets.BossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }
        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            if (Main.rand.NextBool(20))
            {
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<TiedsMask>());
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<TiedsSuit>());
                player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemType<TiedsLeggings>());
            }
        }
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<OOMask>(), 7));
            itemLoot.Add(ItemDropRule.OneFromOptions(1, ItemType<BlastBattery>(), ItemType<OOFingergun>(), ItemType<SunInThePalm>(), ItemType<BrainDigger>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<CorruptedXenomite>(), 1, 16, 28));
            itemLoot.Add(ItemDropRule.Common(ItemType<OmegaPowerCell>(), 1, 8, 16));
            itemLoot.Add(ItemDropRule.Common(ItemType<RoboBrain>(), 1, 1, 2));
            itemLoot.Add(ItemDropRule.Common(ItemType<ObliterationDrive>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<OO>()));
        }
    }
}