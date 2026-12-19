using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Projectiles.Hostile
{
    public class DiamondZap_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = true;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool? CanCutTiles() => false;
        public override void AI()
        {
            if (Main.npc[(int)Projectile.ai[2]].HasValidTarget)
            {
                Entity attacker = HostAttacker();
                if (!Projectile.tileCollide && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height) && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, attacker.position, attacker.width, attacker.height))
                    Projectile.tileCollide = true;
            }

            Projectile.alpha -= 10;
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();
        public override Color? GetAlpha(Color lightColor)
        {
            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.White, new(243, 212, 236), Color.White);
        }
        public override void OnKill(int timeLeft)
        {
            int pieCut = 8;
            for (int m = 0; m < pieCut; m++)
            {
                int dustID = Dust.NewDust(Projectile.Center - Vector2.One, 2, 2, DustID.PlatinumCoin, 0f, 0f, 100, Color.White);
                Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(2f, 0f), m / (float)pieCut * 6.28f);
                Main.dust[dustID].noLight = false;
                Main.dust[dustID].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }
            Main.EntitySpriteDraw(texture, position, null, lightColor, Projectile.rotation, origin, Projectile.scale, 0, 0);

            Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Vector2 origin2 = new(flare.Width / 2, flare.Height / 2);
            Main.EntitySpriteDraw(flare, position, null, new Color(243, 212, 236).WithAlpha(0f), Projectile.rotation, origin2, .5f, 0, 0);
            Main.EntitySpriteDraw(flare, position, null, Color.White.WithAlpha(0f) * 0.4f, Projectile.rotation + MathHelper.PiOver4, origin2, .5f, 0, 0);
            return false;
        }
    }
}