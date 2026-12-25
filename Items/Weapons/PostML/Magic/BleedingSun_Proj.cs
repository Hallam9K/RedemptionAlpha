using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Armor.PostML.Vorti;
using Redemption.Particles;
using Redemption.Projectiles.Magic;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Magic
{
    public class BleedingSun_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Magic/BleedingSun";
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 40;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ownerHitCheck = true;
            Projectile.ignoreWater = true;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            float num = MathHelper.ToRadians(0f);
            Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, true);
            if (Projectile.spriteDirection == -1)
                num = MathHelper.ToRadians(180f);

            if (!player.channel)
                Projectile.Kill();

            ProjHelper.HoldOutProjBasics(Projectile, player, vector);
            Projectile.position = player.RotatedRelativePoint(player.MountedCenter + RedeHelper.PolarVector(18, Projectile.velocity.ToRotation()), true) - Projectile.Size / 2f;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            if (Projectile.localAI[0]++ == 0 && Projectile.owner == Main.myPlayer)
            {
                Projectile.alpha = 0;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, new Vector2(-1, -8), ProjectileType<BleedingSun_Sun>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>("Redemption/Items/Weapons/PostML/Magic/BleedingSun_Glow").Value;
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, new Vector2(texture.Width / 2, texture.Height / 2), Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, new Vector2(texture.Width / 2, texture.Height / 2), Projectile.scale, effects, 0);
            return false;
        }
    }
    public class BleedingSun_Sun : ModProjectile
    {
        public override string Texture => "Redemption/Textures/BleedingSun";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Sun");
            ElementID.ProjFire[Type] = true;
            ElementID.ProjBlood[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.scale = 0.1f;
            Projectile.extraUpdates = 1;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }
        private float godrayFade;
        public Vector2 mark;
        private int charged;
        public Player Owner => Main.player[Projectile.owner];
        private int maxTime;
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;
            Projectile.width = Projectile.height = (int)(40 * Projectile.scale);
            Projectile.velocity *= 0.95f;
            Projectile.timeLeft = 10;
            Projectile staff = Main.projectile[(int)Projectile.ai[0]];
            Player player = Main.player[staff.owner];

            if (Main.rand.NextBool(4))
                RedeParticleManager.CreateSpeedParticle(Projectile.Center + new Vector2(Main.rand.Next((-Projectile.width / 2), (Projectile.width / 2)), 20), new Vector2(0, Main.rand.NextFloat(15, 45)), 1, Color.DarkRed.WithAlpha(0), 0.9f, Main.rand.Next(20, 60), 0, 20 * Projectile.scale);
            if (Main.rand.NextBool(10) && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(Main.rand.Next((-Projectile.width / 2), (Projectile.width / 2)), 20), new Vector2(0, Main.rand.NextFloat(1, 6)), ProjectileID.BloodArrow, Projectile.damage / 2, 2, Projectile.owner);
                Main.projectile[p].DamageType = DamageClass.Magic;
            }

            switch (Projectile.ai[1])
            {
                case 0:
                    godrayFade += 0.02f;
                    Projectile.scale += 0.03f;
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 8;
                    if (Projectile.scale >= 1)
                    {
                        Projectile.localAI[1] = 30;
                        Projectile.scale = 1;
                        if (player.channel)
                            Projectile.ai[1] = 1;
                        else
                            Projectile.Kill();
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (player.DistanceSQ(Projectile.Center) > 1800 * 1800)
                    {
                        staff.active = false;
                        Projectile.Kill();
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.DistanceSQ(player.Center) > 600 * 600)
                    {
                        float speed = MathHelper.Lerp(2, 16, Projectile.DistanceSQ(player.Center) / 1800 / 1800);
                        Projectile.Move(player.Center - new Vector2(0, 100), speed, 20);
                    }
                    else
                    {
                        if (Main.myPlayer == Projectile.owner)
                            Projectile.Move(Main.MouseWorld, 4 / Projectile.scale, 20);
                    }
                    if (Projectile.localAI[0]++ % maxTime == 0 && Projectile.scale < 3)
                    {
                        int mana = player.inventory[player.selectedItem].mana;
                        if (BasePlayer.ReduceMana(player, mana / 10))
                        {
                            SoundEngine.PlaySound(CustomSounds.BloodBlast.WithVolumeScale(0.2f), Projectile.Center);
                            if (Projectile.owner == Main.myPlayer)
                            {
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), staff.Center, RedeHelper.PolarVector(Main.rand.Next(5, 9), (Main.MouseWorld - player.Center).ToRotation() + (MathHelper.PiOver2 * (Main.rand.NextBool() ? -1 : 1))), ProjectileType<BleedingSun_Ball>(), Projectile.damage / 2, 0, player.whoAmI, Projectile.whoAmI);
                            }
                        }
                    }
                    if (Projectile.scale >= 1.1f && !RedeHelper.AnyProjectiles(ProjectileType<BleedingSun_Crosshair>()))
                    {
                        if (charged == 0)
                        {
                            RedeDraw.SpawnExplosion(Projectile.Center, Color.Red, shakeAmount: 0, scale: 2, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.NebSound2 with { Pitch = .2f, Volume = .5f }, Projectile.position);
                            charged = 1;
                        }
                        if (Projectile.owner == Main.myPlayer)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Main.MouseWorld, Vector2.Zero, ProjectileType<BleedingSun_Crosshair>(), 0, 0, player.whoAmI, Projectile.whoAmI);
                    }
                    if (Projectile.scale >= 3 && charged < 2)
                    {
                        RedeDraw.SpawnExplosion(Projectile.Center, Color.Red, shakeAmount: 0, scale: 5, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.NebSound2 with { Volume = .5f }, Projectile.position);
                        charged = 2;
                    }
                    if (!player.channel)
                    {
                        if (Projectile.scale >= 1.1f)
                        {
                            player.RedemptionScreen().ScreenShakeIntensity += 10 * Projectile.scale;
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, Projectile.position);
                            int pieCut = 32;
                            for (int m = 0; m < pieCut; m++)
                            {
                                int dustID = Dust.NewDust(new Vector2(Projectile.Center.X - 1, Projectile.Center.Y - 1), 2, 2, DustID.Blood, 0f, 0f, 100, Color.White, 4);
                                Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(14f, 0f), m / (float)pieCut * 6.28f);
                                Main.dust[dustID].noGravity = true;
                            }
                            if (Projectile.owner == Main.myPlayer)
                                mark = Main.MouseWorld;
                            Projectile.ai[1] = 2;
                        }
                        else
                            Projectile.Kill();
                    }
                    break;
                case 2:
                    if (Projectile.DistanceSQ(mark) < 10 * 10)
                        Projectile.Kill();
                    else
                        Projectile.Move(mark, 34, 1);
                    break;
            }
            Projectile.scale = MathHelper.Min(Projectile.scale, 3);
        }
        public override void OnKill(int timeLeft)
        {
            Projectile staff = Main.projectile[(int)Projectile.ai[0]];
            Player player = Main.player[staff.owner];
            player.RedemptionScreen().ScreenShakeIntensity += 20 * (Projectile.scale * 2);
            for (int i = 0; i < 80; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 3 * Projectile.scale, Color.IndianRed, Color.DarkRed, Color.DarkRed, Main.rand.Next(20, 61), 0.9f);
            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 1, Color.IndianRed, Color.DarkRed, Color.DarkRed, Main.rand.Next(30, 61));
            SoundEngine.PlaySound(SoundID.Item100 with { Volume = 1 * Projectile.scale, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest }, Projectile.position);
            SoundEngine.PlaySound(CustomSounds.ScarletDrenchBoom, Projectile.position);

            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

            int boomOrigin = (int)(120 * Projectile.scale);
            //Rectangle boom = new((int)Projectile.Center.X - boomOrigin, (int)Projectile.Center.Y - boomOrigin, boomOrigin * 2, boomOrigin * 2);
            //RedeHelper.NPCRadiusDamage(boom, Projectile, Projectile.damage * 2, Projectile.knockBack, 0);
            RedeHelper.NPCRadiusDamage(Projectile.Center, boomOrigin * 2, Projectile, Projectile.damage, Projectile.knockBack, 100);

            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, Scale: 2);
                Main.dust[dust].velocity *= 6;
                Main.dust[dust].noGravity = true;
            }
            if (Projectile.owner == Main.myPlayer && Projectile.scale >= 1.1f)
            {
                int rand = (int)(Main.rand.Next(18, 29) * Projectile.scale);
                for (int i = 0; i < rand; i++)
                {
                    int d = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.SpreadUp(24), ProjectileType<Blood_Proj>(), Projectile.damage, 1, Main.myPlayer);
                    Main.projectile[d].usesLocalNPCImmunity = true;
                }
                int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 40f * Projectile.scale, 600f);

                Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                succModProj.effectColor = Color.DarkRed;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[1] == 2)
                modifiers.FinalDamage *= MathF.Pow(Projectile.scale, 2.2f);
            else
                modifiers.FinalDamage *= MathF.Pow(Projectile.scale, 1) / 2;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 600);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D texture2 = CommonTextures.Shockwave3.Value;
            Texture2D aura = CommonTextures.HolyGlow.Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawOrigin2 = new(aura.Width / 2, aura.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.9f, 1.1f, 0.9f);
            float scale2 = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.1f, 0.9f, 1.1f);
            float colourScale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.4f, 0.6f, 0.4f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = Projectile.scale * (1 + fluctuate);

                Color godrayColor = Color.Lerp(Color.Red, Color.White * Projectile.Opacity, 0.5f);
                RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor * godrayFade, 80 * modifiedScale * Projectile.Opacity, 10 * modifiedScale * Projectile.Opacity, 16);
            }

            Main.EntitySpriteDraw(aura, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.Red) * colourScale, Projectile.rotation, drawOrigin2, Projectile.scale * scale, effects, 0);
            Main.EntitySpriteDraw(CommonTextures.BigFlare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.Red) * colourScale, Projectile.rotation, CommonTextures.BigFlare.Size() / 2, Projectile.scale * scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.Red), -Projectile.rotation, drawOrigin, Projectile.scale * scale2 * .25f, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.IndianRed), Projectile.rotation, drawOrigin, Projectile.scale * scale * .25f, effects, 0);
            Main.EntitySpriteDraw(CommonTextures.TransitionTex.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, CommonTextures.TransitionTex.Size() / 2, Projectile.scale * scale * .15f, effects, 0);
            Main.EntitySpriteDraw(CommonTextures.TransitionTex.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, CommonTextures.TransitionTex.Size() / 2, Projectile.scale * scale * .1f, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class BleedingSun_Ball : ModProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Divinity Charge");
            ElementID.ProjFire[Type] = true;
            ElementID.ProjBlood[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.scale = Main.rand.NextFloat(0.4f, 0.6f);
        }
        public override void AI()
        {
            Projectile sun = Main.projectile[(int)Projectile.ai[0]];
            if (!sun.active || sun.type != ProjectileType<BleedingSun_Sun>())
                Projectile.Kill();

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Move(sun.Center, 35, 40);
            if (Projectile.Hitbox.Intersects(sun.Hitbox))
            {
                SoundEngine.PlaySound(SoundID.NPCHit18.WithVolumeScale(0.2f), Projectile.Center);
                sun.scale += 0.02f;
                Projectile.Kill();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 400);
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int dust = Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Blood, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                Main.dust[dust].noGravity = true;
            }
        }
        private readonly int NUMPOINTS = 20;
        public Color baseColor = Color.DarkRed;
        public Color endColor = Color.Black;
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

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.Red, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(CommonTextures.WhiteFlare.Value, Projectile.Center - Main.screenPosition, null, Color.Red, 0, CommonTextures.WhiteFlare.Size() / 2, 1, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }

    }
}
