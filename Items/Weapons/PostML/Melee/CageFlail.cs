using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using Redemption.Projectiles.Melee;
using Redemption.Rarities;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class CageFlail : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS, ElementID.ShadowS);
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemShadow[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 300;
            Item.width = 64;
            Item.height = 44;
            Item.value = Item.sellPrice(0, 14, 0, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.knockBack = 8f;
            Item.noUseGraphic = true;
            Item.shoot = ProjectileType<CageFlail_Ball>();
            Item.shootSpeed = 32f;
            Item.UseSound = CustomSounds.ChainSwing;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = false;
            Item.channel = true;

            Item.Redemption().HideElementTooltip[ElementID.Arcane] = true;
            Item.Redemption().HideElementTooltip[ElementID.Shadow] = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
        }
    }
    public class CageFlail_Ball : Flail
    {
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void SetStats(ref int throwTime, ref float throwSpeed, ref float recoverDistance, ref float recoverDistance2, ref int attackCooldown)
        {
            throwTime = 18;
            throwSpeed = 32f;
            recoverDistance = 36f;
            recoverDistance2 = 36f;
            attackCooldown = 15;
        }
        private bool release = false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] != 0 && !release)
            {
                release = true;
                if (Projectile.OwnedLocally)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<CageExplosion_Visual>(), 0, 0, Main.myPlayer);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.ChainHit with { Pitch = -.2f }, Projectile.position);
                if (Main.netMode != NetmodeID.Server)
                    Gore.NewGorePerfect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotateRandom(MathHelper.PiOver4) * 0.3f, Find<ModGore>("Redemption/CageFlail_Ball").Type, 1);
                for (int i = 0; i < Main.rand.Next(4, 7); i++)
                {
                    if (Projectile.OwnedLocally)
                        Projectile.NewProjectile(Main.player[Projectile.owner].GetSource_FromThis(), Projectile.Center, RedeHelper.PolarVector(Main.rand.Next(3, 14), Main.rand.NextFloat(0, MathHelper.TwoPi)), ProjectileType<Echo_Friendly>(), Projectile.damage, 0, Projectile.owner);
                }
                SoundEngine.PlaySound(SoundID.Zombie81, Projectile.position);
                Projectile.localAI[0] = 2;
            }
        }
        private int soundTimer;
        public override void PostAI()
        {
            if (Projectile.ai[0] == 0 && soundTimer++ % 30 == 0 && !Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.ChainSwing with { Volume = .5f }, Projectile.position);

            if (Projectile.ai[0] != 0 && Projectile.localAI[0] == 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.ChainSwing, Projectile.position);
                Projectile.localAI[0] = 1;
            }
            if (Projectile.ai[0] == 6 && release && soundTimer++ % 30 == 0)
            {
                if (Projectile.OwnedLocally)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(3, Projectile.rotation + MathHelper.PiOver2 + Main.rand.NextFloat(-0.3f, 0.3f)), ProjectileType<Echo_Friendly>(), Projectile.damage, 0, Projectile.owner);
            }
            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = Main.player[Projectile.owner].MountedCenter;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) + 1.57f;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= target.knockBackResist + 1;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D ballTexture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 anchorPos = Projectile.Center;
            Texture2D chainTexture = Request<Texture2D>("Redemption/Items/Weapons/PostML/Melee/CageFlail_Chain").Value;
            Vector2 HeadPos = player.MountedCenter;
            Rectangle sourceRectangle = new(0, 0, chainTexture.Width, chainTexture.Height);
            Vector2 origin = new(chainTexture.Width * 0.5f, chainTexture.Height * 0.5f);
            float num1 = chainTexture.Height;
            Vector2 vector2_4 = anchorPos - HeadPos;
            var effects = player.direction == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
            bool flag = true;
            if (float.IsNaN(HeadPos.X) && float.IsNaN(HeadPos.Y))
                flag = false;
            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                flag = false;
            while (flag)
            {
                if (vector2_4.Length() < num1 + 1.0)
                    flag = false;
                else
                {
                    Vector2 vector2_1 = vector2_4;
                    vector2_1.Normalize();
                    HeadPos += vector2_1 * num1;
                    vector2_4 = anchorPos - HeadPos;
                    Main.EntitySpriteDraw(chainTexture, HeadPos - Main.screenPosition, new Rectangle?(sourceRectangle), Projectile.GetAlpha(lightColor), rotation, origin, 1, SpriteEffects.None, 0);
                }
            }
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, 0, ballTexture.Width, ballTexture.Height);
            Vector2 origin2 = new(ballTexture.Width / 2, ballTexture.Height / 2);

            Main.EntitySpriteDraw(ballTexture, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            if (!release)
                Main.EntitySpriteDraw(ballTexture, position + RedeHelper.PolarVector(10f, Projectile.rotation + MathHelper.PiOver2), new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.Pi, origin2, Projectile.scale, effects, 0);
            return false;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(release);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            release = reader.ReadBoolean();
        }
    }
    public class CageExplosion_Visual : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Explosion");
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
        }

        private float GlowTimer;
        private bool Glow;
        private float Rot;
        public Color color = Color.White;
        public float dustScale = 1f;
        public float scale = 3f;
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
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 8;
                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: 1);
                    Main.dust[dust].velocity *= 3;
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(color.R, color.G, color.B) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
                for (int i = 0; i < Projectile.ai[1]; i++)
                {
                    int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f, Scale: dustScale);
                    Main.dust[dust].velocity *= 15;
                    Main.dust[dust].noGravity = true;
                }
            }
            if (Projectile.localAI[0] >= 20)
                Projectile.Kill();
        }
        public override void PostDraw(Color lightColor)
        {
            Asset<Texture2D> teleportGlow = CommonTextures.WhiteFlare;
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Vector2 origin2 = teleportGlow.Size() / 2;
            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Color colour2 = Color.Lerp(color, color, 1f / GlowTimer * 10f) * (1f / GlowTimer * 10f);
            if (Glow)
            {
                Main.spriteBatch.Draw(teleportGlow.Value, position2, null, colour2, Rot, origin2, scale, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(teleportGlow.Value, position2, null, colour2 * 0.4f, Rot, origin2, scale, SpriteEffects.None, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
