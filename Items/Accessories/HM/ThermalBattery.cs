using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals.Players;
using Redemption.Items.Materials.HM;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    public class ThermalBattery : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 4, 50);
            Item.rare = ItemRarityID.LightPurple;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<RitualistPlayer>().thermalBattery = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<CyberPlating>(), 6)
                .AddIngredient(ItemType<Capacitor>(), 2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class ThermalBattery_Graze : ModProjectile
    {
        public override string Texture => "Redemption/Textures/Shockwave";
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }
        public ref float Graze => ref Projectile.ai[0];
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.GetModPlayer<RitualistPlayer>().thermalBattery || player.dead || !player.active)
                Projectile.Kill();

            Projectile.timeLeft = 2;
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.Center = playerCenter;
            Grazing();
        }

        public int GrazeCooldown;
        public void Grazing()
        {
            Player player = Main.player[Projectile.owner];
            if (--GrazeCooldown < 0)
            {
                GrazeCooldown = 5;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (!proj.active || !proj.hostile || proj.damage <= 0 || proj.Redemption().TechnicallyMelee || Projectile.aiStyle == ProjAIStyleID.FallingTile)
                        continue;

                    if (player.immuneTime > 0)
                        continue;

                    if (Projectile.Hitbox.Intersects(proj.Hitbox))
                    {
                        SoundEngine.PlaySound(CustomSounds.Slice4 with { Pitch = 1f, Volume = .3f }, Projectile.position);
                        GrazeCooldown = 6;
                        player.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(proj.damage * 0.001f);
                        player.GetModPlayer<RitualistPlayer>().SpiritGaugeCD = player.GetModPlayer<RitualistPlayer>().SpiritGaugeCDMax;
                    }
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            float num = GrazeCooldown == 6 ? 1.5f : 0.8f;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(Color.DarkBlue) * num, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(RedeColor.FadeColour1) * num, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
