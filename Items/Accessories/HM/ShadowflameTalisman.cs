using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Globals.Players;
using System.Collections.Generic;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.HM
{
    public class ShadowflameTalisman : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ShadowS, ElementID.FireS);
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 46;
            Item.value = Item.sellPrice(0, 2);
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Shadow] += 0.12f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Fire] += 0.12f;
            player.GetModPlayer<RitualistPlayer>().shadowflameTalisman = true;

            if (hideVisual)
                return;

            player.GetModPlayer<ShadowflameTalisman_Player>().shadowflameTalisman = true;
        }
    }
    public class ShadowflameTalisman_Proj : ModProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private ref float Flag => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];

        private Vector2 startVector;

        private Vector2 positionVector;

        private float Length;

        private float acc;

        private float angle;

        private int level;
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            trailVector = new Vector2[trailLength];
            InitializeTrail();
        }
        public override void AI()
        {
            Projectile.timeLeft = 2;
            Projectile.rotation = Player.MountedCenter.DirectionTo(Projectile.Center).ToRotation();
            Projectile.CritChance = (int)Player.GetCritChance<RitualistClass>();

            if (!Player.active || Player.dead || !Player.GetModPlayer<ShadowflameTalisman_Player>().shadowflameTalisman)
                Projectile.Kill();

            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter, true);
            level = Player.GetModPlayer<RitualistPlayer>().SpiritLevel;

            Projectile.Center = playerCenter + positionVector;
            Projectile.velocity = Player.MountedCenter.DirectionTo(Projectile.Center);

            if (Timer++ == 0)
            {
                acc = 1 + 2 * EaseFunction.EaseQuadOut.Ease(level / 6f);
                angle = 360 / (1 + level / 2);
                startVector = RedeHelper.PolarVector(1, MathHelper.ToRadians(Flag * angle));
                Length = 60f + level * 10f;
            }
            positionVector = Length * startVector.RotatedBy(Timer * 0.05f * acc);

            TrailSetUp();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 60);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter, true);
            Vector2 pos = playerCenter + positionVector.RotatedBy(0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, baseColor, 0, origin, .5f, 0, 0);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, baseColor, 0, origin, .5f, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            DrawTrail();
            return false;
        }
        #region draw trail
        private DanTrail trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private int trailLength = 12;
        private Color baseColor = Color.MediumVioletRed;
        private Color endColor = Color.Purple;

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
                factor =>
                {
                    float progress = EaseFunction.EaseCubicOut.Ease(1 - factor);
                    return 24 * progress;
                },
                factor =>
                {
                    float progress = EaseFunction.EaseCubicOut.Ease(factor.X);
                    return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress);
                });
        }
        
        public void TrailSetUp()
        {
            if (Main.dedServ)
            {
                return;
            }
            
            ManageCache();
            if (trailCache.Count > 3)
            {
                trail.SetPositions(trailCache.ToArray(), Projectile.Center);
            }
        }
        
        public void ManageCache()
        {
            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter, true);

            for (int i = trailVector.Length - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = positionVector;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(playerCenter + trailVector[i]);
                }
            }
        }

        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Effect effect = Request<Effect>("Redemption/Effects/GlowTrailShader").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.025f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class ShadowflameTalisman_Player : ModPlayer
    {
        public bool shadowflameTalisman;
        public int level;
        public int count;
        public override void ResetEffects()
        {
            shadowflameTalisman = false;
        }
        public override void PostUpdate()
        {
            if (shadowflameTalisman && Player.ownedProjectileCounts[ProjectileType<ShadowflameTalisman_Proj>()] <= 0)
            {
                level = Player.GetModPlayer<RitualistPlayer>().SpiritLevel;
                count = 1 + level / 2;
                for (int i = 0; i < count; i++)
                {
                    Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, Vector2.Zero, ProjectileType<ShadowflameTalisman_Proj>(), 50, 10, Player.whoAmI, i);
                }
            }
        }
    }
}
