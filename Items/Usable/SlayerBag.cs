using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.HM;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.HM.Ranged;
using Redemption.Items.Weapons.HM.Summon;
using Redemption.Items.Weapons.HM.Summon.WireTaser;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.KSIII;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class SlayerBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Cyber Loot Box (King Slayer III)");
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
            Item.width = 40;
            Item.height = 24;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
        }

        public override bool CanRightClick() => true;
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<KingSlayerMask>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1, ItemType<SlayerGun>(), ItemType<Nanoswarmer>(), ItemType<SlayerFist>(), ItemType<WireTaser>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<ThermalBattery>(), 5));
            itemLoot.Add(ItemDropRule.Common(ItemType<SlayerController>(), 10));
            itemLoot.Add(ItemDropRule.Common(ItemType<Holokey>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<CyberPlating>(), 1, 30, 38));
            itemLoot.Add(ItemDropRule.Common(ItemType<PocketShieldGenerator>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<KS3>()));
        }
    }
}