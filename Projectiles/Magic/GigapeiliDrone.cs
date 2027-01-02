using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class GigapeiliDrone : ModProjectile
    {
        public override string Texture => "Redemption/Projectiles/Minions/MicroshieldDrone";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Gigapeili Drone");
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3600;
            Projectile.localAI[1] = 10;
        }
        public override bool ShouldUpdatePosition() => Projectile.ai[0] == 1;
        public Player Owner => Main.player[Projectile.owner];
        public ref float PulseTimer => ref Projectile.localAI[0];
        public ref float ReturnTimer => ref Projectile.localAI[1];
        private Vector2 origPos;
        private Vector2 targetPos;
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(origPos);
            writer.WriteVector2(targetPos);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            origPos = reader.ReadVector2();
            targetPos = reader.ReadVector2();
        }
        private bool spawned;
        public override void AI()
        {
            if (!spawned)
            {
                spawned = true;
                origPos = Projectile.Center;
                Vector2 vel = Projectile.velocity.SafeNormalize(default);
                float dist = 0;
                Vector2 pos = origPos;
                for (int i = 0; i < 50; i++)
                {
                    if (!Collision.CanHitLine(pos, 2, 2, pos + vel * 16, 2, 2))
                    {
                        pos -= vel * 16;
                        break;
                    }
                    pos += vel * 16;
                    dist += vel.Length() * 16;
                    if (Projectile.OwnedLocally)
                    {
                        Projectile.netUpdate = true;
                        if (Owner.Center.Distance(Main.MouseWorld) < dist)
                        {
                            pos -= vel * 16;
                            break;
                        }
                    }
                }
                targetPos = pos;
            }
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            if (Owner.dead || !Owner.active)
                Projectile.Kill();

            if (Projectile.ai[0] is 1)//return to player
            {
                ReturnTimer++;
                Projectile.rotation.SlowRotation((Owner.Center - Projectile.Center).ToRotation(), MathHelper.Pi / 90);
                Projectile.Move(Owner.Center, ReturnTimer, 1);
                if (Projectile.Hitbox.Intersects(Owner.Hitbox))
                {
                    SoundEngine.PlaySound(CustomSounds.ShootChange, Owner.position);
                    Projectile.Kill();
                }
                return;
            }
            if (Projectile.timeLeft < 90)
            {
                Projectile.ai[0] = 1;
                Projectile.netUpdate = true;
            }
            if (Projectile.timeLeft > 3540)
            {
                float p = EaseFunction.EaseQuinticOut.Ease(MathF.Min(PulseTimer / 60f, 1));
                Projectile.Center = Vector2.Lerp(origPos, targetPos, p);
                Projectile.rotation = ReturnTimer;
                ReturnTimer *= 0.9f;
                Projectile.netUpdate = true;
            }
            else
            {
                Projectile.velocity *= 0;
                for (int j = 0; j < Main.maxProjectiles; j++)
                {
                    Projectile proj = Main.projectile[j];
                    if (!proj.active || proj.type != ProjectileType<GigapeiliBolt>() || proj.ai[0] != 0)
                        continue;

                    if (!MiscHelper.CheckCircularCollision(Projectile.Center, 100, proj.Hitbox))
                        continue;

                    SoundEngine.PlaySound(SoundID.NPCHit34, Projectile.position);

                    proj.damage = (int)(proj.damage * 1.5f);
                    proj.extraUpdates += 1;
                    proj.ai[0] = 1;
                    proj.ai[1] = Projectile.whoAmI;
                    proj.netUpdate = true;
                }
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.7f, 0f, 0f);
            if (PulseTimer++ > 60)
                PulseTimer = 0;
        }

        public static float c = 1f / 255f;
        public Color innerColor = new(150 * c * 0.5f, 20 * c * 0.5f, 54 * c * 0.5f, 1f);
        public Color borderColor = new(215 * c, 79 * c, 214 * c, 1f);

        public override bool PreDraw(ref Color lightcolor)
        {
            Main.spriteBatch.End();
            Texture2D texture = Request<Texture2D>("Redemption/Textures/PlainCircle").Value;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2, texture.Height / 2);

            Effect ShieldEffect = Request<Effect>("Redemption/Effects/Shield").Value;
            Texture2D HexagonTexture = Request<Texture2D>("Redemption/Textures/Hexagons").Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;

            ShieldEffect.Parameters["offset"]?.SetValue(new Vector2(0.2f, 0f));
            ShieldEffect.Parameters["sampleTexture"]?.SetValue(HexagonTexture);
            ShieldEffect.Parameters["time"]?.SetValue(Main.GlobalTimeWrappedHourly * 6);
            ShieldEffect.Parameters["border"]?.SetValue(Color.Multiply(borderColor, .5f).ToVector4());
            ShieldEffect.Parameters["inner"]?.SetValue(Color.Multiply(innerColor, .5f).ToVector4());
            ShieldEffect.Parameters["sinMult"]?.SetValue(3f);
            ShieldEffect.Parameters["spriteRatio"]?.SetValue(new Vector2(3f, 3f));
            ShieldEffect.Parameters["conversion"]?.SetValue(new Vector2(1f / (texture.Width / 2), 1f / (texture.Height / 2)));
            ShieldEffect.Parameters["frameAmount"]?.SetValue(1f);
            Main.spriteBatch.BeginAdditive(true);
            ShieldEffect.CurrentTechnique.Passes[0].Apply();
            if (Projectile.ai[0] != 1)
            {
                Main.EntitySpriteDraw(texture, pos, rect, Color.Red * 0.2f, 0, origin, 1, effects, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return true;
        }

        public override void PostDraw(Color lightColor)
        {
            Texture2D circle = Request<Texture2D>("Redemption/Textures/RadialTelegraph3").Value;

            Rectangle rect = new(0, 0, circle.Width, circle.Height);
            Vector2 origin = new(circle.Width / 2, circle.Height / 2);

            Color colour = new(255, 0, 0);
            Vector2 position = Projectile.Center + Vector2.UnitY * 1 - Main.screenPosition;
            float scale;
            float opacity;

            if (PulseTimer <= 30)
            {
                scale = EaseFunction.EaseQuadOut.Ease(PulseTimer / 32);
                opacity = 1f;
            }
            else if (PulseTimer < 60)
            {
                opacity = 1f - (PulseTimer - 30) / 30;
                scale = 1 + (PulseTimer - 30) / 320;
            }
            else scale = opacity = 0f;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (Projectile.ai[0] != 1)
            {
                Main.EntitySpriteDraw(circle, position, new Rectangle?(rect), colour, Projectile.rotation - MathHelper.PiOver2, origin, 0.43f, 0, 0);
                Main.EntitySpriteDraw(circle, position, new Rectangle?(rect), colour * opacity, Projectile.rotation - MathHelper.PiOver2, origin, 0.43f * scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}
