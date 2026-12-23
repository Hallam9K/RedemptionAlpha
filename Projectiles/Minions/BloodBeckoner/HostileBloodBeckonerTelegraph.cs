using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Textures;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.BloodBeckoner
{
    public class HostileBloodBeckonerTelegraph : ModProjectile
    {
        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 9999;
            Projectile.hide = true;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            if (Projectile.ai[0] <= 120)
            {
                float timer = Projectile.ai[0];

                telegraphStrength = MathHelper.Lerp(0f, 1f, timer / 120f);
            }

            if (Projectile.ai[0] == 120 && Projectile.ShouldHandleNet())
            {
                if (Projectile.ai[1] == 0)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<HostileBloodBeckonerMinion_Fist>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
                else
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<HostileBloodBeckonerMinion_Tendril>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 8);
                }
            }

            if (Projectile.ai[0] >= 120 && Projectile.ai[0] <= 150)
            {
                float timer = Projectile.ai[0] - 120;

                telegraphStrength = MathHelper.Lerp(1f, 0f, timer / 30f);
            }

            if (Projectile.ai[0] >= 150)
            {
                Projectile.Kill();
                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(-90);

            Projectile.ai[0]++;
        }

        float telegraphStrength = 0f;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D telegraph = CommonTextures.Ray.Value;

            if (telegraphStrength > 0f)
            {
                Main.EntitySpriteDraw(telegraph, Projectile.Center - Main.screenPosition, null, new Color(182, 12, 12) * telegraphStrength, Projectile.rotation, new Vector2(telegraph.Width / 2, 10f), new Vector2(3f, 2f) * telegraphStrength * 2f, SpriteEffects.None, 0);
            }

            return false;
        }
    }
}