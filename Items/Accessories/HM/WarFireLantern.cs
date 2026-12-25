using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.DamageClasses;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Usable;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    public class WarFireLantern : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS);
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 54;
            Item.value = Item.sellPrice(0, 3, 20);
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<RitualistPlayer>().warFireLantern = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Fire] += 0.1f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MoonflareLantern>()
                .AddIngredient(ItemID.SpookyWood, 200)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
    public class WarFireLantern_Proj : ModProjectile
    {
        public bool detect;
        public bool pulseAttack;
        public float absorb;
        NPC target;
        public override string Texture => "Redemption/Items/Accessories/HM/WarFireLantern";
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
        public override void AI()
        {
            Player Player = Main.player[Projectile.owner];
            if (!Player.active || Player.dead || !Player.GetModPlayer<RitualistPlayer>().warFireLantern)
                Projectile.Kill();

            Projectile.LookByVelocity();
            Projectile.rotation = Projectile.velocity.X * 0.03f;
            Projectile.timeLeft = 2;

            detect = false;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item spirit = Main.item[i];
                if (!spirit.active || spirit.ModItem is not RitSpirit)
                    continue;

                if (Projectile.DistanceSQ(spirit.Center) < 600 * 600 && absorb < 10)
                {
                    Projectile.Move(spirit.Center, 10, 30);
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
                Vector2 head = Player.Top + Vector2.UnitY * -30;
                if (Projectile.DistanceSQ(head) > 50 * 50)
                {
                    Projectile.Move(head, 10, 30);
                }
                else
                {
                    Projectile.ai[0]++;
                    Projectile.position += Vector2.UnitY * 0.5f * MathF.Sin(Projectile.ai[0] / 20);
                    Projectile.velocity *= 0.98f;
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

                if (++Projectile.localAI[0] % 50 == 0)
                {
                    if (absorb-- < 0)
                        absorb = 0;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<WarFireLantern_Pulse>(), 250, 0, Player.whoAmI, Projectile.whoAmI);

                    if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.SpreadUp(20), ProjectileType<WarFireLantern_Ember>(), 250, 10, Player.whoAmI, Projectile.whoAmI);
                    }
                    else
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.SpreadUp(20), ProjectileType<WarFireLantern_Ember>(), 250, 10, Player.whoAmI, Projectile.whoAmI);
                    }
                }

                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player = Main.player[i];
                    if (!player.active || player.dead || Projectile.DistanceSQ(player.Center) > 500 * 500)
                        continue;

                    player.AddBuff(BuffType<WarFireLanternBuff>(), 60);
                }
            }

            if (Main.myPlayer == Player.whoAmI && Projectile.DistanceSQ(Player.Center) > 2000 * 2000)
            {
                Projectile.position = Player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.6f, Projectile.Opacity * 0.3f, Projectile.Opacity * 0.3f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);

            float opacity = absorb * 0.1f;
            Color c = lightColor with { A = 0 } * opacity;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, c, Projectile.rotation, drawOrigin, Projectile.scale * 1.15f, 0, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
    public class WarFireLantern_Pulse : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        public override string Texture => "Redemption/Textures/DreamsongLight_Visual";
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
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
        public override void OnSpawn(IEntitySource source)
        {
            float totalCrit = Player.GetTotalCritChance<RitualistClass>();
            Projectile.CritChance = (int)totalCrit;
        }
        public override void AI()
        {
            Projectile.timeLeft = 10;
            Projectile.velocity *= 0;

            if (Projectile.localAI[0] < 60)
            {
                if (Projectile.localAI[0] < 50)
                    Projectile.alpha -= 5;
                else
                    Projectile.alpha += 30;
                Projectile.scale += 0.015f;
            }
            else
            {
                Projectile.alpha = 255;
                Projectile.Kill();
            }
            Projectile.localAI[0]++;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, (int)(300 * Projectile.scale), targetHitbox))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 180);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Color color = Color.Salmon;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, position, new Rectangle?(rect), Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class WarFireLantern_Ember : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.penetrate = 2;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);

            float totalCrit = Player.GetTotalCritChance<RitualistClass>();
            Projectile.CritChance = (int)totalCrit;
        }
        private void MakeDust()
        {
            int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - new Vector2(2), 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.1f);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].velocity *= 0.4f;
            Color dustColor = baseColor with { A = 0 };
            Main.dust[dust].color = dustColor;
            int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity - new Vector2(2), 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.1f);
            Main.dust[dust2].noGravity = true;
            Main.dust[dust2].velocity *= 0.4f;
            Color dustColor2 = baseColor with { A = 0 };
            Main.dust[dust2].color = dustColor2;
        }
        NPC target;
        private float Timer;
        public override void AI()
        {
            if (fakeTimer > 0)
            {
                FakeKill();
                return;
            }
            MakeDust();

            opacity = MathHelper.Clamp(Projectile.velocity.Length() * 0.1f, 0, 1);

            if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
            {
                Projectile.timeLeft = 30;
                Projectile.Move(target.Center, 30, 16);
            }
            else
            {
                Projectile.velocity *= 0.9f;
            }
            if (Timer++ == 120)
            {
                FakeKill();
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (fakeTimer > 0)
                return;

            for (int i = 0; i < 3; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.SpreadUp(1), 1, Main.rand.Next(90, 121));

            for (int i = 0; i < 6; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust].noGravity = true;
                Color dustColor = new(253, 221, 3) { A = 0 };
                Main.dust[dust].color = dustColor;
                int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                Main.dust[dust2].noGravity = true;
                Color dustColor2 = new(253, 62, 3) { A = 0 };
                Main.dust[dust2].color = dustColor2;
            }
            for (int i = 0; i < 12; i++)
            {
                int dust2 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Torch, 0, 0, Scale: 2);
                Main.dust[dust2].velocity *= 5f;
                Main.dust[dust2].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            FakeKill();
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = .6f, Pitch = 0.1f }, Projectile.position);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<WarFireLantern_Explosion>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            target.AddBuff(BuffID.OnFire3, 180);
        }
        private float opacity;
        public void InitializeTrail()
        {
            trail ??= new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(12),
                factor =>
                {
                    float mult = factor;
                    if (mult < 0.01f)
                    {
                        mult = 0.01f;
                    }

                    return 48 * mult;
                },
                factor =>
                {
                    if (factor.X > 0.99f)
                        return Color.Transparent;

                    return edgeColor * 0.1f * factor.X * opacity;
                }
            );

            trail2 ??= new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(12),
                factor =>
                {
                    float mult = factor;
                    if (mult < 0.01f)
                    {
                        mult = 0.01f;
                    }
                    return 24 * mult;
                },
                factor =>
                {
                    float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                    return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * opacity;
                }
            );
        }
        public void ManageTrail()
        {
            Vector2 nextPos = Projectile.Center + Projectile.velocity;

            trail.SetPositions(cache.ToArray(), nextPos);
            trail2.SetPositions(cache2.ToArray(), nextPos);
        }
        private int fakeTimer;
        private void FakeKill()
        {
            baseColor = endColor = edgeColor = Color.Transparent;
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 3; i++)
                    RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.SpreadUp(1), 1, Main.rand.Next(90, 121));

                for (int i = 0; i < 12; i++)
                {
                    int dust2 = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Torch, 0, 0, Scale: 2);
                    Main.dust[dust2].velocity *= 5f;
                    Main.dust[dust2].noGravity = true;
                }
                for (int i = 0; i < 6; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = baseColor with { A = 0 };
                    Main.dust[dust].color = dustColor;
                    int dust2 = Dust.NewDust(Projectile.Center + Projectile.velocity, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 0.2f);
                    Main.dust[dust2].noGravity = true;
                    Color dustColor2 = baseColor with { A = 0 };
                    Main.dust[dust2].color = dustColor2;
                }
            }
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= 0.1f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (fakeTimer >= 60)
                Projectile.Kill();
        }
        private readonly int NUMPOINTS = 10;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private Color baseColor = new(253, 221, 3);
        private Color endColor = new(253, 62, 3);
        private Color edgeColor = new(253, 221, 3);
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                ManageTrail();
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);

            return true;
        }
    }
    public class WarFireLantern_Explosion : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private float GlowTimer;
        private float Rot;
        private bool Glow;
        private Color color = Color.Orange;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override void OnSpawn(IEntitySource source)
        {
            float totalCrit = Player.GetTotalCritChance<RitualistClass>();
            Projectile.CritChance = (int)totalCrit;

        }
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

                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                    Main.dust[dust].velocity *= 2;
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
            Texture2D teleportGlow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Rectangle rect2 = new(0, 0, teleportGlow.Width, teleportGlow.Height);
            Vector2 origin2 = new(teleportGlow.Width / 2, teleportGlow.Height / 2);
            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Color colour2 = Color.Lerp(color, color, 1f / GlowTimer * 10f) * (1f / GlowTimer * 10f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (Glow)
            {
                Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2, Rot, origin2, 2, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2 * 0.4f, Rot, origin2, 2, SpriteEffects.None, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}