using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Tiles;
using Redemption.Items.Usable;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class MoonflareLantern : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
            ElementID.ItemNature[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 26;
            Item.value = Item.sellPrice(0, 0, 35, 0);
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<MoonflareDebuff>());
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<RitualistPlayer>().moonflareLantern = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MoonflareFragment>(5)
                .AddIngredient<ElderWood>(5)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }
    public class MoonflareLantern_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Accessories/PreHM/MoonflareLantern";

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.scale = 1;
        }

        public bool detect;
        public float absorb;

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.6f, Projectile.Opacity * 0.3f, Projectile.Opacity * 0.3f);
            Player Player = Main.player[Projectile.owner];

            Projectile.LookByVelocity();
            Projectile.timeLeft = 2;

            detect = false;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item spirit = Main.item[i];
                if (!spirit.active || spirit.ModItem is not RitSpirit)
                    continue;

                if (Projectile.DistanceSQ(spirit.Center) < 400 * 400)
                {
                    Projectile.Move(spirit.Center, 8, 30);
                    detect = true;
                }

                if (Projectile.getRect().Intersects(spirit.getRect()) && absorb < 10)
                {
                    absorb += spirit.scale;
                    spirit.active = false;
                }
            }

            if (!detect)
            {
                if (Projectile.DistanceSQ(Player.Top) > 150 * 150)
                    Projectile.Move(Player.Top, 8, 30);
                else
                {
                    Projectile.ai[0]++;
                    Projectile.position += Vector2.UnitY * 0.5f * MathF.Sin(Projectile.ai[0] / 10);
                    Projectile.velocity *= 0.96f;
                }
            }

            if (absorb > 0)
            {
                if (Projectile.alpha < 255 && Projectile.localAI[0] % 3 == 0)
                {
                    int dust = Dust.NewDust(Projectile.Bottom - Vector2.One, 1, 1, DustType<MoonflareDust>(), 0, -3, 0, default, 1f);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(253, 221, 3, 100);
                    Main.dust[dust].color = dustColor;
                }

                if (++Projectile.localAI[0] % 50 == 0 && Projectile.OwnedLocally)
                {
                    if (absorb-- < 0)
                        absorb = 0;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<MoonflareLantern_Pulse>(), 10 * (Player.GetModPlayer<RitualistPlayer>().SpiritLevel + 1), 0, Player.whoAmI, Projectile.whoAmI);
                }
            }

            if (!Player.active || Player.dead || !Player.GetModPlayer<RitualistPlayer>().moonflareLantern)
                Projectile.Kill();

            if (Main.myPlayer == Player.whoAmI && Projectile.DistanceSQ(Player.Center) > 2000 * 2000)
            {
                Projectile.position = Player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = lightColor * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class MoonflareLantern_Pulse : ModProjectile
    {
        public override string Texture => "Redemption/Textures/DreamsongLight_Visual";
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjNature[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 600;
            Projectile.height = 600;
            Projectile.scale = 0.1f;
            Projectile.alpha = 255;

            Projectile.hostile = false;
            Projectile.friendly = true;

            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.penetrate = -1;
        }
        public override void AI()
        {
            Projectile host = Main.projectile[(int)Projectile.ai[0]];
            Projectile.Center = host.Center;
            if (!host.active)
                Projectile.Kill();

            Projectile.timeLeft = 10;
            Projectile.velocity *= 0;
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] < 60)
            {
                if (Projectile.localAI[0] < 50)
                    Projectile.alpha -= 5;
                else
                    Projectile.alpha += 30;
                Projectile.scale += 0.01f;
            }
            else
            {
                Projectile.alpha = 255;
                Projectile.scale = 1;
                Projectile.Kill();
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, (int)(300 * Projectile.scale), targetHitbox))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<MoonflareDebuff>(), 240);
        }
        public Color color;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            color = Color.LightGoldenrodYellow;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
