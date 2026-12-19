using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Helpers;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class EmeraldOpus_Proj2 : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 78;
            Projectile.height = 78;
            Projectile.scale = 1.25f;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3600;
        }

        public float Timer;
        public float hitNumber;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, Projectile.Opacity * 0.7f, 0f);
            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.active || player.Center.DistanceSQ(Projectile.Center) > 10000 * 10000)
                Projectile.Kill();

            for (int j = 0; j < Main.maxProjectiles; j++)
            {
                Projectile proj = Main.projectile[j];
                if (!proj.active || proj.type != ProjectileType<EmeraldOpus_Proj1>() || proj.ai[0] != 0)
                    continue;

                if (!MiscHelper.CheckCircularCollision(Projectile.Center, 80, proj.Hitbox))
                    continue;

                for (int i = 0; i < 12; i++)
                {
                    Vector2 vel = Projectile.velocity.RotateRandom(.25f) * 0.5f;
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, vel.X, vel.Y, Scale: 1);
                    Main.dust[d].noGravity = true;
                }
                SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact, Projectile.position);
                proj.ai[0] = 1;
                hitNumber++;
            }

            if (hitNumber >= 20)
            {
                for (int i = 0; i < 30; i++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 20), Main.rand.NextVector2Unit().ToRotation()), ProjectileType<EmeraldOpus_Proj1>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 2);
                }
                if (Main.netMode != NetmodeID.Server)
                {
                    int d = Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 20), Main.rand.NextVector2Unit().ToRotation()), Find<ModGore>("Redemption/EmeraldOpusGore2").Type);
                    Main.gore[d].timeLeft = 30;
                    for (int i = 0; i < 4; i++)
                    {
                        d = Gore.NewGore(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.PolarVector(Main.rand.NextFloat(10, 20), Main.rand.NextVector2Unit().ToRotation()), Find<ModGore>("Redemption/EmeraldOpusGore" + (i + 1)).Type);
                        Main.gore[d].timeLeft = 30;
                    }
                }
                SoundEngine.PlaySound(CustomSounds.GuardBreak with { Volume = 2f, Pitch = .51f }, Projectile.position);
                RedeDraw.SpawnExplosion(Projectile.Center, Color.LightSeaGreen, shakeAmount: 20, tex: "Redemption/Textures/HolyGlow2");
                Projectile.Kill();
            }
            if (Projectile.ai[0] != 0)
            {
                if (player.Center.Distance(Projectile.Center) > 100)
                {
                    Projectile.Move(player.Center, 30, 40);
                    Timer = 0;
                }
                else
                    Projectile.ai[0] = 0;
            }
            if (Timer++ >= 10)
                Projectile.velocity *= .9f;
        }

        public float[] randomDir = new float[4];
        public override void OnSpawn(IEntitySource source)
        {
            for (int i = 0; i < 4; i++)
                randomDir[i] = Main.rand.NextFloat(100, 140);
        }
        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Vector2 v = Projectile.Center;
            float num = hitNumber / 20;
            Vector2 shake = Main.rand.NextVector2Unit() * num * 10;

            if (hitNumber >= 5)
                DrawLight(v + shake, 1);
            if (hitNumber >= 10)
                DrawLight(v + shake, 2);
            if (hitNumber >= 15)
                DrawLight(v + shake, 3);
            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, v + shake - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation + Main.GlobalTimeWrappedHourly, origin, Projectile.scale * 0.9f * (1 + num / 10), spriteEffects);
            Main.EntitySpriteDraw(texture, v + shake - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.LightSeaGreen), Projectile.rotation + Main.GlobalTimeWrappedHourly, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public void DrawLight(Vector2 pos, int flag)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D ray = Request<Texture2D>("Redemption/Textures/Ray2").Value;
            Rectangle rect = ray.Frame();
            Vector2 origin = new(rect.Size().X / 2, rect.Size().Y);
            Main.EntitySpriteDraw(ray, pos - Main.screenPosition, rect, Projectile.GetAlpha(Color.LightSeaGreen), MathHelper.ToRadians(flag * randomDir[flag] + Main.GlobalTimeWrappedHourly * 16f), origin, Projectile.scale * 2, SpriteEffects.FlipVertically, 0);

            Texture2D beam = Request<Texture2D>("Redemption/Textures/WhiteLightBeam").Value;
            Rectangle rect2 = beam.Frame();
            Vector2 origin2 = new(rect2.Size().X / 2, rect2.Size().Y);
            Vector2 size = new Vector2(.25f, .75f) * Projectile.scale;
            Main.EntitySpriteDraw(beam, pos - Main.screenPosition, rect2, Projectile.GetAlpha(Color.LightSeaGreen), MathHelper.ToRadians(flag * randomDir[flag] + Main.GlobalTimeWrappedHourly * 16f), origin2, size, SpriteEffects.FlipVertically, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}