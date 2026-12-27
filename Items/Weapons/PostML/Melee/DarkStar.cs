using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Melee;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class DarkStar : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadExtraRange[Item.type] = 15;
            ItemID.Sets.GamepadSmartQuickReach[Item.type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 290;
            Item.width = 30;
            Item.height = 32;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.knockBack = 5f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.value = Item.buyPrice(0, 4, 0, 0);
            Item.rare = RarityType<SoullessRarity>();
            Item.shoot = ProjectileType<DarkStar_Main>();
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.UseSound = SoundID.Item1;
            Item.channel = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
        }
        public override Color? GetAlpha(Color lightColor) => RedeColor.COLOR_GLOWPULSE;
    }
    public class DarkStar_Main : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/DarkStar";
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.Redemption().TechnicallyMelee = true;
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Projectile.type] = -1f;
            ProjectileID.Sets.YoyosMaximumRange[Projectile.type] = 600f;
            ProjectileID.Sets.YoyosTopSpeed[Projectile.type] = 15f;
        }
        public int cooldown;
        public bool onSpawn;
        public override void AI()
        {
            if (!onSpawn)
            {
                onSpawn = true;
                if (Projectile.OwnedLocally)
                {
                    for (int i = 0; i < 5; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<DarkStar_Proj>(), Projectile.damage / 2, 0, Projectile.owner, Projectile.whoAmI, i);
                }
            }
            if (cooldown > 0)
                cooldown--;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (cooldown <= 0 && Projectile.OwnedLocally)
            {
                float rotation = Main.rand.NextFloat(-180, 180);
                for (int i = 0; i < 8; i++)
                {
                    Vector2 spawnPos = target.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(45 * i + rotation)) * (Math.Max(target.width, target.height) + 40);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), spawnPos, RedeHelper.PolarVector(0.1f, (target.Center - spawnPos).ToRotation()), ProjectileType<WhiteNeedle_Proj>(), Projectile.damage / 3, 0, Projectile.owner);
                }
                cooldown = 30;
            }
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rectangle = texture.Frame(1, 1);
            Vector2 origin = rectangle.Size() / 2;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0f);
            return false;
        }
    }
    public class DarkStar_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.tileCollide = false;
        }
        public int cooldown;
        public ref float Flag => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            Projectile host = Main.projectile[(int)Projectile.ai[0]];
            if (!host.active)
                Projectile.Kill();

            Timer++;
            Projectile.timeLeft = 2;
            Projectile.Center = host.Center + RedeHelper.PolarVector(80 + 20 * MathF.Sin(Timer / 10), MathHelper.ToRadians(Flag * 72) + Timer * 0.1f);
            if (cooldown > 0)
                cooldown--;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
        }
        private readonly int NUMPOINTS = 20;
        public Color baseColor = new(255, 220, 214);
        public Color endColor = new(254, 78, 146);
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 6f;
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, baseColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.BeginDefault();

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, null, Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.PiOver2, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
