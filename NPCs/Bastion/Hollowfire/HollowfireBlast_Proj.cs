using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bastion.Hollowfire
{
    public class HollowfireBlast_Proj : ModRedeProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DD2ExplosiveTrapT3Explosion;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 130;
            Projectile.height = 130;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool CanHitPlayer(Player target)
        {
            if (Projectile.ai[2] < 0)
                return base.CanHitPlayer(target);
            return !Main.npc[(int)Projectile.ai[2]].friendly;
        }

        bool IsPurple => Projectile.ai[1] == 1;

        float squishX;
        float squishY;

        float startRot;
        int startDir;
        public override void AI()
        {
            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 5)
                    Projectile.Kill();
            }
            squishX -= .07f;
            squishY += .04f;
            flareOpacity -= .1f;

            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not HollowfireDemon demon)
            {
                Projectile.Kill();
                return;
            }
            if (startRot == 0)
                startRot = demon.NewArmRot[(int)Projectile.ai[0]];
            if (startDir == 0)
                startDir = npc.spriteDirection;

            Projectile.rotation = startDir == 1 ? MathHelper.PiOver2 : -MathHelper.PiOver2;
            Projectile.Center = npc.Center + demon.ArmsPos[(int)Projectile.ai[0]] + RedeHelper.OffsetWithRotation(startRot, 0, 60);

            if (Projectile.frame > 2)
            {
                Projectile.hostile = false;
                Projectile.friendly = false;
            }
        }
        float flareOpacity = 1;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Asset<Texture2D> flare = CommonTextures.BigFlare;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2f + new Vector2(0, 56);
            Color color = IsPurple ?  Color.Purple : Color.White;

            for (int i = 0; i < 4; i++)
                Main.EntitySpriteDraw(texture.Value, position + RedeHelper.OffsetWithRotation(Projectile, 0, 56) + RedeHelper.Spread(4), new Rectangle?(rect), Projectile.GetAlpha(color.WithAlpha(0)) * .5f, Projectile.rotation, origin, new Vector2(Projectile.scale + squishX, Projectile.scale + squishY), 0, 0);

            Main.EntitySpriteDraw(flare.Value, position + RedeHelper.OffsetWithRotation(Projectile, 0, 56), null, Projectile.GetAlpha(color.WithAlpha(0)) * flareOpacity, Projectile.rotation, flare.Size() / 2, Projectile.scale * .3f, 0, 0);

            color = IsPurple ? Color.Violet : Color.Orange;
            Main.EntitySpriteDraw(flare.Value, position + RedeHelper.OffsetWithRotation(Projectile, 0, 56), null, Projectile.GetAlpha(color.WithAlpha(0)) * flareOpacity, Projectile.rotation, flare.Size() / 2, Projectile.scale * .5f, 0, 0);
            return false;
        }
    }
}