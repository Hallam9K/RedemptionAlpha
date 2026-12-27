using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class ShinkiteAxe : TrueMeleeProjectile
    {
        private Vector2 startVector;
        private Vector2 vector;
        public ref float Length => ref Projectile.localAI[0];
        public ref float Rot => ref Projectile.localAI[1];
        public ref float Timer => ref Projectile.localAI[2];
        public int pauseTimer;
        public float progress;
        public float SwingSpeed;
        public override void SetSafeDefaults()
        {
            Projectile.aiStyle = -1;
            Projectile.width = 76;
            Projectile.height = 76;
            Projectile.alpha = 255;
        }
        private Player player => Main.player[Projectile.owner];
        public override void AI()
        {
            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            player.itemTime = 2;
            player.itemAnimation = 2;
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) + vector;
            SwingSpeed = 1 / player.GetTotalAttackSpeed(DamageClass.Melee);

            float angle = (Main.MouseWorld - player.Center).ToRotation();

            Projectile.spriteDirection = player.direction;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - player.Center).ToRotation() + MathHelper.PiOver4;
            else
                Projectile.rotation = (Projectile.Center - player.Center).ToRotation() + 3 * MathHelper.PiOver4;

            player.SetCompositeArmFront(true, Length >= 100 ? Player.CompositeArmStretchAmount.Full : Player.CompositeArmStretchAmount.Quarter, (player.Center - Projectile.Center).ToRotation() + MathHelper.PiOver2);
            if (Projectile.OwnedLocally && --pauseTimer <= 0)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        progress = Timer / (60 * SwingSpeed);
                        if (Timer++ == 0)
                        {
                            Length = 70;
                            startVector = RedeHelper.PolarVector(1, Projectile.velocity.ToRotation() - (3 * MathHelper.PiOver4 * Projectile.spriteDirection));
                        }
                        if (Timer == 20)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Swing1 with { Pitch = -.6f }, player.position);
                        }
                        if (progress < 1f)
                        {
                            Rot = MathHelper.ToRadians(120 + 108f * MathF.Atan(3 * MathHelper.Pi * (progress - 0.5f))) * Projectile.spriteDirection;
                            vector = startVector.RotatedBy(Rot) * Length;
                        }
                        else
                            Projectile.Kill();
                        break;
                }
            }

            if (Timer > 2)
                Projectile.alpha = 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            //Blade
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 v = Projectile.Center;
            Main.EntitySpriteDraw(texture, v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            //Swing effect
            Texture2D Swing = Request<Texture2D>("Redemption/Textures/BladeSwing").Value;
            float rotation = 0.5f * Rot + startVector.ToRotation();
            if (Projectile.spriteDirection == -1)
                rotation = 0.5f * Rot + startVector.ToRotation() + MathHelper.PiOver2;
            Vector2 Center = player.RotatedRelativePoint(player.MountedCenter);
            Rectangle rectangle = Swing.Frame(1, 4);
            Vector2 origin = rectangle.Size() / 2f;
            float opacity = 1 / (1 + 600 * ((progress - 0.5f) * (progress - 0.5f)));
            float fromValue = Lighting.GetColor(Projectile.Center.ToTileCoordinates()).ToVector3().Length() / (float)Math.Sqrt(3.0);
            float scale = Projectile.ai[0] == 2 ? 1.5f : 1f;
            if (Projectile.ai[0] == 0 || Projectile.ai[0] == 2)
            {
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 0), Color.DarkRed * opacity * 0.15f, rotation + player.direction * 0.01f, origin, scale * Projectile.scale * 1.3f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 1), Color.DarkRed * fromValue * opacity * 0.3f, rotation, origin, scale * Projectile.scale * 1.2f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 2), Color.DarkRed * fromValue * opacity * 0.5f, rotation, origin, scale * Projectile.scale * 1.3f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 3), Color.DarkRed * 0.7f * opacity, rotation + player.direction * 0.01f, origin, scale * Projectile.scale * 1.3f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 3), Color.DarkRed * 0.6f * opacity, rotation + player.direction * 0.01f, origin, scale * Projectile.scale, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 3), Color.DarkRed * 0.5f * opacity, rotation + player.direction * -0.05f, origin, scale * Projectile.scale * 0.8f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 3), Color.DarkRed * 0.4f * opacity, rotation + player.direction * -0.1f, origin, scale * Projectile.scale * 0.6f, effects, 0f);
            }
            return false;
        }
    }
}