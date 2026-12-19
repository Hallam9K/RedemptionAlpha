using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PostML
{
    public class NanoAxe2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);
        public override void SetDefaults()
        {
            Item.attackSpeedOnlyAffectsWeaponAnimation = true;
            Item.damage = 555;
            Item.DamageType = DamageClass.Melee;
            Item.width = 52;
            Item.height = 58;
            Item.useTime = 2;
            Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.pick = 5000;
            Item.knockBack = 4;
            Item.value = Item.sellPrice(0, 0, 0, 0);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item15;
            Item.tileBoost += 6;
            Item.autoReuse = true;
            Item.useTurn = true;
        }
    }
}