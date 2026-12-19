using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Minibosses.EaglecrestGolem
{
    public class RockSlash_Proj : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Rock Slash");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjWind[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 82;
            Projectile.height = 82;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = false;
            Projectile.extraUpdates = 1;
            Projectile.Redemption().friendlyHostile = true;
        }
        public bool parried;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            Projectile.alpha += 4;
            if (Math.Abs(Projectile.velocity.X) > 0.2)
                Projectile.spriteDirection = -Projectile.direction;

            Projectile.velocity *= .96f;
            if (Projectile.alpha >= 255)
                Projectile.Kill();

            bool parryActive = false;
            if (Projectile.alpha <= 60)
                parryActive = true;

            NPC npc = Main.npc[(int)Projectile.ai[2]];
            npc.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);
        }

        public override bool? SafeCanHitNPC(NPC target) => Projectile.alpha <= 200 ? null : false;
        public override bool CanHitPlayer(Player target)
        {
            if (Projectile.alpha <= 40)
            {
                NPC npc = Main.npc[(int)Projectile.ai[2]];
                ProjHelper.SwordClashHostile(Projectile, npc, ref parried);
            }
            return !parried && Projectile.alpha <= 200;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            return true;
        }
    }
}