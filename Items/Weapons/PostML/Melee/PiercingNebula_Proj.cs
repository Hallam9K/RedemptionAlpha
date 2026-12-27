using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class PiercingNebula_Proj : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Neb/PNebula1";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Piercing Nebula");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ProjectileLists.ProjSpear[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 8;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.noEnchantmentVisuals = true;
            InitializeTrail();
        }
        public float vectorOffset = 0f;
        public bool offsetLeft = false;
        public ref float ProjType => ref Projectile.ai[0];
        public Vector2 originalVelocity = Vector2.Zero;
        public override void OnSpawn(IEntitySource source)
        {
            if (ProjType == -1)
                offsetLeft = false;
            if (ProjType == 1)
                offsetLeft = true;
        }
        public override void AI()
        {
            Projectile.alpha += 2;

            if (originalVelocity == Vector2.Zero)
                originalVelocity = Projectile.velocity;

            if (ProjType != 0)
            {
                if (offsetLeft)
                {
                    vectorOffset -= 0.1f * Projectile.velocity.Length() / 9f;
                    if (vectorOffset <= -1f)
                    {
                        vectorOffset = -1f;
                        offsetLeft = false;
                    }
                }
                else
                {
                    vectorOffset += 0.1f * Projectile.velocity.Length() / 9f;
                    if (vectorOffset >= 1f)
                    {
                        vectorOffset = 1f;
                        offsetLeft = true;
                    }
                }
                float velRot = BaseUtility.RotationTo(Projectile.Center, Projectile.Center + originalVelocity);
                Projectile.velocity = BaseUtility.RotateVector(default, new Vector2(Projectile.velocity.Length(), 0f), velRot + (vectorOffset * 0.5f));
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust dust = Main.dust[Dust.NewDust(Projectile.Center, 2, 2, DustType<GlowDust>(), Scale: 2 * Projectile.Opacity)];
                    dust.noGravity = true;
                    dust.noLight = true;
                    Color dustColor = new(RedeColor.NebColour.R, RedeColor.NebColour.G, RedeColor.NebColour.B) { A = 0 };
                    dust.color = dustColor * .2f * Projectile.Opacity;
                }
                if (Projectile.localAI[0]++ % 10 == 0)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.Spread(1), ProjectileType<PiercingNebula_TinyStar>(), Projectile.damage / 3, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
            }
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 1.57f;

            if (Projectile.localAI[1] == 1)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type != ProjectileType<PiercingNebula_TinyStar>() || proj.ai[0] != Projectile.whoAmI || proj.owner != Projectile.owner)
                        continue;

                    proj.ai[1] = 1;
                }
            }

            if (ProjType != 0)
            {
                if (!Main.dedServ && !Main.gamePaused)
                {
                    TrailHelper.ManageBasicCaches(ref cache, ref cache2, NUMPOINTS, Projectile.Center + Projectile.velocity);
                    ManageTrail();
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ProjType != 0)
                return;
            Projectile.localAI[1] = 1;
            Main.player[Projectile.owner].RedemptionScreen().ScreenShakeIntensity += 2;
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            RedeDraw.SpawnExplosion(Projectile.Center, Main.DiscoColor * 0.2f, 6, 0, 30, 2, 1 * Projectile.Opacity, true, "Redemption/NPCs/Bosses/Neb/GiantStar_Proj", RedeHelper.RandomRotation());
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 1.1f * Projectile.timeLeft / 120;
        }
        private readonly int NUMPOINTS = 50;
        public Color baseColor = Color.Pink;
        public Color endColor = RedeColor.NebColour;
        public Color edgeColor = Color.Purple;
        private List<Vector2> cache;
        private List<Vector2> cache2;
        private DanTrail trail;
        private DanTrail trail2;
        private readonly float thickness = 4f;
        public override bool PreDraw(ref Color lightColor)
        {
            if (ProjType == 0)
            {
                Vector2 drawOrigin = new(TextureAssets.Projectile[Projectile.type].Value.Width * 0.5f, Projectile.height * 0.5f);
                for (int k = 0; k < Projectile.oldPos.Length; k++)
                {
                    Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                    Color color = Projectile.GetAlpha(new Color(255, 255, 255, 0)) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                    Main.EntitySpriteDraw(TextureAssets.Projectile[Projectile.type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
                }
                Main.EntitySpriteDraw(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
                return false;
            }
            else
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                Vector2 drawOrigin = new(CommonTextures.WhiteOrb.Width() / 2, CommonTextures.WhiteOrb.Height() / 2);
                Main.EntitySpriteDraw(CommonTextures.WhiteOrb.Value, Projectile.Center - (Projectile.velocity / 20) - Main.screenPosition, null, Color.Pink, Projectile.rotation, drawOrigin, 1 * Projectile.Opacity, SpriteEffects.None, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();

                Main.spriteBatch.End();
                Effect effect = Terraria.Graphics.Effects.Filters.Scene["MoR:GlowTrailShader"]?.GetShader().Shader;

                Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
                Matrix view = Main.GameViewMatrix.ZoomMatrix;
                Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

                effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
                effect.Parameters["sampleTexture"]?.SetValue(CommonTextures.Trail_4.Value);
                effect.Parameters["time"]?.SetValue(Main.GameUpdateCount * 0.05f);
                effect.Parameters["repeats"]?.SetValue(1f);

                trail?.Render(effect);
                trail2?.Render(effect);

                Main.spriteBatch.BeginDefault();
                return true;
            }
        }
        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(12),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 6 * mult * Projectile.Opacity;
            },
            factor =>
            {
                if (factor.X > 0.99f)
                    return Color.Transparent;

                return edgeColor * 0.1f * factor.X * Projectile.Opacity;
            });
            trail2 = new DanTrail(RedeGraphics.Instance.Primitives, new RoundedTip(12),
            factor =>
            {
                float mult = factor;
                if (mult < 0.01f)
                {
                    mult = 0.01f;
                }

                return thickness * 3 * mult * Projectile.Opacity;
            },
            factor =>
            {
                float progress = EaseFunction.EaseCubicOut.Ease(1 - factor.X);
                return Color.Lerp(baseColor, endColor, EaseFunction.EaseCubicIn.Ease(progress)) * (1 - progress) * Projectile.Opacity;
            });
        }
        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity * 2);
            trail2.SetPositions(cache2.ToArray(), Projectile.Center + Projectile.velocity * 2);
        }
    }
    public class PiercingNebula_TinyStar : ModProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.alpha = 5;
            Projectile.scale = Main.rand.NextFloat(.1f, .3f);
            Projectile.noEnchantmentVisuals = true;

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = 60;
            Projectile.penetrate = 1;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 1;

            randRot = Main.rand.NextFloat(0f, 360f);
        }
        public override void AI()
        {
            Projectile.rotation += 0.1f;
            Projectile.velocity *= 0.96f;

            if (Projectile.penetrate > 0)
            {
                Projectile.Opacity = Utils.GetLerpValue(0, 20, Projectile.timeLeft, true);
                if (Projectile.ai[1] == 1)
                {
                    Projectile.velocity = Projectile.velocity.RotateRandom(0.25f);
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 600, Projectile.Center, true))
                    {
                        Projectile.timeLeft = 60;
                        Projectile.Move(target.Center, 30, 20, speedMultiplier: 1.1f);
                    }
                }
            }
            else
            {
                Projectile.alpha += 25;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
        }
        float randRot;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            float amount = MathHelper.Lerp(0f, 1f, Main.GlobalTimeWrappedHourly * 64f % 360 / 360);
            Color hsl = Main.hslToRgb(amount, 1f, 0.75f);
            Color color2 = Color.Multiply(new(hsl.R, hsl.G, hsl.B, 0), Projectile.Opacity);
            Main.spriteBatch.Draw(CommonTextures.RainbowParticle2.Value, Projectile.Center - Main.screenPosition, null, color2, randRot.InRadians().AngleLerp((randRot + 90f).InRadians(), (120f - Projectile.timeLeft) / 120f), new Vector2(71, 21), 0.75f * Projectile.scale, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(CommonTextures.RainbowParticle2.Value, Projectile.Center - Main.screenPosition, null, color2, randRot.InRadians().AngleLerp((randRot + 90f).InRadians(), (120f - Projectile.timeLeft) / 120f) + MathHelper.PiOver2, new Vector2(71, 21), 0.75f * Projectile.scale, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(tex, Projectile.Center - Main.screenPosition, null, color2 * .5f, randRot.InRadians().AngleLerp((randRot + 90f).InRadians(), (120f - Projectile.timeLeft) / 120f), new Vector2(114 / 2, 114 / 2), Projectile.scale + .5f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(CommonTextures.GlowParticle.Value, Projectile.Center - Main.screenPosition, null, color2, Projectile.rotation, new Vector2(64, 64), Projectile.scale * .3f, SpriteEffects.None, 0f);
            return false;
        }
    }

}