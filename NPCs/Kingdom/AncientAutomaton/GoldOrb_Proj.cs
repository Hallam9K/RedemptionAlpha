using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Kingdom.AncientAutomaton
{
    public class GoldOrb_Proj : ModRedeProjectile
    {
        public Vector2[] oldPos = new Vector2[10];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjThunder[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 800;
            Projectile.extraUpdates = 3;
            Projectile.scale = 0.2f;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool? SafeCanHitNPC(NPC target) => Projectile.ai[0] is 0 ? null : false;
        public override bool CanHitPlayer(Player target) => Projectile.ai[0] is 0;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity, Projectile.Opacity * 0.8f, Projectile.Opacity * 0.5f);

            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.scale += 0.05f;
            Projectile.scale = MathHelper.Clamp(Projectile.scale, 0, 1);

            if (Projectile.timeLeft < 60)
            {
                Projectile.alpha += 4;
            }
            if (Projectile.timeLeft % 10 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                }
                oldPos[0] = Projectile.Center;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffType<StaticStunDebuff>(), 30);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.NPCHit34, Projectile.position);
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 1.3f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0;
                Color dustColor = Color.Gold with { A = 0 };
                Main.dust[dust].color = dustColor;
            }
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCHit53, Projectile.position);
            for (int i = 0; i < 20; i++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Sandnado, Projectile.velocity.X, Projectile.velocity.Y, Scale: 2f);
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 1.3f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0;
                Color dustColor = Color.Gold with { A = 0 };
                Main.dust[dust].color = dustColor;
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2 / 4);
            Color color = Color.Gold;
            for (int k = oldPos.Length - 1; k >= 0; k -= 1)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                float alpha = 1f - (k + 1) / (float)(oldPos.Length + 2);
                Main.EntitySpriteDraw(texture, drawPos, texture.Frame(1, 4, 0, Projectile.frame), color * alpha * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), texture.Frame(1, 4, 0, Projectile.frame), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}