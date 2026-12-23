using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs;
using Redemption.Buffs.Cooldowns;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Tiles.Furniture.Templar;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class RenounceDarkness : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ShadowS, ElementID.HolyS);
        public override void SetDefaults()
        {
            Item.mana = 150;
            Item.width = 30;
            Item.height = 34;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.channel = true;
            Item.value = Item.sellPrice(0, 25, 0, 0);
            Item.rare = ItemRarityID.Yellow;
            Item.shootSpeed = 0;
            Item.shoot = ProjectileType<RenounceDarkness_Effect>();
            Item.UseSound = CustomSounds.Ghost1;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = player.Center;
        }
        public override bool CanUseItem(Player player) => !player.HasBuff<RenounceDarknessBuff>() && !player.HasBuff<RenounceDarknessCooldown>();

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpellTome)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddIngredient(ItemID.DarkShard)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddTile<CreedAltarTile>()
                .AddDecraftCondition(Condition.DownedMechBossAny)
                .Register();
        }
    }
    public class RenounceDarkness_Effect : ModProjectile
    {
        public override string Texture => "Redemption/Textures/Elements/Holy";

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 22;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            Projectile.Center = player.MountedCenter;

            if (Projectile.ai[0]++ < 90)
            {
                if (!player.channel)
                    Projectile.Kill();

                for (int k = 0; k < 3; k++)
                {
                    Vector2 vector2;
                    double angle2 = Main.rand.NextDouble() * 2d * Math.PI;
                    vector2.X = (float)(Math.Sin(angle2) * 60);
                    vector2.Y = (float)(Math.Cos(angle2) * 60);
                    Dust dust = Main.dust[Dust.NewDust(Projectile.Center + vector2, 2, 2, DustType<DustSpark2>(), newColor: new Color(242, 245, 191, 0), Scale: 1f)];
                    dust.noGravity = true;
                    dust.velocity = dust.position.DirectionTo(Projectile.Center) * 2f;
                }
            }
            else
            {
                Projectile.scale += .01f;
                if (godrayFade >= 1)
                {
                    Projectile.Center = player.MountedCenter + new Vector2(0, -80);

                    Projectile.alpha += 2;
                    if (Projectile.alpha >= 255)
                    {
                        Projectile.Kill();
                    }
                }
                else
                {
                    godrayFade += .02f;
                    Projectile.alpha -= 3;
                    Projectile.Center = player.MountedCenter + new Vector2(0, MathHelper.Lerp(0, -80, EaseFunction.EaseCubicOut.Ease(godrayFade)));
                }
            }
            if (Projectile.ai[0] == 90)
            {
                for (int i = 0; i < 100; i++)
                {
                    RedeParticleManager.CreateQuadParticle2(player.Center + RedeHelper.PolarVector(Main.rand.Next(200), RedeHelper.RandomRotation()), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.5f, 1f)), Color.LightGoldenrodYellow.WithAlpha(0), Color.LightGoldenrodYellow.WithAlpha(0), 120, .96f, .98f, Main.rand.NextFloat(.7f, 1.3f));
                }

                player.AddBuff(BuffType<RenounceDarknessBuff>(), 36000);

                SoundEngine.PlaySound(CustomSounds.WorldTree.WithPitchOffset(.2f), player.Center);
                SoundEngine.PlaySound(CustomSounds.Choir.WithPitchOffset(-0.2f), player.Center);
            }
        }
        private float godrayFade;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = texture.Size() / 2f;

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 2.5f)) * 0.1f;
                float modifiedScale = Projectile.scale * (1 + fluctuate);

                RedeDraw.DrawBossrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, Color.LightGoldenrodYellow.WithAlpha(0) * godrayFade * Projectile.Opacity * .3f, 120 * modifiedScale * godrayFade, 18 * modifiedScale * godrayFade, 27);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(200)), Projectile.rotation, origin, Projectile.scale, 0, 0);
            return false;
        }
    }
}