using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Donator.Gonk;
using Redemption.Items.Materials.HM;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Cleaver;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class OmegaCleaverBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Treasure Box (Omega Cleaver)");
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
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<CleaverMask>(), 7));
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<SwordHeadband>(), 5));
            itemLoot.Add(ItemDropRule.Common(ItemType<GonkPet>(), 10));
            itemLoot.Add(ItemDropRule.Common(ItemType<CorruptedXenomite>(), 1, 4, 8));
            itemLoot.Add(ItemDropRule.Common(ItemType<MechanicalSheath>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<OmegaCleaver>()));
        }
    }
}