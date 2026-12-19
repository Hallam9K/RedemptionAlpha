using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Cooldowns;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Vorti
{
    public class VortiStar1 : ModProjectile
    {
        public override string Texture => "Redemption/Items/Armor/PostML/Vorti/VortiStar1";
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float Timer2 => ref Projectile.ai[1];
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.RedemptionPlayerBuff().vortiBonus || player.dead || !player.active)
                Projectile.Kill();

            Projectile.rotation += 0.02f;
            Timer += 2;
            if (Timer >= 360)
                Timer = 0;
            Projectile.timeLeft = 2;

            if (player.HasBuff(BuffType<SupernovaCooldown>()))
                Supernova();
            else
                Orbiting();

            MakeDust();
        }
        public void Orbiting()
        {
            Player player = Main.player[Projectile.owner];
            float degree = MathHelper.ToRadians(Timer);
            float x = 3 * MathF.Cos(degree);
            float y = MathF.Sin(degree);
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) + new Vector2(0, -6) + new Vector2(x, y) * 10;
        }
        public void MakeDust()
        {
            Layer l = Timer < 180 ? Layer.BeforeDust : Layer.BeforePlayers;
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 0.75f, Color.Pink, 1, 0, entity: Projectile, layer: l);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 0.75f, Color.Pink, 1, 0, entity: Projectile, layer: l);
            Lighting.AddLight(Projectile.Center, 1f, 116 / 255f, 118 / 255f);
        }
        public void Supernova()
        {
            Player player = Main.player[Projectile.owner];
            float degree = MathHelper.ToRadians(Timer);
            float x = 3 * MathF.Cos(degree);
            float y = MathF.Sin(degree);
            float height = 10 + 30 * MathF.Pow(Timer2 / 30, 2);
            float r = 1 + 7 * MathF.Sin(MathHelper.ToRadians(Timer2 * 7));
            r = MathF.Max(r, 0);
            Projectile.Center = player.Center + new Vector2(0, -height) + new Vector2(x, y) * 10 * r;
            if (Timer2++ > 30)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<VortiStar_Explosion>(), 10000, Projectile.knockBack, Main.myPlayer);
                Projectile.Kill();
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Timer < 180)
                overPlayers.Add(index);
            else
                behindNPCs.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 v = Projectile.Center;
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale * 1.3f, effects, 0);
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
    public class VortiStar2 : ModProjectile
    {
        public override string Texture => "Redemption/Items/Armor/PostML/Vorti/VortiStar2";
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float Timer2 => ref Projectile.ai[1];
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.RedemptionPlayerBuff().vortiBonus || player.dead || !player.active)
                Projectile.Kill();

            Projectile.rotation += 0.04f;
            Timer += 2;
            if (Timer >= 360)
                Timer = 0;
            Projectile.timeLeft = 2;

            if (player.HasBuff(BuffType<SupernovaCooldown>()))
                Supernova();
            else
                Orbiting();

            MakeDust();
        }
        public void MakeDust()
        {
            Layer l = Timer > 180 ? Layer.BeforeDust : Layer.BeforePlayers;
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 0.5f, Color.LightCyan, 1, 0, entity: Projectile, layer: l);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Vector2.Zero, Vector2.One * 0.5f, Color.LightCyan, 1, 0, entity: Projectile, layer: l);
            Lighting.AddLight(Projectile.Center, 152 / 255f, 159 / 255f, 1f);
        }
        public void Orbiting()
        {
            Player player = Main.player[Projectile.owner];
            float degree = MathHelper.ToRadians(Timer + 180);
            float x = 3 * MathF.Cos(degree);
            float y = MathF.Sin(degree);
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) + new Vector2(0, -6) + new Vector2(x, y) * 10;
        }
        public void Supernova()
        {
            Player player = Main.player[Projectile.owner];
            float degree = MathHelper.ToRadians(Timer + 180);
            float x = 3 * MathF.Cos(degree);
            float y = MathF.Sin(degree);
            float height = 10 + 30 * MathF.Pow(Timer2 / 30, 2);
            float r = 1 + 7 * MathF.Sin(MathHelper.ToRadians(Timer2 * 7));
            r = MathF.Max(r, 0);
            Projectile.Center = player.Center + new Vector2(0, -height) + new Vector2(x, y) * 10 * r;
            if (Timer2++ > 30)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<VortiStar_Explosion>(), 10000, Projectile.knockBack, Main.myPlayer);
                Projectile.Kill();
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Timer > 180)
                overPlayers.Add(index);
            else
                behindNPCs.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 v = Projectile.Center;
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor) * 0.5f, Projectile.rotation, drawOrigin, Projectile.scale * 1.1f, effects, 0);
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }

    public class VortiStar_Explosion : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;

        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjExplosive[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            flareScale = 7;
            dustScale = 4;
        }
        private float GlowTimer;
        private float Rot;
        public float dustScale;
        public float flareScale;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1, 146f / 255, 245f / 255);
            RedeParticleManager.CreateRainbowParticle(Projectile.Center, RedeHelper.Spread(5), Main.rand.NextFloat(.2f, .25f) * Projectile.Opacity, 1, Main.rand.Next(20, 40));

            GlowTimer += 3;
            if (Projectile.localAI[0]++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<VortiStar_Shockwave>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
                    int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 40f, 600f);

                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                    succModProj.effectColor = Main.DiscoColor;
                }

                SoundEngine.PlaySound(CustomSounds.SparkBlast with { Volume = 1.5f }, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.MissileExplosion with { Volume = 1.5f }, Projectile.position);
                SoundEngine.PlaySound(CustomSounds.ThunderExplosion with { Pitch = 1, Volume = 1.5f }, Projectile.position);

                Rot = Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4);
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;
                for (int i = 0; i < 15; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center, 1, 1, DustType<GlowDust>(), Scale: dustScale);
                    Main.dust[dust].velocity *= 3;
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].color = Main.DiscoColor.WithAlpha(0);
                }
            }
            if (Projectile.localAI[0] >= 20)
                Projectile.Kill();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (MiscHelper.CheckCircularCollision(Projectile.Center, 500, targetHitbox))
                return true;
            return null;
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Textures/BigFlare").Value;

            Texture2D teleportGlow = texture;
            Rectangle rect2 = new(0, 0, teleportGlow.Width, teleportGlow.Height);
            Vector2 origin2 = new(teleportGlow.Width / 2, teleportGlow.Height / 2);
            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Color colour2 = Color.Lerp(Main.DiscoColor, Main.DiscoColor, 1f / GlowTimer * 10f) * (1f / GlowTimer * 10f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2, Rot, origin2, flareScale / 2, SpriteEffects.None, 0);
            Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2 * 0.4f, Rot, origin2, flareScale / 2, SpriteEffects.None, 0);
            Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2, Rot, origin2, flareScale / 4, SpriteEffects.None, 0);
            Main.spriteBatch.Draw(teleportGlow, position2, new Rectangle?(rect2), colour2 * 0.4f, Rot, origin2, flareScale / 4, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
    public class VortiStar_Shockwave : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public float progress;
        public override void AI()
        {
            if (!Main.dedServ)
            {
                progress = (180f - Projectile.timeLeft) / 20f;
                float pulseCount = 1f;
                float rippleSize = 5f;
                float speed = 20;
                Filters.Scene["MoR:Shockwave"].GetShader().UseProgress(progress).UseOpacity(100f * (1 - progress / 3f));
                Projectile.localAI[1]++;
                if (Projectile.localAI[1] >= 0 && Projectile.localAI[1] <= 60)
                {
                    if (!Filters.Scene["MoR:Shockwave"].IsActive())
                    {                                                             //pulseCount rippleSize speed
                        Filters.Scene.Activate("MoR:Shockwave", Projectile.Center).GetShader().UseColor(pulseCount, rippleSize, speed).UseTargetPosition(Projectile.Center);
                    }
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
                Filters.Scene["MoR:Shockwave"].Deactivate();
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.localAI[1] >= 0 && Projectile.localAI[1] <= 60 && MiscHelper.CheckCircularCollision(Projectile.Center, (int)(1000 * progress), targetHitbox))
                return true;
            return null;
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (!target.friendly && Projectile.localAI[1] >= 0 && Projectile.localAI[1] <= 60 && MiscHelper.CheckCircularCollision(Projectile.Center, (int)(1000 * progress), target.getRect()) && target.immune[Projectile.owner] == 0)
                return null;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.knockBackResist > 0)
                target.AddBuff(BuffType<StunnedDebuff>(), 240);

            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.ShimmerArrow, settings, Projectile.owner);
        }
    }
}
