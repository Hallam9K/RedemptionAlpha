using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Erhan
{
    public class Erhan_HolyShield : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Holy Shield");
        }
        public override void SetDefaults()
        {
            Projectile.width = 84;
            Projectile.height = 84;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
        }
        public override void AI()
        {
            Player player = Main.player[RedeHelper.GetNearestAlivePlayer(Projectile)];
            NPC host = Main.npc[(int)Projectile.ai[0]];
            if (!host.active || (host.type != NPCType<Erhan>() && host.type != NPCType<ErhanSpirit>()))
                Projectile.Kill();
            Projectile.timeLeft = 10;
            Projectile.rotation = (host.Center - Projectile.Center).ToRotation();

            if (host.ai[0] != 3)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }

            float offset = 0;
            switch (Projectile.ai[1])
            {
                case 1:
                    offset = MathHelper.PiOver2;
                    break;
                case 2:
                    offset = -MathHelper.PiOver2;
                    break;
                case 3:
                    offset = MathHelper.Pi;
                    break;
            }
            Projectile.localAI[0].SlowRotation((player.Center - host.Center).ToRotation() - MathHelper.PiOver4 + offset, (float)Math.PI / 60);
            Projectile.Center = host.Center + Vector2.One.RotatedBy(Projectile.localAI[0]) * 50;

            if (Projectile.alpha < 100)
            {
                foreach (Projectile target in Main.ActiveProjectiles)
                {
                    if (!ProjReflect.HostileReflectCheck(Projectile, target, host, 100) || ProjReflect.ProjBlockBlacklist(target))
                        continue;

                    if (target.velocity.Length() == 0 || !Projectile.Hitbox.Intersects(target.Hitbox))
                        continue;

                    SoundEngine.PlaySound(SoundID.Item29, Projectile.position);
                    RedeDraw.SpawnExplosion(target.Center, new Color(246, 255, 148), shakeAmount: 0, scale: .5f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");
                    if (ProjectileID.Sets.CultistIsResistantTo[target.type])
                    {
                        target.Kill();
                        continue;
                    }
                    ProjReflect.HostileReflectEffect(target, false);
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0f, 0.15f, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale + scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}