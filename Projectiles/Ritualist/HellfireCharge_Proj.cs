using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Ritualist
{
    public class HellfireCharge_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Hellfire Charge");
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 1200;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
        }
        private Vector2 pos;
        private float rot;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[0]];

            if (Projectile.localAI[0] == 0)
            {
                rot = Main.rand.NextBool(2) ? 0.1f : -0.1f;
                pos = new Vector2(Main.rand.Next(0, npc.width), Main.rand.Next(0, npc.height));

                Projectile.localAI[0] = 1;
            }
            
            if (!npc.active)
                Projectile.Kill();

            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.3f, Projectile.Opacity * 0.1f, Projectile.Opacity * 0.1f);
            Projectile.velocity *= 0;
            Projectile.Center = npc.position + pos;
            Projectile.rotation += rot;

            if (Projectile.ai[1] > 0)
            {
                if (Projectile.ai[2] > 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode with { MaxInstances = 5 }, Projectile.position);
                    RedeDraw.SpawnExplosion(Projectile.Center, Color.Orange, 6, 4, 10, 1, 0.5f);
                    RedeHelper.NPCRadiusDamage(Projectile.Center, 100, Projectile, Projectile.damage, Projectile.knockBack, Projectile.CritChance, -1, false);
                    Projectile.Kill();
                }

                if (Projectile.OwnedLocally && Main.rand.NextBool(4))
                {
                    Projectile.ai[2] = 1;
                    Projectile.netUpdate = true;
                }
            }

            if (Projectile.alpha >= 0)
            {
                Projectile.alpha -= 10;
            }
            else
                Projectile.alpha = 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Vector2 drawOrigin = new(glow.Width / 2, glow.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Color.Orange * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale * 0.3f, 0, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Color.Orange * Projectile.Opacity, -Projectile.rotation, drawOrigin, Projectile.scale * 0.3f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}