using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bastion.Noza
{
    public class Noza_BigBlast_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/FireBlast";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjFire[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 192;
            Projectile.height = 192;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.hide = true;
            Projectile.scale = 4;
            Projectile.Redemption().friendlyHostile = true;
            Projectile.Redemption().ParryBlacklist = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] <= 120)
            {
                radiusOpacity = MathHelper.Lerp(0, 1, Projectile.localAI[0] / 60f);
                return;
            }

            Projectile.alpha = 0;

            if (radiusOpacity > 0)
                radiusOpacity -= .2f;

            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 5)
                {
                    if (Projectile.localAI[1] != 0)
                    {
                        Projectile.Kill();
                    }

                    Projectile.frame = 0;
                    Projectile.localAI[1] = 1;
                }
            }
            if (Projectile.localAI[0] == 122)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.HeavyExplosion1.WithVolumeScale(2.5f).WithPitchOffset(1f), Projectile.position);

                if (Main.LocalPlayer.DistanceSQ(Projectile.Center) < 1800 * 1800)
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 50;

                RedeDraw.SpawnExplosion(Projectile.Center, Color.OrangeRed, scale: 8);
                for (int i = 0; i < 100; i++)
                    RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(50), 5, Main.rand.Next(90, 121), 0.9f);

                for (int i = 0; i < 40; i++)
                {
                    RedeParticleManager.CreateEmberBurstParticle(RedeHelper.RandAreaInEntity(Projectile), RedeHelper.Spread(20), Main.rand.NextFloat(1f, 2f), RedeParticleManager.nozaMagicColors, 120, .97f);
                }
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.localAI[0] >= 122 && Projectile.localAI[0] <= 126 && MiscHelper.CheckCircularCollision(Projectile.Center, 647, targetHitbox))
                return true;
            return false;
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.Knockback.Base += 18;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 900);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 900);
        }

        float radiusOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(5, 2, Projectile.frame, (int)Projectile.localAI[1]);
            Vector2 drawOrigin = rect.Size() / 2;

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale * 1.8f, 0, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.IndianRed), Projectile.rotation + .3f, drawOrigin, Projectile.scale * 2.2f, 0, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.Red), Projectile.rotation - .3f, drawOrigin, Projectile.scale * 2.6f, 0, 0);

            if (radiusOpacity <= 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
                return false;
            }

            Asset<Texture2D> radius = CommonTextures.FadeTelegraph;
            Asset<Texture2D> radius2 = CommonTextures.RadialTelegraph1;

            Vector2 origin = new Vector2(radius2.Width() / 2, 205);
            Main.EntitySpriteDraw(radius2.Value, Projectile.Center + new Vector2(0, 14) - Main.screenPosition, null, Color.IndianRed * radiusOpacity * .5f, MathHelper.Pi, origin, Projectile.scale * 0.85f, 0, 0);

            origin = new Vector2(0, radius.Height() / 2);
            Main.EntitySpriteDraw(radius.Value, Projectile.Center + new Vector2(0, 2) - Main.screenPosition, null, Color.IndianRed * radiusOpacity * .8f, -MathHelper.PiOver2, origin, Projectile.scale * 0.65f * 4, 0, 0);
            Main.EntitySpriteDraw(radius.Value, Projectile.Center + new Vector2(0, 2) - Main.screenPosition, null, Color.Red * radiusOpacity, -MathHelper.PiOver2, origin, Projectile.scale * 0.675f * 4, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}