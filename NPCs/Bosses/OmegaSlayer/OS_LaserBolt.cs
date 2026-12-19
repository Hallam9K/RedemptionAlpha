using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_LaserBolt : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 0;

            ElementID.ProjThunder[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
            Projectile.scale = 1.5f;
            Projectile.Redemption().friendlyHostile = true;
        }

        protected float scaleInc = 0.001f;
        public override void AI()
        {
            Projectile.frame = (int)Projectile.ai[0];
            scaleInc += 0.05f;
            scaleInc = MathHelper.Min(scaleInc, 1);
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 1.57f;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White.WithAlpha(0) * Projectile.Opacity;
        }
        public override void OnKill(int timeLeft)
        {
            if ((int)Projectile.ai[0] == 0)
            {
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .8f, new Color(255, 30, 30), .99f, .98f, 20);
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .4f, Color.White, .99f, .98f, 20);
            }
            else
            {
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .8f, new Color(30, 255, 255), .99f, .98f, 20);
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .4f, Color.White, .99f, .98f, 20);
            }
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 2;
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition;
                float scaleFade = (Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length;
                Color color = Projectile.GetAlpha(RedeColor.VlitchGlowColour.WithAlpha(0)) * scaleFade;
                Main.spriteBatch.Draw(texture.Value, drawPos, rect, color, Projectile.rotation, drawOrigin, Projectile.scale * scaleInc, 0, 0f);
            }
            return false;
        }
    }
    public class OS_LaserBolt_F : OS_LaserBolt
    {
        public override string Texture => "Redemption/NPCs/Bosses/OmegaSlayer/OS_LaserBolt";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.penetrate = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.Redemption().friendlyHostile = false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition;
                float scaleFade = (Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length;
                Color color = Projectile.GetAlpha(RedeColor.VlitchGlowColour.WithAlpha(0)) * scaleFade;
                Main.spriteBatch.Draw(texture.Value, drawPos, rect, color * .7f, Projectile.rotation, drawOrigin, Projectile.scale * scaleInc, 0, 0f);
            }
            return false;
        }
    }
}