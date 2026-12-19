using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class OmegaZapLaser_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Textures/CultistOrb";
        public Vector2[] oldPos = new Vector2[10];
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.penetrate = 8;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 3600;
            Projectile.extraUpdates = 6;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.scale = 0.1f;
        }

        public override bool? CanCutTiles() => false;
        public ref float Element => ref Projectile.ai[1];
        private Color elemColor;
        bool onSpawn;

        public override void AI()
        {
            if (!onSpawn)
            {
                if (Element > 0)
                {
                    elemColor = Element switch
                    {
                        2 => Color.Orange,
                        3 => Color.SkyBlue,
                        4 => Color.LightCyan,
                        5 => Color.SandyBrown,
                        6 => Color.LightGray,
                        7 => Color.LightYellow,
                        8 => Color.LightGoldenrodYellow,
                        9 => Color.MediumSlateBlue,
                        10 => Color.LawnGreen,
                        11 => Color.MediumPurple,
                        12 => Color.IndianRed,
                        13 => Color.LightPink,
                        14 => Color.Pink,
                        15 => Color.OrangeRed,
                        _ => Color.LightBlue,
                    };
                    Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[(int)Element] = 1;
                }

                if (Main.rand.NextBool())
                    Projectile.tileCollide = false;

                onSpawn = true;

                Projectile.netUpdate = true;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;

            Lighting.AddLight(Projectile.Center, Main.DiscoColor.ToVector3());

            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.scale += 0.01f;
            Projectile.scale = MathHelper.Clamp(Projectile.scale, 0, 1);

            NPC target = null;
            if (RedeHelper.ClosestNPC(ref target, 9999, Projectile.Center, true))
            {
                if (Projectile.ai[2] >= 1)
                {
                    Projectile.ai[2]++;
                    Projectile.tileCollide = false;

                    ringOpacity += 0.01f;
                    ringOpacity = MathHelper.Min(ringOpacity, 2);
                    if (Projectile.ai[2] < 60)
                        Projectile.Move(target.Center, 10, 60, false, true);
                    else
                        Projectile.Move(target.Center, 10, 60);
                }
                else
                {
                    if (Main.player[Projectile.owner].ownedProjectileCounts[Type] >= 70)
                    {
                        Projectile.ai[2] = 1;
                        Projectile.penetrate = 1;
                        Projectile.velocity *= 0;
                        Projectile.ResetLocalNPCHitImmunity();
                    }
                }
            }

            if (Projectile.timeLeft % 10 == 0)
            {
                for (int k = oldPos.Length - 1; k > 0; k--)
                {
                    oldPos[k] = oldPos[k - 1];
                }
                oldPos[0] = Projectile.Center;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Main.rand.NextBool(20))
                modifiers.ScalingArmorPenetration += 1f;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Projectile.velocity *= 0.95f;

            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .8f, Main.DiscoColor, .99f, .98f, 20);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .4f, Main.DiscoColor, .99f, .98f, 20);
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[2] >= 1)
            {
                SoundEngine.PlaySound(CustomSounds.EnergyBeam, Projectile.Center);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, new(4f), Main.DiscoColor, 20);
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, new(3f), Main.DiscoColor, 40);

                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
            }

            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit, 400);

            if (Main.rand.NextBool(100))
                target.RedemptionGuard().GuardPoints = 0;

            if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.ai[2] <= 0)
            {
                if (Main.rand.NextBool(5 * (1 + (int)Projectile.ai[0])))
                {
                    int element = 0;
                    if (Main.rand.NextBool(2))
                        element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotatedByRandom(3.14f) * Main.rand.NextFloat(0.25f, 1.25f), Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, element);
                }
                if (Main.rand.NextBool(5 * (1 + (int)Projectile.ai[0])))
                {
                    int element = 0;
                    if (Main.rand.NextBool(2))
                        element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotatedByRandom(3.14f) * Main.rand.NextFloat(0.25f, 1.25f), Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, element);
                }
                if (Main.rand.NextBool(5 * (1 + (int)Projectile.ai[0])))
                {
                    int element = 0;
                    if (Main.rand.NextBool(2))
                        element = Main.rand.Next(ElementID.Arcane, ElementID.Explosive + 1);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity.RotatedByRandom(3.14f) * Main.rand.NextFloat(0.25f, 1.25f), Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, element);
                }
            }

            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .8f, Main.DiscoColor, .99f, .98f, 20);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .4f, Main.DiscoColor, .99f, .98f, 20);

            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, new(3f), elemColor, 20);
            RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, new(2f), elemColor, 40);
        }
        public override void OnKill(int timeLeft)
        {
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .8f, Main.DiscoColor, .99f, .98f, 20);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center + Projectile.velocity, Vector2.Zero, .4f, Main.DiscoColor, .99f, .98f, 20);
        }

        float ringOpacity = 1;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            for (int k = oldPos.Length - 1; k >= 0; k -= 1)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                float alpha = 1f - (k + 1) / (float)(oldPos.Length + 2);
                Main.EntitySpriteDraw(texture.Value, drawPos, rect, Main.DiscoColor.WithAlpha(0) * .5f * alpha * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale * .2f * alpha, 0, 0);
            }
            Main.EntitySpriteDraw(texture.Value, position, rect, Projectile.GetAlpha(Main.DiscoColor.WithAlpha(0)) * .5f, Projectile.rotation, origin, Projectile.scale * .2f, 0, 0);
            Main.EntitySpriteDraw(texture.Value, position, rect, Projectile.GetAlpha(Main.DiscoColor.WithAlpha(0)) * .5f, Projectile.rotation, origin, Projectile.scale * .2f, 0, 0);

            Asset<Texture2D> flare = CommonTextures.magic_01;
            origin = flare.Size() / 2;
            Main.EntitySpriteDraw(flare.Value, position, null, Main.DiscoColor.WithAlpha(0f) * .2f * ringOpacity, Main.GlobalTimeWrappedHourly * 3, origin, Projectile.scale * 1f * .15f, 0, 0);
            Main.EntitySpriteDraw(flare.Value, position, null, Main.DiscoColor.WithAlpha(0f) * .4f * ringOpacity, -Main.GlobalTimeWrappedHourly * 5, origin, Projectile.scale * 0.6f * .12f, 0, 0);

            flare = CommonTextures.WhiteFlare;
            origin = flare.Size() / 2;
            Main.EntitySpriteDraw(flare.Value, position, null, Main.DiscoColor.WithAlpha(0f), Main.GlobalTimeWrappedHourly * 3, origin, Projectile.scale * 1f, 0, 0);
            Main.EntitySpriteDraw(flare.Value, position, null, Color.White.WithAlpha(0f), -Main.GlobalTimeWrappedHourly * 5, origin, Projectile.scale * 0.6f, 0, 0);
            return false;
        }
    }
}
