using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ammo
{
    public class MoonflareArrow : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Moonflare Arrow");
            /* Tooltip.SetDefault("Burns targets while the moon is out" +
				"\nFlame intensity is based on moon phase"); */
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.ShimmerArrow;
            Item.ResearchUnlockCount = 99;
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);

        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 14;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.knockBack = 2.5f;
            Item.value = 2;
            Item.rare = ItemRarityID.Blue;
            Item.shoot = ProjectileType<MoonflareArrow_Proj>();
            Item.shootSpeed = 7f;
            Item.ammo = AmmoID.Arrow;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<MoonflareDebuff>());
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            string text = "There is no moonlight to reflect...";
            if (Main.dayTime || Main.moonPhase == 4)
            {
                TooltipLine line = new(Mod, "text", text)
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Insert(2, line);
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe(20)
                .AddIngredient(ItemID.WoodenArrow, 20)
                .AddIngredient(ItemType<MoonflareFragment>())
                .AddTile(TileID.WorkBenches)
                .AddCondition(RedeConditions.InMoonlight)
                .Register();
        }
    }
}
