using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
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

namespace Redemption.NPCs.Bastion.Hollowfire
{
    public class HollowfireSun_Proj : ModRedeProjectile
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
        public override bool CanHitPlayer(Player target)
        {
            if (Projectile.ai[2] < 0)
                return base.CanHitPlayer(target);
            return !Main.npc[(int)Projectile.ai[2]].friendly;
        }

        public ref float Charged => ref Projectile.localAI[2];
        bool IsPurple => Projectile.ai[0] == 1;

        private float godrayFade;
        public Vector2 mark;
        public bool spawned;
        public override void AI()
        {
            if (!spawned)
            {
                if (IsPurple)
                    Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Shadow] = 1;

                spawned = true;
            }
            Projectile.width = Projectile.height = (int)(40 * Projectile.scale);
            Projectile.timeLeft = 10;

            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not HollowfireDemon || npc.ai[0] != (int)HollowfireDemon.ActionState.SpellOrb)
            {
                Projectile.Kill();
                return;
            }

            float maxScale = Main.getGoodWorld ? 6 : 2;
            Color color = IsPurple ? Color.Purple : Color.Orange;

            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.Center = npc.Center - new Vector2(0, 70);
                    godrayFade += 0.02f;
                    Projectile.scale += 0.03f;
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 8;
                    if (Projectile.scale >= 1)
                    {
                        Projectile.localAI[1] = 30;
                        Projectile.scale = 1;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    Projectile.Center = npc.Center - new Vector2(0, 70);
                    int time = Main.getGoodWorld ? 2 : 10;
                    if (Projectile.localAI[0]++ % time == 0 && Projectile.scale < maxScale && npc.ai[2] < 2)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot.WithVolumeScale(.6f), Projectile.Center);
                        if (Projectile.owner == Main.myPlayer)
                        {
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center - new Vector2(0, 16), RedeHelper.PolarVector(Main.rand.Next(5, 9), (Projectile.Center - npc.Center).ToRotation() + (MathHelper.PiOver2 * (Main.rand.NextBool() ? -1 : 1))), ProjectileType<HollowfireSunCharge_Proj>(), Projectile.damage / 2, 0, Main.myPlayer, Projectile.whoAmI, ai2: npc.whoAmI);
                        }
                    }
                    if (Projectile.scale >= 1.1f && Charged == 0)
                    {
                        RedeDraw.SpawnExplosion(Projectile.Center, color, shakeAmount: 0, scale: 2, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.NebSound2 with { Pitch = .2f, Volume = .5f }, Projectile.position);

                        if (Projectile.owner == Main.myPlayer)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), npc.Center, Vector2.Zero, ProjectileType<HollowfireSun_Crosshair>(), 0, 0, Main.myPlayer, Projectile.whoAmI, ai2: npc.whoAmI);

                        Charged = 1;
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.scale >= maxScale && Charged < 2)
                    {
                        RedeDraw.SpawnExplosion(Projectile.Center, color, shakeAmount: 0, scale: 5, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.NebSound2 with { Volume = .5f }, Projectile.position);
                        Charged = 2;
                        Projectile.netUpdate = true;
                    }
                    if (npc.ai[2] >= 3)
                    {
                        if (Projectile.scale >= 1.1f && npc.HasValidTarget)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, Projectile.position);

                            mark = HostAttacker().Center;

                            Projectile.velocity = RedeHelper.GetArcVel(Projectile.Center, mark, 0.2f, 60, null, maxXvel: 20);
                            Projectile.localAI[0] = 0;
                            Projectile.ai[1] = 2;
                            Projectile.netUpdate = true;
                        }
                        else
                            Projectile.Kill();
                    }
                    break;
                case 2:
                    Projectile.velocity.Y += .2f;

                    Projectile.localAI[0]++;
                    if (Projectile.DistanceSQ(mark) < 20 * 20 || Projectile.localAI[0] >= 120)
                    {
                        Projectile.Kill();
                        return;
                    }

                    for (int k = oldPos.Length - 1; k > 0; k--)
                        oldPos[k] = oldPos[k - 1];
                    oldPos[0] = Projectile.Center;
                    break;
            }
            Projectile.scale = MathHelper.Min(Projectile.scale, maxScale);
        }
        public override void OnKill(int timeLeft)
        {
            Color[] emberColors = IsPurple ? RedeParticleManager.purpleEmberColors : RedeParticleManager.emberColors;

            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20 * (Projectile.scale * 2);
            for (int i = 0; i < 80; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 3 * Projectile.scale, emberColors, Main.rand.Next(90, 121), 0.9f);
            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 1, emberColors, Main.rand.Next(90, 121));

            SoundEngine.PlaySound(SoundID.Item100 with { Volume = 1 * Projectile.scale, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest }, Projectile.position);
            SoundEngine.PlaySound(CustomSounds.FlameRise with { Pitch = -.3f }, Projectile.position);

            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

            int boomOrigin = (int)(80 * Projectile.scale);

            RedeHelper.PlayerRadiusDamage(boomOrigin, Projectile, NPCHelper.HostileProjDamageInc(Projectile.damage), Projectile.knockBack);
            RedeHelper.NPCRadiusDamage(Host(), boomOrigin, Projectile, Projectile.damage, Projectile.knockBack);

            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, IsPurple ? DustID.Shadowflame : DustID.OrangeTorch, Scale: 2);
                Main.dust[dust].velocity *= 6;
                Main.dust[dust].noGravity = true;
            }
        }
        public override bool SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[1] == 2)
                modifiers.FinalDamage *= (Projectile.scale + 1) / 2;
            else
                modifiers.FinalDamage *= MathF.Pow(Projectile.scale, 1) / 2;

            return true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (IsPurple)
                target.AddBuff(BuffID.ShadowFlame, 600);
            else
                target.AddBuff(BuffID.OnFire3, 600);
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Projectile.ai[1] == 2)
                modifiers.FinalDamage *= (Projectile.scale + 1) / 2;
            else
                modifiers.FinalDamage *= MathF.Pow(Projectile.scale, 1) / 2;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (IsPurple)
                target.AddBuff(BuffID.ShadowFlame, 600);
            else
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
            Color baseColor = IsPurple ? new Color(195, 68, 234) : new Color(235, 113, 67);

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = Projectile.scale * (1 + fluctuate);

                Color godrayColor = Color.Lerp(baseColor, Color.White * Projectile.Opacity, 0.5f);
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
                    Color color = baseColor * ((oldPos.Length - i) / (float)oldPos.Length);
                    Main.EntitySpriteDraw(texture.Value, drawPos, null, Projectile.GetAlpha(color), Projectile.rotation, drawOrigin, Projectile.scale * scale * ((oldPos.Length - i) / (float)oldPos.Length), 0, 0);
                }
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(baseColor), Projectile.rotation, drawOrigin, Projectile.scale * scale, 0, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(baseColor), -Projectile.rotation, drawOrigin, Projectile.scale * scale2, 0, 0);

            Main.EntitySpriteDraw(aura.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(baseColor) * colourScale, Projectile.rotation, drawOrigin2, Projectile.scale * scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            return false;
        }
    }
    public class HollowfireSunCharge_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180 + 60;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.scale = Main.rand.NextFloat(0.4f, 0.6f);
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool CanHitPlayer(Player target)
        {
            if (Projectile.ai[2] < 0)
                return base.CanHitPlayer(target);
            return !Main.npc[(int)Projectile.ai[2]].friendly;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 400);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 400);
        }
        public override void AI()
        {
            if (Projectile.timeLeft <= 60)
            {
                Projectile.alpha = 255;
                Projectile.hostile = false;
                Projectile.friendly = false;
                Projectile.velocity *= 0.1f;
                return;
            }
            Projectile sun = Main.projectile[(int)Projectile.ai[0]];
            if (!sun.active || sun.type != ProjectileType<HollowfireSun_Proj>())
            {
                Projectile.timeLeft = 60;
                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Move(sun.Center, 35, 40);
            if (Projectile.Hitbox.Intersects(sun.Hitbox))
            {
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact.WithVolumeScale(.6f), Projectile.Center);
                sun.scale += 0.02f;
                sun.netUpdate = true;
                Projectile.timeLeft = 60;
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Torch, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                Main.dust[dust].noGravity = true;
            }
        }
        private readonly int NUMPOINTS = 20;
        public Color baseColor = new(255, 220, 71);
        public Color endColor = Color.White;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private float thickness = 2f;

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Main.dedServ && !Main.gamePaused)
            {
                TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center);
                TrailHelper.ManageBasicTrail(RedeGraphics.Instance.Primitives, cache, cache2, ref trail, ref trail2, Projectile.Center + Projectile.velocity, baseColor, endColor, baseColor, thickness);
            }
            Main.spriteBatch.End();
            Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["sampleTexture"]?.SetValue(Request<Texture2D>("Redemption/Textures/Trails/GlowTrail").Value);
            effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
            effect.Parameters["repeats"]?.SetValue(1f);

            trail?.Render(effect);
            trail2?.Render(effect);

            Main.spriteBatch.Begin(default, default, default, default, default, default, Main.GameViewMatrix.ZoomMatrix);

            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            Vector2 drawOrigin = texture.Size() / 2;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, new(255, 220, 71), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class HollowfireSun_Crosshair : ModRedeProjectile
    {
        public override string Texture => "Redemption/Projectiles/Magic/Divinity_Crosshair";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 58;
            Projectile.height = 58;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.alpha = 255;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.timeLeft = 4;
            Projectile.rotation = Main.GlobalTimeWrappedHourly * 3;
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not HollowfireDemon || npc.ai[0] != (int)HollowfireDemon.ActionState.SpellOrb)
            {
                Projectile.Kill();
                return;
            }
            Projectile sun = Main.projectile[(int)Projectile.ai[0]];
            if (!sun.active || sun.type != ProjectileType<HollowfireSun_Proj>())
            {
                Projectile.Kill();
                return;
            }

            if (sun.ModProjectile is HollowfireSun_Proj sunEntity && sunEntity.mark != Vector2.Zero)
                Projectile.Center = sunEntity.mark;
            else
            {
                if (npc.HasValidTarget)
                    Projectile.Center = npc.GetTargetData().Center;
            }
            Projectile.alpha -= 10;
            Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 50);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White) * 0.5f, -Projectile.rotation, drawOrigin, Projectile.scale * 1.5f, SpriteEffects.None, 0);
            return false;
        }
    }
}