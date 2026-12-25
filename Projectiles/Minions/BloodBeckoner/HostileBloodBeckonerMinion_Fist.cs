using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions.BloodBeckoner
{
    public class HostileBloodBeckonerMinion_Fist : ModProjectile
    {
        public override string Texture => ModContent.GetInstance<BloodBeckonerMinion_Fist>().Texture;

        private Vector2 originCenter;
        public ref float AIState => ref Projectile.ai[1];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
            ElementID.ProjEarth[Type] = true;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 110;
            Projectile.height = 110;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.hide = true;
            Projectile.alpha = 0;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        private float startRotation;
        public override void OnSpawn(IEntitySource source)
        {
            startRotation = Projectile.velocity.ToRotation();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (originCenter == default)
            {
                Projectile.position += Projectile.velocity * 10;
                originCenter = Projectile.Center;

                RedeDraw.SpawnExplosion(originCenter, Color.IndianRed, shakeAmount: 0, noDust: true, scale: 4, tex: "Redemption/Textures/BigFlare");
                RedeDraw.SpawnExplosion(originCenter, Color.Red, shakeAmount: 0, noDust: true, scale: 3, tex: "Redemption/Textures/BigFlare");

                for (int i = 0; i < 60; i++)
                {
                    RedeParticleManager.CreateSpeedParticle(originCenter, RedeHelper.PolarVector(Main.rand.NextFloat(40, 60), RedeHelper.RandomRotation()), 1, Color.IndianRed.WithAlpha(0), 0.91f, 40, 0, 100);
                }

                Projectile.velocity *= -1;
            }

            switch (AIState)
            {
                default:
                    bool tileCollide = Collision.SolidCollision(Projectile.position + new Vector2(20), Projectile.width - 40, Projectile.height - 40);
                    if (Projectile.localAI[0]++ >= 1 && (tileCollide || Projectile.DistanceSQ(originCenter) > 170 * 170))
                    {
                        if (Projectile.localAI[1] == 0)
                        {
                            SoundEngine.PlaySound(CustomSounds.StoneBlast, Projectile.position);
                            SoundEngine.PlaySound(CustomSounds.VoidGate, Projectile.Center);
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;

                            for (int i = 0; i < 60; i++)
                            {
                                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType<SlateRubbleDust>(), -Projectile.velocity.X / 4, -Projectile.velocity.Y / 4, Scale: Main.rand.NextFloat(1, 1.5f));
                                Main.dust[d].fadeIn = 400;
                            }
                            for (int i = 0; i < 20; i++)
                            {
                                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Crimstone, -Projectile.velocity.X / 3, -Projectile.velocity.Y / 3, Scale: Main.rand.NextFloat(1, 1.5f));
                            }
                            Projectile.localAI[1] = 1;
                        }

                        Projectile.velocity *= 0f;
                    }

                    scale += 0.1f;

                    if (scale >= 1 && Projectile.localAI[0] > 15)
                    {
                        Projectile.localAI[0] = 0;
                        Projectile.localAI[1] = 0;
                        AIState = 1;
                    }
                    break;
                case 1:
                    Projectile.velocity *= .98f;
                    Projectile.localAI[1] += .05f;
                    if (Projectile.localAI[0]++ > 20)
                    {
                        Projectile.Move(originCenter, 20, 1);
                        Projectile.scale -= 0.1f;
                        scale -= 0.04f;
                        if (Projectile.DistanceSQ(originCenter) < 50 * 50)
                        {
                            if (scale <= 0)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, Projectile.position);
                                Projectile.Kill();
                            }
                        }
                    }
                    break;
            }

            scale = MathHelper.Clamp(scale, 0, 1);
            Projectile.scale = MathHelper.Clamp(Projectile.scale, 0, 1);
            glowOpacity -= 0.04f;
            glowOpacity = MathHelper.Min(glowOpacity, 1);

            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = originCenter;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
            Projectile.localAI[1] = MathHelper.Min(Projectile.localAI[1], 1);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            Vector2 pos = Vector2.Lerp(Projectile.Center, target.Center, .75f);
            for (int i = 0; i < 14; i++)
            {
                if (i % 2 == 0)
                    RedeParticleManager.CreateImpactParticle(pos, Main.rand.NextVector2Circular(25, 25), 1f, new Color(255, 10, 10));

                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                RedeParticleManager.CreateAdditiveGlowParticle(pos + new Vector2(Main.rand.NextFloat(40)).RotatedBy(angle), new Vector2(Main.rand.NextFloat(20)).RotatedBy(angle), new Vector2(1, 0.1f), new Color(255, 10, 10), 60);
            }
        }

        float scale = 1;
        float glowOpacity = 1;
        float drawTimer;
        Asset<Texture2D> armTex;
        Asset<Texture2D> portalTex;
        public override bool PreDraw(ref Color lightColor)
        {
            if (originCenter == default)
                return false;

            portalTex ??= Request<Texture2D>("Redemption/Textures/DarkSoulTex");
            Asset<Texture2D> portalSpiral = CommonTextures.SpiritPortalTex;

            Asset<Texture2D> flare = CommonTextures.BigFlare;

            float flareScale = Projectile.scale * Main.rand.NextFloat(.9f, 1.1f);
            Main.EntitySpriteDraw(flare.Value, originCenter - Main.screenPosition, null, Color.IndianRed.WithAlpha(0) * scale, 0, flare.Size() / 2, flareScale, 0, 0);
            Main.EntitySpriteDraw(flare.Value, originCenter - Main.screenPosition, null, Color.Red.WithAlpha(0) * scale, 0, flare.Size() / 2, flareScale * .5f, 0, 0);
            Main.EntitySpriteDraw(flare.Value, originCenter - Main.screenPosition, null, Color.DarkRed.WithAlpha(0) * scale, 0, flare.Size() / 2, flareScale * .25f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            DrawPortal(portalTex.Value, originCenter, Color.DarkRed * scale, Projectile.rotation + Main.GlobalTimeWrappedHourly * 2, scale * 1.5f);
            DrawPortal(portalSpiral.Value, originCenter, Color.Red.WithAlpha(0) * scale, Projectile.rotation + Main.GlobalTimeWrappedHourly * 2, scale * 1.5f);
            DrawPortal(portalSpiral.Value, originCenter, Color.DarkRed.WithAlpha(0) * scale, Projectile.rotation - Main.GlobalTimeWrappedHourly * 3, scale * 1);
            DrawPortal(portalSpiral.Value, originCenter, Color.Red.WithAlpha(0) * scale, Projectile.rotation - Main.GlobalTimeWrappedHourly * 1, scale * 2);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            /*
            Main.EntitySpriteDraw(portalTex.Value, originCenter - Main.screenPosition, null, Color.DarkRed * scale, Projectile.rotation + Main.GlobalTimeWrappedHourly * 2, portalTex.Size() / 2, Projectile.scale * scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(portalSpiral.Value, originCenter - Main.screenPosition, null, Color.Red.WithAlpha(0) * scale, Projectile.rotation + Main.GlobalTimeWrappedHourly * 2, portalSpiral.Size() / 2, Projectile.scale * scale * 1.5f, 0, 0);
            Main.EntitySpriteDraw(portalSpiral.Value, originCenter - Main.screenPosition, null, Color.DarkRed.WithAlpha(0) * scale, Projectile.rotation - Main.GlobalTimeWrappedHourly * 3, portalSpiral.Size() / 2, Projectile.scale * scale * 1f, 0, 0);
            Main.EntitySpriteDraw(portalSpiral.Value, originCenter - Main.screenPosition, null, Color.Red.WithAlpha(0) * scale, Projectile.rotation - Main.GlobalTimeWrappedHourly * 1, portalSpiral.Size() / 2, Projectile.scale * scale * 2f, 0, 0);
            */

            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            armTex ??= Request<Texture2D>(Texture + "_Arm");
            Vector2 origin;

            origin = texture.Size() / 2 + new Vector2(9, -43);

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation + MathHelper.Pi, origin, Projectile.scale, 0, 0);

            origin = armTex.Size() / 2 + new Vector2(0, -68);
            Vector2 armScale = new(1, Projectile.Distance(originCenter) / 136f);

            Main.EntitySpriteDraw(armTex.Value, originCenter - Main.screenPosition, null, Lighting.GetColor(originCenter.ToTileCoordinates()), Projectile.rotation + MathHelper.Pi, origin, Projectile.scale * armScale, 0, 0);

            origin = texture.Size() / 2 + new Vector2(9, -43);

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture.Value, ref drawTimer, Projectile.Center - Main.screenPosition, null, Color.IndianRed, Projectile.rotation + MathHelper.Pi, origin, Projectile.scale, 0, glowOpacity);

            origin = armTex.Size() / 2 + new Vector2(0, -68);
            armScale = new(1, Projectile.Distance(originCenter) / 136f);

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, armTex.Value, ref drawTimer, originCenter - Main.screenPosition, null, Color.IndianRed, Projectile.rotation + MathHelper.Pi, origin, Projectile.scale * armScale, 0, glowOpacity);

            Main.EntitySpriteDraw(flare.Value, originCenter - Main.screenPosition, null, Color.Black * scale, 0, flare.Size() / 2, flareScale, 0, 0);

            return false;
        }
        private void DrawPortal(Texture2D tex, Vector2 pos, Color col, float rotation, float scale)
        {
            Effect effect = Request<Effect>("Redemption/Effects/Portal").Value;
            effect.Parameters["uTexture"]?.SetValue(tex);
            effect.Parameters["uRotation"]?.SetValue(rotation);
            effect.Parameters["uColor"]?.SetValue(col.ToVector4());

            TetragonPrimitive tetra = new()
            {
                Position = pos - Main.screenPosition,
                Rotation = startRotation,
                Width = 50 * scale,
                Height = 150 * scale,
                Color = Color.White,
            };
            PrimitiveRenderer.DrawPrimitiveShape(tetra, effect);
        }
    }
}