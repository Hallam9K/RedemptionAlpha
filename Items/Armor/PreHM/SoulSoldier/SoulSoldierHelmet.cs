using Redemption.BaseExtension;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PreHM.SoulSoldier
{
    [AutoloadEquip(EquipType.Head)]
    public class SoulSoldierHelmet : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Head_Glow");
        }
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 30;
            Item.value = Item.sellPrice(silver: 30);
            Item.rare = ItemRarityID.Green;
            Item.defense = 3;
        }
        public override void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor) => glowMaskColor = Color.White;
        public override void UpdateEquip(Player player)
        {
            player.RedemptionPlayerBuff().statSpiritScale += .04f;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<SoulSoldierChestplate>() && legs.type == ItemType<SoulSoldierGreaves>();
        }
        public override void ArmorSetShadows(Player player)
        {
            if (Main.rand.NextBool(10) && Math.Abs(player.velocity.X) + Math.Abs(player.velocity.Y) > 1f && !player.rocketFrame)
            {
                int index = Dust.NewDust(new Vector2(player.position.X - player.velocity.X * 2f, player.position.Y - 2f - player.velocity.Y * 2f), player.width, player.height,
                    DustID.Web);
                Main.dust[index].noGravity = true;
                Dust dust = Main.dust[index];
                dust.velocity -= player.velocity * 0.5f;
            }
        }
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.SoulSoldier");
            player.GetModPlayer<RitualistPlayer>().soulSoldierBonus = true;
            player.RedemptionPlayerBuff().MetalSet = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<GraveSteelAlloy>(12)
                .AddIngredient<LostSoul>(3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}