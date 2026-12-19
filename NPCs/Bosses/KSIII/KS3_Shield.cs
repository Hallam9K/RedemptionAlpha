using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.KSIII
{
    public class KS3_Shield : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/BubbleShield";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 175;
            Projectile.height = 175;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White.WithAlpha(0) * Projectile.Opacity;
        }

        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ai[0] == 10 || npc.ai[0] == 9 || npc.ai[0] == 12 || npc.ModNPC is not KS3)
                Projectile.Kill();

            Projectile.Center = npc.Center;
            Projectile.timeLeft = 10;

            Projectile.alpha += 2;
            Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 255);

            Projectile.scale -= 0.02f;
            Projectile.scale = (int)MathHelper.Clamp(Projectile.scale, 1, 2);

            foreach (Projectile target in Main.ActiveProjectiles)
            {
                if (target.damage <= 0 || !ProjReflect.HostileReflectCheck(Projectile, target, npc, 10000) || ProjReflect.ProjBlockBlacklist(target))
                    continue;

                if (!Projectile.Hitbox.Intersects(target.Hitbox))
                    continue;

                target.Kill();
                Projectile.localAI[0] += target.damage;
                CombatText.NewText(Projectile.getRect(), Color.Orange, target.damage, true, true);
                SoundEngine.PlaySound(SoundID.NPCHit34, Projectile.position);
                Projectile.alpha -= 40;
                Projectile.scale += 0.04f;

                if (Projectile.localAI[0] < (npc.type == NPCType<KS3>() ? 3000 : 9000))
                    continue;

                SoundEngine.PlaySound(SoundID.NPCDeath56, Projectile.position);
                for (int k = 0; k < 60; k++)
                {
                    Vector2 vector;
                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                    vector.X = (float)(Math.Sin(angle) * 88);
                    vector.Y = (float)(Math.Cos(angle) * 88);
                    Dust dust2 = Main.dust[Dust.NewDust(Projectile.Center + vector, 2, 2, DustID.Frost, 0f, 0f, 100, default, 3f)];
                    dust2.noGravity = true;
                    dust2.velocity = Projectile.DirectionTo(dust2.position) * 4f;
                }
                Projectile.Kill();
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle rect = texture.Frame(1, 2, 0, 1);
            Vector2 drawOrigin = rect.Size() / 2;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(RedeColor.FadeColour1 with { A = 0 }) * .5f, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            rect = texture.Frame(1, 2, 0, 0);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
    public class KS3_Shield2 : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/BubbleShield";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 175;
            Projectile.height = 175;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White.WithAlpha(0) * Projectile.Opacity;
        }

        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC is not KS3)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = npc.Center;
            if (Projectile.alpha > 0)
                Projectile.alpha -= 5;

            if (npc.dontTakeDamage && (npc.ModNPC as KS3).phase < 5)
                return;

            for (int k = 0; k < 20; k++)
            {
                Vector2 vector;
                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                vector.X = (float)(Math.Sin(angle) * 88);
                vector.Y = (float)(Math.Cos(angle) * 88);
                Dust dust2 = Main.dust[Dust.NewDust(Projectile.Center + vector, 2, 2, DustID.Frost, 0f, 0f, 100, default, 3f)];
                dust2.noGravity = true;
                dust2.velocity = -Projectile.DirectionTo(dust2.position) * 4f;
            }
            Projectile.Kill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Rectangle rect = texture.Frame(1, 2, 0, 1);
            Vector2 drawOrigin = rect.Size() / 2;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(RedeColor.FadeColour1 with { A = 0 }) * .5f, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            rect = texture.Frame(1, 2, 0, 0);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}