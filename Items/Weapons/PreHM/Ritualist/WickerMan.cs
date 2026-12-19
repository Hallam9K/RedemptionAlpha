using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Materials.PreHM;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class WickerMan : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 34;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(0, 0, 20);

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 10;
            Item.knockBack = 4;
            Item.noMelee = true;

            Item.shootSpeed = 30;
            Item.shoot = ProjectileType<WickerMan_Ember>();
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip1"));
            if (tooltipLocation != -1)
            {
                bool shift = Main.keyState.PressingShift();
                if (!shift)
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelViewer"))
                    {
                        OverrideColor = new Color(150, 170, 200),
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
                for (int i = 1; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "WickerMan", ElementID.ExplosiveS)) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(player.GetSource_FromAI(), player.Center, -velocity.RotatedBy(Main.rand.NextFloat(-1f, 1f)), ProjectileType<WickerMan_Ember>(), damage, knockback, player.whoAmI, player.GetModPlayer<RitualistPlayer>().SpiritLevel);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Hay, 20)
                .AddIngredient<LostSoul>(2)
                .AddTile(TileID.Loom)
                .Register();
        }
    }
    public class WickerManEmberExplosion_Visual : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override void OnSpawn(IEntitySource source)
        {
        }
        private float GlowTimer;
        private bool Glow;
        private float Rot;
        public Color color = Color.Orange;
        public float dustScale = 1f;
        public float scale = 3f;
        public Texture2D texture;
        public override void AI()
        {
            if (Glow)
            {
                GlowTimer += 3;
                if (GlowTimer > 60)
                {
                    Glow = false;
                    GlowTimer = 0;
                }
            }
            if (Projectile.localAI[0]++ == 0)
            {
                Glow = true;
                Projectile.alpha = 255;
                Rot = Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4);

                float shake = Projectile.ai[0] == -2 ? 0 : 1;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += shake;
                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                    Main.dust[dust].velocity *= 3 + Projectile.ai[0];
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(color.R, color.G, color.B) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
            }
            if (Projectile.localAI[0] >= 20)
                Projectile.Kill();
        }
        public override void PostDraw(Color lightColor)
        {
            texture = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D teleportGlow = texture;
            Rectangle rect2 = new(0, 0, teleportGlow.Width, teleportGlow.Height);
            Vector2 origin2 = new(teleportGlow.Width / 2, teleportGlow.Height / 2);
            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Color colour2 = Color.Lerp(color, color, 1f / GlowTimer * 10f) * (1f / GlowTimer * 10f);
            if (Glow)
            {
                Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2, Rot, origin2, scale, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2 * 0.4f, Rot, origin2, scale, SpriteEffects.None, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
