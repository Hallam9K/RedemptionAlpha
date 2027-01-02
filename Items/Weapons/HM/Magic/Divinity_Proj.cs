using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Magic
{
    public class Divinity_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/HM/Magic/Divinity";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Divinity");
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.width = 30;
            Projectile.height = 36;
            Projectile.alpha = 255;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
        }
        public override void AI()
        {
            Player Owner = Main.player[Projectile.owner];
            float num = MathHelper.ToRadians(0f);
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            if (Projectile.spriteDirection == -1)
                num = MathHelper.ToRadians(180f);

            if (!Owner.channel)
                Projectile.Kill();

            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);
            Projectile.position = Owner.RotatedRelativePoint(playerCenter + RedeHelper.PolarVector(18, Projectile.velocity.ToRotation())) - Projectile.Size / 2f;
            Projectile.rotation = Projectile.velocity.ToRotation() + num;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            if (Projectile.alpha == 255)
            {
                Projectile.alpha = 0;
                if (Projectile.OwnedLocally)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, new Vector2(-1, -8), ProjectileType<Divinity_Sun>(), Projectile.damage, 0, Projectile.owner, Projectile.whoAmI);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>("Redemption/Items/Weapons/HM/Magic/Divinity_Glow").Value;
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, new Vector2(texture.Width / 2, texture.Height / 2), Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, new Vector2(texture.Width / 2, texture.Height / 2), Projectile.scale, effects, 0);
            return false;
        }
    }
    public class Divinity_Sun : ModProjectile
    {
        public override string Texture => "Redemption/Textures/Sun";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Sun");
            ElementID.ProjFire[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.alpha = 255;
            Projectile.scale = 0.1f;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.penetrate = -1;
        }
        public Player Owner => Main.player[Projectile.owner];
        public ref float AttackState => ref Projectile.localAI[0];
        public ref float Charged => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        private Vector2 crosshairPos;
        private float crosshairRot;
        private float crosshairOpacity;
        private float godrayFade;
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(crosshairPos);
            writer.Write(godrayFade);
            writer.Write(Projectile.scale);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            crosshairPos = reader.ReadVector2();
            godrayFade = reader.ReadSingle();
            Projectile.scale = reader.ReadSingle();
        }
        private int maxTime;
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;
            Projectile.width = Projectile.height = (int)(40 * Projectile.scale);
            Projectile.velocity *= 0.95f;
            Projectile.timeLeft = 10;
            Projectile staff = Main.projectile[(int)Projectile.ai[0]];

            switch (AttackState)
            {
                case 0:
                    godrayFade += 0.02f;
                    Projectile.scale += 0.03f;
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 8;

                    if (Projectile.scale >= 1)
                    {
                        Projectile.scale = 1;
                        if (Owner.channel)
                        {
                            AttackState = 1;
                            Projectile.netUpdate = true;
                        }
                        else
                            Projectile.Kill();
                    }
                    break;
                case 1:
                    if (Owner.DistanceSQ(Projectile.Center) > 1800 * 1800)
                    {
                        staff.active = false;
                        Projectile.Kill();
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.DistanceSQ(Owner.Center) > 300 * 300)
                    {
                        float speed = MathHelper.Lerp(2, 16, Projectile.DistanceSQ(Owner.Center) / 1800 / 1800);
                        Projectile.Move(Owner.Center - new Vector2(0, 100), speed, 20);
                    }
                    if (Timer % maxTime == 0 && Projectile.scale < 3)
                    {
                        int mana = Owner.inventory[Owner.selectedItem].mana;
                        if (BasePlayer.ReduceMana(Owner, mana / 10))
                        {
                            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, Projectile.Center);
                            if (Projectile.OwnedLocally)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), staff.Center, RedeHelper.PolarVector(Main.rand.Next(5, 9), (Main.MouseWorld - Owner.Center).ToRotation() + (MathHelper.PiOver2 * (Main.rand.NextBool() ? -1 : 1))), ProjectileType<Divinity_Ball>(), Projectile.damage / 2, 0, Owner.whoAmI, Projectile.whoAmI);
                        }
                    }
                    if (Projectile.scale >= 1.1f)
                    {
                        if (Charged == 0)
                        {
                            Charged = 1;
                            if (Projectile.OwnedLocally)
                                RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0, scale: 2, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                            SoundEngine.PlaySound(CustomSounds.NebSound2 with { Pitch = .2f, Volume = .5f }, Projectile.position);
                            Projectile.netUpdate = true;
                        }
                        if (Projectile.OwnedLocally)
                        {
                            //only visible on local client
                            crosshairRot += 0.05f;
                            crosshairOpacity = MathF.Min(1, crosshairOpacity + 0.05f);
                            crosshairPos = Main.MouseWorld;
                            Projectile.netUpdate = true;
                        }
                    }
                    if (Projectile.scale >= 3 && Charged < 2)
                    {
                        Charged = 2;
                        if (Projectile.OwnedLocally)
                            RedeDraw.SpawnExplosion(Projectile.Center, Color.White, shakeAmount: 0, scale: 5, noDust: true, tex: "Redemption/Textures/HolyGlow2");
                        SoundEngine.PlaySound(CustomSounds.NebSound2 with { Volume = .5f }, Projectile.position);
                        Projectile.netUpdate = true;
                    }
                    if (!Owner.channel)
                    {
                        if (Charged >= 1)
                        {
                            SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, Projectile.position);

                            int pieCut = 32;
                            for (int m = 0; m < pieCut; m++)
                            {
                                int dustID = Dust.NewDust(new Vector2(Projectile.Center.X - 1, Projectile.Center.Y - 1), 2, 2, DustID.OrangeTorch, 0f, 0f, 100, Color.White, 4);
                                Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(14f, 0f), m / (float)pieCut * 6.28f);
                                Main.dust[dustID].noGravity = true;
                            }
                            AttackState = 2;
                        }
                        else
                            Projectile.Kill();
                    }
                    break;
                case 2:
                    if (Projectile.DistanceSQ(crosshairPos) < 10 * 10)
                        Projectile.Kill();
                    else
                        Projectile.Move(crosshairPos, 34, 1);
                    break;
            }
            Projectile.scale = MathHelper.Min(Projectile.scale, 3);
            Timer++;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 80; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 3 * Projectile.scale, Main.rand.Next(90, 121), 0.9f);
            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 1, Main.rand.Next(90, 121));

            SoundEngine.PlaySound(SoundID.Item100 with { Volume = 1 * Projectile.scale, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest }, Projectile.position);
            SoundEngine.PlaySound(CustomSounds.FlameRise with { Pitch = -.3f }, Projectile.position);

            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[ElementID.Explosive] = ElementID.AddElement;

            int boomOrigin = (int)(120 * Projectile.scale);
            RedeHelper.NPCRadiusDamage(Projectile.Center, boomOrigin * 2, Projectile, Projectile.damage, Projectile.knockBack, 100);

            Owner.RedemptionScreen().ScreenShakeIntensity += 20 * (Projectile.scale * 2);
            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.OrangeTorch, Scale: 2);
                Main.dust[dust].velocity *= 6;
                Main.dust[dust].noGravity = true;
            }
            if (Projectile.OwnedLocally && Charged >= 1)
            {
                for (int i = 0; i < Main.rand.Next(8, 14) * Projectile.scale; i++)
                {
                    int d = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.SpreadUp(12), ProjectileID.MolotovFire3, Projectile.damage / 2, 1, Main.myPlayer);
                    Main.projectile[d].usesIDStaticNPCImmunity = false;
                    Main.projectile[d].usesLocalNPCImmunity = true;
                    Main.projectile[d].localNPCHitCooldown = 10;
                }
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (AttackState == 2)
                modifiers.FinalDamage *= MathF.Pow(Projectile.scale, 2.5f);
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
            Texture2D aura = Request<Texture2D>("Redemption/Textures/HolyGlow").Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawOrigin2 = new(aura.Width / 2, aura.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.9f, 1.1f, 0.9f);
            float scale2 = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.1f, 0.9f, 1.1f);
            float colourScale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.4f, 0.6f, 0.4f);

            if (godrayFade > 0)
            {
                float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
                float modifiedScale = Projectile.scale * (1 + fluctuate);

                Color godrayColor = Color.Lerp(new Color(252, 243, 201), Color.White * Projectile.Opacity, 0.5f);
                godrayColor.A = 0;
                RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor * godrayFade, 80 * modifiedScale * Projectile.Opacity, 10 * modifiedScale * Projectile.Opacity, 16);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale * scale, effects, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), -Projectile.rotation, drawOrigin, Projectile.scale * scale2, effects, 0);

            Main.EntitySpriteDraw(aura, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * colourScale, Projectile.rotation, drawOrigin2, Projectile.scale * scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            return false;
        }
        public override void PostDraw(Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Projectiles/Magic/Divinity_Crosshair").Value;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            Main.EntitySpriteDraw(texture, crosshairPos - Main.screenPosition, new Rectangle?(rect), Color.White * crosshairOpacity, crosshairRot, drawOrigin, 1, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, crosshairPos - Main.screenPosition, new Rectangle?(rect), Color.White * crosshairOpacity * 0.5f, -crosshairRot, drawOrigin, 1.5f, SpriteEffects.None, 0);
        }
    }
    public class Divinity_Ball : ModProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Divinity Charge");
            ElementID.ProjFire[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.scale = Main.rand.NextFloat(0.4f, 0.6f);
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.penetrate = -1;
        }
        public override void AI()
        {
            Projectile sun = Main.projectile[(int)Projectile.ai[0]];
            if (!sun.active || sun.type != ProjectileType<Divinity_Sun>())
                Projectile.Kill();

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Move(sun.Center, 35, 40);

            if (Projectile.Hitbox.Intersects(sun.Hitbox))
            {
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, Projectile.Center);
                sun.scale += 0.02f;
                sun.netUpdate = true;
                Projectile.Kill();
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 400);
        }
        public override void OnKill(int timeLeft)
        {
            if (cache != null)
            {
                for (int i = 0; i < cache.Count - 1; i++)
                {
                    Vector2 dir = cache[i].DirectionTo(cache[i + 1]);
                    Vector2 scale = new Vector2(2, 0.5f) * i / cache.Count;
                    RedeParticleManager.CreateAdditiveGlowParticle(cache[i], dir * 6, scale, Color.LightYellow * 0.5f, 12);
                }
            }
        }
        private readonly int NUMPOINTS = 20;
        public Color baseColor = new(252, 243, 201);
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

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, new Color(252, 243, 201), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
