using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class ClockworkClock_Wave : ModProjectile
    {
        public override string Texture => "Redemption/Textures/Shockwave";
        public override void SetStaticDefaults()
        {
            ElementID.ProjPsychic[Type] = true;
            ProjectileID.Sets.SentryShot[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.alpha = 100;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (Projectile.ai[0] == 1 && Projectile.ai[1] == 0)
            {
                Projectile.alpha = 200;
                Projectile.ai[1] = 1;
            }
            Projectile.localAI[0]++;
            Projectile.alpha += 5;
            Projectile.scale += 0.3f;
            if (Projectile.localAI[0] == 5)
            {
                RedeHelper.NPCRadiusDamage(Projectile.Center, 1600, Projectile, Projectile.damage, Projectile.knockBack, 0, -1, false);
                if (Projectile.ai[0] is 0)
                {
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        Projectile proj = Main.projectile[i];
                        if (!proj.active || !proj.hostile || proj.type == Projectile.type || proj.type == ProjectileType<ClockworkClock>())
                            continue;
                        if (!proj.GetGlobalProjectile<TimeStopProjectile>().TimeFreezeImmune && proj.Distance(Projectile.Center) < 800)
                            proj.GetGlobalProjectile<TimeStopProjectile>().TimeFrozen = 180;
                    }
                }
            }
            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] is 0)
            {
                target.GetGlobalNPC<TimeStopNPC>().ResetRotation();
                target.AddBuff(BuffType<TimeFrozenDebuff>(), 180);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, position, null, (Projectile.ai[0] is 0 ? Color.Gold : lightColor) * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}