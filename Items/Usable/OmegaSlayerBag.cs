using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class OmegaSlayerBag : ModItem
    {
        public override void SetStaticDefaults()
        {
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
            itemLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<RagnosFigurine>()));

            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<OmegaSlayerMask>(), 7));
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<RadianMask>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(3, 1, ItemType<DarkLightChakram>(), ItemType<OmegaTechBlaster>(), ItemType<OmegaTechPistols>(), ItemType<OmegaGrenadeLauncher>(), ItemType<ObliteratorCannon>(), ItemType<HyperCleaver>(), ItemType<OmegaMagnetDrone>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<OmegaZap>(), 20));
            itemLoot.Add(ItemDropRule.Common(ItemType<BionicAugment>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<StrangeSkull>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<HamSandwich>()));
            itemLoot.Add(ItemDropRule.Common(ItemType<ThankYouLetter>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCType<OS>()));
        }
    }
}