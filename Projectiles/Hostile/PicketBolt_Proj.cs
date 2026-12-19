using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Kingdom;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Projectiles.Hostile
{
    public class PicketBolt_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Kingdom/Alrok/AlrokEyeBolt";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 2;
            Projectile.scale = .8f;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool? SafeCanHitNPC(NPC target)
        {
            if (Projectile.reflected)
                return null;
            return target.type != NPCType<KeepPicket>() ? null : false;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.frame = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, .3f * Projectile.Opacity, .7f * Projectile.Opacity, .3f * Projectile.Opacity);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact, Projectile.position);
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SightDust>(), -Projectile.velocity.X * 0.6f, -Projectile.velocity.Y * 0.6f);
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White with { A = 0 } * Projectile.Opacity;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawOrigin = new(TextureAssets.Projectile[Type].Value.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }
            return true;
        }
    }
}