using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.HM.OmegaOverseer
{
    [AutoloadEquip(EquipType.Head)]
    public class OmegaOverseerHead : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = RedeColor.RedPulse;

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 7);
            Item.rare = ItemRarityID.Yellow;
            Item.defense = 20;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage<RitualistClass>() += .1f;
            player.GetCritChance<RitualistClass>() += 5;
        }

        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
            player.armorEffectDrawOutlines = true;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<OmegaOverseerBody>() && legs.type == ItemType<OmegaOverseerLeggings>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.OmegaOverseer", ElementID.ThunderS);

            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Thunder] += 0.1f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Thunder] += 0.1f;

            player.GetModPlayer<RitualistPlayer>().omegaOverseerBonus = true;
            if (player.whoAmI == Main.myPlayer && player.active && !player.dead && player.ownedProjectileCounts[ProjectileType<OmegaJellyfishDrone>()] < 1)
                Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, Vector2.Zero, ProjectileType<OmegaJellyfishDrone>(), 0, 2, player.whoAmI);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<OmegaPowerCell>()
                .AddIngredient(ItemType<CorruptedXenomite>(), 4)
                .AddIngredient(ItemType<CarbonMyofibre>(), 4)
                .AddIngredient(ItemType<Plating>(), 2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}