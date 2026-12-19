using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.Noza
{
    public class Noza_Fireball_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/Sun";
        public Vector2[] oldPos = new Vector2[8];
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;

            ElementID.ProjFire[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.scale = 0.1f;
            Projectile.Redemption().friendlyHostile = true;
        }

        private float godrayFade;
        public override void AI()
        {
            Projectile.width = Projectile.height = (int)(40 * Projectile.scale);
            Projectile.timeLeft = 10;

            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not Noza)
            {
                Projectile.Kill();
                return;
            }

            for (int i = 0; i < 3; i++)
            {
                Vector2 vel = Projectile.velocity.SafeNormalize(default).RotateRandom(0.25f) * 4;
                ParticleSystem.NewParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox) + Projectile.velocity + new Vector2(0, 4), vel, new FlameParticle(30, 0.15f), Color.OrangeRed, 0.02f * Projectile.scale);
            }

            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.velocity *= .97f;
                    godrayFade += 0.02f;
                    Projectile.localAI[0]++;

                    Projectile.scale = MathHelper.Lerp(0.1f, 2, Projectile.localAI[0] / 60f);
                    Projectile.position.X -= .5f;

                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 8;
                    if (Projectile.localAI[0] >= 60)
                    {
                        Projectile.scale = 2;

                        Projectile.localAI[0] = 0;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    Projectile.localAI[0]++;
                    if (Projectile.localAI[0] >= 49)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, Projectile.position);

                        if (HostAttacker() != null)
                            Projectile.velocity = Projectile.DirectionTo(HostAttacker().Center) * 30;
                        else
                            Projectile.velocity = new Vector2(30 * npc.spriteDirection, 0);

                        Projectile.localAI[0] = 0;
                        Projectile.ai[1] = 2;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 vel = Projectile.velocity.SafeNormalize(default).RotateRandom(0.25f) * 6;
                        ParticleSystem.NewParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox) + Projectile.velocity + new Vector2(0, 4), vel, new FlameParticle(30, 0.15f), Color.OrangeRed, 0.02f * Projectile.scale);
                    }

                    Projectile.tileCollide = true;

                    for (int k = oldPos.Length - 1; k > 0; k--)
                        oldPos[k] = oldPos[k - 1];
                    oldPos[0] = Projectile.Center;
                    break;
            }
        }
        public override void OnKill(int timeLeft)
        {
            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
            for (int i = 0; i < 50; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 3, Main.rand.Next(90, 121), 0.9f);
            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 1, Main.rand.Next(90, 121));

            SoundEngine.PlaySound(SoundID.Item100, Projectile.position);
            SoundEngine.PlaySound(CustomSounds.FireExplosion, Projectile.position);

            int boomOrigin = (int)(50 * Projectile.scale);

            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

            RedeHelper.PlayerRadiusDamage(boomOrigin, Projectile, NPCHelper.HostileProjDamageInc(Projectile.damage), Projectile.knockBack);
            RedeHelper.NPCRadiusDamage(Host(), boomOrigin, Projectile, Projectile.damage, Projectile.knockBack);

            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.OrangeTorch, Scale: 2);
                Main.dust[dust].velocity *= 6;
                Main.dust[dust].noGravity = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 600);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 600);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            Asset<Texture2D> aura = CommonTextures.HolyGlow;
            Vector2 drawOrigin = texture.Size() / 2;
            Vector2 drawOrigin2 = aura.Size() / 2;

            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.9f, 1.1f, 0.9f);
            float scale2 = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.1f, 0.9f, 1.1f);
            float colourScale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.4f, 0.6f, 0.4f);

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = Projectile.scale * (1 + fluctuate);

                Color godrayColor = Color.Lerp(Color.OrangeRed, Color.White * Projectile.Opacity, 0.5f);
                godrayColor.A = 0;
                RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor * godrayFade, 80 * modifiedScale * Projectile.Opacity, 10 * modifiedScale * Projectile.Opacity, 16);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (Projectile.ai[1] == 2)
            {
                for (int i = 0; i < oldPos.Length; i++)
                {
                    Vector2 drawPos = oldPos[i] - Main.screenPosition;
                    Color color = Color.OrangeRed * ((oldPos.Length - i) / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale * scale * ((oldPos.Length - i) / (float)oldPos.Length), 0, 0);
                }
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.OrangeRed), Projectile.rotation, drawOrigin, Projectile.scale * scale, 0, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.OrangeRed), -Projectile.rotation, drawOrigin, Projectile.scale * scale2, 0, 0);

            Main.EntitySpriteDraw(aura.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.OrangeRed) * colourScale, Projectile.rotation, drawOrigin2, Projectile.scale * scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            return false;
        }
    }
}